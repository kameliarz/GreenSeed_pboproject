using GreenSeed_pboproject.Controllers;
using GreenSeed_pboproject.Helpers;
using GreenSeed_pboproject.Interfaces;
using GreenSeed_pboproject.Models;
using Microsoft.VisualBasic.ApplicationServices;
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
    public partial class MengubahAkunKasir : Form
    {
        public M_User SelectedUser { get; set; }
        private readonly IProduk productInterface;
        public MengubahAkunKasir(M_User user)
        {
            InitializeComponent();
            SelectedUser = user;

            tbUsername.Text = SelectedUser.Username;
            tbAlmt.Text = SelectedUser.Alamat;
            tbEmail.Text = SelectedUser.Email;
            tbPassword.Text = "";
        }
        private C_Akun akunController = new C_Akun();

        private void MengubaAkunKasir_Load(object sender, EventArgs e)
        {

        }

        private void btnUbah_Click_1(object sender, EventArgs e)
        {

        }

        private void btnHapus_Click(object sender, EventArgs e)
        {

        }

        private void BtnBackUbahAkunKsr_Click(object sender, EventArgs e)
        {
            
        }

        private void btnHapusKasir_Click(object sender, EventArgs e)
        {
            try
            {
                if (SelectedUser == null)
                {
                    MessageBox.Show("Tidak ada akun yang dipilih.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                DialogResult konfirmasi = MessageBox.Show(
                    "Anda yakin ingin menghapus akun ini? (Soft Delete)",
                    "Konfirmasi",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (konfirmasi == DialogResult.Yes)
                {
                    C_Akun akunController = new C_Akun();
                    akunController.DeleteAkun(SelectedUser.Id);

                    //MessageBox.Show("Akun berhasil dihapus (Soft Delete).", "Sukses",
                    //    MessageBoxButtons.OK, MessageBoxIcon.Information);

                    //this.Close();
                    MessageBox.Show("Akun berhasil dihapus (Soft Delete).", "Sukses",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    this.Close();   // kembali dan refresh

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Gagal menghapus akun: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSimpanPerubahan_Click(object sender, EventArgs e)
        {
            try
            {
                if (SelectedUser == null)
                {
                    MessageBox.Show("Tidak ada akun yang dipilih.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string username = tbUsername.Text;
                string lokasi = tbAlmt.Text;
                string email = tbEmail.Text;
                string password = tbPassword.Text;

                if (string.IsNullOrWhiteSpace(username) ||
                    string.IsNullOrWhiteSpace(lokasi) ||
                    string.IsNullOrWhiteSpace(email))
                {
                    MessageBox.Show("Field tidak boleh kosong.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // jika password tidak diisi, pakai password lama
                string hashedPw = string.IsNullOrWhiteSpace(password)
                    ? SelectedUser.Password
                    : PasswordHelper.HashPassword(password);

                M_User updatedUser = new M_User
                {
                    Id = SelectedUser.Id,
                    Username = username,
                    Email = email,
                    Alamat = lokasi,
                    Password = hashedPw,
                    //Role = RoleAkun.kasir
                };

                akunController.UpdateAkun(updatedUser);

                //MessageBox.Show("Akun berhasil diubah!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                //this.Close();
                MessageBox.Show("Akun berhasil diubah!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();   // WAJIB agar DataAkunKasir refresh otomatis

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Gagal mengubah akun: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BackUbahAkunKsr_Click(object sender, EventArgs e)
        {
            BerandaAdm admin = new BerandaAdm(productInterface);
            admin.FormClosed += (s, args) => this.Close();
            admin.Show();
            this.Hide();
        }
    }
}