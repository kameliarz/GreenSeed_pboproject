namespace GreenSeed_pboproject
{
    partial class MenambahAkunKasir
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MenambahAkunKasir));
            textBoxTambahUsn = new TextBox();
            textBoxTambahLokasi = new TextBox();
            textBoxTambahEml = new TextBox();
            textBoxTambahPw = new TextBox();
            pictureBox1 = new PictureBox();
            btnSimpanAkun = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)btnSimpanAkun).BeginInit();
            SuspendLayout();
            // 
            // textBoxTambahUsn
            // 
            textBoxTambahUsn.BackColor = Color.White;
            textBoxTambahUsn.BorderStyle = BorderStyle.None;
            textBoxTambahUsn.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxTambahUsn.Location = new Point(649, 227);
            textBoxTambahUsn.Name = "textBoxTambahUsn";
            textBoxTambahUsn.Size = new Size(497, 32);
            textBoxTambahUsn.TabIndex = 17;
            // 
            // textBoxTambahLokasi
            // 
            textBoxTambahLokasi.BackColor = Color.White;
            textBoxTambahLokasi.BorderStyle = BorderStyle.None;
            textBoxTambahLokasi.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxTambahLokasi.Location = new Point(649, 325);
            textBoxTambahLokasi.Name = "textBoxTambahLokasi";
            textBoxTambahLokasi.Size = new Size(497, 32);
            textBoxTambahLokasi.TabIndex = 18;
            // 
            // textBoxTambahEml
            // 
            textBoxTambahEml.BackColor = Color.White;
            textBoxTambahEml.BorderStyle = BorderStyle.None;
            textBoxTambahEml.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxTambahEml.Location = new Point(649, 423);
            textBoxTambahEml.Name = "textBoxTambahEml";
            textBoxTambahEml.Size = new Size(497, 32);
            textBoxTambahEml.TabIndex = 19;
            // 
            // textBoxTambahPw
            // 
            textBoxTambahPw.BackColor = Color.White;
            textBoxTambahPw.BorderStyle = BorderStyle.None;
            textBoxTambahPw.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxTambahPw.Location = new Point(649, 520);
            textBoxTambahPw.Name = "textBoxTambahPw";
            textBoxTambahPw.Size = new Size(497, 32);
            textBoxTambahPw.TabIndex = 20;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.Location = new Point(71, 39);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(64, 57);
            pictureBox1.TabIndex = 23;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // btnSimpanAkun
            // 
            btnSimpanAkun.BackColor = Color.Transparent;
            btnSimpanAkun.BackgroundImage = Properties.Resources.Group_138;
            btnSimpanAkun.Location = new Point(1069, 628);
            btnSimpanAkun.Name = "btnSimpanAkun";
            btnSimpanAkun.Size = new Size(190, 52);
            btnSimpanAkun.TabIndex = 24;
            btnSimpanAkun.TabStop = false;
            btnSimpanAkun.Click += btnSimpanAkun_Click;
            // 
            // MenambahAkunKasir
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1350, 729);
            Controls.Add(btnSimpanAkun);
            Controls.Add(pictureBox1);
            Controls.Add(textBoxTambahPw);
            Controls.Add(textBoxTambahEml);
            Controls.Add(textBoxTambahLokasi);
            Controls.Add(textBoxTambahUsn);
            DoubleBuffered = true;
            Name = "MenambahAkunKasir";
            Text = "MenambahAkunKasir";
            Load += MenambahAkunKasir_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)btnSimpanAkun).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBoxTambahUsn;
        private TextBox textBoxTambahLokasi;
        private TextBox textBoxTambahEml;
        private TextBox textBoxTambahPw;
        private PictureBox pictureBox1;
        private PictureBox btnSimpanAkun;
    }
}