using GreenSeed_pboproject.Controllers;
using GreenSeed_pboproject.Helpers;
using GreenSeed_pboproject.Interfaces;
using GreenSeed_pboproject.Models;
using GreenSeed_pboproject.Views;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GreenSeed_pboproject
{
    public partial class RiwayatTransaksi : Form {
        private C_Transaksi controller;
        private readonly IProduk productInterface;
        public RiwayatTransaksi(C_Transaksi controller) {
            InitializeComponent();
            this.controller = controller;
            dataGridViewRiwayatTransaksi.CellClick += dataGridViewRiwayatTransaksi_CellClick;
            LoadRiwayatTransaksi();
        }

        private void RiwayatTransaksi_Load(object sender, EventArgs e) {
            LoadRiwayatTransaksi();
        }

        private void LoadRiwayatTransaksi() {
            var data = controller.GetRiwayatTransaksi();
            dataGridViewRiwayatTransaksi.DataSource = data;

            // Tambah tombol hanya sekali
            if (dataGridViewRiwayatTransaksi.Columns["btnDetail"] == null) {
                DataGridViewButtonColumn btn = new DataGridViewButtonColumn();
                btn.Name = "btnDetail";
                btn.HeaderText = "Detail";
                btn.Text = "Lihat";
                btn.UseColumnTextForButtonValue = true;

                dataGridViewRiwayatTransaksi.Columns.Add(btn);
            }
        }

        private void dataGridViewRiwayatTransaksi_CellClick(object sender, DataGridViewCellEventArgs e) {
            if (e.RowIndex < 0) return;

            // jika tombol "Lihat" yang diklik
            if (dataGridViewRiwayatTransaksi.Columns[e.ColumnIndex].Name == "btnDetail") {
                int idTransaksi = Convert.ToInt32(
                    dataGridViewRiwayatTransaksi.Rows[e.RowIndex].Cells["IdTransaksi"].Value
                );

                var detailList = controller.GetDetailTransaksi(idTransaksi);

                var transaksi = controller
                    .GetRiwayatTransaksi()
                    .FirstOrDefault(t => t.IdTransaksi == idTransaksi);

                DetailTransaksiView form = new DetailTransaksiView(transaksi, detailList);
                form.ShowDialog();
            }
        }

        private void btnBackRiwayat_Click(object sender, EventArgs e) {
            this.Close();
        }

        private void RiwayatTransaksi_Load_1(object sender, EventArgs e) {

        }

        private void btnBackRiwayatTransaksi_Click(object sender, EventArgs e) {
            if (AppSession.CurrentUser.Role == RoleAkun.admin) {
                BerandaAdm admin = new BerandaAdm(productInterface);
                admin.FormClosed += (s, args) => this.Close();
                admin.Show();
                this.Hide();
            }
            else {
                BerandaKasir userView = new BerandaKasir();
                userView.FormClosed += (s, args) => this.Close();
                userView.Show();
                this.Hide();
            }
        }

        private void RiwayatTransaksi_Load_2(object sender, EventArgs e) {

        }
    }
}
