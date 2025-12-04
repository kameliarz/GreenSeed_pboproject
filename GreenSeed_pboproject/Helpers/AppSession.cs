using GreenSeed_pboproject.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GreenSeed_pboproject.Helpers {
    public static class AppSession {
        public static M_User CurrentUser { get; set; }
        public static bool IsAuthenticated => CurrentUser != null;

        public static void SetUser(M_User user) {
            CurrentUser = user;
        }

        public static void Logout() 
        {
            CurrentUser = null;
        }
    }
}
