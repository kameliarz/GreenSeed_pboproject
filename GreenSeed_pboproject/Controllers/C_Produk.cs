using GreenSeed_pboproject.Database;
using GreenSeed_pboproject.Interfaces;
using GreenSeed_pboproject.Models;
using GreenSeed_pboproject.Helpers;
using System;
using Npgsql;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GreenSeed_pboproject.Controllers {
    public class C_Produk : IProduk
    {
        private DbContext _dbContext;

        public C_Produk() {
            _dbContext = new DbContext();
        }

        public void CreateProduct(M_Produk product) {
            try {
                if (AppSession.CurrentUser == null) {
                    MessageBox.Show("User tidak terautentikasi. Silakan login terlebih dahulu.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (AppSession.CurrentUser.Id <= 0) {
                    MessageBox.Show($"UserId tidak valid: {AppSession.CurrentUser.Id}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                using (NpgsqlConnection conn = new NpgsqlConnection(_dbContext.connStr)) {
                    conn.Open();
                    string query = @"INSERT INTO produk(nama_produk, stok_produk, foto_produk, harga_produk)
                    VALUES (@nama, @stok, @foto, @harga)";

                    using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn)) {
                        cmd.Parameters.AddWithValue("@foto", product.foto_produk);
                        cmd.Parameters.AddWithValue("@nama", product.nama_produk);
                        cmd.Parameters.AddWithValue("@harga", product.harga_produk);
                        cmd.Parameters.AddWithValue("@stok", product.stok_produk);
                        //cmd.Parameters.AddWithValue("@userId", AppSession.CurrentUser.Id);

                        cmd.ExecuteNonQuery();

                    }
                }
            }
            catch (Exception ex) {
                MessageBox.Show($"Create Product Error: {ex.Message}", "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public List<M_Produk> GetAllProduct()
        {
            List<M_Produk> products = new List<M_Produk>();

            try
            {
                using (NpgsqlConnection conn = new NpgsqlConnection(_dbContext.connStr))
                {
                    conn.Open();
                    string query = @"SELECT id_produk, nama_produk, stok_produk, harga_produk, foto_produk
                    FROM produk";

                    using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                    {
                        using (NpgsqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                M_Produk product = new M_Produk
                                {
                                    id_produk = reader.GetInt32(0).ToString(),
                                    nama_produk = reader.GetString(1),
                                    stok_produk = reader.GetInt32(2),
                                    harga_produk = reader.GetInt32(3),
                                    foto_produk = reader["foto_produk"] as byte[]
                                };
                                products.Add(product);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Get Product By UserID Error: {ex.Message}", "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return products;
        }

        public M_Produk GetProdukById(int idProduk) {
            using (NpgsqlConnection conn = new NpgsqlConnection(_dbContext.connStr)) {
                conn.Open();

                string query = "SELECT id_produk, nama_produk, harga_produk FROM produk WHERE id_produk = @id LIMIT 1";

                using (var cmd = new NpgsqlCommand(query, conn)) {
                    cmd.Parameters.AddWithValue("id", idProduk);

                    using (var reader = cmd.ExecuteReader()) {
                        if (reader.Read()) {
                            return new M_Produk
                            {
                                id_produk = reader["id_produk"].ToString(),
                                nama_produk = reader["nama_produk"].ToString(),
                                harga_produk = Convert.ToInt32(reader["harga_produk"])
                            };
                        }
                    }
                }
            }

            return null;
        }

        public void UpdateProduct(M_Produk product, int id) {
            try {
                using (NpgsqlConnection conn = new NpgsqlConnection(_dbContext.connStr)) {
                    conn.Open();

                    string query = @"UPDATE produk
                             SET nama_produk = @nama,
                                 stok_produk = @stok,
                                 harga_produk = @harga,
                                 foto_produk = @foto
                             WHERE id_produk = @id";

                    using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn)) {
                        cmd.Parameters.AddWithValue("@nama", product.nama_produk);
                        cmd.Parameters.AddWithValue("@stok", product.stok_produk);
                        cmd.Parameters.AddWithValue("@harga", product.harga_produk);

                        if (product.foto_produk != null)
                            cmd.Parameters.AddWithValue("@foto", product.foto_produk);
                        else
                            cmd.Parameters.AddWithValue("@foto", DBNull.Value);

                        cmd.Parameters.AddWithValue("@id", id);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Produk berhasil diupdate!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) {
                MessageBox.Show($"Update Product Error: {ex.Message}", "Connection Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void DeleteProduct(int id) {
            try {
                using (NpgsqlConnection conn = new NpgsqlConnection(_dbContext.connStr)) {
                    conn.Open();

                    string query = @"DELETE FROM produk WHERE id_produk = @id";

                    using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn)) {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Produk berhasil dihapus!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) {
                MessageBox.Show($"Delete Product Error: {ex.Message}", "Connection Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

    }
}
