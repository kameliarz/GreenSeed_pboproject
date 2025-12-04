using GreenSeed_pboproject.Database;
using GreenSeed_pboproject.Models;
using Microsoft.VisualBasic.ApplicationServices;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GreenSeed_pboproject.Helpers {
    public static class AdminSeeder {

        private static DbContext dbContext = new DbContext();
        public static void Seed() 
        {
            using (NpgsqlConnection conn = new NpgsqlConnection(dbContext.connStr)) 
            {
                conn.Open();
                string query = @"INSERT INTO akun(username_akun, password_akun, email_akun, alamat_akun, role_akun)
                VALUES(@username, @password, @email, @alamat, @role::user_role)";

                using (var cmd = new NpgsqlCommand(query, conn)) {
                    M_User user = new M_User();
                    string hashedPassword = PasswordHelper.HashPassword("admin123");
                    RoleAkun role = (RoleAkun)Enum.Parse(typeof(RoleAkun), "admin");

                    cmd.Parameters.AddWithValue("@username", "admin");
                    cmd.Parameters.AddWithValue("@password", hashedPassword);
                    cmd.Parameters.AddWithValue("@email", "admin@gmail.com");
                    cmd.Parameters.AddWithValue("@role", "admin");
                    cmd.Parameters.AddWithValue("@alamat", "Jember");
                    cmd.ExecuteNonQuery();

                }
            }
        }
    }
}
