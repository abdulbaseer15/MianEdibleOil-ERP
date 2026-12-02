using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace IAGDataSyncApp
{
    class NetworkShare
    {
        [DllImport("mpr.dll")]
        private static extern int WNetAddConnection2(
            ref NetResource netResource,
            string password,
            string username,
            int flags);

        [DllImport("mpr.dll")]
        private static extern int WNetCancelConnection2(string name, int flags, bool force);

        [StructLayout(LayoutKind.Sequential)]
        private struct NetResource
        {
            public int Scope;
            public int Type;
            public int DisplayType;
            public int Usage;
            public string LocalName;
            public string RemoteName;
            public string Comment;
            public string Provider;
        }

        public static void Connect(string networkPath, string username, string password)
        {
            NetResource netResource = new NetResource
            {
                Type = 1, // Disk
                RemoteName = networkPath
            };

            int result = WNetAddConnection2(ref netResource, password, username, 0);
            if (result != 0)
            {
                throw new Win32Exception(result, "Error connecting to remote share");
            }
        }

        public static void Disconnect(string networkPath)
        {
            int result = WNetCancelConnection2(networkPath, 0, true);
            if (result != 0)
            {
                throw new Win32Exception(result, "Error disconnecting from remote share");
            }
        }
    }
}
