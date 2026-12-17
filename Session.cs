using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Spotibai
{
    internal class Session
    {
        public static int? UserId = null;
        public static string Username = "Guest";
        public static string Role = "guest";

        public static bool isAdmin => Role == "admin";
        public static bool isGuest => Role == "guest";

        public static void Logout()
        {
            UserId =null;
            Username = "Guest";
            Role = "guest";
        }
    }
}
