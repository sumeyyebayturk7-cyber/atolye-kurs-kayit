namespace AtolyeKursKayit.UI
{
    partial class SalonFormu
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
            pnlSol = new Panel();
            pnlSag = new Panel();
            label1 = new Label();
            pnlListe = new Panel();
            lstSalonlar = new ListBox();
            label2 = new Label();
            pnlSalonAdi = new Panel();
            txtSalonAdi = new TextBox();
            btnEkle = new DuzDugme();
            btnGuncelle = new DuzDugme();
            btnSil = new DuzDugme();
            label3 = new Label();
            pnlSol.SuspendLayout();
            pnlSag.SuspendLayout();
            pnlListe.SuspendLayout();
            pnlSalonAdi.SuspendLayout();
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
            lblBaslik.Text = "Salonlar";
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
            lblAlt.Text = "Atölyedeki salonları kolayca yönetin.";
            // 
            // pnlSol
            // 
            pnlSol.BackColor = Color.Transparent;
            pnlSol.BackgroundImage = Properties.Resources.kart_yarim;
            pnlSol.BackgroundImageLayout = ImageLayout.Stretch;
            pnlSol.Controls.Add(label1);
            pnlSol.Controls.Add(pnlListe);
            pnlSol.Location = new Point(20, 138);
            pnlSol.Name = "pnlSol";
            pnlSol.Size = new Size(480, 510);
            pnlSol.TabIndex = 2;
            // 
            // pnlSag
            // 
            pnlSag.BackColor = Color.Transparent;
            pnlSag.BackgroundImage = Properties.Resources.kart_yarim;
            pnlSag.BackgroundImageLayout = ImageLayout.Stretch;
            pnlSag.Controls.Add(label2);
            pnlSag.Controls.Add(pnlSalonAdi);
            pnlSag.Controls.Add(btnEkle);
            pnlSag.Controls.Add(btnGuncelle);
            pnlSag.Controls.Add(btnSil);
            pnlSag.Controls.Add(label3);
            pnlSag.Location = new Point(500, 138);
            pnlSag.Name = "pnlSag";
            pnlSag.Size = new Size(480, 510);
            pnlSag.TabIndex = 3;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(154, 160, 174);
            label1.Location = new Point(40, 34);
            label1.Name = "label1";
            label1.TabIndex = 4;
            label1.Text = "Kayıtlı salonlar";
            // 
            // pnlListe
            // 
            pnlListe.BackColor = Color.Transparent;
            pnlListe.BackgroundImage = Properties.Resources.liste_kurs;
            pnlListe.BackgroundImageLayout = ImageLayout.Stretch;
            pnlListe.Controls.Add(lstSalonlar);
            pnlListe.Location = new Point(40, 68);
            pnlListe.Name = "pnlListe";
            pnlListe.Size = new Size(400, 390);
            pnlListe.TabIndex = 5;
            // 
            // lstSalonlar
            // 
            lstSalonlar.BackColor = Color.FromArgb(15, 16, 20);
            lstSalonlar.BorderStyle = BorderStyle.None;
            lstSalonlar.Font = new Font("Segoe UI", 11F);
            lstSalonlar.ForeColor = Color.FromArgb(245, 247, 255);
            lstSalonlar.FormattingEnabled = true;
            lstSalonlar.HorizontalScrollbar = true;
            lstSalonlar.IntegralHeight = false;
            lstSalonlar.ItemHeight = 25;
            lstSalonlar.Location = new Point(14, 14);
            lstSalonlar.Name = "lstSalonlar";
            lstSalonlar.Size = new Size(372, 362);
            lstSalonlar.TabIndex = 6;
            lstSalonlar.SelectedIndexChanged += LstSalonlar_SelectedIndexChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(154, 160, 174);
            label2.Location = new Point(30, 34);
            label2.Name = "label2";
            label2.TabIndex = 7;
            label2.Text = "Salon adı";
            // 
            // pnlSalonAdi
            // 
            pnlSalonAdi.BackColor = Color.Transparent;
            pnlSalonAdi.BackgroundImage = Properties.Resources.kutu_genis;
            pnlSalonAdi.BackgroundImageLayout = ImageLayout.Stretch;
            pnlSalonAdi.Controls.Add(txtSalonAdi);
            pnlSalonAdi.Location = new Point(30, 62);
            pnlSalonAdi.Name = "pnlSalonAdi";
            pnlSalonAdi.Size = new Size(420, 48);
            pnlSalonAdi.TabIndex = 8;
            // 
            // txtSalonAdi
            // 
            txtSalonAdi.BackColor = Color.FromArgb(15, 16, 20);
            txtSalonAdi.BorderStyle = BorderStyle.None;
            txtSalonAdi.Font = new Font("Segoe UI", 12F);
            txtSalonAdi.ForeColor = Color.FromArgb(245, 247, 255);
            txtSalonAdi.Location = new Point(16, 11);
            txtSalonAdi.Name = "txtSalonAdi";
            txtSalonAdi.Size = new Size(388, 27);
            txtSalonAdi.TabIndex = 9;
            // 
            // btnEkle
            // 
            btnEkle.BackColor = Color.Transparent;
            btnEkle.BackgroundImage = Properties.Resources.dugme_genis_koyu;
            btnEkle.BackgroundImageLayout = ImageLayout.Stretch;
            btnEkle.Cursor = Cursors.Hand;
            btnEkle.FlatAppearance.BorderSize = 0;
            btnEkle.FlatAppearance.MouseDownBackColor = Color.Transparent;
            btnEkle.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btnEkle.FlatStyle = FlatStyle.Flat;
            btnEkle.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            btnEkle.ForeColor = Color.FromArgb(245, 247, 255);
            btnEkle.Location = new Point(30, 162);
            btnEkle.Name = "btnEkle";
            btnEkle.Size = new Size(420, 64);
            btnEkle.TabIndex = 10;
            btnEkle.Text = "Ekle";
            btnEkle.UseVisualStyleBackColor = false;
            btnEkle.Click += BtnEkle_Click;
            btnEkle.MouseEnter += GenisDugme_MouseEnter;
            btnEkle.MouseLeave += GenisDugme_MouseLeave;
            // 
            // btnGuncelle
            // 
            btnGuncelle.BackColor = Color.Transparent;
            btnGuncelle.BackgroundImage = Properties.Resources.dugme_genis_koyu;
            btnGuncelle.BackgroundImageLayout = ImageLayout.Stretch;
            btnGuncelle.Cursor = Cursors.Hand;
            btnGuncelle.FlatAppearance.BorderSize = 0;
            btnGuncelle.FlatAppearance.MouseDownBackColor = Color.Transparent;
            btnGuncelle.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btnGuncelle.FlatStyle = FlatStyle.Flat;
            btnGuncelle.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            btnGuncelle.ForeColor = Color.FromArgb(245, 247, 255);
            btnGuncelle.Location = new Point(30, 242);
            btnGuncelle.Name = "btnGuncelle";
            btnGuncelle.Size = new Size(420, 64);
            btnGuncelle.TabIndex = 11;
            btnGuncelle.Text = "Güncelle";
            btnGuncelle.UseVisualStyleBackColor = false;
            btnGuncelle.Click += BtnGuncelle_Click;
            btnGuncelle.MouseEnter += GenisDugme_MouseEnter;
            btnGuncelle.MouseLeave += GenisDugme_MouseLeave;
            // 
            // btnSil
            // 
            btnSil.BackColor = Color.Transparent;
            btnSil.BackgroundImage = Properties.Resources.dugme_genis_koyu;
            btnSil.BackgroundImageLayout = ImageLayout.Stretch;
            btnSil.Cursor = Cursors.Hand;
            btnSil.FlatAppearance.BorderSize = 0;
            btnSil.FlatAppearance.MouseDownBackColor = Color.Transparent;
            btnSil.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btnSil.FlatStyle = FlatStyle.Flat;
            btnSil.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            btnSil.ForeColor = Color.FromArgb(245, 247, 255);
            btnSil.Location = new Point(30, 322);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(420, 64);
            btnSil.TabIndex = 12;
            btnSil.Text = "Sil";
            btnSil.UseVisualStyleBackColor = false;
            btnSil.Click += BtnSil_Click;
            btnSil.MouseEnter += GenisDugme_MouseEnter;
            btnSil.MouseLeave += GenisDugme_MouseLeave;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            label3.ForeColor = Color.FromArgb(154, 160, 174);
            label3.Location = new Point(34, 422);
            label3.Name = "label3";
            label3.TabIndex = 13;
            label3.Text = "Salonda tanımlı kurs varsa salon silinemez.";
            // 
            // SalonFormu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(8, 9, 13);
            BackgroundImage = Properties.Resources.ortak_arkaplan;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1000, 660);
            Controls.Add(pnlSag);
            Controls.Add(pnlSol);
            Controls.Add(lblAlt);
            Controls.Add(lblBaslik);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "SalonFormu";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Salonlar";
            pnlSol.ResumeLayout(false);
            pnlSag.ResumeLayout(false);
            pnlListe.ResumeLayout(false);
            pnlSalonAdi.ResumeLayout(false);
            pnlSalonAdi.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBaslik;
        private Label lblAlt;
        private Panel pnlSol;
        private Panel pnlSag;
        private Label label1;
        private Panel pnlListe;
        private ListBox lstSalonlar;
        private Label label2;
        private Panel pnlSalonAdi;
        private TextBox txtSalonAdi;
        private DuzDugme btnEkle;
        private DuzDugme btnGuncelle;
        private DuzDugme btnSil;
        private Label label3;
    }
}