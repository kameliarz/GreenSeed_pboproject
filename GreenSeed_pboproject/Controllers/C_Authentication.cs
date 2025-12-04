using GreenSeed_pboproject.Database;
using GreenSeed_pboproject.Helpers;
using GreenSeed_pboproject.Models;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GreenSeed_pboproject.Controllers {
    public class C_Authentication {
        public class AuthController {
            private DbContext _dbContext;
            public static M_User? CurrentUser { get; set; }

            public AuthController() {
                _dbContext = new DbContext();
            }
            public M_User Login(M_User user) {
                try {
                    using (var conn = new NpgsqlConnection(_dbContext.connStr)) {
                        conn.Open();
                        string query = @"
                        SELECT id_akun, username_akun, password_akun, email_akun, alamat_akun, role_akun FROM akun 
                        WHERE email_akun = @email AND password_akun = @password LIMIT 1";


                        using (var cmd = new NpgsqlCommand(query, conn)) {
                            string hashedPassword = PasswordHelper.HashPassword(user.Password);

                            cmd.Parameters.AddWithValue("@email", user.Email);
                            cmd.Parameters.AddWithValue("@password", hashedPassword);

                            using (var read = cmd.ExecuteReader()) {
                                if (read.Read()) {
                                    int userId = read.GetInt32(0);
                                    string role = read.GetString(5);
                                    RoleAkun roleEnum = (RoleAkun)Enum.Parse(typeof(RoleAkun), role);

                                    M_User loggedInuser = new M_User
                                    {
                                        Id = userId,
                                        Role = roleEnum,
                                        Username = read.GetString(1),
                                        Email = read.GetString(3),
                                        Password = hashedPassword,
                                    };

                                    return loggedInuser;
                                }

                                return null;

                            }
                        }

                    }
                }
                catch (Exception ex) {
                    MessageBox.Show($"LOGIN ERROR: {ex.Message}", "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return null;
                }
            }
            public void Logout() {
                AppSession.CurrentUser = null;
            }
        }
    }

}
