using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Security.Cryptography;

namespace Passecure
{
    internal static class Session
    {
        public static string username;
        private static string userKey;

        public static void Start(string user_name, string password)
        {
            UserManager userManager = new UserManager(new Storage());
            var user = userManager.LoadUsers().Find(x => x.Username == user_name);
            userKey = Crypto.DecryptWithPassword(user.EncryptedKey, password);
            username = user_name;
        }

        public static void End()
        {
            username = null;
            userKey = null;
        }

        public static byte[] GetUserKeyBytes()
        {
            return Convert.FromBase64String(userKey);
        }
    }
}
