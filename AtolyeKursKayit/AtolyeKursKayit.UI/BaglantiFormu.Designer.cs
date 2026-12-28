namespace AtolyeKursKayit.UI
{
    partial class BaglantiFormu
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
            pnlSunucu = new Panel();
            txtSunucu = new TextBox();
            label2 = new Label();
            pnlPort = new Panel();
            txtPort = new TextBox();
            label3 = new Label();
            pnlKullanici = new Panel();
            txtKullanici = new TextBox();
            label4 = new Label();
            pnlSifre = new Panel();
            txtSifre = new TextBox();
            label5 = new Label();
            pnlVeritabani = new Panel();
            txtVeritabani = new TextBox();
            chkSifreGoster = new CheckBox();
            lblHata = new Label();
            btnBaglan = new DuzDugme();
            label6 = new Label();
            pnlKart.SuspendLayout();
            pnlSunucu.SuspendLayout();
            pnlPort.SuspendLayout();
            pnlKullanici.SuspendLayout();
            pnlSifre.SuspendLayout();
            pnlVeritabani.SuspendLayout();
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
            lblBaslik.Text = "Veritabanı bağlantısı";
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
            lblAlt.Text = "Okulun MySQL sunucusuna bağlanın.";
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
            pnlKart.Controls.Add(pnlSunucu);
            pnlKart.Controls.Add(label2);
            pnlKart.Controls.Add(pnlPort);
            pnlKart.Controls.Add(label3);
            pnlKart.Controls.Add(pnlKullanici);
            pnlKart.Controls.Add(label4);
            pnlKart.Controls.Add(pnlSifre);
            pnlKart.Controls.Add(label5);
            pnlKart.Controls.Add(pnlVeritabani);
            pnlKart.Controls.Add(chkSifreGoster);
            pnlKart.Controls.Add(lblHata);
            pnlKart.Controls.Add(btnBaglan);
            pnlKart.Controls.Add(label6);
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
            lblKartBaslik.Text = "Bağlantı bilgileri";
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
            label1.Text = "Sunucu";
            // 
            // pnlSunucu
            // 
            pnlSunucu.BackColor = Color.Transparent;
            pnlSunucu.BackgroundImage = Properties.Resources.kutu_dar;
            pnlSunucu.BackgroundImageLayout = ImageLayout.Stretch;
            pnlSunucu.Location = new Point(30, 100);
            pnlSunucu.Name = "pnlSunucu";
            pnlSunucu.Size = new Size(200, 48);
            pnlSunucu.TabIndex = 4;
            pnlSunucu.Controls.Add(txtSunucu);
            // 
            // txtSunucu
            // 
            txtSunucu.BackColor = Color.FromArgb(15, 16, 20);
            txtSunucu.BorderStyle = BorderStyle.None;
            txtSunucu.Font = new Font("Segoe UI", 12F);
            txtSunucu.ForeColor = Color.FromArgb(245, 247, 255);
            txtSunucu.Location = new Point(16, 11);
            txtSunucu.Name = "txtSunucu";
            txtSunucu.Size = new Size(168, 27);
            txtSunucu.TabIndex = 5;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(154, 160, 174);
            label2.Location = new Point(250, 76);
            label2.Name = "label2";
            label2.TabIndex = 6;
            label2.Text = "Port";
            // 
            // pnlPort
            // 
            pnlPort.BackColor = Color.Transparent;
            pnlPort.BackgroundImage = Properties.Resources.kutu_dar;
            pnlPort.BackgroundImageLayout = ImageLayout.Stretch;
            pnlPort.Location = new Point(250, 100);
            pnlPort.Name = "pnlPort";
            pnlPort.Size = new Size(200, 48);
            pnlPort.TabIndex = 7;
            pnlPort.Controls.Add(txtPort);
            // 
            // txtPort
            // 
            txtPort.BackColor = Color.FromArgb(15, 16, 20);
            txtPort.BorderStyle = BorderStyle.None;
            txtPort.Font = new Font("Segoe UI", 12F);
            txtPort.ForeColor = Color.FromArgb(245, 247, 255);
            txtPort.Location = new Point(16, 11);
            txtPort.Name = "txtPort";
            txtPort.Size = new Size(168, 27);
            txtPort.TabIndex = 8;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            label3.ForeColor = Color.FromArgb(154, 160, 174);
            label3.Location = new Point(30, 158);
            label3.Name = "label3";
            label3.TabIndex = 9;
            label3.Text = "Öğrenci numarası";
            // 
            // pnlKullanici
            // 
            pnlKullanici.BackColor = Color.Transparent;
            pnlKullanici.BackgroundImage = Properties.Resources.kutu_dar;
            pnlKullanici.BackgroundImageLayout = ImageLayout.Stretch;
            pnlKullanici.Location = new Point(30, 182);
            pnlKullanici.Name = "pnlKullanici";
            pnlKullanici.Size = new Size(200, 48);
            pnlKullanici.TabIndex = 10;
            pnlKullanici.Controls.Add(txtKullanici);
            // 
            // txtKullanici
            // 
            txtKullanici.BackColor = Color.FromArgb(15, 16, 20);
            txtKullanici.BorderStyle = BorderStyle.None;
            txtKullanici.Font = new Font("Segoe UI", 12F);
            txtKullanici.ForeColor = Color.FromArgb(245, 247, 255);
            txtKullanici.Location = new Point(16, 11);
            txtKullanici.Name = "txtKullanici";
            txtKullanici.Size = new Size(168, 27);
            txtKullanici.TabIndex = 11;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            label4.ForeColor = Color.FromArgb(154, 160, 174);
            label4.Location = new Point(250, 158);
            label4.Name = "label4";
            label4.TabIndex = 12;
            label4.Text = "MySQL şifresi";
            // 
            // pnlSifre
            // 
            pnlSifre.BackColor = Color.Transparent;
            pnlSifre.BackgroundImage = Properties.Resources.kutu_dar;
            pnlSifre.BackgroundImageLayout = ImageLayout.Stretch;
            pnlSifre.Location = new Point(250, 182);
            pnlSifre.Name = "pnlSifre";
            pnlSifre.Size = new Size(200, 48);
            pnlSifre.TabIndex = 13;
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
            txtSifre.Size = new Size(168, 27);
            txtSifre.TabIndex = 14;
            txtSifre.UseSystemPasswordChar = true;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            label5.ForeColor = Color.FromArgb(154, 160, 174);
            label5.Location = new Point(30, 240);
            label5.Name = "label5";
            label5.TabIndex = 15;
            label5.Text = "Veritabanı";
            // 
            // pnlVeritabani
            // 
            pnlVeritabani.BackColor = Color.Transparent;
            pnlVeritabani.BackgroundImage = Properties.Resources.kutu_genis;
            pnlVeritabani.BackgroundImageLayout = ImageLayout.Stretch;
            pnlVeritabani.Location = new Point(30, 264);
            pnlVeritabani.Name = "pnlVeritabani";
            pnlVeritabani.Size = new Size(420, 48);
            pnlVeritabani.TabIndex = 16;
            pnlVeritabani.Controls.Add(txtVeritabani);
            // 
            // txtVeritabani
            // 
            txtVeritabani.BackColor = Color.FromArgb(15, 16, 20);
            txtVeritabani.BorderStyle = BorderStyle.None;
            txtVeritabani.Font = new Font("Segoe UI", 12F);
            txtVeritabani.ForeColor = Color.FromArgb(245, 247, 255);
            txtVeritabani.Location = new Point(16, 11);
            txtVeritabani.Name = "txtVeritabani";
            txtVeritabani.Size = new Size(388, 27);
            txtVeritabani.TabIndex = 17;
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
            chkSifreGoster.TabIndex = 18;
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
            lblHata.TabIndex = 19;
            lblHata.Text = "";
            // 
            // btnBaglan
            // 
            btnBaglan.BackColor = Color.Transparent;
            btnBaglan.BackgroundImage = Properties.Resources.dugme_genis_koyu;
            btnBaglan.BackgroundImageLayout = ImageLayout.Stretch;
            btnBaglan.Cursor = Cursors.Hand;
            btnBaglan.FlatAppearance.BorderSize = 0;
            btnBaglan.FlatAppearance.MouseDownBackColor = Color.Transparent;
            btnBaglan.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btnBaglan.FlatStyle = FlatStyle.Flat;
            btnBaglan.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            btnBaglan.ForeColor = Color.FromArgb(245, 247, 255);
            btnBaglan.Location = new Point(30, 376);
            btnBaglan.Name = "btnBaglan";
            btnBaglan.Size = new Size(420, 64);
            btnBaglan.TabIndex = 20;
            btnBaglan.Text = "Bağlan";
            btnBaglan.UseVisualStyleBackColor = false;
            btnBaglan.Click += BtnBaglan_Click;
            btnBaglan.MouseEnter += GenisDugme_MouseEnter;
            btnBaglan.MouseLeave += GenisDugme_MouseLeave;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.Transparent;
            label6.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            label6.ForeColor = Color.FromArgb(154, 160, 174);
            label6.Location = new Point(30, 452);
            label6.Name = "label6";
            label6.TabIndex = 21;
            label6.Text = "Bilgiler hiçbir yere kaydedilmez.";
            // 
            // BaglantiFormu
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
            AcceptButton = btnBaglan;
            txtKullanici.TextChanged += TxtKullanici_TextChanged;
            txtVeritabani.KeyPress += TxtVeritabani_KeyPress;
            Name = "BaglantiFormu";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Veritabanı bağlantısı";
            pnlKart.ResumeLayout(false);
            pnlKart.PerformLayout();
            pnlSunucu.ResumeLayout(false);
            pnlSunucu.PerformLayout();
            pnlPort.ResumeLayout(false);
            pnlPort.PerformLayout();
            pnlKullanici.ResumeLayout(false);
            pnlKullanici.PerformLayout();
            pnlSifre.ResumeLayout(false);
            pnlSifre.PerformLayout();
            pnlVeritabani.ResumeLayout(false);
            pnlVeritabani.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBaslik;
        private Label lblAlt;
        private Panel pnlKart;
        private Label lblKartBaslik;
        private Label label1;
        private Panel pnlSunucu;
        private TextBox txtSunucu;
        private Label label2;
        private Panel pnlPort;
        private TextBox txtPort;
        private Label label3;
        private Panel pnlKullanici;
        private TextBox txtKullanici;
        private Label label4;
        private Panel pnlSifre;
        private TextBox txtSifre;
        private Label label5;
        private Panel pnlVeritabani;
        private TextBox txtVeritabani;
        private CheckBox chkSifreGoster;
        private Label lblHata;
        private DuzDugme btnBaglan;
        private Label label6;
    }
}
