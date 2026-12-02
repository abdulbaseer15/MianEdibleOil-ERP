using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using iTextSharp.text;
using iTextSharp.text.html.simpleparser;
using iTextSharp.text.pdf;
using System.Web.UI;
namespace IAGDataSyncApp
{
    public partial class DataSync : MetroFramework.Forms.MetroForm
    {
        public DataSync()
        {
            InitializeComponent();
        }

        private void DataSync_Load(object sender, EventArgs e)
        {
            metroProgressSpinner1.Value += 20;

         
        }
             
        private static void EmailSyncFunc()
        {
            try
            {
                
                bool connection = CheckForInternetConnection();
                //bool connection = true;
                if (connection == true)
                {
                   //Yaqoob-PC Local PC
                  //  string connectionString = "Data Source=YAQOOB-PC;Initial Catalog=GharibSons;User ID=sa;Password=123;";
                    //string connectionString = "Data Source=.;Initial Catalog=WBMS_SPT;Integrated Security=True";
                    
                    //Sufi Sheraz (Hemaish Flyweighbridge)
                    string connectionString = "Data Source=DESKTOP-QI6H2EA;Initial Catalog=N_Weight;Integrated Security=True;user id=sa;password=";
                   
                    SqlConnection con = new SqlConnection(connectionString);
                   
                    con.Open();

                    SqlCommand cmd11 = new SqlCommand("Select ID FROM WeightMain WHERE PartyWeight=0", con);

                    SqlDataReader reader1;
                    reader1 = cmd11.ExecuteReader();
                    DataTable dt1 = new DataTable();
                    dt1.Load(reader1);

                    var results = from myRow in dt1.AsEnumerable()

                                  select myRow;

                    foreach (var dr in results)
                    {
                        //SendPDFEmail(Convert.ToInt32(Convert.ToString(dr["ID"].ToString())), "second", con);

                       
                    }
                   
                   
                    con.Close();


                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private static void SendPDFEmail(int id, string type, SqlConnection con)
        {

            StringBuilder sb = new StringBuilder();
            string email = "";
            using (StringWriter sw = new StringWriter())
            {
                using (HtmlTextWriter hw = new HtmlTextWriter(sw))
                {

                    string contactNo = "32579286,32572905";
                    sb.Append("<table width='100%' cellspacing='0' cellpadding='2'>");
                    sb.Append("<tr><td align='center' style='background-color: #18B5F0' colspan = '2'><b>SPT WEIGHBRIDGE</b></td></tr>");
                    sb.Append("<tr><td colspan = '2'></td></tr>");
                    sb.Append("<tr><td><b>Contact No:</b>");
                    sb.Append(contactNo);
                    sb.Append("</td><td><b>Date: </b>");
                    sb.Append(DateTime.Now);
                    sb.Append("</td></tr>");
                    sb.Append("</table>");
                    sb.Append("<br />");

                    SqlCommand cmd = new SqlCommand("Select IsReceived from WeightMain where WeightMain.ID='" + id + "'", con);
                    string isrecieved = cmd.ExecuteScalar().ToString();
                    SqlCommand cmd2 = null;
                    if (isrecieved.Equals("False"))
                    {
                        cmd2 = new SqlCommand("select WeightMain.ID ,WeightMain.VehcileNo,WeightMain.PartyCode,WeightMain.PartyName as PartyName,WeightMain.ProductCode,WeightMain.ProductName as ProductName,WeightMain.FirstWeight,isnull(WeightMain.SecondWeight,0) as SecondWeight,WeightMain.NetWeight,REPLACE(CONVERT(CHAR(10), WeightMain.FirstDate, 103), '/', '-') as FirstDate,WeightMain.FirstTime,REPLACE(CONVERT(CHAR(10),WeightMain.SecondDate, 103), '/', '-') as SecondDate,WeightMain.SecondTime,WeightMain.MondsAlter,WeightMain.Monds,0 as CacheReceipt,WeightMain.Comments,WeightMain.Kgs,WeightMain.KgsAlter,isnull(WeightMain.IndexNo,0) as IndexNo,isnull(WeightMain.ChalanNo,0) as ChalanNo ,isnull(WeightMain.PartyWeight,0) as PartyWeight,Party.Email as Email,WeightMain.BookNo from WeightMain join Party On WeightMain.PartyCode=Party.ID join Product on WeightMain.ProductCode=Product.ID where WeightMain.ID=" + id + "", con);

                        //SqlDataAdapter adp = new SqlDataAdapter("select WeightMain.ConsumerNo as WeightID,WeightMain.VehcileNo as VehicleNo,WeightMain.PartyCode as PartyID,WeightMain.PartyName as PartyName,WeightMain.ProductCode as ProductID,WeightMain.ProductName as ProductName,WeightMain.FirstWeight,isnull(WeightMain.SecondWeight,0) as SecondWeight,WeightMain.NetWeight,REPLACE(CONVERT(CHAR(10), WeightMain.FirstDate, 103), '/', '-') as FirstDate,WeightMain.FirstTime,REPLACE(CONVERT(CHAR(10), WeightMain.SecondDate, 103), '/', '-') as SecondDate,WeightMain.SecondTime,WeightMain.MondsAlter,WeightMain.Monds,0 as CacheRecpeit,WeightMain.Comments,(Select '" + UserName + "') as UserName ,(select KGPM from CompanyInfo) as KgPerMonds,(select KGPM from CompanyInfo) as KgPerMonds,(select FactoryName from CompanyInfo) as FactoryName,(select FactoryAddress from CompanyInfo) as FactoryAddress,WeightMain.Kgs,WeightMain.KgsAlter,WeightMain.TypeSecond,WeightMain.TypeFirst,WeightMain.ContainerNo as UserFirst,WeightMain.IndexNo as UserSecond,WeightMain.ChalanNo as UpdatedBy from WeightMain  where WeightMain.ID='" + WeightId + "'", con);

                        
                    }
                    if (isrecieved.Equals("True"))
                    {
                        cmd2 = new SqlCommand("select WeightMain.ID ,WeightMain.VehcileNo,WeightMain.PartyCode,WeightMain.PartyName as PartyName,WeightMain.ProductCode,WeightMain.ProductName as ProductName,WeightMain.FirstWeight,isnull(WeightMain.SecondWeight,0) as SecondWeight,WeightMain.NetWeight,REPLACE(CONVERT(CHAR(10), WeightMain.FirstDate, 103), '/', '-') as FirstDate,WeightMain.FirstTime,REPLACE(CONVERT(CHAR(10),WeightMain.SecondDate, 103), '/', '-') as SecondDate,WeightMain.SecondTime,WeightMain.MondsAlter,WeightMain.Monds,WeightMain.CacheReceipt,WeightMain.Comments,WeightMain.Kgs,WeightMain.KgsAlter,isnull(WeightMain.IndexNo,0) as IndexNo,isnull(WeightMain.ChalanNo,0) as ChalanNo ,isnull(WeightMain.PartyWeight,0) as PartyWeight,Party.Email as Email,WeightMain.BookNo from WeightMain join Party On WeightMain.PartyCode=Party.ID join Product on WeightMain.ProductCode=Product.ID where WeightMain.ID=" + id + "", con);

                    }

                   // SqlCommand cmd = new SqlCommand("select WeightMain.ID ,WeightMain.VehcileNo,WeightMain.PartyCode,WeightMain.PartyName as PartyName,WeightMain.ProductCode,WeightMain.ProductName as ProductName,WeightMain.FirstWeight,isnull(WeightMain.SecondWeight,0) as SecondWeight,WeightMain.NetWeight,REPLACE(CONVERT(CHAR(10), WeightMain.FirstDate, 103), '/', '-') as FirstDate,WeightMain.FirstTime,REPLACE(CONVERT(CHAR(10),WeightMain.SecondDate, 103), '/', '-') as SecondDate,WeightMain.SecondTime,WeightMain.MondsAlter,WeightMain.Monds,WeightMain.CacheReceipt,WeightMain.Comments,WeightMain.Kgs,WeightMain.KgsAlter,isnull(WeightMain.IndexNo,0) as IndexNo,isnull(WeightMain.ChalanNo,0) as ChalanNo ,isnull(WeightMain.PartyWeight,0) as PartyWeight,Party.Email as Email from WeightMain join Party On WeightMain.PartyCode=Party.ID join Product on WeightMain.ProductCode=Product.ID where WeightMain.ID=" + id + "", con);

                    SqlDataReader reader;

                    reader = cmd2.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            email = Convert.ToString(reader["Email"]);
                          
                            sb.Append("<table border = '1'>");

                            sb.Append("<tr>");

                            sb.Append("<td>");
                            sb.Append("Sr No");
                            sb.Append("</td>");

                            sb.Append("<td>");
                            sb.Append(Convert.ToString(reader["BookNo"]));
                            //sb.Append(Convert.ToString(reader["ID"]));
                            sb.Append("</td>");
                            sb.Append("</tr>");

                            sb.Append("<tr>");

                            sb.Append("<td>");
                            sb.Append("Vehicle No");
                            sb.Append("</td>");

                            sb.Append("<td>");
                            sb.Append("<b>" + Convert.ToString(reader["VehcileNo"]) + "</b>");
                            sb.Append("</td>");
                            sb.Append("</tr>");

                            sb.Append("<tr>");

                            sb.Append("<td>");
                            sb.Append("Product");
                            sb.Append("</td>");

                            sb.Append("<td>");
                            sb.Append(Convert.ToString(reader["ProductName"]));
                            sb.Append("</td>");
                            sb.Append("</tr>");


                            sb.Append("<tr>");

                            sb.Append("<td>");
                            sb.Append("First Weight");
                            sb.Append("</td>");

                            sb.Append("<td>");
                            sb.Append(Convert.ToString(reader["FirstWeight"]) + "kg");

                            sb.Append("</td>");
                            sb.Append("</tr>");
                            sb.Append("<tr>");

                            sb.Append("<td>");
                            sb.Append("First DateTime");
                            sb.Append("</td>");

                            sb.Append("<td>");
                            sb.Append(Convert.ToString(reader["FirstDate"]) + " " + Convert.ToString(reader["FirstTime"]));

                            sb.Append("</td>");
                            sb.Append("</tr>");
                            if (type.Equals("first"))
                            {


                                sb.Append("<tr>");

                                sb.Append("<td>");
                                sb.Append("Second Weight");
                                sb.Append("</td>");

                                sb.Append("<td>");
                                sb.Append("Not Calculated Yet");

                                sb.Append("</td>");
                                sb.Append("</tr>");


                                sb.Append("<tr>");

                                sb.Append("<td>");
                                sb.Append("Second DateTime");
                                sb.Append("</td>");

                                sb.Append("<td>");
                                sb.Append("Not Calculated Yet");

                                sb.Append("</td>");
                                sb.Append("</tr>");
                            }

                            else
                            {

                             
                                sb.Append("<tr>");

                                sb.Append("<td>");
                                sb.Append("Second Weight");
                                sb.Append("</td>");

                                sb.Append("<td>");
                                sb.Append(Convert.ToString(reader["SecondWeight"]) + "kg");

                                sb.Append("</td>");
                                sb.Append("</tr>");


                                sb.Append("<tr>");

                                sb.Append("<td>");
                                sb.Append("Second DateTime");
                                sb.Append("</td>");

                                sb.Append("<td>");
                                sb.Append( Convert.ToString(reader["SecondDate"]) + " " + Convert.ToString(reader["SecondTime"]));

                                sb.Append("</td>");
                                sb.Append("</tr>");
                            }
                            sb.Append("<tr>");
                            
                            decimal NetWeight = Convert.ToInt32(reader["FirstWeight"])> Convert.ToInt32(reader["SecondWeight"])?
                        Convert.ToInt32(reader["FirstWeight"]) - Convert.ToInt32(reader["SecondWeight"]) :
                       Convert.ToInt32(reader["SecondWeight"])- Convert.ToInt32(reader["FirstWeight"]);

                            sb.Append("<td>");
                            sb.Append("Net Weight");
                            sb.Append("</td>");

                            sb.Append("<td>");
                            sb.Append("<b>" + Convert.ToString(NetWeight) + "kg" + "</b>");
                            sb.Append("</td>");
                            sb.Append("</tr>");

                            sb.Append("<tr>");
                            sb.Append("<td>");
                            sb.Append("Amount");
                            sb.Append("</td>");

                            sb.Append("<td>");
                            sb.Append("Rs " + Convert.ToString(reader["CacheReceipt"]));
                            sb.Append("</td>");
                            sb.Append("</tr>");

                            sb.Append("</table>");

                        }
                    }

                    reader.Close();

                    //ReportDocument rpt = new ReportDocument();
                    //ReportsOperations rptOperations = new ReportsOperations();
                    //dsWeight dsweight = new dsWeight();
                    //rptOperations.GenrateWeightReport(con, dsweight, Convert.ToString(id), LoginInfo.UserName);
                    //rpt.Load(Path.Combine(Application.StartupPath, "Reports", "weight_Parchi.rpt"));
                    //rpt.SetDataSource(dsweight);

                    //Stream stream = rpt.ExportToStream(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat);
                    //stream.Seek(0, SeekOrigin.Begin);

                    System.Net.Mail.MailMessage mm = new System.Net.Mail.MailMessage("info@weighbridge.pk", email);
                    mm.Subject = "Weight ticket from SPT WEIGHBRIDGE";

                    mm.Body = sb.ToString();

                    // mm.Attachments.Add(new Attachment(stream, "weighticket.pdf"));


                    mm.IsBodyHtml = true;
                    SmtpClient smtp = new SmtpClient();
                    smtp.Host = "mail.weighbridge.pk";
                    smtp.EnableSsl = false;
                    NetworkCredential NetworkCred = new NetworkCredential();
                    NetworkCred.UserName = "info@weighbridge.pk";
                    NetworkCred.Password = "Iag@@soft123";
                    smtp.UseDefaultCredentials = true;
                    smtp.Credentials = NetworkCred;
                    smtp.Port = 26;
                    smtp.Send(mm);
                   
                    //email schedule
                    SqlCommand cmd3 = new SqlCommand("update WeightMain set WeightMain.PartyWeight=1 where WeightMain.ID=" + id + "", con);
                    cmd3.ExecuteNonQuery();
                }
            }


        }
        public static bool CheckForInternetConnection()
        {
            try
            {
                using (var client = new WebClient())
                {
                    using (client.OpenRead("http://clients3.google.com/generate_204"))
                    {
                        return true;
                    }
                }
            }
            catch
            {
                return false;
            }
        }

        private void metroProgressSpinner1_Click(object sender, EventArgs e)
        {

        }
    }
}
