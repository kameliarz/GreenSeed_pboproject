using GreenSeed_pboproject.Controllers;
using GreenSeed_pboproject.Interfaces;
using GreenSeed_pboproject.Models;
using GreenSeed_pboproject.Helpers;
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
    public partial class MengubahProduk : Form
    {
        private M_Produk currentProduct;
        private int productId;
        private readonly IProduk productInterface;
        private ImageUploader uploader = new MenambahFotoUploader();
        private C_Produk controller = new C_Produk();

        public MengubahProduk(M_Produk product)
        {
            InitializeComponent();
            currentProduct = product;
            productId = int.Parse(product.id_produk);
            uploader = new MengubahFotoUploader(product.foto_produk);



            if (product.foto_produk != null)
            {
                using (var ms = new MemoryStream(product.foto_produk))
                {
                    pictureBoxMengubahProduk.Image = Image.FromStream(ms);
                    pictureBoxMengubahProduk.SizeMode = PictureBoxSizeMode.Zoom;
                }
            }

            textBoxMengubahNamaProduk.Text = product.nama_produk;
            textBoxMengubahHargaProduk.Text = product.harga_produk.ToString();
            textBoxMengubahStokProduk.Text = product.stok_produk.ToString();
        }

        private void MengubahProduk_Load(object sender, EventArgs e)
        {

        }
        private void btnUploadFotoProduk_Click(object sender, EventArgs e)
        {
            Image img = uploader.LoadImage();
            if (img != null)
            {
                pictureBoxMengubahProduk.Image = img;
                pictureBoxMengubahProduk.SizeMode = PictureBoxSizeMode.Zoom;
            }
        }

        private void btnHapusProduk_Click(object sender, EventArgs e)
        {

        }

        private void BtnSimpanPerubahanProduk_Click(object sender, EventArgs e)
        {

        }

        private void BtnBackMengubahProduk_Click(object sender, EventArgs e)
        {

        }

        private void SimpanPerubahanProduk_Click(object sender, EventArgs e)
        {
            currentProduct.nama_produk = textBoxMengubahNamaProduk.Text;
            currentProduct.harga_produk = int.Parse(textBoxMengubahHargaProduk.Text);
            currentProduct.stok_produk = int.Parse(textBoxMengubahStokProduk.Text);
            if (pictureBoxMengubahProduk.Image != null)
            {
                using (MemoryStream ms = new MemoryStream())
                {
                    pictureBoxMengubahProduk.Image.Save(ms, pictureBoxMengubahProduk.Image.RawFormat);
                    currentProduct.foto_produk = ms.ToArray();
                }
            }

            controller.UpdateProduct(currentProduct, productId);
            BerandaAdm admin = new BerandaAdm(productInterface);
            admin.FormClosed += (s, args) => this.Close();
            admin.Show();
            this.Hide();
        }

        private void BackMengubahProduk_Click(object sender, EventArgs e)
        {
            BerandaAdm admin = new BerandaAdm(productInterface);
            admin.FormClosed += (s, args) => this.Close();
            admin.Show();
            this.Hide();
        }

        private void HapusProduk_Click(object sender, EventArgs e)
        {
            var confirm = MessageBox.Show(
                "Yakin ingin menghapus produk ini?",
                "Konfirmasi",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm == DialogResult.Yes)
            {
                controller.DeleteProduct(productId);
                BerandaAdm admin = new BerandaAdm(productInterface);
                admin.FormClosed += (s, args) => this.Close();
                admin.Show();
                this.Hide();
            }
        }
    }
}
