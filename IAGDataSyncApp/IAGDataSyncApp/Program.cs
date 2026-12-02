using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.RegularExpressions;

namespace IAGDataSyncApp
{
    public static class Program
    {
        public static string WeightValue;
        public static string WeightType;
        public static bool Next = false;
        public static bool isThreadAlive;
        public static string IndicatorName;
        public static string allowthird;
        public static string glweight;
        public static System.Threading.Thread liveWeight;
        public static SerialPort mySerialPort = null;
        public static string rxdata;
        public static string finalweight;
        public static readonly object portLock = new object();
        private static DateTime _lastInternetCheck = DateTime.MinValue;
        private static bool _lastInternetStatus = false;
        //public static  string weighip = IAGDataSyncApp.Properties.Settings.Default["IP"].ToString();
        //public static string weighport = IAGDataSyncApp.Properties.Settings.Default["Port"].ToString();
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        /// 
        static bool isFree = true;
        public static bool isReading = false;
        private static int currentIndex = 0;
        public static string Weighbridge { get; private set; }
        public static string LocationName { get; private set; }

        // Cloud server-new                             
        static string connectionString2 = "Data Source=173.208.208.143,61926;Initial Catalog=GharibSons_WightWeb;user id=admin;password=6w%lJ!#8Cd@";

        //Yaqoob Local PC
        //static string dataConnection1 = "Data Source=Yaqoob-PC;Initial Catalog=GharibSons;user id=sa;password=123";         
        public static object locks = new object();

