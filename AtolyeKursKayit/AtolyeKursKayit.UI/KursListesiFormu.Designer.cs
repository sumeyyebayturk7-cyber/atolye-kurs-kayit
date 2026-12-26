namespace AtolyeKursKayit.UI
{
    partial class KursListesiFormu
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
            pnlTur = new Panel();
            cmbTur = new ComboBox();
            pnlListe = new Panel();
            lstKurslar = new ListBox();
            btnKayitOl = new DuzDugme();
            btnKayitlarim = new DuzDugme();
            pnlKart.SuspendLayout();
            pnlTur.SuspendLayout();
            pnlListe.SuspendLayout();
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
            lblAlt.Text = "Bir kurs seçip \"Kayıt ol\"a basın.";
            // 
            // pnlKart
            // 
            pnlKart.BackColor = Color.Transparent;
            pnlKart.BackgroundImage = Properties.Resources.kart_tam;
            pnlKart.BackgroundImageLayout = ImageLayout.Stretch;
            pnlKart.Controls.Add(label1);
            pnlKart.Controls.Add(pnlTur);
            pnlKart.Controls.Add(pnlListe);
            pnlKart.Controls.Add(btnKayitOl);
            pnlKart.Controls.Add(btnKayitlarim);
            pnlKart.Location = new Point(20, 138);
            pnlKart.Name = "pnlKart";
            pnlKart.Size = new Size(960, 510);
            pnlKart.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(154, 160, 174);
            label1.Location = new Point(40, 34);
            label1.Name = "label1";
            label1.TabIndex = 3;
            label1.Text = "Kurs türü";
            // 
            // pnlTur
            // 
            pnlTur.BackColor = Color.Transparent;
            pnlTur.BackgroundImage = Properties.Resources.kutu_genis;
            pnlTur.BackgroundImageLayout = ImageLayout.Stretch;
            pnlTur.Controls.Add(cmbTur);
            pnlTur.Location = new Point(40, 58);
            pnlTur.Name = "pnlTur";
            pnlTur.Size = new Size(420, 48);
            pnlTur.TabIndex = 4;
            // 
            // cmbTur
            // 
            cmbTur.BackColor = Color.FromArgb(15, 16, 20);
            cmbTur.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTur.FlatStyle = FlatStyle.Flat;
            cmbTur.Font = new Font("Segoe UI", 11F);
            cmbTur.ForeColor = Color.FromArgb(245, 247, 255);
            cmbTur.FormattingEnabled = true;
            cmbTur.Items.AddRange(new object[] { "Tümü", "Seramik Atölyesi", "Suluboya Resim", "Takı Tasarımı", "Fotoğrafçılık", "Ahşap İşleri", "Ekmek ve Hamur İşleri" });
            cmbTur.Location = new Point(10, 8);
            cmbTur.Name = "cmbTur";
            cmbTur.Size = new Size(400, 33);
            cmbTur.TabIndex = 5;
            cmbTur.SelectedIndexChanged += CmbTur_SelectedIndexChanged;
            // 
            // pnlListe
            // 
            pnlListe.BackColor = Color.Transparent;
            pnlListe.BackgroundImage = Properties.Resources.liste_tam;
            pnlListe.BackgroundImageLayout = ImageLayout.Stretch;
            pnlListe.Controls.Add(lstKurslar);
            pnlListe.Location = new Point(40, 120);
            pnlListe.Name = "pnlListe";
            pnlListe.Size = new Size(880, 300);
            pnlListe.TabIndex = 6;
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
            lstKurslar.Size = new Size(852, 272);
            lstKurslar.TabIndex = 7;
            // 
            // btnKayitOl
            // 
            btnKayitOl.BackColor = Color.Transparent;
            btnKayitOl.BackgroundImage = Properties.Resources.dugme_orta_koyu;
            btnKayitOl.BackgroundImageLayout = ImageLayout.Stretch;
            btnKayitOl.Cursor = Cursors.Hand;
            btnKayitOl.FlatAppearance.BorderSize = 0;
            btnKayitOl.FlatAppearance.MouseDownBackColor = Color.Transparent;
            btnKayitOl.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btnKayitOl.FlatStyle = FlatStyle.Flat;
            btnKayitOl.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            btnKayitOl.ForeColor = Color.FromArgb(245, 247, 255);
            btnKayitOl.Location = new Point(34, 418);
            btnKayitOl.Name = "btnKayitOl";
            btnKayitOl.Size = new Size(210, 64);
            btnKayitOl.TabIndex = 8;
            btnKayitOl.Text = "Kayıt ol";
            btnKayitOl.UseVisualStyleBackColor = false;
            btnKayitOl.Click += BtnKayitOl_Click;
            btnKayitOl.MouseEnter += OrtaDugme_MouseEnter;
            btnKayitOl.MouseLeave += OrtaDugme_MouseLeave;
            // 
            // btnKayitlarim
            // 
            btnKayitlarim.BackColor = Color.Transparent;
            btnKayitlarim.BackgroundImage = Properties.Resources.dugme_orta_koyu;
            btnKayitlarim.BackgroundImageLayout = ImageLayout.Stretch;
            btnKayitlarim.Cursor = Cursors.Hand;
            btnKayitlarim.FlatAppearance.BorderSize = 0;
            btnKayitlarim.FlatAppearance.MouseDownBackColor = Color.Transparent;
            btnKayitlarim.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btnKayitlarim.FlatStyle = FlatStyle.Flat;
            btnKayitlarim.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            btnKayitlarim.ForeColor = Color.FromArgb(245, 247, 255);
            btnKayitlarim.Location = new Point(254, 418);
            btnKayitlarim.Name = "btnKayitlarim";
            btnKayitlarim.Size = new Size(210, 64);
            btnKayitlarim.TabIndex = 9;
            btnKayitlarim.Text = "Kayıtlarım";
            btnKayitlarim.UseVisualStyleBackColor = false;
            btnKayitlarim.Click += BtnKayitlarim_Click;
            btnKayitlarim.MouseEnter += OrtaDugme_MouseEnter;
            btnKayitlarim.MouseLeave += OrtaDugme_MouseLeave;
            // 
            // KursListesiFormu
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
            Name = "KursListesiFormu";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Kurs Listesi";
            pnlKart.ResumeLayout(false);
            pnlTur.ResumeLayout(false);
            pnlListe.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBaslik;
        private Label lblAlt;
        private Panel pnlKart;
        private Label label1;
        private Panel pnlTur;
        private ComboBox cmbTur;
        private Panel pnlListe;
        private ListBox lstKurslar;
        private DuzDugme btnKayitOl;
        private DuzDugme btnKayitlarim;
    }
}