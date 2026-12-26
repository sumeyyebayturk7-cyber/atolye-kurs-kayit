namespace AtolyeKursKayit.UI
{
    partial class KullanicilarFormu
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
            label1 = new Label();
            pnlKullanicilar = new Panel();
            lstKullanicilar = new ListBox();
            lblBolum1 = new Label();
            label2 = new Label();
            pnlHesapsiz = new Panel();
            cmbHesapsiz = new ComboBox();
            label3 = new Label();
            pnlEgitmenSifre = new Panel();
            txtEgitmenSifre = new TextBox();
            btnHesapAc = new DuzDugme();
            lblBolum2 = new Label();
            label4 = new Label();
            pnlYeniAd = new Panel();
            txtYeniAd = new TextBox();
            label5 = new Label();
            pnlYeniSoyad = new Panel();
            txtYeniSoyad = new TextBox();
            label6 = new Label();
            pnlBrans = new Panel();
            cmbBrans = new ComboBox();
            label7 = new Label();
            pnlYeniSifre = new Panel();
            txtYeniSifre = new TextBox();
            btnEgitmenEkle = new DuzDugme();
            pnlKart.SuspendLayout();
            pnlKullanicilar.SuspendLayout();
            pnlHesapsiz.SuspendLayout();
            pnlEgitmenSifre.SuspendLayout();
            pnlYeniAd.SuspendLayout();
            pnlYeniSoyad.SuspendLayout();
            pnlBrans.SuspendLayout();
            pnlYeniSifre.SuspendLayout();
            SuspendLayout();
            // 
            // lblBaslik
            // 
            lblBaslik.Name = "lblBaslik";
            lblBaslik.TabIndex = 1;
            lblBaslik.BackColor = Color.Transparent;
            lblBaslik.Font = new Font("Segoe UI Semibold", 28F, FontStyle.Bold);
            lblBaslik.ForeColor = Color.FromArgb(10, 10, 12);
            lblBaslik.Location = new Point(34, 22);
            lblBaslik.Text = "Kullanıcılar";
            lblBaslik.AutoSize = true;
            // 
            // lblAlt
            // 
            lblAlt.Name = "lblAlt";
            lblAlt.TabIndex = 2;
            lblAlt.BackColor = Color.Transparent;
            lblAlt.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            lblAlt.ForeColor = Color.FromArgb(10, 10, 12);
            lblAlt.Location = new Point(42, 92);
            lblAlt.Text = "Hesapları görün, eğitmen ve çalışan hesabı açın. Hesaplar silinmez.";
            lblAlt.AutoSize = true;
            // 
            // pnlKart
            // 
            pnlKart.Name = "pnlKart";
            pnlKart.TabIndex = 3;
            pnlKart.BackColor = Color.Transparent;
            pnlKart.Location = new Point(20, 138);
            pnlKart.Size = new Size(960, 510);
            pnlKart.BackgroundImage = Properties.Resources.kart_tam;
            pnlKart.BackgroundImageLayout = ImageLayout.Stretch;
            pnlKart.Controls.Add(label1);
            pnlKart.Controls.Add(pnlKullanicilar);
            pnlKart.Controls.Add(lblBolum1);
            pnlKart.Controls.Add(label2);
            pnlKart.Controls.Add(pnlHesapsiz);
            pnlKart.Controls.Add(label3);
            pnlKart.Controls.Add(pnlEgitmenSifre);
            pnlKart.Controls.Add(btnHesapAc);
            pnlKart.Controls.Add(lblBolum2);
            pnlKart.Controls.Add(label4);
            pnlKart.Controls.Add(pnlYeniAd);
            pnlKart.Controls.Add(label5);
            pnlKart.Controls.Add(pnlYeniSoyad);
            pnlKart.Controls.Add(label6);
            pnlKart.Controls.Add(pnlBrans);
            pnlKart.Controls.Add(label7);
            pnlKart.Controls.Add(pnlYeniSifre);
            pnlKart.Controls.Add(btnEgitmenEkle);
            // 
            // label1
            // 
            label1.Name = "label1";
            label1.TabIndex = 4;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(154, 160, 174);
            label1.Location = new Point(40, 34);
            label1.Text = "Hesaplar";
            label1.AutoSize = true;
            // 
            // pnlKullanicilar
            // 
            pnlKullanicilar.Name = "pnlKullanicilar";
            pnlKullanicilar.TabIndex = 5;
            pnlKullanicilar.BackColor = Color.Transparent;
            pnlKullanicilar.Location = new Point(40, 62);
            pnlKullanicilar.Size = new Size(400, 400);
            pnlKullanicilar.BackgroundImage = Properties.Resources.liste_kurs;
            pnlKullanicilar.BackgroundImageLayout = ImageLayout.Stretch;
            pnlKullanicilar.Controls.Add(lstKullanicilar);
            // 
            // lstKullanicilar
            // 
            lstKullanicilar.Name = "lstKullanicilar";
            lstKullanicilar.TabIndex = 6;
            lstKullanicilar.BackColor = Color.FromArgb(15, 16, 20);
            lstKullanicilar.BorderStyle = BorderStyle.None;
            lstKullanicilar.Font = new Font("Segoe UI", 11F);
            lstKullanicilar.ForeColor = Color.FromArgb(245, 247, 255);
            lstKullanicilar.FormattingEnabled = true;
            lstKullanicilar.HorizontalScrollbar = true;
            lstKullanicilar.IntegralHeight = false;
            lstKullanicilar.ItemHeight = 25;
            lstKullanicilar.Location = new Point(14, 14);
            lstKullanicilar.Size = new Size(372, 372);
            // 
            // lblBolum1
            // 
            lblBolum1.Name = "lblBolum1";
            lblBolum1.TabIndex = 7;
            lblBolum1.BackColor = Color.Transparent;
            lblBolum1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            lblBolum1.ForeColor = Color.FromArgb(245, 247, 255);
            lblBolum1.Location = new Point(470, 30);
            lblBolum1.Text = "Eğitmen / çalışan hesabı aç";
            lblBolum1.AutoSize = true;
            // 
            // label2
            // 
            label2.Name = "label2";
            label2.TabIndex = 8;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(154, 160, 174);
            label2.Location = new Point(470, 60);
            label2.Text = "Hesabı olmayan eğitmen ya da çalışan";
            label2.AutoSize = true;
            // 
            // pnlHesapsiz
            // 
            pnlHesapsiz.Name = "pnlHesapsiz";
            pnlHesapsiz.TabIndex = 9;
            pnlHesapsiz.BackColor = Color.Transparent;
            pnlHesapsiz.Location = new Point(470, 82);
            pnlHesapsiz.Size = new Size(420, 48);
            pnlHesapsiz.BackgroundImage = Properties.Resources.kutu_genis;
            pnlHesapsiz.BackgroundImageLayout = ImageLayout.Stretch;
            pnlHesapsiz.Controls.Add(cmbHesapsiz);
            // 
            // cmbHesapsiz
            // 
            cmbHesapsiz.Name = "cmbHesapsiz";
            cmbHesapsiz.TabIndex = 10;
            cmbHesapsiz.BackColor = Color.FromArgb(15, 16, 20);
            cmbHesapsiz.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbHesapsiz.FlatStyle = FlatStyle.Flat;
            cmbHesapsiz.Font = new Font("Segoe UI", 11F);
            cmbHesapsiz.ForeColor = Color.FromArgb(245, 247, 255);
            cmbHesapsiz.FormattingEnabled = true;
            cmbHesapsiz.Location = new Point(10, 8);
            cmbHesapsiz.Size = new Size(400, 33);
            // 
            // label3
            // 
            label3.Name = "label3";
            label3.TabIndex = 11;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            label3.ForeColor = Color.FromArgb(154, 160, 174);
            label3.Location = new Point(470, 138);
            label3.Text = "Şifre (en az 6 karakter)";
            label3.AutoSize = true;
            // 
            // pnlEgitmenSifre
            // 
            pnlEgitmenSifre.Name = "pnlEgitmenSifre";
            pnlEgitmenSifre.TabIndex = 12;
            pnlEgitmenSifre.BackColor = Color.Transparent;
            pnlEgitmenSifre.Location = new Point(470, 160);
            pnlEgitmenSifre.Size = new Size(200, 48);
            pnlEgitmenSifre.BackgroundImage = Properties.Resources.kutu_dar;
            pnlEgitmenSifre.BackgroundImageLayout = ImageLayout.Stretch;
            pnlEgitmenSifre.Controls.Add(txtEgitmenSifre);
            // 
            // txtEgitmenSifre
            // 
            txtEgitmenSifre.Name = "txtEgitmenSifre";
            txtEgitmenSifre.TabIndex = 13;
            txtEgitmenSifre.BackColor = Color.FromArgb(15, 16, 20);
            txtEgitmenSifre.BorderStyle = BorderStyle.None;
            txtEgitmenSifre.Font = new Font("Segoe UI", 12F);
            txtEgitmenSifre.ForeColor = Color.FromArgb(245, 247, 255);
            txtEgitmenSifre.Location = new Point(16, 11);
            txtEgitmenSifre.Size = new Size(168, 27);
            txtEgitmenSifre.UseSystemPasswordChar = true;
            // 
            // btnHesapAc
            // 
            btnHesapAc.Name = "btnHesapAc";
            btnHesapAc.TabIndex = 14;
            btnHesapAc.BackColor = Color.Transparent;
            btnHesapAc.Cursor = Cursors.Hand;
            btnHesapAc.FlatAppearance.BorderSize = 0;
            btnHesapAc.FlatAppearance.MouseDownBackColor = Color.Transparent;
            btnHesapAc.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btnHesapAc.FlatStyle = FlatStyle.Flat;
            btnHesapAc.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            btnHesapAc.ForeColor = Color.FromArgb(245, 247, 255);
            btnHesapAc.Location = new Point(684, 152);
            btnHesapAc.Size = new Size(210, 64);
            btnHesapAc.Text = "Hesap aç";
            btnHesapAc.UseVisualStyleBackColor = false;
            btnHesapAc.Click += BtnHesapAc_Click;
            btnHesapAc.BackgroundImage = Properties.Resources.dugme_orta_koyu;
            btnHesapAc.BackgroundImageLayout = ImageLayout.Stretch;
            btnHesapAc.MouseEnter += OrtaDugme_MouseEnter;
            btnHesapAc.MouseLeave += OrtaDugme_MouseLeave;
            // 
            // lblBolum2
            // 
            lblBolum2.Name = "lblBolum2";
            lblBolum2.TabIndex = 15;
            lblBolum2.BackColor = Color.Transparent;
            lblBolum2.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            lblBolum2.ForeColor = Color.FromArgb(245, 247, 255);
            lblBolum2.Location = new Point(470, 230);
            lblBolum2.Text = "Yeni eğitmen ekle";
            lblBolum2.AutoSize = true;
            // 
            // label4
            // 
            label4.Name = "label4";
            label4.TabIndex = 16;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            label4.ForeColor = Color.FromArgb(154, 160, 174);
            label4.Location = new Point(470, 260);
            label4.Text = "Ad";
            label4.AutoSize = true;
            // 
            // pnlYeniAd
            // 
            pnlYeniAd.Name = "pnlYeniAd";
            pnlYeniAd.TabIndex = 17;
            pnlYeniAd.BackColor = Color.Transparent;
            pnlYeniAd.Location = new Point(470, 282);
            pnlYeniAd.Size = new Size(200, 48);
            pnlYeniAd.BackgroundImage = Properties.Resources.kutu_dar;
            pnlYeniAd.BackgroundImageLayout = ImageLayout.Stretch;
            pnlYeniAd.Controls.Add(txtYeniAd);
            // 
            // txtYeniAd
            // 
            txtYeniAd.Name = "txtYeniAd";
            txtYeniAd.TabIndex = 18;
            txtYeniAd.BackColor = Color.FromArgb(15, 16, 20);
            txtYeniAd.BorderStyle = BorderStyle.None;
            txtYeniAd.Font = new Font("Segoe UI", 12F);
            txtYeniAd.ForeColor = Color.FromArgb(245, 247, 255);
            txtYeniAd.Location = new Point(16, 11);
            txtYeniAd.Size = new Size(168, 27);
            // 
            // label5
            // 
            label5.Name = "label5";
            label5.TabIndex = 19;
            label5.BackColor = Color.Transparent;
            label5.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            label5.ForeColor = Color.FromArgb(154, 160, 174);
            label5.Location = new Point(690, 260);
            label5.Text = "Soyad";
            label5.AutoSize = true;
            // 
            // pnlYeniSoyad
            // 
            pnlYeniSoyad.Name = "pnlYeniSoyad";
            pnlYeniSoyad.TabIndex = 20;
            pnlYeniSoyad.BackColor = Color.Transparent;
            pnlYeniSoyad.Location = new Point(690, 282);
            pnlYeniSoyad.Size = new Size(200, 48);
            pnlYeniSoyad.BackgroundImage = Properties.Resources.kutu_dar;
            pnlYeniSoyad.BackgroundImageLayout = ImageLayout.Stretch;
            pnlYeniSoyad.Controls.Add(txtYeniSoyad);
            // 
            // txtYeniSoyad
            // 
            txtYeniSoyad.Name = "txtYeniSoyad";
            txtYeniSoyad.TabIndex = 21;
            txtYeniSoyad.BackColor = Color.FromArgb(15, 16, 20);
            txtYeniSoyad.BorderStyle = BorderStyle.None;
            txtYeniSoyad.Font = new Font("Segoe UI", 12F);
            txtYeniSoyad.ForeColor = Color.FromArgb(245, 247, 255);
            txtYeniSoyad.Location = new Point(16, 11);
            txtYeniSoyad.Size = new Size(168, 27);
            // 
            // label6
            // 
            label6.Name = "label6";
            label6.TabIndex = 22;
            label6.BackColor = Color.Transparent;
            label6.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            label6.ForeColor = Color.FromArgb(154, 160, 174);
            label6.Location = new Point(470, 338);
            label6.Text = "Branş";
            label6.AutoSize = true;
            // 
            // pnlBrans
            // 
            pnlBrans.Name = "pnlBrans";
            pnlBrans.TabIndex = 23;
            pnlBrans.BackColor = Color.Transparent;
            pnlBrans.Location = new Point(470, 360);
            pnlBrans.Size = new Size(200, 48);
            pnlBrans.BackgroundImage = Properties.Resources.kutu_dar;
            pnlBrans.BackgroundImageLayout = ImageLayout.Stretch;
            pnlBrans.Controls.Add(cmbBrans);
            // 
            // cmbBrans
            // 
            cmbBrans.Name = "cmbBrans";
            cmbBrans.TabIndex = 24;
            cmbBrans.BackColor = Color.FromArgb(15, 16, 20);
            cmbBrans.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbBrans.FlatStyle = FlatStyle.Flat;
            cmbBrans.Font = new Font("Segoe UI", 11F);
            cmbBrans.ForeColor = Color.FromArgb(245, 247, 255);
            cmbBrans.FormattingEnabled = true;
            cmbBrans.Location = new Point(10, 8);
            cmbBrans.Size = new Size(180, 33);
            // 
            // label7
            // 
            label7.Name = "label7";
            label7.TabIndex = 25;
            label7.BackColor = Color.Transparent;
            label7.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            label7.ForeColor = Color.FromArgb(154, 160, 174);
            label7.Location = new Point(690, 338);
            label7.Text = "Şifre";
            label7.AutoSize = true;
            // 
            // pnlYeniSifre
            // 
            pnlYeniSifre.Name = "pnlYeniSifre";
            pnlYeniSifre.TabIndex = 26;
            pnlYeniSifre.BackColor = Color.Transparent;
            pnlYeniSifre.Location = new Point(690, 360);
            pnlYeniSifre.Size = new Size(200, 48);
            pnlYeniSifre.BackgroundImage = Properties.Resources.kutu_dar;
            pnlYeniSifre.BackgroundImageLayout = ImageLayout.Stretch;
            pnlYeniSifre.Controls.Add(txtYeniSifre);
            // 
            // txtYeniSifre
            // 
            txtYeniSifre.Name = "txtYeniSifre";
            txtYeniSifre.TabIndex = 27;
            txtYeniSifre.BackColor = Color.FromArgb(15, 16, 20);
            txtYeniSifre.BorderStyle = BorderStyle.None;
            txtYeniSifre.Font = new Font("Segoe UI", 12F);
            txtYeniSifre.ForeColor = Color.FromArgb(245, 247, 255);
            txtYeniSifre.Location = new Point(16, 11);
            txtYeniSifre.Size = new Size(168, 27);
            txtYeniSifre.UseSystemPasswordChar = true;
            // 
            // btnEgitmenEkle
            // 
            btnEgitmenEkle.Name = "btnEgitmenEkle";
            btnEgitmenEkle.TabIndex = 28;
            btnEgitmenEkle.BackColor = Color.Transparent;
            btnEgitmenEkle.Cursor = Cursors.Hand;
            btnEgitmenEkle.FlatAppearance.BorderSize = 0;
            btnEgitmenEkle.FlatAppearance.MouseDownBackColor = Color.Transparent;
            btnEgitmenEkle.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btnEgitmenEkle.FlatStyle = FlatStyle.Flat;
            btnEgitmenEkle.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            btnEgitmenEkle.ForeColor = Color.FromArgb(245, 247, 255);
            btnEgitmenEkle.Location = new Point(464, 412);
            btnEgitmenEkle.Size = new Size(420, 64);
            btnEgitmenEkle.Text = "Eğitmen ekle";
            btnEgitmenEkle.UseVisualStyleBackColor = false;
            btnEgitmenEkle.Click += BtnEgitmenEkle_Click;
            btnEgitmenEkle.BackgroundImage = Properties.Resources.dugme_genis_koyu;
            btnEgitmenEkle.BackgroundImageLayout = ImageLayout.Stretch;
            btnEgitmenEkle.MouseEnter += GenisDugme_MouseEnter;
            btnEgitmenEkle.MouseLeave += GenisDugme_MouseLeave;
            // 
            // KullanicilarFormu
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
            Name = "KullanicilarFormu";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Kullanıcılar";
            pnlKart.ResumeLayout(false);
            pnlKart.PerformLayout();
            pnlKullanicilar.ResumeLayout(false);
            pnlKullanicilar.PerformLayout();
            pnlHesapsiz.ResumeLayout(false);
            pnlHesapsiz.PerformLayout();
            pnlEgitmenSifre.ResumeLayout(false);
            pnlEgitmenSifre.PerformLayout();
            pnlYeniAd.ResumeLayout(false);
            pnlYeniAd.PerformLayout();
            pnlYeniSoyad.ResumeLayout(false);
            pnlYeniSoyad.PerformLayout();
            pnlBrans.ResumeLayout(false);
            pnlBrans.PerformLayout();
            pnlYeniSifre.ResumeLayout(false);
            pnlYeniSifre.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBaslik;
        private Label lblAlt;
        private Panel pnlKart;
        private Label label1;
        private Panel pnlKullanicilar;
        private ListBox lstKullanicilar;
        private Label lblBolum1;
        private Label label2;
        private Panel pnlHesapsiz;
        private ComboBox cmbHesapsiz;
        private Label label3;
        private Panel pnlEgitmenSifre;
        private TextBox txtEgitmenSifre;
        private DuzDugme btnHesapAc;
        private Label lblBolum2;
        private Label label4;
        private Panel pnlYeniAd;
        private TextBox txtYeniAd;
        private Label label5;
        private Panel pnlYeniSoyad;
        private TextBox txtYeniSoyad;
        private Label label6;
        private Panel pnlBrans;
        private ComboBox cmbBrans;
        private Label label7;
        private Panel pnlYeniSifre;
        private TextBox txtYeniSifre;
        private DuzDugme btnEgitmenEkle;
    }
}
