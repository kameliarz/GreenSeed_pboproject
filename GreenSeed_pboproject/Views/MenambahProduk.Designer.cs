namespace GreenSeed_pboproject
{
    partial class MenambahProduk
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
            pictureBoxMenambahProduk = new PictureBox();
            textBoxMenambahNamaProduk = new TextBox();
            textBoxMenambahHargaProduk = new TextBox();
            textBoxMenambahStokProduk = new TextBox();
            btnUploadFotoProduk = new Button();
            BackMenambahProduk = new PictureBox();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBoxMenambahProduk).BeginInit();
            ((System.ComponentModel.ISupportInitialize)BackMenambahProduk).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pictureBoxMenambahProduk
            // 
            pictureBoxMenambahProduk.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBoxMenambahProduk.Location = new Point(157, 201);
            pictureBoxMenambahProduk.Name = "pictureBoxMenambahProduk";
            pictureBoxMenambahProduk.Size = new Size(354, 463);
            pictureBoxMenambahProduk.TabIndex = 14;
            pictureBoxMenambahProduk.TabStop = false;
            // 
            // textBoxMenambahNamaProduk
            // 
            textBoxMenambahNamaProduk.BackColor = Color.White;
            textBoxMenambahNamaProduk.BorderStyle = BorderStyle.None;
            textBoxMenambahNamaProduk.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxMenambahNamaProduk.Location = new Point(620, 312);
            textBoxMenambahNamaProduk.Name = "textBoxMenambahNamaProduk";
            textBoxMenambahNamaProduk.Size = new Size(500, 32);
            textBoxMenambahNamaProduk.TabIndex = 15;
            // 
            // textBoxMenambahHargaProduk
            // 
            textBoxMenambahHargaProduk.BackColor = Color.White;
            textBoxMenambahHargaProduk.BorderStyle = BorderStyle.None;
            textBoxMenambahHargaProduk.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxMenambahHargaProduk.Location = new Point(620, 440);
            textBoxMenambahHargaProduk.Name = "textBoxMenambahHargaProduk";
            textBoxMenambahHargaProduk.Size = new Size(500, 32);
            textBoxMenambahHargaProduk.TabIndex = 16;
            // 
            // textBoxMenambahStokProduk
            // 
            textBoxMenambahStokProduk.BackColor = Color.White;
            textBoxMenambahStokProduk.BorderStyle = BorderStyle.None;
            textBoxMenambahStokProduk.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxMenambahStokProduk.Location = new Point(620, 556);
            textBoxMenambahStokProduk.Name = "textBoxMenambahStokProduk";
            textBoxMenambahStokProduk.Size = new Size(500, 32);
            textBoxMenambahStokProduk.TabIndex = 17;
            // 
            // btnUploadFotoProduk
            // 
            btnUploadFotoProduk.Location = new Point(277, 670);
            btnUploadFotoProduk.Name = "btnUploadFotoProduk";
            btnUploadFotoProduk.Size = new Size(102, 31);
            btnUploadFotoProduk.TabIndex = 18;
            btnUploadFotoProduk.Text = "Upload Foto";
            btnUploadFotoProduk.UseVisualStyleBackColor = true;
            btnUploadFotoProduk.Click += btnUploadFotoProduk_Click;
            // 
            // BackMenambahProduk
            // 
            BackMenambahProduk.BackColor = Color.Transparent;
            BackMenambahProduk.Location = new Point(87, 38);
            BackMenambahProduk.Name = "BackMenambahProduk";
            BackMenambahProduk.Size = new Size(64, 67);
            BackMenambahProduk.TabIndex = 19;
            BackMenambahProduk.TabStop = false;
            BackMenambahProduk.Click += BackMenambahProduk_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.BackgroundImage = Properties.Resources.Group_188;
            pictureBox1.Location = new Point(1080, 659);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(193, 59);
            pictureBox1.TabIndex = 20;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // MenambahProduk
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.Menambahkan;
            ClientSize = new Size(1350, 729);
            Controls.Add(pictureBox1);
            Controls.Add(BackMenambahProduk);
            Controls.Add(btnUploadFotoProduk);
            Controls.Add(textBoxMenambahStokProduk);
            Controls.Add(textBoxMenambahHargaProduk);
            Controls.Add(textBoxMenambahNamaProduk);
            Controls.Add(pictureBoxMenambahProduk);
            Name = "MenambahProduk";
            Text = "MenambahProduk";
            Load += MenambahProduk_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBoxMenambahProduk).EndInit();
            ((System.ComponentModel.ISupportInitialize)BackMenambahProduk).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private PictureBox pictureBoxMenambahProduk;
        private TextBox textBoxMenambahNamaProduk;
        private TextBox textBoxMenambahHargaProduk;
        private TextBox textBoxMenambahStokProduk;
        private Button btnUploadFotoProduk;
        private PictureBox BackMenambahProduk;
        private PictureBox pictureBox1;
    }
}