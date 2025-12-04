namespace GreenSeed_pboproject
{
    partial class MengubahAkunKasir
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
            BtnBackUbahAkunKsr = new Button();
            tbUsername = new TextBox();
            tbAlmt = new TextBox();
            tbEmail = new TextBox();
            tbPassword = new TextBox();
            BackUbahAkunKsr = new PictureBox();
            btnHapusKasir = new PictureBox();
            btnSimpanPerubahan = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)BackUbahAkunKsr).BeginInit();
            ((System.ComponentModel.ISupportInitialize)btnHapusKasir).BeginInit();
            ((System.ComponentModel.ISupportInitialize)btnSimpanPerubahan).BeginInit();
            SuspendLayout();
            // 
            // BtnBackUbahAkunKsr
            // 
            BtnBackUbahAkunKsr.BackColor = Color.Transparent;
            BtnBackUbahAkunKsr.FlatAppearance.BorderSize = 0;
            BtnBackUbahAkunKsr.FlatStyle = FlatStyle.Flat;
            BtnBackUbahAkunKsr.Location = new Point(352, 40);
            BtnBackUbahAkunKsr.Name = "BtnBackUbahAkunKsr";
            BtnBackUbahAkunKsr.Size = new Size(50, 55);
            BtnBackUbahAkunKsr.TabIndex = 9;
            BtnBackUbahAkunKsr.UseVisualStyleBackColor = false;
            BtnBackUbahAkunKsr.Click += BtnBackUbahAkunKsr_Click;
            // 
            // tbUsername
            // 
            tbUsername.BackColor = Color.White;
            tbUsername.BorderStyle = BorderStyle.None;
            tbUsername.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tbUsername.Location = new Point(646, 227);
            tbUsername.Name = "tbUsername";
            tbUsername.Size = new Size(497, 32);
            tbUsername.TabIndex = 18;
            // 
            // tbAlmt
            // 
            tbAlmt.BackColor = Color.White;
            tbAlmt.BorderStyle = BorderStyle.None;
            tbAlmt.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tbAlmt.Location = new Point(646, 326);
            tbAlmt.Name = "tbAlmt";
            tbAlmt.Size = new Size(497, 32);
            tbAlmt.TabIndex = 19;
            // 
            // tbEmail
            // 
            tbEmail.BackColor = Color.White;
            tbEmail.BorderStyle = BorderStyle.None;
            tbEmail.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tbEmail.Location = new Point(646, 424);
            tbEmail.Name = "tbEmail";
            tbEmail.Size = new Size(497, 32);
            tbEmail.TabIndex = 20;
            // 
            // tbPassword
            // 
            tbPassword.BackColor = Color.White;
            tbPassword.BorderStyle = BorderStyle.None;
            tbPassword.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tbPassword.Location = new Point(646, 523);
            tbPassword.Name = "tbPassword";
            tbPassword.Size = new Size(497, 32);
            tbPassword.TabIndex = 21;
            // 
            // BackUbahAkunKsr
            // 
            BackUbahAkunKsr.BackColor = Color.Transparent;
            BackUbahAkunKsr.Location = new Point(83, 40);
            BackUbahAkunKsr.Name = "BackUbahAkunKsr";
            BackUbahAkunKsr.Size = new Size(50, 50);
            BackUbahAkunKsr.TabIndex = 22;
            BackUbahAkunKsr.TabStop = false;
            BackUbahAkunKsr.Click += BackUbahAkunKsr_Click;
            // 
            // btnHapusKasir
            // 
            btnHapusKasir.BackColor = Color.Transparent;
            btnHapusKasir.Location = new Point(991, 626);
            btnHapusKasir.Name = "btnHapusKasir";
            btnHapusKasir.Size = new Size(73, 56);
            btnHapusKasir.TabIndex = 23;
            btnHapusKasir.TabStop = false;
            btnHapusKasir.Click += btnHapusKasir_Click;
            // 
            // btnSimpanPerubahan
            // 
            btnSimpanPerubahan.BackColor = Color.Transparent;
            btnSimpanPerubahan.BackgroundImage = Properties.Resources.Group_118;
            btnSimpanPerubahan.Location = new Point(1069, 626);
            btnSimpanPerubahan.Name = "btnSimpanPerubahan";
            btnSimpanPerubahan.Size = new Size(188, 57);
            btnSimpanPerubahan.TabIndex = 24;
            btnSimpanPerubahan.TabStop = false;
            btnSimpanPerubahan.Click += btnSimpanPerubahan_Click;
            // 
            // MengubahAkunKasir
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.menghapus_Kasir;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1350, 729);
            Controls.Add(btnSimpanPerubahan);
            Controls.Add(btnHapusKasir);
            Controls.Add(BackUbahAkunKsr);
            Controls.Add(tbPassword);
            Controls.Add(tbEmail);
            Controls.Add(tbAlmt);
            Controls.Add(tbUsername);
            Controls.Add(BtnBackUbahAkunKsr);
            DoubleBuffered = true;
            Name = "MengubahAkunKasir";
            Text = "MengubaAkunKasir";
            Load += MengubaAkunKasir_Load;
            ((System.ComponentModel.ISupportInitialize)BackUbahAkunKsr).EndInit();
            ((System.ComponentModel.ISupportInitialize)btnHapusKasir).EndInit();
            ((System.ComponentModel.ISupportInitialize)btnSimpanPerubahan).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button BtnBackUbahAkunKsr;
        private TextBox tbUsername;
        private TextBox tbAlmt;
        private TextBox tbEmail;
        private TextBox tbPassword;
        private PictureBox BackUbahAkunKsr;
        private PictureBox btnHapusKasir;
        private PictureBox btnSimpanPerubahan;
    }
}