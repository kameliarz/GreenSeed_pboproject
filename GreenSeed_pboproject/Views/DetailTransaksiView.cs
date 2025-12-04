using GreenSeed_pboproject.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GreenSeed_pboproject.Views {
    public partial class DetailTransaksiView : Form {
        public DetailTransaksiView(M_Transaksi transaksi, List<DetailTransaksi> detailList) {
            InitializeComponent();

            lblId.Text = transaksi.IdTransaksi.ToString();
            lblTanggal.Text = transaksi.WaktuTransaksi.ToString("yyyy-MM-dd HH:mm");
            lblTotal.Text = transaksi.TotalHargaProduk.ToString("N0");

            dataGridViewDetail.DataSource = detailList;
            if (dataGridViewDetail.Columns["IdProduk"] != null) {
                dataGridViewDetail.Columns["IdProduk"].Visible = false;
            }
        }

        private void DetailTransaksiView_Load(object sender, EventArgs e) {

        }

    }
}
