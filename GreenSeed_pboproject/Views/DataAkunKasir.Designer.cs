namespace GreenSeed_pboproject
{
    partial class DataAkunKasir
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dataGridViewAkunKasir = new DataGridView();
            btnTambahAkunksr = new PictureBox();
            BackDataAkunKsr = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)dataGridViewAkunKasir).BeginInit();
            ((System.ComponentModel.ISupportInitialize)btnTambahAkunksr).BeginInit();
            ((System.ComponentModel.ISupportInitialize)BackDataAkunKsr).BeginInit();
            SuspendLayout();
            // 
            // dataGridViewAkunKasir
            // 
            dataGridViewAkunKasir.BackgroundColor = Color.White;
            dataGridViewAkunKasir.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewAkunKasir.Location = new Point(71, 274);
            dataGridViewAkunKasir.Name = "dataGridViewAkunKasir";
            dataGridViewAkunKasir.Size = new Size(1223, 461);
            dataGridViewAkunKasir.TabIndex = 10;
            dataGridViewAkunKasir.CellContentClick += dataGridViewAkunKasir_CellContentClick;
            // 
            // btnTambahAkunksr
            // 
            btnTambahAkunksr.BackColor = Color.Transparent;
            btnTambahAkunksr.BackgroundImage = Properties.Resources.Group_137;
            btnTambahAkunksr.Location = new Point(1014, 167);
            btnTambahAkunksr.Name = "btnTambahAkunksr";
            btnTambahAkunksr.Size = new Size(296, 74);
            btnTambahAkunksr.TabIndex = 11;
            btnTambahAkunksr.TabStop = false;
            btnTambahAkunksr.Click += btnTambahAkunksr_Click;
            // 
            // BackDataAkunKsr
            // 
            BackDataAkunKsr.BackColor = Color.Transparent;
            BackDataAkunKsr.Location = new Point(71, 47);
            BackDataAkunKsr.Name = "BackDataAkunKsr";
            BackDataAkunKsr.Size = new Size(47, 63);
            BackDataAkunKsr.TabIndex = 12;
            BackDataAkunKsr.TabStop = false;
            BackDataAkunKsr.Click += BackDataAkunKsr_Click;
            // 
            // DataAkunKasir
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.DataKasir;
            ClientSize = new Size(1350, 729);
            Controls.Add(BackDataAkunKsr);
            Controls.Add(btnTambahAkunksr);
            Controls.Add(dataGridViewAkunKasir);
            Name = "DataAkunKasir";
            Text = "DataAkunKasir";
            Load += DataAkunKasir_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewAkunKasir).EndInit();
            ((System.ComponentModel.ISupportInitialize)btnTambahAkunksr).EndInit();
            ((System.ComponentModel.ISupportInitialize)BackDataAkunKsr).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private DataGridView dataGridViewAkunKasir;
        private PictureBox btnTambahAkunksr;
        private PictureBox BackDataAkunKsr;
    }
}