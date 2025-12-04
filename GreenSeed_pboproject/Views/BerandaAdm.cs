using GreenSeed_pboproject.Controllers;
using GreenSeed_pboproject.Helpers;
using GreenSeed_pboproject.Interfaces;
using GreenSeed_pboproject.Models;
using Microsoft.VisualBasic.Logging;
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
    public partial class BerandaAdm : Form
    {
        private IProduk productController;
        public BerandaAdm(IProduk productInterface)
        {
            InitializeComponent();
            productController = new C_Produk();
            LoadProducts();
        }
        public Panel CreateProductPanel(M_Produk product)
        {
            Panel panel = new Panel
            {
                Size = new Size(187, 235),
                Margin = new Padding(10),
                BackColor = Color.Transparent,
                BackgroundImage = Properties.Resources.Group_119,
                BackgroundImageLayout = ImageLayout.Stretch,
            };

            PictureBox displayProduct = new PictureBox
            {
                Location = new Point(0, 0),
                Size = new Size(187, 150),
                BackColor = Color.Transparent,
                SizeMode = PictureBoxSizeMode.StretchImage,
                BackgroundImageLayout = ImageLayout.Stretch
            };
            displayProduct.Image = ImageHelper.BinaryToImage(product.foto_produk);

            Label namaProduk = new Label
            {
                Text = product.nama_produk,
                Location = new Point(43, 154),
                Size = new Size(104, 20),
                BackColor = Color.Transparent,
                ForeColor = Color.White,
                Font = new Font("Inter", 12, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            };

            Label hargaProduk = new Label
            {
                Text = "Rp" + product.harga_produk.ToString(),
                Location = new Point(42, 178),
                Size = new Size(105, 20),
                BackColor = Color.Transparent,
                ForeColor = Color.Green,
                Font = new Font("Inter", 11, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            };

            Button buttonEdit = new Button
            {
                Location = new Point(47, 197),
                Size = new Size(98, 32),
                BackgroundImage = Properties.Resources.Group_108,
                BackgroundImageLayout = ImageLayout.Stretch,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(41, 37, 36),


            };
            buttonEdit.Click += (s, e) =>
            {
                MengubahProduk edit = new MengubahProduk(product);
                edit.FormClosed += (s, args) => this.Close();
                edit.Show();
                this.Hide();
                LoadProducts();
            };
            buttonEdit.FlatAppearance.BorderSize = 0;
            panel.Controls.Add(displayProduct);
            panel.Controls.Add(namaProduk);
            panel.Controls.Add(hargaProduk);
            panel.Controls.Add(buttonEdit);

            return panel;
        }

        public void LoadProducts()
        {
            flowLayoutPanel2.Controls.Clear();

            List<M_Produk> products = productController.GetAllProduct();

            foreach (M_Produk product in products)
            {
                Panel panelProduk = CreateProductPanel(product);
                flowLayoutPanel2.Controls.Add(panelProduk);
            }
        }
        private void BerandaAdm_Load(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnTambahProduk_Click(object sender, EventArgs e)
        {
           
        }

        private void BtnAkunKasir_Click(object sender, EventArgs e)
        {
        }

        private void btnLogoutAdm_Click(object sender, EventArgs e)
        {

        }

        private void AkunKasir_Click(object sender, EventArgs e)
        {
            DataAkunKasir datakasir = new DataAkunKasir();
            datakasir.FormClosed += (s, args) => this.Close();
            datakasir.Show();
            this.Hide();
        }

        private void LogoutAdm_Click(object sender, EventArgs e)
        {
            var authController = new C_Authentication.AuthController();

            authController.Logout();

            Form1 loginForm = new Form1();
            loginForm.FormClosed += (s, args) => this.Close();
            loginForm.Show();
            this.Hide();
        }

        private void TambahProduk_Click(object sender, EventArgs e)
        {
            MenambahProduk mp = new MenambahProduk();
            mp.FormClosed += (s, args) => this.Close();
            mp.Show();
            this.Hide();
        }
    }
}