        [STAThread]
        static void Main()
        {

           // Live Weight
            var timerWeight = new System.Threading.Timer(
             ee =>{
                    if (!isReading)
                    loadWeight();
                  }, null, TimeSpan.Zero, TimeSpan.FromSeconds(3));

            bool isAllow = true;
            List<string> macadresses = new List<string>();

            //   Yaqoob-PC
            macadresses.Add("8CB197515551");
            macadresses.Add("6057189C167F");
            macadresses.Add("68F728783D12");
            macadresses.Add("6057189C1683");

            foreach (NetworkInterface nic in NetworkInterface.GetAllNetworkInterfaces())
            {
                if (!string.IsNullOrEmpty(Convert.ToString(nic.GetPhysicalAddress())))
                {
                    if (macadresses.Contains(Convert.ToString(nic.GetPhysicalAddress())))
                    {
                        isAllow = true;
                    }
                    //else
                    //{
                    //    isAllow = true;
                    //}
                }



            }
          
        //    isAllow = false;
            //Date check
            //if (System.DateTime.Now.Date > Convert.ToDateTime("2024-10-30"))
            //{
            //    isAllow = false;

            //} 
            
            if (isAllow)
            {
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.Run(new DataSync());
            }
            else
            {
                MessageBox.Show("Software protection card not found!Contact IAGSOFT Multan.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                Application.Exit();
            }

        }
        static int memorySpikeCount = 0;

        private static void LiveWeight(string finalWeight)
        {
            try
            {
                if (!CheckForInternetConnectionNew())
                    return;
                using (SqlConnection conCloud = new SqlConnection(connectionString2))
                {
                    conCloud.Open();
                    SqlCommand cmd2 = new SqlCommand("SELECT TOP 1 LiveWeight FROM tblLiveWeight", conCloud);

                    string LiveWeightCloud = Convert.ToString(cmd2.ExecuteScalar());

                    if (LiveWeightCloud != finalWeight)
                    {
                        cmd2.Dispose();
                        cmd2 = new SqlCommand("UPDATE tblLiveWeight SET LiveWeight=@Weight, timestamp=@Time",conCloud);
                        cmd2.Parameters.AddWithValue("@Weight", finalWeight);
                        cmd2.Parameters.AddWithValue("@Time", DateTime.Now);
                        cmd2.CommandTimeout = 480;
                        cmd2.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        public static DataTable GetCOMPortNo(SqlConnection con)
        {
            SqlCommand cmd = new SqlCommand("Select ComPort,Speed,Parity,DataBit,StopBit,PortSeting from Company", con);
            SqlDataReader reader;
            reader = cmd.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Load(reader);
            return dt;
        }
        public static string GetIndicator(SqlConnection con)
        {
            SqlCommand cmd = new SqlCommand("Select IndicatorName from Company", con);
            string IndicatorName = cmd.ExecuteScalar().ToString();
            return IndicatorName;
        }
        public static string GetAllowThird(SqlConnection con)
        {
            SqlCommand cmd = new SqlCommand("Select ThirdParty from Company", con);
            string ThirdParty = cmd.ExecuteScalar().ToString();
            return ThirdParty;
        }
        public static void loadWeight()
        {
            if (isReading) return; 
            isReading = true;
            try
            {
                MemoryOptimizer.MinimizeMemory();
                GC.Collect();
                GC.WaitForPendingFinalizers();

                lock (portLock)
                {
                    if (mySerialPort != null)
                    {
                        if (mySerialPort.IsOpen) return;  
                        else
                        {
                            mySerialPort.Dispose();
                            mySerialPort = null;
                        }
                    }

                    SqlConnection conCloud = new SqlConnection(connectionString2);
                    conCloud.Open();
                    DataTable PortSetting = GetCOMPortNo(conCloud);
                    IndicatorName = GetIndicator(conCloud);

                    allowthird = GetAllowThird(conCloud);
                    conCloud.Close();
                    Parity P;
                    if (PortSetting.Rows[0]["Parity"].ToString() == "e")
                    {
                        P = Parity.Even;
                    }
                    else if (PortSetting.Rows[0]["Parity"].ToString() == "o")
                    {
                        P = Parity.Odd;
                    }
                    else
                    {
                        P = Parity.None;
                    }
                    StopBits S;
                    if (PortSetting.Rows[0]["StopBit"].ToString() == "0")
                    {
                        S = StopBits.None;
                    }
                    else
                    {
                        S = StopBits.One;
                    }
                    Program.mySerialPort = new SerialPort("COM" + PortSetting.Rows[0]["ComPort"] + "",
                          Convert.ToInt32(PortSetting.Rows[0]["Speed"]), P,
                          Convert.ToInt32(PortSetting.Rows[0]["DataBit"]), S);

                    Program.mySerialPort.ReceivedBytesThreshold = 24;
                    Program.mySerialPort.Handshake = Handshake.None;
                    Program.mySerialPort.ReadTimeout = 500;
                    Program.mySerialPort.WriteTimeout = 500;
                    mySerialPort.DataReceived -= SerialPort7_DataReceived;
                    mySerialPort.DataReceived += SerialPort7_DataReceived;
                    mySerialPort.Open();   
                    GC.Collect();
                    GC.WaitForPendingFinalizers();

                }
            }
            catch (UnauthorizedAccessException)
            {
                Thread.Sleep(1000);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                isReading = false; 
            }
        }
        private static void SerialPort7_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            try
            {
                lock (portLock)
                {
                    if (mySerialPort == null || !mySerialPort.IsOpen)
                        return;
                    mySerialPort = (SerialPort)sender;
                    if (IndicatorName != "PNG1")
                    {
                        rxdata = mySerialPort.ReadExisting();
                    }
                    if (IndicatorName == "YH-T7E")
                    {
                        if (rxdata != null && rxdata != "")
                        {
                            string Weight = "";
                            Char[] my = rxdata.ToCharArray();
                            for (int i = 0; i < my.Length; i++)
                            {
                                if (my[i] == '=')
                                {
                                    for (int j = i + 1; j < my.Length; j++)
                                    {
                                        if (my[j] != '=')
                                        {
                                            Weight += my[j];
                                        }
                                        else
                                        {
                                            break;
                                        }
                                    }
                                    break;
                                }
                            }
                            char[] charArray = Weight.ToCharArray();
                            Array.Reverse(charArray);
                            string weight = new string(charArray);
                            weight = weight.Substring(0, weight.IndexOf("."));
                            finalweight = Convert.ToString(Convert.ToInt32(weight));
                            WeightType = "Auto";
                        }
                    }
                    else if (IndicatorName == "NG")
                    {
                        if (rxdata != null && rxdata != "")
                        {
                            int index = rxdata.IndexOf(":");
                            rxdata = rxdata.Substring(index + 2);
                            string Weight = rxdata.Substring(0, 7);
                            Weight = Regex.Replace(Weight, @"\s+", "");
                            finalweight = Convert.ToString(Convert.ToInt32(Weight));
                            WeightType = "Auto";
                        }
                    }
                    else if (IndicatorName == "D1000C")
                    {
                        if (rxdata != null && rxdata != "")
                        {
                            int index = rxdata.IndexOf("+");
                            rxdata = rxdata.Substring(index + 1).Trim();
                            string Weight = new string(rxdata.TakeWhile(char.IsDigit).ToArray());
                            finalweight = Convert.ToString(Convert.ToInt32(Weight));
                            WeightType = "Auto";
                        }
                    }
                    else if (IndicatorName == "D2000C")
                    {
                        if (rxdata != null && rxdata != "")
                        {
                            int index = rxdata.IndexOf("+");
                            rxdata = rxdata.Substring(index + 1).Trim();
                            string Weight = new string(rxdata.TakeWhile(char.IsDigit).ToArray());
                            finalweight = Convert.ToString(Convert.ToInt32(Weight));
                            WeightType = "Auto";
                        }
                    }
                    else if (IndicatorName == "D500n")
                    {
                        if (rxdata != null && rxdata != "")
                        {
                            int index = rxdata.IndexOf(" ");
                            rxdata = rxdata.Substring(index + 1);
                            string Weight = rxdata.Substring(0, 6);
                            finalweight = Convert.ToString(Convert.ToInt32(Weight));
                            WeightType = "Auto";

                        }

                    }

                    else if (IndicatorName == "XK3190")
                    {

                        if (rxdata != null && rxdata != "")
                        {
                            int index = rxdata.IndexOf("+");
                            rxdata = rxdata.Substring(index + 1);
                            string Weight = rxdata.Substring(0, 6);
                            if (Weight.Contains('.'))
                            {
                                Weight = Weight.Substring(0, Weight.IndexOf("."));
                            }
                            finalweight = Convert.ToString(Convert.ToInt32(Weight));
                            WeightType = "Auto";
                        }
                    }

                    else if (IndicatorName == "PNG1")
                    {
                        byte[] comBuffer = new byte[32];
                        mySerialPort.Read(comBuffer, 0, 32);
                        string str;
                        System.Text.ASCIIEncoding enc = new System.Text.ASCIIEncoding();
                        str = enc.GetString(comBuffer);
                        int index = str.IndexOf(")");
                        str = str.Substring(index + 2);
                        string Weight = str.Substring(0, 10);
                        Weight = Regex.Replace(Weight, @"\s+", "");

                        finalweight = Convert.ToString(Convert.ToInt32(Weight));
                        WeightType = "Auto";

                    }
                    else if (IndicatorName == "SingleStone")
                    {
                        byte[] comBuffer = new byte[32];
                        mySerialPort.Read(comBuffer, 0, 32);
                        string str;
                        System.Text.ASCIIEncoding enc = new System.Text.ASCIIEncoding();
                        str = enc.GetString(comBuffer);
                        str = Regex.Replace(str, @"\s+", "");
                        int index = str.IndexOf("n");
                        string Weight = str.Substring(index + 1, 6).ToString();
                        finalweight = Convert.ToString(Convert.ToInt32(Weight));
                        WeightType = "Auto";
                    }
                }
                LiveWeight(finalweight);
            }
            catch (Exception ex)
            {
                string exp = ex.ToString();
            }
        }
      
        public static bool CheckForInternetConnectionNew()
        {
            // Check once every 10 seconds only
            if ((DateTime.Now - _lastInternetCheck).TotalSeconds < 3)
                return _lastInternetStatus;

            try
            {
                using (var client = new WebClient())
                using (client.OpenRead("http://clients3.google.com/generate_204"))
                {
                    _lastInternetStatus = true;
                }
            }
            catch
            {
                _lastInternetStatus = false;
            }

            _lastInternetCheck = DateTime.Now;
            return _lastInternetStatus;
        }
    }
}
