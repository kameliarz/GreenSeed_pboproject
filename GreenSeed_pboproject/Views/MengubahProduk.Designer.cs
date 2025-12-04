namespace GreenSeed_pboproject
{
    partial class MengubahProduk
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
            pictureBoxMengubahProduk = new PictureBox();
            textBoxMengubahNamaProduk = new TextBox();
            textBoxMengubahHargaProduk = new TextBox();
            textBoxMengubahStokProduk = new TextBox();
            btnUploadFotoProduk = new Button();
            BackMengubahProduk = new PictureBox();
            HapusProduk = new PictureBox();
            SimpanPerubahanProduk = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBoxMengubahProduk).BeginInit();
            ((System.ComponentModel.ISupportInitialize)BackMengubahProduk).BeginInit();
            ((System.ComponentModel.ISupportInitialize)HapusProduk).BeginInit();
            ((System.ComponentModel.ISupportInitialize)SimpanPerubahanProduk).BeginInit();
            SuspendLayout();
            // 
            // pictureBoxMengubahProduk
            // 
            pictureBoxMengubahProduk.BackgroundImageLayout = ImageLayout.Zoom;
            pictureBoxMengubahProduk.Location = new Point(154, 213);
            pictureBoxMengubahProduk.Name = "pictureBoxMengubahProduk";
            pictureBoxMengubahProduk.Size = new Size(348, 386);
            pictureBoxMengubahProduk.TabIndex = 15;
            pictureBoxMengubahProduk.TabStop = false;
            // 
            // textBoxMengubahNamaProduk
            // 
            textBoxMengubahNamaProduk.BackColor = Color.White;
            textBoxMengubahNamaProduk.BorderStyle = BorderStyle.None;
            textBoxMengubahNamaProduk.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxMengubahNamaProduk.Location = new Point(724, 317);
            textBoxMengubahNamaProduk.Name = "textBoxMengubahNamaProduk";
            textBoxMengubahNamaProduk.Size = new Size(386, 32);
            textBoxMengubahNamaProduk.TabIndex = 16;
            // 
            // textBoxMengubahHargaProduk
            // 
            textBoxMengubahHargaProduk.BackColor = Color.White;
            textBoxMengubahHargaProduk.BorderStyle = BorderStyle.None;
            textBoxMengubahHargaProduk.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxMengubahHargaProduk.Location = new Point(724, 394);
            textBoxMengubahHargaProduk.Name = "textBoxMengubahHargaProduk";
            textBoxMengubahHargaProduk.Size = new Size(386, 32);
            textBoxMengubahHargaProduk.TabIndex = 17;
            // 
            // textBoxMengubahStokProduk
            // 
            textBoxMengubahStokProduk.BackColor = Color.White;
            textBoxMengubahStokProduk.BorderStyle = BorderStyle.None;
            textBoxMengubahStokProduk.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxMengubahStokProduk.Location = new Point(724, 471);
            textBoxMengubahStokProduk.Name = "textBoxMengubahStokProduk";
            textBoxMengubahStokProduk.Size = new Size(386, 32);
            textBoxMengubahStokProduk.TabIndex = 18;
            // 
            // btnUploadFotoProduk
            // 
            btnUploadFotoProduk.Location = new Point(277, 605);
            btnUploadFotoProduk.Name = "btnUploadFotoProduk";
            btnUploadFotoProduk.Size = new Size(102, 31);
            btnUploadFotoProduk.TabIndex = 21;
            btnUploadFotoProduk.Text = "Upload Foto";
            btnUploadFotoProduk.UseVisualStyleBackColor = true;
            btnUploadFotoProduk.Click += btnUploadFotoProduk_Click;
            // 
            // BackMengubahProduk
            // 
            BackMengubahProduk.BackColor = Color.Transparent;
            BackMengubahProduk.Location = new Point(80, 35);
            BackMengubahProduk.Name = "BackMengubahProduk";
            BackMengubahProduk.Size = new Size(61, 59);
            BackMengubahProduk.TabIndex = 22;
            BackMengubahProduk.TabStop = false;
            BackMengubahProduk.Click += BackMengubahProduk_Click;
            // 
            // HapusProduk
            // 
            HapusProduk.BackColor = Color.Transparent;
            HapusProduk.Location = new Point(1002, 625);
            HapusProduk.Name = "HapusProduk";
            HapusProduk.Size = new Size(50, 56);
            HapusProduk.TabIndex = 23;
            HapusProduk.TabStop = false;
            HapusProduk.Click += HapusProduk_Click;
            // 
            // SimpanPerubahanProduk
            // 
            SimpanPerubahanProduk.BackColor = Color.Transparent;
            SimpanPerubahanProduk.BackgroundImage = Properties.Resources.Group4;
            SimpanPerubahanProduk.Location = new Point(1068, 625);
            SimpanPerubahanProduk.Name = "SimpanPerubahanProduk";
            SimpanPerubahanProduk.Size = new Size(191, 58);
            SimpanPerubahanProduk.TabIndex = 24;
            SimpanPerubahanProduk.TabStop = false;
            SimpanPerubahanProduk.Click += SimpanPerubahanProduk_Click;
            // 
            // MengubahProduk
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.menghapus_Produk1;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1350, 729);
            Controls.Add(SimpanPerubahanProduk);
            Controls.Add(HapusProduk);
            Controls.Add(BackMengubahProduk);
            Controls.Add(btnUploadFotoProduk);
            Controls.Add(textBoxMengubahStokProduk);
            Controls.Add(textBoxMengubahHargaProduk);
            Controls.Add(textBoxMengubahNamaProduk);
            Controls.Add(pictureBoxMengubahProduk);
            DoubleBuffered = true;
            Name = "MengubahProduk";
            Text = "MengubahProduk";
            Load += MengubahProduk_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBoxMengubahProduk).EndInit();
            ((System.ComponentModel.ISupportInitialize)BackMengubahProduk).EndInit();
            ((System.ComponentModel.ISupportInitialize)HapusProduk).EndInit();
            ((System.ComponentModel.ISupportInitialize)SimpanPerubahanProduk).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private PictureBox pictureBoxMengubahProduk;
        private TextBox textBoxMengubahNamaProduk;
        private TextBox textBoxMengubahHargaProduk;
        private TextBox textBoxMengubahStokProduk;
        private Button btnUploadFotoProduk;
        private PictureBox BackMengubahProduk;
        private PictureBox HapusProduk;
        private PictureBox SimpanPerubahanProduk;
    }
}