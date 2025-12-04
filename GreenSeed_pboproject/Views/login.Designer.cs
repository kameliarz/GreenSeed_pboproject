namespace GreenSeed_pboproject
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            textBoxLoginEmail = new TextBox();
            textBoxLoginPassword = new TextBox();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // textBoxLoginEmail
            // 
            textBoxLoginEmail.BackColor = Color.FloralWhite;
            textBoxLoginEmail.BorderStyle = BorderStyle.None;
            textBoxLoginEmail.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxLoginEmail.Location = new Point(774, 356);
            textBoxLoginEmail.Name = "textBoxLoginEmail";
            textBoxLoginEmail.Size = new Size(458, 32);
            textBoxLoginEmail.TabIndex = 0;
            // 
            // textBoxLoginPassword
            // 
            textBoxLoginPassword.BackColor = Color.FloralWhite;
            textBoxLoginPassword.BorderStyle = BorderStyle.None;
            textBoxLoginPassword.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxLoginPassword.Location = new Point(774, 483);
            textBoxLoginPassword.Name = "textBoxLoginPassword";
            textBoxLoginPassword.Size = new Size(458, 32);
            textBoxLoginPassword.TabIndex = 1;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.BackgroundImage = Properties.Resources.Group_102;
            pictureBox1.Location = new Point(863, 622);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(298, 64);
            pictureBox1.TabIndex = 3;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.Login_Mitra;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1350, 729);
            Controls.Add(pictureBox1);
            Controls.Add(textBoxLoginPassword);
            Controls.Add(textBoxLoginEmail);
            DoubleBuffered = true;
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBoxLoginEmail;
        private TextBox textBoxLoginPassword;
        private PictureBox pictureBox1;
    }
}
