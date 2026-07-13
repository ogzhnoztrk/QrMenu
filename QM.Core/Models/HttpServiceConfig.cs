using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QM.Core.Models
{
    public static class HttpServiceConfig
    {
        public static string ip { get; set; } // 10.60.60.240
        public static int port { get; set; } //4050
        public static bool usessl { get; set; } //false
        public static string startpath { get; set; } //api


        public static string _baseUrl { get; set; } //https://12.12.12.12:8080

        public static void _UrlGenerate(string ip, int port, bool useSsl)
        {
            string link;
            if (port == 0)
            {
                 link = string.Format("{0}://{1}", (object)(useSsl ? "https" : "http"), (object)ip);

            }
            else
            {
                 link = string.Format("{0}://{1}:{2}", (object)(useSsl ? "https" : "http"), (object)ip, (object)port);

            }
            _baseUrl = link;
        }


    }
}
