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
    public class C_Akun {
        private DbContext _dbContext;

        public C_Akun() {
            _dbContext = new DbContext();
        }

        public void CreateAkun(M_User akun) {
            // Implementation for creating an account
            try {
                using (NpgsqlConnection conn = new NpgsqlConnection(_dbContext.connStr)) {
                    conn.Open();
                    string query = @"INSERT INTO akun (username_akun, password_akun, email_akun, alamat_akun, role_akun) 
                    VALUES (@username_akun, @password_akun, @email_akun, @alamat_akun, @role_akun::user_role)";

                    //var passwordHash = PasswordHelper.HashPassword("new_password");

                    using (var cmd = new NpgsqlCommand(query, conn)) {
                        string hashedPassword = PasswordHelper.HashPassword(akun.Password);

                        cmd.Parameters.AddWithValue("@username_akun", akun.Username);
                        cmd.Parameters.AddWithValue("@password_akun", hashedPassword);
                        cmd.Parameters.AddWithValue("@email_akun", akun.Email);
                        cmd.Parameters.AddWithValue("@alamat_akun", akun.Alamat);
                        cmd.Parameters.AddWithValue("@role_akun", "kasir");

                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex) {
                // Handle exceptions
                MessageBox.Show($"Gagal menambah akun: {ex.Message}", "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void UpdateAkun(M_User akun) {
            try {
                using (var conn = new NpgsqlConnection(_dbContext.connStr)) {
                    conn.Open();

                    string query = @"UPDATE akun SET 
                                username_akun = @username_akun,
                                password_akun = @password_akun,
                                email_akun = @email_akun,
                                alamat_akun = @alamat_akun
                             WHERE id_akun = @id_akun";

                    using (var cmd = new NpgsqlCommand(query, conn)) {
                        string hashedPassword = PasswordHelper.HashPassword(akun.Password);

                        cmd.Parameters.AddWithValue("@id_akun", akun.Id);
                        cmd.Parameters.AddWithValue("@username_akun", akun.Username);
                        cmd.Parameters.AddWithValue("@password_akun", hashedPassword);
                        cmd.Parameters.AddWithValue("@email_akun", akun.Email);
                        cmd.Parameters.AddWithValue("@alamat_akun", akun.Alamat);
                        cmd.Parameters.AddWithValue("@role_akun", akun.Role.ToString());

                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex) {
                MessageBox.Show($"Gagal mengubah akun: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void DeleteAkun(int id) {
            try {
                using (var conn = new NpgsqlConnection(_dbContext.connStr)) {
                    conn.Open();

                    string query = @"UPDATE akun 
                             SET is_deleted = TRUE 
                             WHERE id_akun = @id_akun";

                    using (var cmd = new NpgsqlCommand(query, conn)) {
                        cmd.Parameters.AddWithValue("@id_akun", id);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex) {
                MessageBox.Show($"Gagal menghapus akun: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public List<M_User> GetAllAkun() {
            List<M_User> accounts = new List<M_User>();
            // Implementation for retrieving all accounts
            try {
                using (var conn = new NpgsqlConnection(_dbContext.connStr)) {
                    conn.Open();
                    string query = @"SELECT id_akun, username_akun, email_akun, alamat_akun, role_akun 
                    FROM akun 
                    WHERE is_deleted = FALSE";

                    using (var cmd = new NpgsqlCommand(query, conn))
                    //using (var dr = cmd.ExecuteReader())
                    {
                        using (var reader = cmd.ExecuteReader()) {
                            while (reader.Read()) {
                                M_User akun = new M_User
                                {
                                    Id = reader.GetInt32(0),
                                    Username = reader.GetString(1),
                                    Email = reader.GetString(2),
                                    Alamat = reader.GetString(3),
                                    Role = (RoleAkun)Enum.Parse(typeof(RoleAkun), reader.GetString(4))
                                };
                                accounts.Add(akun);
                            }
                        }
                    }
                }
            }
            catch (Exception ex) {
                // Handle exceptions
                MessageBox.Show($"Delete accounts error: {ex.Message}", "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return accounts;
        }
    }
}