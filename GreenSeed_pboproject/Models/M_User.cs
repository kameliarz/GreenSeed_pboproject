using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GreenSeed_pboproject.Models {
    public class M_User 
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string Alamat { get; set; }
        public RoleAkun Role { get; set; }
    }

   public enum RoleAkun 
   {
        admin, kasir
   }
}
