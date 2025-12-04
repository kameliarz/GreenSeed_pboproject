using GreenSeed_pboproject.Controllers;
using GreenSeed_pboproject.Helpers;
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

namespace GreenSeed_pboproject {
    public partial class MenambahAkunKasir : Form
    {
        private C_Akun controllers;
        public MenambahAkunKasir()
        {
            InitializeComponent();
            controllers = new C_Akun();
        }

        private void MenambahAkunKasir_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void btnHapus_Click(object sender, EventArgs e) { }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            DataAkunKasir akunKasir = new DataAkunKasir();
            akunKasir.FormClosed += (s, args) => this.Close();
            akunKasir.Show();
            this.Hide();
        }

        private void btnSimpanAkun_Click(object sender, EventArgs e)
        {
            try
            {
                string username = textBoxTambahUsn.Text;
                string lokasi = textBoxTambahLokasi.Text;
                string email = textBoxTambahEml.Text;
                string password = textBoxTambahPw.Text;

                if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(lokasi) ||
                    string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
                {
                    MessageBox.Show("Semua field harus diisi.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {

                    // Buat object user baru
                    M_User newUser = new M_User
                    {
                        Username = username,
                        Alamat = lokasi,
                        Email = email,
                        Password = password,
                        Role = RoleAkun.kasir // role kasir
                    };

                    // Kirim ke controller
                    controllers.CreateAkun(newUser);

                    MessageBox.Show("Akun kasir berhasil ditambahkan.", "Sukses",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Kosongkan form
                    textBoxTambahUsn.Clear();
                    textBoxTambahLokasi.Clear();
                    textBoxTambahEml.Clear();
                    textBoxTambahPw.Clear();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Gagal menambahkan akun kasie: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}