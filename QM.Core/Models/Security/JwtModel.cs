using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QM.Core.Models.Security
{
    public static class JwtModel
    {

        public static string Issuer { get; set; }
        public static string Audience { get; set; }
        public static string Key { get; set; }


        public static void Configure(string issuer, string audience, string key)
        {
            Issuer = issuer;
            Audience = audience;
            Key = key;
        }

    }
}
