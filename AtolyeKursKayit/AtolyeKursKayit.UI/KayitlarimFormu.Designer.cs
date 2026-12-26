namespace AtolyeKursKayit.UI
{
    partial class KayitlarimFormu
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
            pnlListe = new Panel();
            lstKayitlar = new ListBox();
            btnIptal = new DuzDugme();
            btnKatiliyorum = new DuzDugme();
            btnVazgectim = new DuzDugme();
            pnlKart.SuspendLayout();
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
            lblBaslik.Text = "Kayıtlarım";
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
            lblAlt.Text = "Kayıtlarınız";
            // 
            // pnlKart
            // 
            pnlKart.BackColor = Color.Transparent;
            pnlKart.BackgroundImage = Properties.Resources.kart_tam;
            pnlKart.BackgroundImageLayout = ImageLayout.Stretch;
            pnlKart.Controls.Add(label1);
            pnlKart.Controls.Add(pnlListe);
            pnlKart.Controls.Add(btnIptal);
            pnlKart.Controls.Add(btnKatiliyorum);
            pnlKart.Controls.Add(btnVazgectim);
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
            label1.Text = "Tüm kayıtlarınız (yer açılanlar en üstte)";
            // 
            // pnlListe
            // 
            pnlListe.BackColor = Color.Transparent;
            pnlListe.BackgroundImage = Properties.Resources.liste_tam;
            pnlListe.BackgroundImageLayout = ImageLayout.Stretch;
            pnlListe.Controls.Add(lstKayitlar);
            pnlListe.Location = new Point(40, 68);
            pnlListe.Name = "pnlListe";
            pnlListe.Size = new Size(880, 300);
            pnlListe.TabIndex = 4;
            // 
            // lstKayitlar
            // 
            lstKayitlar.BackColor = Color.FromArgb(15, 16, 20);
            lstKayitlar.BorderStyle = BorderStyle.None;
            lstKayitlar.Font = new Font("Segoe UI", 11F);
            lstKayitlar.ForeColor = Color.FromArgb(245, 247, 255);
            lstKayitlar.FormattingEnabled = true;
            lstKayitlar.HorizontalScrollbar = true;
            lstKayitlar.IntegralHeight = false;
            lstKayitlar.ItemHeight = 25;
            lstKayitlar.Location = new Point(14, 14);
            lstKayitlar.Name = "lstKayitlar";
            lstKayitlar.Size = new Size(852, 272);
            lstKayitlar.TabIndex = 5;
            // 
            // btnIptal
            // 
            btnIptal.BackColor = Color.Transparent;
            btnIptal.BackgroundImage = Properties.Resources.dugme_orta_koyu;
            btnIptal.BackgroundImageLayout = ImageLayout.Stretch;
            btnIptal.Cursor = Cursors.Hand;
            btnIptal.FlatAppearance.BorderSize = 0;
            btnIptal.FlatAppearance.MouseDownBackColor = Color.Transparent;
            btnIptal.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btnIptal.FlatStyle = FlatStyle.Flat;
            btnIptal.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            btnIptal.ForeColor = Color.FromArgb(245, 247, 255);
            btnIptal.Location = new Point(34, 384);
            btnIptal.Name = "btnIptal";
            btnIptal.Size = new Size(210, 64);
            btnIptal.TabIndex = 6;
            btnIptal.Text = "Kaydı iptal et";
            btnIptal.UseVisualStyleBackColor = false;
            btnIptal.Click += BtnIptal_Click;
            btnIptal.MouseEnter += OrtaDugme_MouseEnter;
            btnIptal.MouseLeave += OrtaDugme_MouseLeave;
            // 
            // btnKatiliyorum
            // 
            btnKatiliyorum.BackColor = Color.Transparent;
            btnKatiliyorum.BackgroundImage = Properties.Resources.dugme_orta_koyu;
            btnKatiliyorum.BackgroundImageLayout = ImageLayout.Stretch;
            btnKatiliyorum.Cursor = Cursors.Hand;
            btnKatiliyorum.FlatAppearance.BorderSize = 0;
            btnKatiliyorum.FlatAppearance.MouseDownBackColor = Color.Transparent;
            btnKatiliyorum.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btnKatiliyorum.FlatStyle = FlatStyle.Flat;
            btnKatiliyorum.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            btnKatiliyorum.ForeColor = Color.FromArgb(245, 247, 255);
            btnKatiliyorum.Location = new Point(254, 384);
            btnKatiliyorum.Name = "btnKatiliyorum";
            btnKatiliyorum.Size = new Size(210, 64);
            btnKatiliyorum.TabIndex = 7;
            btnKatiliyorum.Text = "Katılıyorum";
            btnKatiliyorum.UseVisualStyleBackColor = false;
            btnKatiliyorum.Click += BtnKatiliyorum_Click;
            btnKatiliyorum.MouseEnter += OrtaDugme_MouseEnter;
            btnKatiliyorum.MouseLeave += OrtaDugme_MouseLeave;
            // 
            // btnVazgectim
            // 
            btnVazgectim.BackColor = Color.Transparent;
            btnVazgectim.BackgroundImage = Properties.Resources.dugme_orta_koyu;
            btnVazgectim.BackgroundImageLayout = ImageLayout.Stretch;
            btnVazgectim.Cursor = Cursors.Hand;
            btnVazgectim.FlatAppearance.BorderSize = 0;
            btnVazgectim.FlatAppearance.MouseDownBackColor = Color.Transparent;
            btnVazgectim.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btnVazgectim.FlatStyle = FlatStyle.Flat;
            btnVazgectim.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            btnVazgectim.ForeColor = Color.FromArgb(245, 247, 255);
            btnVazgectim.Location = new Point(474, 384);
            btnVazgectim.Name = "btnVazgectim";
            btnVazgectim.Size = new Size(210, 64);
            btnVazgectim.TabIndex = 8;
            btnVazgectim.Text = "Vazgeçtim";
            btnVazgectim.UseVisualStyleBackColor = false;
            btnVazgectim.Click += BtnVazgectim_Click;
            btnVazgectim.MouseEnter += OrtaDugme_MouseEnter;
            btnVazgectim.MouseLeave += OrtaDugme_MouseLeave;
            // 
            // KayitlarimFormu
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
            Name = "KayitlarimFormu";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Kayıtlarım";
            pnlKart.ResumeLayout(false);
            pnlListe.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBaslik;
        private Label lblAlt;
        private Panel pnlKart;
        private Label label1;
        private Panel pnlListe;
        private ListBox lstKayitlar;
        private DuzDugme btnIptal;
        private DuzDugme btnKatiliyorum;
        private DuzDugme btnVazgectim;
    }
}