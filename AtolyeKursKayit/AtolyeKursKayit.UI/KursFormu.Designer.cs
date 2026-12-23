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
            lstKurslar = new ListBox();
            label1 = new Label();
            cmbKursAdi = new ComboBox();
            label2 = new Label();
            dtpTarih = new DateTimePicker();
            label3 = new Label();
            dtpBaslangic = new DateTimePicker();
            label4 = new Label();
            dtpBitis = new DateTimePicker();
            label5 = new Label();
            cmbSalon = new ComboBox();
            label6 = new Label();
            cmbEgitmen = new ComboBox();
            label7 = new Label();
            txtKontenjan = new TextBox();
            btnEkle = new Button();
            btnGuncelle = new Button();
            btnPasifeAl = new Button();
            btnSil = new Button();
            SuspendLayout();
            // 
            // lstKurslar
            // 
            lstKurslar.FormattingEnabled = true;
            lstKurslar.Location = new Point(25, 25);
            lstKurslar.Margin = new Padding(4, 4, 4, 4);
            lstKurslar.Name = "lstKurslar";
            lstKurslar.Size = new Size(412, 479);
            lstKurslar.TabIndex = 0;
            lstKurslar.SelectedIndexChanged += LstKurslar_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(475, 29);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(79, 25);
            label1.TabIndex = 1;
            label1.Text = "Kurs adı:";
            // 
            // cmbKursAdi
            // 
            cmbKursAdi.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKursAdi.FormattingEnabled = true;
            cmbKursAdi.Items.AddRange(new object[] { "Seramik Atölyesi", "Suluboya Resim", "Takı Tasarımı", "Fotoğrafçılık", "Ahşap İşleri", "Ekmek ve Hamur İşleri" });
            cmbKursAdi.Location = new Point(625, 25);
            cmbKursAdi.Margin = new Padding(4, 4, 4, 4);
            cmbKursAdi.Name = "cmbKursAdi";
            cmbKursAdi.Size = new Size(286, 33);
            cmbKursAdi.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(475, 79);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(52, 25);
            label2.TabIndex = 3;
            label2.Text = "Tarih:";
            // 
            // dtpTarih
            // 
            dtpTarih.Format = DateTimePickerFormat.Short;
            dtpTarih.Location = new Point(625, 75);
            dtpTarih.Margin = new Padding(4, 4, 4, 4);
            dtpTarih.Name = "dtpTarih";
            dtpTarih.Size = new Size(286, 31);
            dtpTarih.TabIndex = 4;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(475, 129);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(89, 25);
            label3.TabIndex = 5;
            label3.Text = "Başlangıç:";
            // 
            // dtpBaslangic
            // 
            dtpBaslangic.CustomFormat = "HH:mm";
            dtpBaslangic.Format = DateTimePickerFormat.Custom;
            dtpBaslangic.Location = new Point(625, 125);
            dtpBaslangic.Margin = new Padding(4, 4, 4, 4);
            dtpBaslangic.Name = "dtpBaslangic";
            dtpBaslangic.ShowUpDown = true;
            dtpBaslangic.Size = new Size(149, 31);
            dtpBaslangic.TabIndex = 6;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(475, 179);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(48, 25);
            label4.TabIndex = 7;
            label4.Text = "Bitiş:";
            // 
            // dtpBitis
            // 
            dtpBitis.CustomFormat = "HH:mm";
            dtpBitis.Format = DateTimePickerFormat.Custom;
            dtpBitis.Location = new Point(625, 175);
            dtpBitis.Margin = new Padding(4, 4, 4, 4);
            dtpBitis.Name = "dtpBitis";
            dtpBitis.ShowUpDown = true;
            dtpBitis.Size = new Size(149, 31);
            dtpBitis.TabIndex = 8;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(475, 229);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(60, 25);
            label5.TabIndex = 9;
            label5.Text = "Salon:";
            // 
            // cmbSalon
            // 
            cmbSalon.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSalon.FormattingEnabled = true;
            cmbSalon.Location = new Point(625, 225);
            cmbSalon.Margin = new Padding(4, 4, 4, 4);
            cmbSalon.Name = "cmbSalon";
            cmbSalon.Size = new Size(286, 33);
            cmbSalon.TabIndex = 10;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(475, 279);
            label6.Margin = new Padding(4, 0, 4, 0);
            label6.Name = "label6";
            label6.Size = new Size(81, 25);
            label6.TabIndex = 11;
            label6.Text = "Eğitmen:";
            // 
            // cmbEgitmen
            // 
            cmbEgitmen.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEgitmen.FormattingEnabled = true;
            cmbEgitmen.Location = new Point(625, 275);
            cmbEgitmen.Margin = new Padding(4, 4, 4, 4);
            cmbEgitmen.Name = "cmbEgitmen";
            cmbEgitmen.Size = new Size(286, 33);
            cmbEgitmen.TabIndex = 12;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(475, 329);
            label7.Margin = new Padding(4, 0, 4, 0);
            label7.Name = "label7";
            label7.Size = new Size(95, 25);
            label7.TabIndex = 13;
            label7.Text = "Kontenjan:";
            // 
            // txtKontenjan
            // 
            txtKontenjan.Location = new Point(625, 325);
            txtKontenjan.Margin = new Padding(4, 4, 4, 4);
            txtKontenjan.Name = "txtKontenjan";
            txtKontenjan.Size = new Size(149, 31);
            txtKontenjan.TabIndex = 14;
            // 
            // btnEkle
            // 
            btnEkle.Location = new Point(475, 394);
            btnEkle.Margin = new Padding(4, 4, 4, 4);
            btnEkle.Name = "btnEkle";
            btnEkle.Size = new Size(212, 44);
            btnEkle.TabIndex = 15;
            btnEkle.Text = "Ekle";
            btnEkle.UseVisualStyleBackColor = true;
            btnEkle.Click += BtnEkle_Click;
            // 
            // btnGuncelle
            // 
            btnGuncelle.Location = new Point(700, 394);
            btnGuncelle.Margin = new Padding(4, 4, 4, 4);
            btnGuncelle.Name = "btnGuncelle";
            btnGuncelle.Size = new Size(212, 44);
            btnGuncelle.TabIndex = 16;
            btnGuncelle.Text = "Güncelle";
            btnGuncelle.UseVisualStyleBackColor = true;
            btnGuncelle.Click += BtnGuncelle_Click;
            // 
            // btnPasifeAl
            // 
            btnPasifeAl.Location = new Point(475, 450);
            btnPasifeAl.Margin = new Padding(4, 4, 4, 4);
            btnPasifeAl.Name = "btnPasifeAl";
            btnPasifeAl.Size = new Size(212, 44);
            btnPasifeAl.TabIndex = 17;
            btnPasifeAl.Text = "Pasife al";
            btnPasifeAl.UseVisualStyleBackColor = true;
            btnPasifeAl.Click += BtnPasifeAl_Click;
            // 
            // btnSil
            // 
            btnSil.Location = new Point(700, 450);
            btnSil.Margin = new Padding(4, 4, 4, 4);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(212, 44);
            btnSil.TabIndex = 18;
            btnSil.Text = "Sil";
            btnSil.UseVisualStyleBackColor = true;
            btnSil.Click += BtnSil_Click;
            // 
            // KursFormu
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(950, 538);
            Controls.Add(btnSil);
            Controls.Add(btnPasifeAl);
            Controls.Add(btnGuncelle);
            Controls.Add(btnEkle);
            Controls.Add(txtKontenjan);
            Controls.Add(label7);
            Controls.Add(cmbEgitmen);
            Controls.Add(label6);
            Controls.Add(cmbSalon);
            Controls.Add(label5);
            Controls.Add(dtpBitis);
            Controls.Add(label4);
            Controls.Add(dtpBaslangic);
            Controls.Add(label3);
            Controls.Add(dtpTarih);
            Controls.Add(label2);
            Controls.Add(cmbKursAdi);
            Controls.Add(label1);
            Controls.Add(lstKurslar);
            Margin = new Padding(4, 4, 4, 4);
            Name = "KursFormu";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Kurslar";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox lstKurslar;
        private Label label1;
        private ComboBox cmbKursAdi;
        private Label label2;
        private DateTimePicker dtpTarih;
        private Label label3;
        private DateTimePicker dtpBaslangic;
        private Label label4;
        private DateTimePicker dtpBitis;
        private Label label5;
        private ComboBox cmbSalon;
        private Label label6;
        private ComboBox cmbEgitmen;
        private Label label7;
        private TextBox txtKontenjan;
        private Button btnEkle;
        private Button btnGuncelle;
        private Button btnPasifeAl;
        private Button btnSil;
    }
}