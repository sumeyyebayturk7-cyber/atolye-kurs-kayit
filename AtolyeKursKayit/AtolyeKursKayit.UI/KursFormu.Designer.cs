namespace AtolyeKursKayit.UI
{
    partial class KursFormu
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
            label8 = new Label();
            pnlListe = new Panel();
            lstKurslar = new ListBox();
            label1 = new Label();
            pnlKursAdi = new Panel();
            label9 = new Label();
            pnlUcret = new Panel();
            txtUcret = new TextBox();
            cmbKursAdi = new ComboBox();
            label2 = new Label();
            pnlTarih = new Panel();
            mtbTarih = new MaskedTextBox();
            label7 = new Label();
            pnlKontenjan = new Panel();
            txtKontenjan = new TextBox();
            label3 = new Label();
            pnlBaslangic = new Panel();
            cmbBaslangic = new ComboBox();
            label4 = new Label();
            pnlBitis = new Panel();
            cmbBitis = new ComboBox();
            label5 = new Label();
            pnlSalon = new Panel();
            cmbSalon = new ComboBox();
            label6 = new Label();
            pnlEgitmen = new Panel();
            cmbEgitmen = new ComboBox();
            btnEkle = new DuzDugme();
            btnGuncelle = new DuzDugme();
            btnPasifeAl = new DuzDugme();
            btnSil = new DuzDugme();
            pnlKart.SuspendLayout();
            pnlListe.SuspendLayout();
            pnlKursAdi.SuspendLayout();
            pnlUcret.SuspendLayout();
            pnlTarih.SuspendLayout();
            pnlKontenjan.SuspendLayout();
            pnlBaslangic.SuspendLayout();
            pnlBitis.SuspendLayout();
            pnlSalon.SuspendLayout();
            pnlEgitmen.SuspendLayout();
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
            lblBaslik.Text = "Kurslar";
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
            lblAlt.Text = "Kurs ekleyin; tarih, saat, salon, eğitmen ve kontenjan belirleyin.";
            // 
            // pnlKart
            // 
            pnlKart.BackColor = Color.Transparent;
            pnlKart.BackgroundImage = Properties.Resources.kart_tam;
            pnlKart.BackgroundImageLayout = ImageLayout.Stretch;
            pnlKart.Controls.Add(label8);
            pnlKart.Controls.Add(pnlListe);
            pnlKart.Controls.Add(label1);
            pnlKart.Controls.Add(pnlKursAdi);
            pnlKart.Controls.Add(label9);
            pnlKart.Controls.Add(pnlUcret);
            pnlKart.Controls.Add(label2);
            pnlKart.Controls.Add(pnlTarih);
            pnlKart.Controls.Add(label7);
            pnlKart.Controls.Add(pnlKontenjan);
            pnlKart.Controls.Add(label3);
            pnlKart.Controls.Add(pnlBaslangic);
            pnlKart.Controls.Add(label4);
            pnlKart.Controls.Add(pnlBitis);
            pnlKart.Controls.Add(label5);
            pnlKart.Controls.Add(pnlSalon);
            pnlKart.Controls.Add(label6);
            pnlKart.Controls.Add(pnlEgitmen);
            pnlKart.Controls.Add(btnEkle);
            pnlKart.Controls.Add(btnGuncelle);
            pnlKart.Controls.Add(btnPasifeAl);
            pnlKart.Controls.Add(btnSil);
            pnlKart.Location = new Point(20, 138);
            pnlKart.Name = "pnlKart";
            pnlKart.Size = new Size(960, 510);
            pnlKart.TabIndex = 2;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.BackColor = Color.Transparent;
            label8.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            label8.ForeColor = Color.FromArgb(154, 160, 174);
            label8.Location = new Point(40, 34);
            label8.Name = "label8";
            label8.TabIndex = 3;
            label8.Text = "Kurslar";
            // 
            // pnlListe
            // 
            pnlListe.BackColor = Color.Transparent;
            pnlListe.BackgroundImage = Properties.Resources.liste_kurs;
            pnlListe.BackgroundImageLayout = ImageLayout.Stretch;
            pnlListe.Controls.Add(lstKurslar);
            pnlListe.Location = new Point(40, 68);
            pnlListe.Name = "pnlListe";
            pnlListe.Size = new Size(400, 390);
            pnlListe.TabIndex = 4;
            // 
            // lstKurslar
            // 
            lstKurslar.BackColor = Color.FromArgb(15, 16, 20);
            lstKurslar.BorderStyle = BorderStyle.None;
            lstKurslar.Font = new Font("Segoe UI", 11F);
            lstKurslar.ForeColor = Color.FromArgb(245, 247, 255);
            lstKurslar.FormattingEnabled = true;
            lstKurslar.HorizontalScrollbar = true;
            lstKurslar.IntegralHeight = false;
            lstKurslar.ItemHeight = 25;
            lstKurslar.Location = new Point(14, 14);
            lstKurslar.Name = "lstKurslar";
            lstKurslar.Size = new Size(372, 362);
            lstKurslar.TabIndex = 5;
            lstKurslar.SelectedIndexChanged += LstKurslar_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(154, 160, 174);
            label1.Location = new Point(470, 34);
            label1.Name = "label1";
            label1.TabIndex = 6;
            label1.Text = "Kurs adı";
            // 
            // pnlKursAdi
            // 
            pnlKursAdi.BackColor = Color.Transparent;
            pnlKursAdi.BackgroundImage = Properties.Resources.kutu_dar;
            pnlKursAdi.BackgroundImageLayout = ImageLayout.Stretch;
            pnlKursAdi.Controls.Add(cmbKursAdi);
            pnlKursAdi.Location = new Point(470, 58);
            pnlKursAdi.Name = "pnlKursAdi";
            pnlKursAdi.Size = new Size(200, 48);
            pnlKursAdi.TabIndex = 7;
            // 
            // cmbKursAdi
            // 
            cmbKursAdi.BackColor = Color.FromArgb(15, 16, 20);
            cmbKursAdi.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKursAdi.FlatStyle = FlatStyle.Flat;
            cmbKursAdi.Font = new Font("Segoe UI", 11F);
            cmbKursAdi.ForeColor = Color.FromArgb(245, 247, 255);
            cmbKursAdi.FormattingEnabled = true;
            cmbKursAdi.Items.AddRange(new object[] { "Seramik Atölyesi", "Suluboya Resim", "Takı Tasarımı", "Fotoğrafçılık", "Ahşap İşleri", "Ekmek ve Hamur İşleri" });
            cmbKursAdi.Location = new Point(10, 8);
            cmbKursAdi.Name = "cmbKursAdi";
            cmbKursAdi.Size = new Size(180, 33);
            cmbKursAdi.TabIndex = 8;
            cmbKursAdi.SelectedIndexChanged += CmbKursAdi_SelectedIndexChanged;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.BackColor = Color.Transparent;
            label9.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            label9.ForeColor = Color.FromArgb(154, 160, 174);
            label9.Location = new Point(700, 34);
            label9.Name = "label9";
            label9.TabIndex = 31;
            label9.Text = "Saatlik ücret (TL)";
            // 
            // pnlUcret
            // 
            pnlUcret.BackColor = Color.Transparent;
            pnlUcret.BackgroundImage = Properties.Resources.kutu_dar;
            pnlUcret.BackgroundImageLayout = ImageLayout.Stretch;
            pnlUcret.Controls.Add(txtUcret);
            pnlUcret.Location = new Point(700, 58);
            pnlUcret.Name = "pnlUcret";
            pnlUcret.Size = new Size(200, 48);
            pnlUcret.TabIndex = 32;
            // 
            // txtUcret
            // 
            txtUcret.BackColor = Color.FromArgb(15, 16, 20);
            txtUcret.BorderStyle = BorderStyle.None;
            txtUcret.Font = new Font("Segoe UI", 12F);
            txtUcret.ForeColor = Color.FromArgb(245, 247, 255);
            txtUcret.Location = new Point(16, 11);
            txtUcret.Name = "txtUcret";
            txtUcret.Size = new Size(168, 27);
            txtUcret.TabIndex = 33;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(154, 160, 174);
            label2.Location = new Point(470, 114);
            label2.Name = "label2";
            label2.TabIndex = 9;
            label2.Text = "Tarih";
            // 
            // pnlTarih
            // 
            pnlTarih.BackColor = Color.Transparent;
            pnlTarih.BackgroundImage = Properties.Resources.kutu_dar;
            pnlTarih.BackgroundImageLayout = ImageLayout.Stretch;
            pnlTarih.Controls.Add(mtbTarih);
            pnlTarih.Location = new Point(470, 138);
            pnlTarih.Name = "pnlTarih";
            pnlTarih.Size = new Size(200, 48);
            pnlTarih.TabIndex = 10;
            // 
            // mtbTarih
            // 
            mtbTarih.BackColor = Color.FromArgb(15, 16, 20);
            mtbTarih.BorderStyle = BorderStyle.None;
            mtbTarih.Font = new Font("Segoe UI", 12F);
            mtbTarih.ForeColor = Color.FromArgb(245, 247, 255);
            mtbTarih.Location = new Point(16, 11);
            mtbTarih.Mask = "00/00/0000";
            mtbTarih.Name = "mtbTarih";
            mtbTarih.Size = new Size(168, 27);
            mtbTarih.TabIndex = 11;
            mtbTarih.TextMaskFormat = MaskFormat.ExcludePromptAndLiterals;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.Transparent;
            label7.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            label7.ForeColor = Color.FromArgb(154, 160, 174);
            label7.Location = new Point(700, 114);
            label7.Name = "label7";
            label7.TabIndex = 12;
            label7.Text = "Kontenjan";
            // 
            // pnlKontenjan
            // 
            pnlKontenjan.BackColor = Color.Transparent;
            pnlKontenjan.BackgroundImage = Properties.Resources.kutu_dar;
            pnlKontenjan.BackgroundImageLayout = ImageLayout.Stretch;
            pnlKontenjan.Controls.Add(txtKontenjan);
            pnlKontenjan.Location = new Point(700, 138);
            pnlKontenjan.Name = "pnlKontenjan";
            pnlKontenjan.Size = new Size(200, 48);
            pnlKontenjan.TabIndex = 13;
            // 
            // txtKontenjan
            // 
            txtKontenjan.BackColor = Color.FromArgb(15, 16, 20);
            txtKontenjan.BorderStyle = BorderStyle.None;
            txtKontenjan.Font = new Font("Segoe UI", 12F);
            txtKontenjan.ForeColor = Color.FromArgb(245, 247, 255);
            txtKontenjan.Location = new Point(16, 11);
            txtKontenjan.Name = "txtKontenjan";
            txtKontenjan.Size = new Size(168, 27);
            txtKontenjan.TabIndex = 14;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            label3.ForeColor = Color.FromArgb(154, 160, 174);
            label3.Location = new Point(470, 194);
            label3.Name = "label3";
            label3.TabIndex = 15;
            label3.Text = "Başlangıç";
            // 
            // pnlBaslangic
            // 
            pnlBaslangic.BackColor = Color.Transparent;
            pnlBaslangic.BackgroundImage = Properties.Resources.kutu_dar;
            pnlBaslangic.BackgroundImageLayout = ImageLayout.Stretch;
            pnlBaslangic.Controls.Add(cmbBaslangic);
            pnlBaslangic.Location = new Point(470, 218);
            pnlBaslangic.Name = "pnlBaslangic";
            pnlBaslangic.Size = new Size(200, 48);
            pnlBaslangic.TabIndex = 16;
            // 
            // cmbBaslangic
            // 
            cmbBaslangic.BackColor = Color.FromArgb(15, 16, 20);
            cmbBaslangic.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbBaslangic.FlatStyle = FlatStyle.Flat;
            cmbBaslangic.Font = new Font("Segoe UI", 11F);
            cmbBaslangic.ForeColor = Color.FromArgb(245, 247, 255);
            cmbBaslangic.FormattingEnabled = true;
            cmbBaslangic.Items.AddRange(new object[] { "08:00", "08:30", "09:00", "09:30", "10:00", "10:30", "11:00", "11:30", "12:00", "12:30", "13:00", "13:30", "14:00", "14:30", "15:00", "15:30", "16:00", "16:30", "17:00", "17:30", "18:00", "18:30", "19:00", "19:30", "20:00", "20:30", "21:00" });
            cmbBaslangic.Location = new Point(10, 8);
            cmbBaslangic.Name = "cmbBaslangic";
            cmbBaslangic.Size = new Size(180, 33);
            cmbBaslangic.TabIndex = 17;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            label4.ForeColor = Color.FromArgb(154, 160, 174);
            label4.Location = new Point(700, 194);
            label4.Name = "label4";
            label4.TabIndex = 18;
            label4.Text = "Bitiş";
            // 
            // pnlBitis
            // 
            pnlBitis.BackColor = Color.Transparent;
            pnlBitis.BackgroundImage = Properties.Resources.kutu_dar;
            pnlBitis.BackgroundImageLayout = ImageLayout.Stretch;
            pnlBitis.Controls.Add(cmbBitis);
            pnlBitis.Location = new Point(700, 218);
            pnlBitis.Name = "pnlBitis";
            pnlBitis.Size = new Size(200, 48);
            pnlBitis.TabIndex = 19;
            // 
            // cmbBitis
            // 
            cmbBitis.BackColor = Color.FromArgb(15, 16, 20);
            cmbBitis.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbBitis.FlatStyle = FlatStyle.Flat;
            cmbBitis.Font = new Font("Segoe UI", 11F);
            cmbBitis.ForeColor = Color.FromArgb(245, 247, 255);
            cmbBitis.FormattingEnabled = true;
            cmbBitis.Items.AddRange(new object[] { "08:00", "08:30", "09:00", "09:30", "10:00", "10:30", "11:00", "11:30", "12:00", "12:30", "13:00", "13:30", "14:00", "14:30", "15:00", "15:30", "16:00", "16:30", "17:00", "17:30", "18:00", "18:30", "19:00", "19:30", "20:00", "20:30", "21:00" });
            cmbBitis.Location = new Point(10, 8);
            cmbBitis.Name = "cmbBitis";
            cmbBitis.Size = new Size(180, 33);
            cmbBitis.TabIndex = 20;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            label5.ForeColor = Color.FromArgb(154, 160, 174);
            label5.Location = new Point(470, 274);
            label5.Name = "label5";
            label5.TabIndex = 21;
            label5.Text = "Salon";
            // 
            // pnlSalon
            // 
            pnlSalon.BackColor = Color.Transparent;
            pnlSalon.BackgroundImage = Properties.Resources.kutu_dar;
            pnlSalon.BackgroundImageLayout = ImageLayout.Stretch;
            pnlSalon.Controls.Add(cmbSalon);
            pnlSalon.Location = new Point(470, 298);
            pnlSalon.Name = "pnlSalon";
            pnlSalon.Size = new Size(200, 48);
            pnlSalon.TabIndex = 22;
            // 
            // cmbSalon
            // 
            cmbSalon.BackColor = Color.FromArgb(15, 16, 20);
            cmbSalon.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSalon.FlatStyle = FlatStyle.Flat;
            cmbSalon.Font = new Font("Segoe UI", 11F);
            cmbSalon.ForeColor = Color.FromArgb(245, 247, 255);
            cmbSalon.FormattingEnabled = true;
            cmbSalon.Location = new Point(10, 8);
            cmbSalon.Name = "cmbSalon";
            cmbSalon.Size = new Size(180, 33);
            cmbSalon.TabIndex = 23;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.Transparent;
            label6.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            label6.ForeColor = Color.FromArgb(154, 160, 174);
            label6.Location = new Point(700, 274);
            label6.Name = "label6";
            label6.TabIndex = 24;
            label6.Text = "Eğitmen";
            // 
            // pnlEgitmen
            // 
            pnlEgitmen.BackColor = Color.Transparent;
            pnlEgitmen.BackgroundImage = Properties.Resources.kutu_dar;
            pnlEgitmen.BackgroundImageLayout = ImageLayout.Stretch;
            pnlEgitmen.Controls.Add(cmbEgitmen);
            pnlEgitmen.Location = new Point(700, 298);
            pnlEgitmen.Name = "pnlEgitmen";
            pnlEgitmen.Size = new Size(200, 48);
            pnlEgitmen.TabIndex = 25;
            // 
            // cmbEgitmen
            // 
            cmbEgitmen.BackColor = Color.FromArgb(15, 16, 20);
            cmbEgitmen.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEgitmen.FlatStyle = FlatStyle.Flat;
            cmbEgitmen.Font = new Font("Segoe UI", 11F);
            cmbEgitmen.ForeColor = Color.FromArgb(245, 247, 255);
            cmbEgitmen.FormattingEnabled = true;
            cmbEgitmen.Location = new Point(10, 8);
            cmbEgitmen.Name = "cmbEgitmen";
            cmbEgitmen.Size = new Size(180, 33);
            cmbEgitmen.TabIndex = 26;
            // 
            // btnEkle
            // 
            btnEkle.BackColor = Color.Transparent;
            btnEkle.BackgroundImage = Properties.Resources.dugme_orta_koyu;
            btnEkle.BackgroundImageLayout = ImageLayout.Stretch;
            btnEkle.Cursor = Cursors.Hand;
            btnEkle.FlatAppearance.BorderSize = 0;
            btnEkle.FlatAppearance.MouseDownBackColor = Color.Transparent;
            btnEkle.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btnEkle.FlatStyle = FlatStyle.Flat;
            btnEkle.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            btnEkle.ForeColor = Color.FromArgb(245, 247, 255);
            btnEkle.Location = new Point(464, 354);
            btnEkle.Name = "btnEkle";
            btnEkle.Size = new Size(210, 64);
            btnEkle.TabIndex = 27;
            btnEkle.Text = "Ekle";
            btnEkle.UseVisualStyleBackColor = false;
            btnEkle.Click += BtnEkle_Click;
            btnEkle.MouseEnter += OrtaDugme_MouseEnter;
            btnEkle.MouseLeave += OrtaDugme_MouseLeave;
            // 
            // btnGuncelle
            // 
            btnGuncelle.BackColor = Color.Transparent;
            btnGuncelle.BackgroundImage = Properties.Resources.dugme_orta_koyu;
            btnGuncelle.BackgroundImageLayout = ImageLayout.Stretch;
            btnGuncelle.Cursor = Cursors.Hand;
            btnGuncelle.FlatAppearance.BorderSize = 0;
            btnGuncelle.FlatAppearance.MouseDownBackColor = Color.Transparent;
            btnGuncelle.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btnGuncelle.FlatStyle = FlatStyle.Flat;
            btnGuncelle.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            btnGuncelle.ForeColor = Color.FromArgb(245, 247, 255);
            btnGuncelle.Location = new Point(694, 354);
            btnGuncelle.Name = "btnGuncelle";
            btnGuncelle.Size = new Size(210, 64);
            btnGuncelle.TabIndex = 28;
            btnGuncelle.Text = "Güncelle";
            btnGuncelle.UseVisualStyleBackColor = false;
            btnGuncelle.Click += BtnGuncelle_Click;
            btnGuncelle.MouseEnter += OrtaDugme_MouseEnter;
            btnGuncelle.MouseLeave += OrtaDugme_MouseLeave;
            // 
            // btnPasifeAl
            // 
            btnPasifeAl.BackColor = Color.Transparent;
            btnPasifeAl.BackgroundImage = Properties.Resources.dugme_orta_koyu;
            btnPasifeAl.BackgroundImageLayout = ImageLayout.Stretch;
            btnPasifeAl.Cursor = Cursors.Hand;
            btnPasifeAl.FlatAppearance.BorderSize = 0;
            btnPasifeAl.FlatAppearance.MouseDownBackColor = Color.Transparent;
            btnPasifeAl.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btnPasifeAl.FlatStyle = FlatStyle.Flat;
            btnPasifeAl.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            btnPasifeAl.ForeColor = Color.FromArgb(245, 247, 255);
            btnPasifeAl.Location = new Point(464, 412);
            btnPasifeAl.Name = "btnPasifeAl";
            btnPasifeAl.Size = new Size(210, 64);
            btnPasifeAl.TabIndex = 29;
            btnPasifeAl.Text = "Pasife al";
            btnPasifeAl.UseVisualStyleBackColor = false;
            btnPasifeAl.Click += BtnPasifeAl_Click;
            btnPasifeAl.MouseEnter += OrtaDugme_MouseEnter;
            btnPasifeAl.MouseLeave += OrtaDugme_MouseLeave;
            // 
            // btnSil
            // 
            btnSil.BackColor = Color.Transparent;
            btnSil.BackgroundImage = Properties.Resources.dugme_orta_koyu;
            btnSil.BackgroundImageLayout = ImageLayout.Stretch;
            btnSil.Cursor = Cursors.Hand;
            btnSil.FlatAppearance.BorderSize = 0;
            btnSil.FlatAppearance.MouseDownBackColor = Color.Transparent;
            btnSil.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btnSil.FlatStyle = FlatStyle.Flat;
            btnSil.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            btnSil.ForeColor = Color.FromArgb(245, 247, 255);
            btnSil.Location = new Point(694, 412);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(210, 64);
            btnSil.TabIndex = 30;
            btnSil.Text = "Sil";
            btnSil.UseVisualStyleBackColor = false;
            btnSil.Click += BtnSil_Click;
            btnSil.MouseEnter += OrtaDugme_MouseEnter;
            btnSil.MouseLeave += OrtaDugme_MouseLeave;
            // 
            // KursFormu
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
            Name = "KursFormu";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Kurslar";
            pnlKart.ResumeLayout(false);
            pnlListe.ResumeLayout(false);
            pnlKursAdi.ResumeLayout(false);
            pnlUcret.ResumeLayout(false);
            pnlUcret.PerformLayout();
            pnlTarih.ResumeLayout(false);
            pnlTarih.PerformLayout();
            pnlKontenjan.ResumeLayout(false);
            pnlKontenjan.PerformLayout();
            pnlBaslangic.ResumeLayout(false);
            pnlBitis.ResumeLayout(false);
            pnlSalon.ResumeLayout(false);
            pnlEgitmen.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBaslik;
        private Label lblAlt;
        private Panel pnlKart;
        private Label label8;
        private Panel pnlListe;
        private ListBox lstKurslar;
        private Label label1;
        private Panel pnlKursAdi;
        private Label label9;
        private Panel pnlUcret;
        private TextBox txtUcret;
        private ComboBox cmbKursAdi;
        private Label label2;
        private Panel pnlTarih;
        private MaskedTextBox mtbTarih;
        private Label label7;
        private Panel pnlKontenjan;
        private TextBox txtKontenjan;
        private Label label3;
        private Panel pnlBaslangic;
        private ComboBox cmbBaslangic;
        private Label label4;
        private Panel pnlBitis;
        private ComboBox cmbBitis;
        private Label label5;
        private Panel pnlSalon;
        private ComboBox cmbSalon;
        private Label label6;
        private Panel pnlEgitmen;
        private ComboBox cmbEgitmen;
        private DuzDugme btnEkle;
        private DuzDugme btnGuncelle;
        private DuzDugme btnPasifeAl;
        private DuzDugme btnSil;
    }
}