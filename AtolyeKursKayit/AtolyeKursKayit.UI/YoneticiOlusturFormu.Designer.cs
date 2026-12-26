namespace AtolyeKursKayit.UI
{
    partial class YoneticiOlusturFormu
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
            lblKartBaslik = new Label();
            label1 = new Label();
            pnlAd = new Panel();
            txtAd = new TextBox();
            label2 = new Label();
            pnlSoyad = new Panel();
            txtSoyad = new TextBox();
            label3 = new Label();
            pnlSifre = new Panel();
            txtSifre = new TextBox();
            chkSifreGoster = new CheckBox();
            lblHata = new Label();
            btnOlustur = new DuzDugme();
            label4 = new Label();
            pnlKart.SuspendLayout();
            pnlAd.SuspendLayout();
            pnlSoyad.SuspendLayout();
            pnlSifre.SuspendLayout();
            SuspendLayout();
            // 
            // lblBaslik
            // 
            lblBaslik.AutoSize = true;
            lblBaslik.BackColor = Color.Transparent;
            lblBaslik.Font = new Font("Segoe UI Semibold", 28F, FontStyle.Bold);
            lblBaslik.ForeColor = Color.FromArgb(10, 10, 12);
            lblBaslik.Location = new Point(34, 22);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "Yönetici hesabı";
            // 
            // lblAlt
            // 
            lblAlt.AutoSize = true;
            lblAlt.BackColor = Color.Transparent;
            lblAlt.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            lblAlt.ForeColor = Color.FromArgb(10, 10, 12);
            lblAlt.Location = new Point(42, 92);
            lblAlt.Name = "lblAlt";
            lblAlt.TabIndex = 1;
            lblAlt.Text = "Program ilk kez açıldı. Sistemde tek bir yönetici olur; önce onu oluşturun.";
            // 
            // pnlKart
            // 
            pnlKart.BackColor = Color.Transparent;
            pnlKart.BackgroundImage = Properties.Resources.kart_yarim;
            pnlKart.BackgroundImageLayout = ImageLayout.Stretch;
            pnlKart.Location = new Point(260, 138);
            pnlKart.Name = "pnlKart";
            pnlKart.Size = new Size(480, 510);
            pnlKart.TabIndex = 1;
            pnlKart.Controls.Add(lblKartBaslik);
            pnlKart.Controls.Add(label1);
            pnlKart.Controls.Add(pnlAd);
            pnlKart.Controls.Add(label2);
            pnlKart.Controls.Add(pnlSoyad);
            pnlKart.Controls.Add(label3);
            pnlKart.Controls.Add(pnlSifre);
            pnlKart.Controls.Add(chkSifreGoster);
            pnlKart.Controls.Add(lblHata);
            pnlKart.Controls.Add(btnOlustur);
            pnlKart.Controls.Add(label4);
            // 
            // lblKartBaslik
            // 
            lblKartBaslik.AutoSize = true;
            lblKartBaslik.BackColor = Color.Transparent;
            lblKartBaslik.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            lblKartBaslik.ForeColor = Color.FromArgb(245, 247, 255);
            lblKartBaslik.Location = new Point(30, 30);
            lblKartBaslik.Name = "lblKartBaslik";
            lblKartBaslik.TabIndex = 2;
            lblKartBaslik.Text = "Yönetici bilgileri";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(154, 160, 174);
            label1.Location = new Point(30, 76);
            label1.Name = "label1";
            label1.TabIndex = 3;
            label1.Text = "Ad";
            // 
            // pnlAd
            // 
            pnlAd.BackColor = Color.Transparent;
            pnlAd.BackgroundImage = Properties.Resources.kutu_genis;
            pnlAd.BackgroundImageLayout = ImageLayout.Stretch;
            pnlAd.Location = new Point(30, 100);
            pnlAd.Name = "pnlAd";
            pnlAd.Size = new Size(420, 48);
            pnlAd.TabIndex = 4;
            pnlAd.Controls.Add(txtAd);
            // 
            // txtAd
            // 
            txtAd.BackColor = Color.FromArgb(15, 16, 20);
            txtAd.BorderStyle = BorderStyle.None;
            txtAd.Font = new Font("Segoe UI", 12F);
            txtAd.ForeColor = Color.FromArgb(245, 247, 255);
            txtAd.Location = new Point(16, 11);
            txtAd.Name = "txtAd";
            txtAd.Size = new Size(388, 27);
            txtAd.TabIndex = 5;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(154, 160, 174);
            label2.Location = new Point(30, 158);
            label2.Name = "label2";
            label2.TabIndex = 6;
            label2.Text = "Soyad";
            // 
            // pnlSoyad
            // 
            pnlSoyad.BackColor = Color.Transparent;
            pnlSoyad.BackgroundImage = Properties.Resources.kutu_genis;
            pnlSoyad.BackgroundImageLayout = ImageLayout.Stretch;
            pnlSoyad.Location = new Point(30, 182);
            pnlSoyad.Name = "pnlSoyad";
            pnlSoyad.Size = new Size(420, 48);
            pnlSoyad.TabIndex = 7;
            pnlSoyad.Controls.Add(txtSoyad);
            // 
            // txtSoyad
            // 
            txtSoyad.BackColor = Color.FromArgb(15, 16, 20);
            txtSoyad.BorderStyle = BorderStyle.None;
            txtSoyad.Font = new Font("Segoe UI", 12F);
            txtSoyad.ForeColor = Color.FromArgb(245, 247, 255);
            txtSoyad.Location = new Point(16, 11);
            txtSoyad.Name = "txtSoyad";
            txtSoyad.Size = new Size(388, 27);
            txtSoyad.TabIndex = 8;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            label3.ForeColor = Color.FromArgb(154, 160, 174);
            label3.Location = new Point(30, 240);
            label3.Name = "label3";
            label3.TabIndex = 9;
            label3.Text = "Şifre (en az 6 karakter)";
            // 
            // pnlSifre
            // 
            pnlSifre.BackColor = Color.Transparent;
            pnlSifre.BackgroundImage = Properties.Resources.kutu_genis;
            pnlSifre.BackgroundImageLayout = ImageLayout.Stretch;
            pnlSifre.Location = new Point(30, 264);
            pnlSifre.Name = "pnlSifre";
            pnlSifre.Size = new Size(420, 48);
            pnlSifre.TabIndex = 10;
            pnlSifre.Controls.Add(txtSifre);
            // 
            // txtSifre
            // 
            txtSifre.BackColor = Color.FromArgb(15, 16, 20);
            txtSifre.BorderStyle = BorderStyle.None;
            txtSifre.Font = new Font("Segoe UI", 12F);
            txtSifre.ForeColor = Color.FromArgb(245, 247, 255);
            txtSifre.Location = new Point(16, 11);
            txtSifre.Name = "txtSifre";
            txtSifre.Size = new Size(388, 27);
            txtSifre.TabIndex = 11;
            txtSifre.UseSystemPasswordChar = true;
            // 
            // chkSifreGoster
            // 
            chkSifreGoster.AutoSize = true;
            chkSifreGoster.BackColor = Color.Transparent;
            chkSifreGoster.Cursor = Cursors.Hand;
            chkSifreGoster.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            chkSifreGoster.ForeColor = Color.FromArgb(154, 160, 174);
            chkSifreGoster.Location = new Point(30, 320);
            chkSifreGoster.Name = "chkSifreGoster";
            chkSifreGoster.TabIndex = 12;
            chkSifreGoster.Text = "Şifreyi göster";
            chkSifreGoster.UseVisualStyleBackColor = false;
            chkSifreGoster.CheckedChanged += ChkSifreGoster_CheckedChanged;
            // 
            // lblHata
            // 
            lblHata.AutoSize = true;
            lblHata.BackColor = Color.Transparent;
            lblHata.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            lblHata.ForeColor = Color.FromArgb(255, 110, 110);
            lblHata.Location = new Point(30, 350);
            lblHata.Name = "lblHata";
            lblHata.TabIndex = 13;
            lblHata.Text = "";
            // 
            // btnOlustur
            // 
            btnOlustur.BackColor = Color.Transparent;
            btnOlustur.BackgroundImage = Properties.Resources.dugme_genis_koyu;
            btnOlustur.BackgroundImageLayout = ImageLayout.Stretch;
            btnOlustur.Cursor = Cursors.Hand;
            btnOlustur.FlatAppearance.BorderSize = 0;
            btnOlustur.FlatAppearance.MouseDownBackColor = Color.Transparent;
            btnOlustur.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btnOlustur.FlatStyle = FlatStyle.Flat;
            btnOlustur.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            btnOlustur.ForeColor = Color.FromArgb(245, 247, 255);
            btnOlustur.Location = new Point(30, 376);
            btnOlustur.Name = "btnOlustur";
            btnOlustur.Size = new Size(420, 64);
            btnOlustur.TabIndex = 14;
            btnOlustur.Text = "Yönetici hesabını oluştur";
            btnOlustur.UseVisualStyleBackColor = false;
            btnOlustur.Click += BtnOlustur_Click;
            btnOlustur.MouseEnter += GenisDugme_MouseEnter;
            btnOlustur.MouseLeave += GenisDugme_MouseLeave;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            label4.ForeColor = Color.FromArgb(154, 160, 174);
            label4.Location = new Point(30, 452);
            label4.Name = "label4";
            label4.TabIndex = 15;
            label4.Text = "Bu ekran sadece bir kez görünür.";
            // 
            // YoneticiOlusturFormu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(8, 9, 13);
            BackgroundImage = Properties.Resources.ortak_arkaplan;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1000, 660);
            Controls.Add(pnlKart);
            Controls.Add(lblAlt);
            Controls.Add(lblBaslik);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            AcceptButton = btnOlustur;
            Name = "YoneticiOlusturFormu";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Yönetici hesabı";
            pnlKart.ResumeLayout(false);
            pnlKart.PerformLayout();
            pnlAd.ResumeLayout(false);
            pnlAd.PerformLayout();
            pnlSoyad.ResumeLayout(false);
            pnlSoyad.PerformLayout();
            pnlSifre.ResumeLayout(false);
            pnlSifre.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBaslik;
        private Label lblAlt;
        private Panel pnlKart;
        private Label lblKartBaslik;
        private Label label1;
        private Panel pnlAd;
        private TextBox txtAd;
        private Label label2;
        private Panel pnlSoyad;
        private TextBox txtSoyad;
        private Label label3;
        private Panel pnlSifre;
        private TextBox txtSifre;
        private CheckBox chkSifreGoster;
        private Label lblHata;
        private DuzDugme btnOlustur;
        private Label label4;
    }
}
