using GreenSeed_pboproject.Controllers;
using GreenSeed_pboproject.Database;
using GreenSeed_pboproject.Helpers;
using GreenSeed_pboproject.Interfaces;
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

namespace GreenSeed_pboproject
{
    public partial class BerandaKasir : Form {
        private List<ItemKeranjang> keranjang = new List<ItemKeranjang>();
        private int totalHarga = 0;
        private C_Transaksi transaksiController = new C_Transaksi();
        private C_Produk productController;


        public BerandaKasir() {
            InitializeComponent();
            productController = new C_Produk();

            flowLayoutPanel1.Controls.Clear();
            LoadProducts();
            LoadProducts2();
        }
        public Panel CreateProductPanel(M_Produk product) {
            Panel panel = new Panel
            {
                Size = new Size(167, 231),
                //Margin = new Padding(3),
                BackColor = Color.Transparent,
                BackgroundImage = Properties.Resources.Group_119,
                BackgroundImageLayout = ImageLayout.Stretch,

            };
            panel.Tag = product;

            PictureBox displayProduct = new PictureBox
            {
                Location = new Point(0, 0),
                Size = new Size(167, 145),
                BackColor = Color.Transparent,
                SizeMode = PictureBoxSizeMode.Zoom
            };
            displayProduct.Image = ImageHelper.BinaryToImage(product.foto_produk);

            Label namaProduk = new Label
            {
                Text = product.nama_produk,
                Location = new Point(32, 147),
                Size = new Size(104, 20),
                BackColor = Color.Transparent,
                ForeColor = Color.Green,
                Font = new Font("Inter", 12, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            };

            Label hargaProduk = new Label
            {
                Text = product.harga_produk.ToString(),
                Location = new Point(33, 168),
                Size = new Size(105, 20),
                BackColor = Color.Transparent,
                ForeColor = Color.White,
                Font = new Font("Inter", 11, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            };

            Button buttonbeli = new Button
            {
                Location = new Point(38, 194),
                Size = new Size(96, 30),
                BackgroundImage = Properties.Resources.Group_128,
                BackgroundImageLayout = ImageLayout.Stretch,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(41, 37, 36),

                //Text = "Beli"

            };
            buttonbeli.Click += btnBeliProduct_Click;
            buttonbeli.FlatAppearance.BorderSize = 0;


            panel.Controls.Add(displayProduct);
            panel.Controls.Add(namaProduk);
            panel.Controls.Add(hargaProduk);
            panel.Controls.Add(buttonbeli);

            return panel;
        }

        public void LoadProducts() {
            flowLayoutPanel2.Controls.Clear();

            List<M_Produk> products = productController.GetAllProduct();

            foreach (M_Produk product in products) {
                Panel panelProduk = CreateProductPanel(product);
                flowLayoutPanel2.Controls.Add(panelProduk);
            }
        }
        private void label1_Click(object sender, EventArgs e) {
            int totalHarga = keranjang.Sum(x => x.HargaProduk * x.Qty);
            label1.Text = "Rp " + totalHarga.ToString("N0");
        }

        private void flowLayoutPanel2_Paint(object sender, PaintEventArgs e) {

        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e) {

        }
        private void btnBeliProduk_Click(object sender, EventArgs e) {

        }

        private void btnHapusListOrder_Click(object sender, EventArgs e) {

        }

        private void btnKurangiProdukKsr_Click(object sender, EventArgs e) {

        }

        public Panel keranjangproduk(ItemKeranjang item) {

            Panel row = new Panel()
            {
                Size = new Size(383, 126),
                BackColor = Color.Transparent,
                BackgroundImage = Properties.Resources.Group_130,
                BackgroundImageLayout = ImageLayout.Stretch,
            };

            PictureBox foto = new PictureBox();
            foto.Size = new Size(106, 106);
            foto.SizeMode = PictureBoxSizeMode.Zoom;
            foto.Location = new Point(14, 9);
            foto.Image = ImageHelper.BinaryToImage(item.FotoProduk);


            Label nama = new Label();
            nama.Text = item.NamaProduk;
            nama.Location = new Point(148, 20);
            nama.Size = new Size(160, 22);

            Label harga = new Label();
            harga.Text = "Rp " + (item.HargaProduk * item.Qty).ToString("N0");
            harga.Location = new Point(148, 40);
            harga.Size = new Size(160, 22);

            TextBox txtQty = new TextBox();
            txtQty.Size = new Size(25, 22);
            txtQty.Location = new Point(309, 99);
            txtQty.BorderStyle = BorderStyle.None;
            txtQty.Text = item.Qty.ToString();
            txtQty.Tag = item;
            txtQty.TextAlign = HorizontalAlignment.Center;
            txtQty.TextChanged += textBoxAngkaProduk_TextChanged;

            Button minus = new Button();
            minus.BackColor = Color.FromArgb(255, 255, 255);
            minus.BackgroundImage = Properties.Resources.minus_01;
            minus.BackgroundImageLayout = ImageLayout.Stretch;
            minus.FlatStyle = FlatStyle.Flat;
            minus.FlatAppearance.BorderSize = 0;
            minus.Tag = item;
            minus.Location = new Point(283, 96);
            minus.Size = new Size(20, 20);
            minus.Click += btnKurangiProductKsr_Click;

            Button plus = new Button();
            plus.BackgroundImage = Properties.Resources.plus_3;
            plus.BackgroundImageLayout = ImageLayout.Stretch;
            plus.FlatStyle = FlatStyle.Flat;
            plus.Tag = item;
            plus.BackColor = Color.FromArgb(255, 255, 255);
            plus.Location = new Point(342, 99);
            plus.Size = new Size(16, 16);
            plus.FlatAppearance.BorderSize = 0;
            plus.Click += btnTambahProdukKsr_Click_1;

            Button hapus = new Button();
            hapus.BackgroundImage = Properties.Resources.trash;
            hapus.BackgroundImageLayout = ImageLayout.Stretch;
            hapus.FlatStyle = FlatStyle.Flat;
            hapus.Tag = item;
            hapus.Location = new Point(243, 93);
            hapus.FlatAppearance.BorderSize = 0;
            hapus.Size = new Size(28, 28);
            hapus.Click += HapusListOrder_Click;


            row.Controls.Add(foto);
            row.Controls.Add(nama);
            row.Controls.Add(harga);
            row.Controls.Add(minus);
            row.Controls.Add(plus);
            row.Controls.Add(hapus);
            row.Controls.Add(txtQty);

            return row;

        }

        public void LoadProducts2() {
            flowLayoutPanel1.Controls.Clear();
            flowLayoutPanel1.AutoScroll = true;

            foreach (var item in keranjang) {
                Panel row = keranjangproduk(item);
                flowLayoutPanel1.Controls.Add(row);
            }
        }

        private void RefreshOrderSummary() {
            totalHarga = keranjang.Sum(x => x.HargaProduk * x.Qty);
            label1.Text = "Rp " + totalHarga.ToString("N0");
            LoadProducts2();
            HitungKembalian();
        }


        public void HitungTotalHarga() {
            int total = keranjang.Sum(x => x.HargaProduk * x.Qty);
            label1.Text = "Rp " + totalHarga.ToString();
        }

        private void btnTambahProdukKsr_Click(object sender, EventArgs e) {

        }

        public static Image BinaryToImage(byte[] data) {
            if (data == null || data.Length == 0) return null;
            using (var ms = new MemoryStream(data))
                return Image.FromStream(ms);
        }

        private void pictureBox1_Click(object sender, EventArgs e) {

        }

        private void textBoxAngkaProduk_TextChanged(object sender, EventArgs e) {
            TextBox txt = sender as TextBox;
            var item = txt.Tag as ItemKeranjang;

            if (int.TryParse(txt.Text, out int qty)) {
                if (qty <= 0)
                    qty = 1;

                item.Qty = qty;
            }
            else {
                item.Qty = 1;
                txt.Text = "1";
            }

            RefreshOrderSummary();
        }

        private void label2_Click(object sender, EventArgs e) {

        }

        private void textBoxPembayaran_TextChanged(object sender, EventArgs e) {
            HitungKembalian();
        }
        private void HitungKembalian() {

            if (decimal.TryParse(textBoxPembayaran.Text, out decimal cash)) {
                decimal kembali = cash - totalHarga;
                label2.Text = "Rp " + (kembali < 0 ? 0 : kembali).ToString("N0");
            }
            else {
                label2.Text = "Rp 0";
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e) {

        }

        private void pictureBoxProduk_Click(object sender, EventArgs e) {

        }


        private void BtnSimpanBerandaksr_Click(object sender, EventArgs e) {
        }

        private void btnLogoutBerandaKsr_Click(object sender, EventArgs e) {

        }

        private void btnBeliProduct_Click(object sender, EventArgs e) {
            Button btnAdd = (Button)sender;
            Panel panel = (Panel)btnAdd.Parent;

            M_Produk produk = (M_Produk)panel.Tag;
            int prodId = int.Parse(produk.id_produk);

            var existingItem = keranjang.FirstOrDefault(x => x.IdProduk == prodId);

            if (existingItem != null) {
                existingItem.Qty++;
            }
            else {
                keranjang.Add(new ItemKeranjang
                {
                    IdProduk = prodId,
                    NamaProduk = produk.nama_produk,
                    HargaProduk = produk.harga_produk,
                    FotoProduk = produk.foto_produk,
                    Qty = 1
                });
            }

            RefreshOrderSummary();
        }

        private void btnTambahProdukKsr_Click_1(object sender, EventArgs e) {
            var item = (ItemKeranjang)((Button)sender).Tag;
            item.Qty++;
            RefreshOrderSummary();
        }

        private void btnKurangiProductKsr_Click(object sender, EventArgs e) {
            var item = (ItemKeranjang)((Button)sender).Tag;

            if (item.Qty > 1)
                item.Qty--;
            else
                keranjang.Remove(item);

            RefreshOrderSummary();
        }

        private void HapusListOrder_Click(object sender, EventArgs e) {
            var item = (ItemKeranjang)((Button)sender).Tag;
            keranjang.Remove(item);
            RefreshOrderSummary();
        }

        private void SimpanBerandaksr_Click(object sender, EventArgs e) {
            if (keranjang.Count == 0) {
                MessageBox.Show("Keranjang masih kosong!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(textBoxPembayaran.Text.Replace("Rp", "").Replace(".", "").Trim(),
                out decimal cash) || cash < totalHarga) {
                MessageBox.Show("Pembayaran tidak valid atau kurang!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            transaksiController.TransaksiAktif = new M_Transaksi
            {
                TotalHargaProduk = totalHarga,
                DetailTransaksiList = keranjang.Select(x => new DetailTransaksi
                {
                    IdProduk = Convert.ToInt32(x.IdProduk),
                    NamaProduk = x.NamaProduk,
                    JumlahProduk = x.Qty,
                    HargaProduk = x.HargaProduk,
                    TotalHargaProduk = x.HargaProduk * x.Qty
                }).ToList()
            };


            try {

                transaksiController.SimpanTransaksi();
                MessageBox.Show("Transaksi berhasil disimpan!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);

                keranjang.Clear();
                RefreshOrderSummary();
                textBoxPembayaran.Text = "";
                label2.Text = "Rp 0";
            }
            catch (Exception ex) {
                MessageBox.Show("Gagal menyimpan transaksi!\n\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LogoutBerandaKsr_Click(object sender, EventArgs e) {
            var authController = new C_Authentication.AuthController();
            authController.Logout();

            Form1 loginForm = new Form1();
            loginForm.FormClosed += (s, args) => this.Close();
            loginForm.Show();
            this.Hide();

        }

        private void RiwayatBerandaKsr_Click(object sender, EventArgs e) {
            RiwayatTransaksi form = new RiwayatTransaksi(transaksiController);
            form.FormClosed += (s, args) => this.Close();
            form.Show();
            this.Hide();
        }
    }


}


