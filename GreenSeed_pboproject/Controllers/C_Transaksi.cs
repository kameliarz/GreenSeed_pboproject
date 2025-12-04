using GreenSeed_pboproject.Database;
using GreenSeed_pboproject.Helpers;
using GreenSeed_pboproject.Models;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static GreenSeed_pboproject.Models.M_Transaksi;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace GreenSeed_pboproject.Controllers {
    public class DataPembayaran {
        public int JumlahPembayaran { get; set; }
    }
    public class C_Transaksi {

        private DbContext _dbContext;
        private C_Produk produkController;
        public M_Transaksi TransaksiAktif { get; set; }

        public C_Transaksi() {
            TransaksiAktif = new M_Transaksi();
            _dbContext = new DbContext();
            produkController = new C_Produk();
        }

        public void TambahItem(int idProduk, string produkNama, int qty, int produkHarga) {
            M_Produk produk = produkController.GetProdukById(idProduk);
            if (produk == null)
                throw new Exception("Produk tidak ditemukan.");

            var detail = new DetailTransaksi
            {
                IdProduk = idProduk,
                NamaProduk = produk.nama_produk,
                JumlahProduk = qty,
                HargaProduk = produk.harga_produk,
                TotalHargaProduk = produk.harga_produk * qty
            };

            TransaksiAktif.DetailTransaksiList.Add(detail);
        }



        public int HitungTotal() {
            int total = TransaksiAktif.DetailTransaksiList.Sum(d => d.HargaProduk * d.JumlahProduk);
            TransaksiAktif.TotalHargaProduk = total;
            return total;
        }
        public void HapusItem(int idProduk) {
            TransaksiAktif.DetailTransaksiList.RemoveAll(d => d.IdProduk == idProduk);
        }
        public void ResetTransaksi() {
            TransaksiAktif = new M_Transaksi();
        }

        private int GenerateTransaksiID() {
            using (NpgsqlConnection conn = new NpgsqlConnection(_dbContext.connStr)) {
                conn.Open();
                string query = "SELECT COALESCE(MAX(id_transaksi), 0) + 1 FROM transaksi";

                using (var cmd = new NpgsqlCommand(query, conn)) {
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }
        private List<int> GenerateDetailTransaksiIDs(int count) {
            var list = new List<int>();
            using (NpgsqlConnection conn = new NpgsqlConnection(_dbContext.connStr)) {
                conn.Open();
                string query = "SELECT COALESCE(MAX(id_detail_transaksi), 0) FROM detail_transaksi";

                using (var cmd = new NpgsqlCommand(query, conn)) {
                    int last = Convert.ToInt32(cmd.ExecuteScalar());

                    for (int i = 1; i <= count; i++)
                        list.Add(last + i);
                }
            }
            return list;
        }


        public void SimpanTransaksi() {
            using (NpgsqlConnection conn = new NpgsqlConnection(_dbContext.connStr)) {
                conn.Open();
                using (var transaction = conn.BeginTransaction()) {
                    try {
                        string qTrans = @"
                    INSERT INTO transaksi (waktu_transaksi, akun_id)
                    VALUES (@wkt, @akun)
                    RETURNING id_transaksi;
                ";

                        int newIdTransaksi;

                        using (var cmd = new NpgsqlCommand(qTrans, conn)) {
                            cmd.Transaction = transaction;
                            cmd.Parameters.AddWithValue("wkt", DateTime.Now);
                            cmd.Parameters.AddWithValue("akun", AppSession.CurrentUser.Id);

                            newIdTransaksi = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        string qDetail = @"
                    INSERT INTO detail_transaksi 
                    (nama_produk, jumlah_produk, harga_produk, total_harga_produk, id_transaksi)
                    VALUES (@nama, @qty, @harga, @total, @trans);
                ";

                        foreach (var d in TransaksiAktif.DetailTransaksiList) {
                            using (var cmd = new NpgsqlCommand(qDetail, conn)) {
                                cmd.Transaction = transaction;

                                cmd.Parameters.AddWithValue("trans", newIdTransaksi);
                                cmd.Parameters.AddWithValue("nama", d.NamaProduk);
                                cmd.Parameters.AddWithValue("qty", d.JumlahProduk);
                                cmd.Parameters.AddWithValue("harga", d.HargaProduk);
                                cmd.Parameters.AddWithValue("total", d.TotalHargaProduk);

                                cmd.ExecuteNonQuery();
                            }
                        }

                        transaction.Commit();
                    }
                    catch (Exception) {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }
        public List<M_Transaksi> GetRiwayatTransaksi() {
            List<M_Transaksi> list = new List<M_Transaksi>();

            using (var conn = new NpgsqlConnection(_dbContext.connStr)) {
                conn.Open();
                string query = @"
            SELECT t.id_transaksi, t.waktu_transaksi, t.akun_id,
                   COALESCE(SUM(d.total_harga_produk), 0) AS total
            FROM transaksi t
            LEFT JOIN detail_transaksi d ON t.id_transaksi = d.id_transaksi
            GROUP BY t.id_transaksi, t.waktu_transaksi, t.akun_id
            ORDER BY t.waktu_transaksi DESC;
        ";

                using (var cmd = new NpgsqlCommand(query, conn))
                using (var reader = cmd.ExecuteReader()) {
                    while (reader.Read()) {
                        var temp = (DateOnly)reader["waktu_transaksi"];


                        list.Add(new M_Transaksi
                        {
                            IdTransaksi = Convert.ToInt32(reader["id_transaksi"]),
                            WaktuTransaksi = temp.ToDateTime(TimeOnly.MinValue),
                            AkunId = Convert.ToInt32(reader["akun_id"]),
                            TotalHargaProduk = Convert.ToInt32(reader["total"])
                        });
                    }
                }
            }

            return list;
        }

        public List<DetailTransaksi> GetDetailTransaksi(int idTransaksi) {
            List<DetailTransaksi> detailList = new List<DetailTransaksi>();

            using (var conn = new NpgsqlConnection(_dbContext.connStr)) {
                conn.Open();
                string query = @"
            SELECT id_detail_transaksi, nama_produk,
                   jumlah_produk, harga_produk, total_harga_produk
            FROM detail_transaksi
            WHERE id_transaksi = @id
            ORDER BY id_detail_transaksi;
        ";

                using (var cmd = new NpgsqlCommand(query, conn)) {
                    cmd.Parameters.AddWithValue("id", idTransaksi);

                    using (var reader = cmd.ExecuteReader()) {
                        while (reader.Read()) {
                            detailList.Add(new DetailTransaksi
                            {
                                IdDetailTransaksi = Convert.ToInt32(reader["id_detail_transaksi"]),
                                NamaProduk = reader["nama_produk"].ToString(),
                                JumlahProduk = Convert.ToInt32(reader["jumlah_produk"]),
                                HargaProduk = Convert.ToInt32(reader["harga_produk"]),
                                TotalHargaProduk = Convert.ToInt32(reader["total_harga_produk"])
                            });
                        }
                    }
                }
            }

            return detailList;
        }

    }
}