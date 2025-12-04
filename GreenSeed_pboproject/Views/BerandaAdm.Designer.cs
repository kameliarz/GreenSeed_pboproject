namespace GreenSeed_pboproject
{
    partial class BerandaAdm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BerandaAdm));
            flowLayoutPanel2 = new FlowLayoutPanel();
            panel2 = new Panel();
            labelHargaProdukAdm = new Label();
            btnEditProduk = new PictureBox();
            pictureBoxProdukAdm = new PictureBox();
            labelNamaProdukbrdAdm = new Label();
            AkunKasir = new PictureBox();
            RiwayatAdm = new PictureBox();
            LogoutAdm = new PictureBox();
            TambahProduk = new PictureBox();
            flowLayoutPanel2.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)btnEditProduk).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxProdukAdm).BeginInit();
            ((System.ComponentModel.ISupportInitialize)AkunKasir).BeginInit();
            ((System.ComponentModel.ISupportInitialize)RiwayatAdm).BeginInit();
            ((System.ComponentModel.ISupportInitialize)LogoutAdm).BeginInit();
            ((System.ComponentModel.ISupportInitialize)TambahProduk).BeginInit();
            SuspendLayout();
            // 
            // flowLayoutPanel2
            // 
            flowLayoutPanel2.BackColor = Color.Transparent;
            flowLayoutPanel2.Controls.Add(panel2);
            flowLayoutPanel2.Location = new Point(38, 289);
            flowLayoutPanel2.Name = "flowLayoutPanel2";
            flowLayoutPanel2.Size = new Size(1254, 440);
            flowLayoutPanel2.TabIndex = 12;
            // 
            // panel2
            // 
            panel2.BackgroundImage = (Image)resources.GetObject("panel2.BackgroundImage");
            panel2.BackgroundImageLayout = ImageLayout.Zoom;
            panel2.Controls.Add(labelHargaProdukAdm);
            panel2.Controls.Add(btnEditProduk);
            panel2.Controls.Add(pictureBoxProdukAdm);
            panel2.Controls.Add(labelNamaProdukbrdAdm);
            panel2.Location = new Point(0, 0);
            panel2.Margin = new Padding(0);
            panel2.Name = "panel2";
            panel2.Size = new Size(187, 235);
            panel2.TabIndex = 0;
            panel2.Paint += panel2_Paint;
            // 
            // labelHargaProdukAdm
            // 
            labelHargaProdukAdm.AutoSize = true;
            labelHargaProdukAdm.BackColor = Color.Transparent;
            labelHargaProdukAdm.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelHargaProdukAdm.ForeColor = SystemColors.ButtonHighlight;
            labelHargaProdukAdm.Location = new Point(42, 174);
            labelHargaProdukAdm.Margin = new Padding(0);
            labelHargaProdukAdm.Name = "labelHargaProdukAdm";
            labelHargaProdukAdm.Size = new Size(105, 20);
            labelHargaProdukAdm.TabIndex = 16;
            labelHargaProdukAdm.Text = "Harga Produk";
            // 
            // btnEditProduk
            // 
            btnEditProduk.BackColor = Color.FromArgb(41, 37, 36);
            btnEditProduk.BackgroundImage = Properties.Resources.Group_108;
            btnEditProduk.Location = new Point(53, 197);
            btnEditProduk.Name = "btnEditProduk";
            btnEditProduk.Size = new Size(80, 27);
            btnEditProduk.TabIndex = 1;
            btnEditProduk.TabStop = false;
            // 
            // pictureBoxProdukAdm
            // 
            pictureBoxProdukAdm.Location = new Point(0, 0);
            pictureBoxProdukAdm.Name = "pictureBoxProdukAdm";
            pictureBoxProdukAdm.Size = new Size(187, 150);
            pictureBoxProdukAdm.TabIndex = 14;
            pictureBoxProdukAdm.TabStop = false;
            // 
            // labelNamaProdukbrdAdm
            // 
            labelNamaProdukbrdAdm.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            labelNamaProdukbrdAdm.AutoSize = true;
            labelNamaProdukbrdAdm.BackColor = Color.Transparent;
            labelNamaProdukbrdAdm.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelNamaProdukbrdAdm.ForeColor = SystemColors.ButtonHighlight;
            labelNamaProdukbrdAdm.Location = new Point(43, 150);
            labelNamaProdukbrdAdm.Name = "labelNamaProdukbrdAdm";
            labelNamaProdukbrdAdm.Size = new Size(104, 20);
            labelNamaProdukbrdAdm.TabIndex = 15;
            labelNamaProdukbrdAdm.Text = "Nama Produk";
            // 
            // AkunKasir
            // 
            AkunKasir.BackColor = Color.Transparent;
            AkunKasir.BackgroundImage = Properties.Resources.Group_13;
            AkunKasir.Location = new Point(750, 43);
            AkunKasir.Name = "AkunKasir";
            AkunKasir.Size = new Size(163, 49);
            AkunKasir.TabIndex = 13;
            AkunKasir.TabStop = false;
            AkunKasir.Click += AkunKasir_Click;
            // 
            // RiwayatAdm
            // 
            RiwayatAdm.BackColor = Color.Transparent;
            RiwayatAdm.BackgroundImage = Properties.Resources.Group_134;
            RiwayatAdm.Location = new Point(942, 44);
            RiwayatAdm.Name = "RiwayatAdm";
            RiwayatAdm.Size = new Size(163, 50);
            RiwayatAdm.TabIndex = 14;
            RiwayatAdm.TabStop = false;
            // 
            // LogoutAdm
            // 
            LogoutAdm.BackColor = Color.Transparent;
            LogoutAdm.BackgroundImage = Properties.Resources.Group_135;
            LogoutAdm.Location = new Point(1128, 43);
            LogoutAdm.Name = "LogoutAdm";
            LogoutAdm.Size = new Size(163, 50);
            LogoutAdm.TabIndex = 15;
            LogoutAdm.TabStop = false;
            LogoutAdm.Click += LogoutAdm_Click;
            // 
            // TambahProduk
            // 
            TambahProduk.BackColor = Color.Transparent;
            TambahProduk.BackgroundImage = Properties.Resources.Group_136;
            TambahProduk.Location = new Point(1002, 169);
            TambahProduk.Name = "TambahProduk";
            TambahProduk.Size = new Size(290, 60);
            TambahProduk.TabIndex = 16;
            TambahProduk.TabStop = false;
            TambahProduk.Click += TambahProduk_Click;
            // 
            // BerandaAdm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.Daftar_Produk_ADM;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1350, 729);
            Controls.Add(TambahProduk);
            Controls.Add(LogoutAdm);
            Controls.Add(RiwayatAdm);
            Controls.Add(AkunKasir);
            Controls.Add(flowLayoutPanel2);
            DoubleBuffered = true;
            Name = "BerandaAdm";
            Text = "BerandaAdm";
            Load += BerandaAdm_Load;
            flowLayoutPanel2.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)btnEditProduk).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxProdukAdm).EndInit();
            ((System.ComponentModel.ISupportInitialize)AkunKasir).EndInit();
            ((System.ComponentModel.ISupportInitialize)RiwayatAdm).EndInit();
            ((System.ComponentModel.ISupportInitialize)LogoutAdm).EndInit();
            ((System.ComponentModel.ISupportInitialize)TambahProduk).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private Button btnRiwayatAdm;
        private FlowLayoutPanel flowLayoutPanel2;
        private Panel panel2;
        private Label labelHargaProdukAdm;
        private Label labelNamaProdukbrdAdm;
        private PictureBox pictureBoxProdukAdm;
        private PictureBox btnEditProduk;
        private PictureBox AkunKasir;
        private PictureBox RiwayatAdm;
        private PictureBox LogoutAdm;
        private PictureBox TambahProduk;
    }
}