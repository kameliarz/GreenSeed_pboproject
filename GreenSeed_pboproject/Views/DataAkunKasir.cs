using GreenSeed_pboproject.Controllers;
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
    public partial class DataAkunKasir : Form
    {
        C_Akun c_Akun = new C_Akun();
        private readonly IProduk productInterface;
        public DataAkunKasir()
        {
            InitializeComponent();
            refreshform();
        }
        private void refreshform()
        {
            List<M_User> listuser = c_Akun.GetAllAkun();
            dataGridViewAkunKasir.DataSource = listuser;

            // Tambah tombol Edit jika belum ada
            if (!dataGridViewAkunKasir.Columns.Contains("btnEdit"))
            {
                DataGridViewButtonColumn btnEdit = new DataGridViewButtonColumn();
                btnEdit.HeaderText = "Edit";
                btnEdit.Text = "Edit";
                btnEdit.Name = "btnEdit";
                btnEdit.UseColumnTextForButtonValue = true;
                dataGridViewAkunKasir.Columns.Add(btnEdit);
            }
        }
        private void DataAkunKasir_Load(object sender, EventArgs e)
        {

        }

        private void dataGridViewAkunKasir_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            //Jika tombol Edit ditekan
            if (e.RowIndex >= 0 && dataGridViewAkunKasir.Columns[e.ColumnIndex].Name == "btnEdit")
            {
                M_User selectedUser = (M_User)dataGridViewAkunKasir.Rows[e.RowIndex].DataBoundItem;

                // Buka form edit
                MengubahAkunKasir formEdit = new MengubahAkunKasir(selectedUser);

                // Setelah form edit ditutup → refresh otomatis
                formEdit.FormClosed += (s, args) => refreshform();

                formEdit.ShowDialog();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void BtnBackDataAkunKsr_Click(object sender, EventArgs e)
        {
            BerandaKasir userView = new BerandaKasir();
            userView.FormClosed += (s, args) => this.Close();
            userView.Show();
            this.Hide();
        }

        private void btnTambahAkunksr_Click(object sender, EventArgs e)
        {
            MenambahAkunKasir addForm = new MenambahAkunKasir();
            addForm.FormClosed += (s, args) => refreshform();

            addForm.ShowDialog();
        }

        private void BackDataAkunKsr_Click(object sender, EventArgs e)
        {
            BerandaAdm admin = new BerandaAdm(productInterface);
            admin.FormClosed += (s, args) => this.Close();
            admin.Show();
            this.Hide();
        }
    }
}

