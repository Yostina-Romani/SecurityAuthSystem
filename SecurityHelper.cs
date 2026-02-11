using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace SecurityAuthSystem
{
    internal class SecurityHelper
    {
       public static  string Generatesalt()
        {
            byte [] bytes =new byte[16];
            using (var rng =new RNGCryptoServiceProvider())
            {
                rng.GetBytes(bytes);
            }
            return Convert.ToBase64String(bytes);
        }

        public static string hash(string pass,string salt)
        {
            using (SHA256 sha =  SHA256.Create())
            {
                string combined = pass + salt;
                byte[] bute = Encoding.UTF8.GetBytes(combined);
                byte []has=sha.ComputeHash(bute);
                return Convert.ToBase64String(has);
            }

        }
    }
}
