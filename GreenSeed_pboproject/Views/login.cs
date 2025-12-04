using GreenSeed_pboproject.Controllers;
using GreenSeed_pboproject.Helpers;
using GreenSeed_pboproject.Interfaces;
using GreenSeed_pboproject.Models;

namespace GreenSeed_pboproject
{
    public partial class Form1 : Form
    {
        private C_Authentication authController;
        private readonly IProduk productInterface;
        public Form1()
        {
            InitializeComponent();
            authController = new C_Authentication();
            productInterface = new C_Produk();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
           
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            string email = textBoxLoginEmail.Text.Trim();
            string password = textBoxLoginPassword.Text.Trim();

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Email & Password harus diisi", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            try
            {
                M_User user = new M_User
                {
                    Email = email,
                    Password = password
                };

                var authController = new C_Authentication.AuthController();
                var auth = authController.Login(user);
                if (auth != null)
                {
                    MessageBox.Show($"Login Berhasil. Selamat datang {user.Username}", "Berhasil", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    AppSession.SetUser(auth);

                    if (AppSession.CurrentUser.Role == RoleAkun.admin)
                    {
                        BerandaAdm admin = new BerandaAdm(productInterface);
                        admin.FormClosed += (s, args) => this.Close();
                        admin.Show();
                        this.Hide();
                    }
                    else
                    {
                        BerandaKasir userView = new BerandaKasir();
                        userView.FormClosed += (s, args) => this.Close();
                        userView.Show();
                        this.Hide();
                    }

                }
                else
                {
                    MessageBox.Show("Email atau Password salah. Silahkan Coba Lagi!!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Gagal Login: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
