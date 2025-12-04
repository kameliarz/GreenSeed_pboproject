using DotNetEnv;
using GreenSeed_pboproject.Database;
using GreenSeed_pboproject.Models;
using GreenSeed_pboproject.Helpers;
using GreenSeed_pboproject.Controllers;
using GreenSeed_pboproject.Interfaces;
using Npgsql;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace GreenSeed_pboproject
{
    public partial class MenambahProduk : Form
    {
        private DbContext Context;
        private IProduk productController;
        private readonly IProduk productInterface;
        private ImageUploader uploader = new MenambahFotoUploader();

        public MenambahProduk()
        {
            InitializeComponent();
            productController = new C_Produk();
            productInterface = new C_Produk();

        }

        private void BtnBackMenambahProduk_Click(object sender, EventArgs e)
        {

        }

        private void MenambahProduk_Load(object sender, EventArgs e)
        {

        }

        private void btnSimpanDataProduk_Click(object sender, EventArgs e)
        {
            
        }


        private void btnUploadFotoProduk_Click(object sender, EventArgs e)
        {
            Image img = uploader.LoadImage();
            if (img != null)
            {
                pictureBoxMenambahProduk.Image = img;
                pictureBoxMenambahProduk.SizeMode = PictureBoxSizeMode.Zoom;
            }
        }

        private void BackMenambahProduk_Click(object sender, EventArgs e)
        {
            BerandaAdm admin = new BerandaAdm(productInterface);
            admin.FormClosed += (s, args) => this.Close();
            admin.Show();
            this.Hide();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            if (pictureBoxMenambahProduk.Image == null)
            {
                MessageBox.Show("Pilih gambar terlebih dahulu!!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            Image gambarProduct = pictureBoxMenambahProduk.Image;
            string namaProduk = textBoxMenambahNamaProduk.Text;
            if (!int.TryParse(textBoxMenambahHargaProduk.Text, out int harga) ||
                !int.TryParse(textBoxMenambahStokProduk.Text, out int stok))
            {
                MessageBox.Show("Harga atau stok harus berupa angka!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                M_Produk product = new M_Produk
                {
                    foto_produk = ImageHelper.ImageToBinary(gambarProduct),
                    nama_produk = namaProduk,
                    stok_produk = stok,
                    harga_produk = harga,
                    id_produk = AppSession.CurrentUser.Id.ToString(),
                };

                productController.CreateProduct(product);
                MessageBox.Show("Produk berhasil ditambahkan", "berhasil", MessageBoxButtons.OK, MessageBoxIcon.Information);

                var berandaAdm = new BerandaAdm(productController);
                berandaAdm.LoadProducts();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Gagal Menambahkan produk {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            BerandaAdm admin = new BerandaAdm(productInterface);
            admin.FormClosed += (s, args) => this.Close();
            admin.Show();
            this.Hide();
        }
    }
}
