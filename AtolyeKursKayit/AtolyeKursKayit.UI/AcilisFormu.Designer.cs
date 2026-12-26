namespace AtolyeKursKayit.UI
{
    partial class AcilisFormu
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
            lblBaslik = new Label();
            lblAlt = new Label();
            pnlKart = new Panel();
            btnGirisYap = new DuzDugme();
            btnKayitOl = new DuzDugme();
            pnlKart.SuspendLayout();
            SuspendLayout();
            // 
            // lblBaslik
            // 
            lblBaslik.AutoSize = true;
            lblBaslik.BackColor = Color.Transparent;
            lblBaslik.Font = new Font("Segoe UI Semibold", 30F, FontStyle.Bold);
            lblBaslik.ForeColor = Color.FromArgb(10, 10, 12);
            lblBaslik.Location = new Point(52, 28);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(280, 67);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "Hoş geldiniz";
            // 
            // lblAlt
            // 
            lblAlt.AutoSize = true;
            lblAlt.BackColor = Color.Transparent;
            lblAlt.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            lblAlt.ForeColor = Color.FromArgb(10, 10, 12);
            lblAlt.Location = new Point(60, 104);
            lblAlt.Name = "lblAlt";
            lblAlt.Size = new Size(560, 28);
            lblAlt.TabIndex = 1;
            lblAlt.Text = "Atölye ve Kısa Kurs Kayıt Sistemi — hesabınızla giriş yapın ya da kayıt olun.";
            // 
            // pnlKart
            // 
            pnlKart.BackColor = Color.Transparent;
            pnlKart.BackgroundImage = Properties.Resources.acilis_kart;
            pnlKart.BackgroundImageLayout = ImageLayout.Stretch;
            pnlKart.Controls.Add(btnGirisYap);
            pnlKart.Controls.Add(btnKayitOl);
            pnlKart.Location = new Point(100, 200);
            pnlKart.Name = "pnlKart";
            pnlKart.Size = new Size(700, 200);
            pnlKart.TabIndex = 2;
            // 
            // btnGirisYap
            // 
            btnGirisYap.BackColor = Color.Transparent;
            btnGirisYap.BackgroundImage = Properties.Resources.menu_dugme_koyu;
            btnGirisYap.BackgroundImageLayout = ImageLayout.Stretch;
            btnGirisYap.Cursor = Cursors.Hand;
            btnGirisYap.FlatAppearance.BorderSize = 0;
            btnGirisYap.FlatAppearance.MouseDownBackColor = Color.Transparent;
            btnGirisYap.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btnGirisYap.FlatStyle = FlatStyle.Flat;
            btnGirisYap.Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold);
            btnGirisYap.ForeColor = Color.FromArgb(245, 247, 255);
            btnGirisYap.Location = new Point(40, 60);
            btnGirisYap.Name = "btnGirisYap";
            btnGirisYap.Size = new Size(300, 80);
            btnGirisYap.TabIndex = 0;
            btnGirisYap.Text = "Giriş yap";
            btnGirisYap.UseVisualStyleBackColor = false;
            btnGirisYap.Click += BtnGirisYap_Click;
            btnGirisYap.MouseEnter += Dugme_MouseEnter;
            btnGirisYap.MouseLeave += Dugme_MouseLeave;
            // 
            // btnKayitOl
            // 
            btnKayitOl.BackColor = Color.Transparent;
            btnKayitOl.BackgroundImage = Properties.Resources.menu_dugme_koyu;
            btnKayitOl.BackgroundImageLayout = ImageLayout.Stretch;
            btnKayitOl.Cursor = Cursors.Hand;
            btnKayitOl.FlatAppearance.BorderSize = 0;
            btnKayitOl.FlatAppearance.MouseDownBackColor = Color.Transparent;
            btnKayitOl.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btnKayitOl.FlatStyle = FlatStyle.Flat;
            btnKayitOl.Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold);
            btnKayitOl.ForeColor = Color.FromArgb(245, 247, 255);
            btnKayitOl.Location = new Point(360, 60);
            btnKayitOl.Name = "btnKayitOl";
            btnKayitOl.Size = new Size(300, 80);
            btnKayitOl.TabIndex = 1;
            btnKayitOl.Text = "Kayıt ol";
            btnKayitOl.UseVisualStyleBackColor = false;
            btnKayitOl.Click += BtnKayitOl_Click;
            btnKayitOl.MouseEnter += Dugme_MouseEnter;
            btnKayitOl.MouseLeave += Dugme_MouseLeave;
            // 
            // AcilisFormu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(8, 9, 13);
            BackgroundImage = Properties.Resources.acilis_arkaplan;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(900, 560);
            Controls.Add(pnlKart);
            Controls.Add(lblAlt);
            Controls.Add(lblBaslik);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "AcilisFormu";
            Shown += AcilisFormu_Shown;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Atölye ve Kısa Kurs Kayıt Sistemi";
            pnlKart.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBaslik;
        private Label lblAlt;
        private Panel pnlKart;
        private DuzDugme btnGirisYap;
        private DuzDugme btnKayitOl;
    }
}