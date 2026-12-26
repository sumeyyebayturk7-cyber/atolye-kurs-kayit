namespace AtolyeKursKayit.UI
{
    partial class YoklamaFormu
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
            pnlKurs = new Panel();
            cmbKurs = new ComboBox();
            pnlListe = new Panel();
            lstKatilimcilar = new ListBox();
            btnGeldi = new DuzDugme();
            btnGelmedi = new DuzDugme();
            pnlKart.SuspendLayout();
            pnlKurs.SuspendLayout();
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
            lblBaslik.Text = "Yoklama";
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
            lblAlt.Text = "Kursu seçin, gelenleri işaretleyin.";
            // 
            // pnlKart
            // 
            pnlKart.BackColor = Color.Transparent;
            pnlKart.BackgroundImage = Properties.Resources.kart_tam;
            pnlKart.BackgroundImageLayout = ImageLayout.Stretch;
            pnlKart.Controls.Add(label1);
            pnlKart.Controls.Add(pnlKurs);
            pnlKart.Controls.Add(pnlListe);
            pnlKart.Controls.Add(btnGeldi);
            pnlKart.Controls.Add(btnGelmedi);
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
            label1.Text = "Kurs";
            // 
            // pnlKurs
            // 
            pnlKurs.BackColor = Color.Transparent;
            pnlKurs.BackgroundImage = Properties.Resources.kutu_genis;
            pnlKurs.BackgroundImageLayout = ImageLayout.Stretch;
            pnlKurs.Controls.Add(cmbKurs);
            pnlKurs.Location = new Point(40, 58);
            pnlKurs.Name = "pnlKurs";
            pnlKurs.Size = new Size(420, 48);
            pnlKurs.TabIndex = 4;
            // 
            // cmbKurs
            // 
            cmbKurs.BackColor = Color.FromArgb(15, 16, 20);
            cmbKurs.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKurs.FlatStyle = FlatStyle.Flat;
            cmbKurs.Font = new Font("Segoe UI", 11F);
            cmbKurs.ForeColor = Color.FromArgb(245, 247, 255);
            cmbKurs.FormattingEnabled = true;
            cmbKurs.Location = new Point(10, 8);
            cmbKurs.Name = "cmbKurs";
            cmbKurs.Size = new Size(400, 33);
            cmbKurs.TabIndex = 5;
            cmbKurs.SelectedIndexChanged += CmbKurs_SelectedIndexChanged;
            // 
            // pnlListe
            // 
            pnlListe.BackColor = Color.Transparent;
            pnlListe.BackgroundImage = Properties.Resources.liste_yoklama;
            pnlListe.BackgroundImageLayout = ImageLayout.Stretch;
            pnlListe.Controls.Add(lstKatilimcilar);
            pnlListe.Location = new Point(40, 124);
            pnlListe.Name = "pnlListe";
            pnlListe.Size = new Size(600, 330);
            pnlListe.TabIndex = 6;
            // 
            // lstKatilimcilar
            // 
            lstKatilimcilar.BackColor = Color.FromArgb(15, 16, 20);
            lstKatilimcilar.BorderStyle = BorderStyle.None;
            lstKatilimcilar.Font = new Font("Segoe UI", 11F);
            lstKatilimcilar.ForeColor = Color.FromArgb(245, 247, 255);
            lstKatilimcilar.FormattingEnabled = true;
            lstKatilimcilar.HorizontalScrollbar = true;
            lstKatilimcilar.IntegralHeight = false;
            lstKatilimcilar.ItemHeight = 25;
            lstKatilimcilar.Location = new Point(14, 14);
            lstKatilimcilar.Name = "lstKatilimcilar";
            lstKatilimcilar.Size = new Size(572, 302);
            lstKatilimcilar.TabIndex = 7;
            // 
            // btnGeldi
            // 
            btnGeldi.BackColor = Color.Transparent;
            btnGeldi.BackgroundImage = Properties.Resources.dugme_orta_koyu;
            btnGeldi.BackgroundImageLayout = ImageLayout.Stretch;
            btnGeldi.Cursor = Cursors.Hand;
            btnGeldi.FlatAppearance.BorderSize = 0;
            btnGeldi.FlatAppearance.MouseDownBackColor = Color.Transparent;
            btnGeldi.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btnGeldi.FlatStyle = FlatStyle.Flat;
            btnGeldi.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            btnGeldi.ForeColor = Color.FromArgb(245, 247, 255);
            btnGeldi.Location = new Point(680, 124);
            btnGeldi.Name = "btnGeldi";
            btnGeldi.Size = new Size(210, 64);
            btnGeldi.TabIndex = 8;
            btnGeldi.Text = "Geldi";
            btnGeldi.UseVisualStyleBackColor = false;
            btnGeldi.Click += BtnGeldi_Click;
            btnGeldi.MouseEnter += OrtaDugme_MouseEnter;
            btnGeldi.MouseLeave += OrtaDugme_MouseLeave;
            // 
            // btnGelmedi
            // 
            btnGelmedi.BackColor = Color.Transparent;
            btnGelmedi.BackgroundImage = Properties.Resources.dugme_orta_koyu;
            btnGelmedi.BackgroundImageLayout = ImageLayout.Stretch;
            btnGelmedi.Cursor = Cursors.Hand;
            btnGelmedi.FlatAppearance.BorderSize = 0;
            btnGelmedi.FlatAppearance.MouseDownBackColor = Color.Transparent;
            btnGelmedi.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btnGelmedi.FlatStyle = FlatStyle.Flat;
            btnGelmedi.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            btnGelmedi.ForeColor = Color.FromArgb(245, 247, 255);
            btnGelmedi.Location = new Point(680, 198);
            btnGelmedi.Name = "btnGelmedi";
            btnGelmedi.Size = new Size(210, 64);
            btnGelmedi.TabIndex = 9;
            btnGelmedi.Text = "Gelmedi";
            btnGelmedi.UseVisualStyleBackColor = false;
            btnGelmedi.Click += BtnGelmedi_Click;
            btnGelmedi.MouseEnter += OrtaDugme_MouseEnter;
            btnGelmedi.MouseLeave += OrtaDugme_MouseLeave;
            // 
            // YoklamaFormu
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
            Name = "YoklamaFormu";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Yoklama";
            pnlKart.ResumeLayout(false);
            pnlKurs.ResumeLayout(false);
            pnlListe.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBaslik;
        private Label lblAlt;
        private Panel pnlKart;
        private Label label1;
        private Panel pnlKurs;
        private ComboBox cmbKurs;
        private Panel pnlListe;
        private ListBox lstKatilimcilar;
        private DuzDugme btnGeldi;
        private DuzDugme btnGelmedi;
    }
}