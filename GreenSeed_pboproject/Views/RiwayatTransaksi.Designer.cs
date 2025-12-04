namespace GreenSeed_pboproject
{
    partial class RiwayatTransaksi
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
        private void InitializeComponent() {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RiwayatTransaksi));
            dataGridViewRiwayatTransaksi = new DataGridView();
            BtnBackRiwayat = new Button();
            btnBackRiwayatTransaksi = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)dataGridViewRiwayatTransaksi).BeginInit();
            ((System.ComponentModel.ISupportInitialize)btnBackRiwayatTransaksi).BeginInit();
            SuspendLayout();
            // 
            // dataGridViewRiwayatTransaksi
            // 
            dataGridViewRiwayatTransaksi.BackgroundColor = SystemColors.ControlLight;
            dataGridViewRiwayatTransaksi.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewRiwayatTransaksi.Location = new Point(76, 265);
            dataGridViewRiwayatTransaksi.Name = "dataGridViewRiwayatTransaksi";
            dataGridViewRiwayatTransaksi.Size = new Size(1186, 419);
            dataGridViewRiwayatTransaksi.TabIndex = 0;
            // 
            // BtnBackRiwayat
            // 
            BtnBackRiwayat.BackColor = Color.Transparent;
            BtnBackRiwayat.FlatAppearance.BorderSize = 0;
            BtnBackRiwayat.FlatStyle = FlatStyle.Flat;
            BtnBackRiwayat.Location = new Point(63, 43);
            BtnBackRiwayat.Name = "BtnBackRiwayat";
            BtnBackRiwayat.Size = new Size(50, 55);
            BtnBackRiwayat.TabIndex = 7;
            BtnBackRiwayat.UseVisualStyleBackColor = false;
            // 
            // btnBackRiwayatTransaksi
            // 
            btnBackRiwayatTransaksi.BackColor = Color.Transparent;
            btnBackRiwayatTransaksi.Location = new Point(63, 43);
            btnBackRiwayatTransaksi.Name = "btnBackRiwayatTransaksi";
            btnBackRiwayatTransaksi.Size = new Size(66, 63);
            btnBackRiwayatTransaksi.TabIndex = 8;
            btnBackRiwayatTransaksi.TabStop = false;
            btnBackRiwayatTransaksi.Click += btnBackRiwayatTransaksi_Click;
            // 
            // RiwayatTransaksi
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1350, 729);
            Controls.Add(btnBackRiwayatTransaksi);
            Controls.Add(BtnBackRiwayat);
            Controls.Add(dataGridViewRiwayatTransaksi);
            DoubleBuffered = true;
            Name = "RiwayatTransaksi";
            Text = "RiwayatTransaksi";
            Load += RiwayatTransaksi_Load_2;
            ((System.ComponentModel.ISupportInitialize)dataGridViewRiwayatTransaksi).EndInit();
            ((System.ComponentModel.ISupportInitialize)btnBackRiwayatTransaksi).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridViewRiwayatTransaksi;
        private Button BtnBackRiwayat;
        private PictureBox btnBackRiwayatTransaksi;
    }
}