namespace AtolyeKursKayit.UI
{
    partial class KatilimciGirisFormu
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
            label4 = new Label();
            label1 = new Label();
            pnlAd = new Panel();
            txtAd = new TextBox();
            label2 = new Label();
            pnlSoyad = new Panel();
            txtSoyad = new TextBox();
            label3 = new Label();
            pnlDogum = new Panel();
            mtbDogumTarihi = new MaskedTextBox();
            btnKaydet = new Button();
            label5 = new Label();
            pnlListe = new Panel();
            lstKatilimcilar = new ListBox();
            btnDevam = new Button();
            pnlSol.SuspendLayout();
            pnlSag.SuspendLayout();
            pnlAd.SuspendLayout();
            pnlSoyad.SuspendLayout();
            pnlDogum.SuspendLayout();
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
            lblBaslik.Text = "Katılımcı Girişi";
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
            lblAlt.Text = "Listeden adınızı seçin ya da yeni kayıt oluşturun.";
            // 
            // pnlSol
            // 
            pnlSol.BackColor = Color.Transparent;
            pnlSol.BackgroundImage = Properties.Resources.kart_yarim;
            pnlSol.BackgroundImageLayout = ImageLayout.Stretch;
            pnlSol.Controls.Add(label4);
            pnlSol.Controls.Add(label1);
            pnlSol.Controls.Add(pnlAd);
            pnlSol.Controls.Add(label2);
            pnlSol.Controls.Add(pnlSoyad);
            pnlSol.Controls.Add(label3);
            pnlSol.Controls.Add(pnlDogum);
            pnlSol.Controls.Add(btnKaydet);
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
            pnlSag.Controls.Add(label5);
            pnlSag.Controls.Add(pnlListe);
            pnlSag.Controls.Add(btnDevam);
            pnlSag.Location = new Point(500, 138);
            pnlSag.Name = "pnlSag";
            pnlSag.Size = new Size(480, 510);
            pnlSag.TabIndex = 3;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            label4.ForeColor = Color.FromArgb(245, 247, 255);
            label4.Location = new Point(30, 34);
            label4.Name = "label4";
            label4.TabIndex = 4;
            label4.Text = "Yeni katılımcı";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(154, 160, 174);
            label1.Location = new Point(30, 74);
            label1.Name = "label1";
            label1.TabIndex = 5;
            label1.Text = "Ad";
            // 
            // pnlAd
            // 
            pnlAd.BackColor = Color.Transparent;
            pnlAd.BackgroundImage = Properties.Resources.kutu_genis;
            pnlAd.BackgroundImageLayout = ImageLayout.Stretch;
            pnlAd.Controls.Add(txtAd);
            pnlAd.Location = new Point(30, 98);
            pnlAd.Name = "pnlAd";
            pnlAd.Size = new Size(420, 48);
            pnlAd.TabIndex = 6;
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
            txtAd.TabIndex = 7;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(154, 160, 174);
            label2.Location = new Point(30, 158);
            label2.Name = "label2";
            label2.TabIndex = 8;
            label2.Text = "Soyad";
            // 
            // pnlSoyad
            // 
            pnlSoyad.BackColor = Color.Transparent;
            pnlSoyad.BackgroundImage = Properties.Resources.kutu_genis;
            pnlSoyad.BackgroundImageLayout = ImageLayout.Stretch;
            pnlSoyad.Controls.Add(txtSoyad);
            pnlSoyad.Location = new Point(30, 182);
            pnlSoyad.Name = "pnlSoyad";
            pnlSoyad.Size = new Size(420, 48);
            pnlSoyad.TabIndex = 9;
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
            txtSoyad.TabIndex = 10;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            label3.ForeColor = Color.FromArgb(154, 160, 174);
            label3.Location = new Point(30, 242);
            label3.Name = "label3";
            label3.TabIndex = 11;
            label3.Text = "Doğum tarihi";
            // 
            // pnlDogum
            // 
            pnlDogum.BackColor = Color.Transparent;
            pnlDogum.BackgroundImage = Properties.Resources.kutu_dar;
            pnlDogum.BackgroundImageLayout = ImageLayout.Stretch;
            pnlDogum.Controls.Add(mtbDogumTarihi);
            pnlDogum.Location = new Point(30, 266);
            pnlDogum.Name = "pnlDogum";
            pnlDogum.Size = new Size(200, 48);
            pnlDogum.TabIndex = 12;
            // 
            // mtbDogumTarihi
            // 
            mtbDogumTarihi.BackColor = Color.FromArgb(15, 16, 20);
            mtbDogumTarihi.BorderStyle = BorderStyle.None;
            mtbDogumTarihi.Font = new Font("Segoe UI", 12F);
            mtbDogumTarihi.ForeColor = Color.FromArgb(245, 247, 255);
            mtbDogumTarihi.Location = new Point(16, 11);
            mtbDogumTarihi.Mask = "00/00/0000";
            mtbDogumTarihi.Name = "mtbDogumTarihi";
            mtbDogumTarihi.Size = new Size(168, 27);
            mtbDogumTarihi.TabIndex = 13;
            mtbDogumTarihi.TextMaskFormat = MaskFormat.ExcludePromptAndLiterals;
            // 
            // btnKaydet
            // 
            btnKaydet.BackColor = Color.Transparent;
            btnKaydet.BackgroundImage = Properties.Resources.dugme_genis_koyu;
            btnKaydet.BackgroundImageLayout = ImageLayout.Stretch;
            btnKaydet.Cursor = Cursors.Hand;
            btnKaydet.FlatAppearance.BorderSize = 0;
            btnKaydet.FlatAppearance.MouseDownBackColor = Color.Transparent;
            btnKaydet.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btnKaydet.FlatStyle = FlatStyle.Flat;
            btnKaydet.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            btnKaydet.ForeColor = Color.FromArgb(245, 247, 255);
            btnKaydet.Location = new Point(30, 392);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(420, 64);
            btnKaydet.TabIndex = 14;
            btnKaydet.Text = "Kaydet";
            btnKaydet.UseVisualStyleBackColor = false;
            btnKaydet.Click += BtnKaydet_Click;
            btnKaydet.MouseEnter += GenisDugme_MouseEnter;
            btnKaydet.MouseLeave += GenisDugme_MouseLeave;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            label5.ForeColor = Color.FromArgb(245, 247, 255);
            label5.Location = new Point(40, 34);
            label5.Name = "label5";
            label5.TabIndex = 15;
            label5.Text = "Kayıtlı katılımcılar";
            // 
            // pnlListe
            // 
            pnlListe.BackColor = Color.Transparent;
            pnlListe.BackgroundImage = Properties.Resources.liste_yarim;
            pnlListe.BackgroundImageLayout = ImageLayout.Stretch;
            pnlListe.Controls.Add(lstKatilimcilar);
            pnlListe.Location = new Point(40, 74);
            pnlListe.Name = "pnlListe";
            pnlListe.Size = new Size(400, 300);
            pnlListe.TabIndex = 16;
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
            lstKatilimcilar.Size = new Size(372, 272);
            lstKatilimcilar.TabIndex = 17;
            // 
            // btnDevam
            // 
            btnDevam.BackColor = Color.Transparent;
            btnDevam.BackgroundImage = Properties.Resources.dugme_genis_koyu;
            btnDevam.BackgroundImageLayout = ImageLayout.Stretch;
            btnDevam.Cursor = Cursors.Hand;
            btnDevam.FlatAppearance.BorderSize = 0;
            btnDevam.FlatAppearance.MouseDownBackColor = Color.Transparent;
            btnDevam.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btnDevam.FlatStyle = FlatStyle.Flat;
            btnDevam.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            btnDevam.ForeColor = Color.FromArgb(245, 247, 255);
            btnDevam.Location = new Point(30, 392);
            btnDevam.Name = "btnDevam";
            btnDevam.Size = new Size(420, 64);
            btnDevam.TabIndex = 18;
            btnDevam.Text = "Devam et";
            btnDevam.UseVisualStyleBackColor = false;
            btnDevam.Click += BtnDevam_Click;
            btnDevam.MouseEnter += GenisDugme_MouseEnter;
            btnDevam.MouseLeave += GenisDugme_MouseLeave;
            // 
            // KatilimciGirisFormu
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
            Name = "KatilimciGirisFormu";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Katılımcı Girişi";
            pnlSol.ResumeLayout(false);
            pnlSag.ResumeLayout(false);
            pnlAd.ResumeLayout(false);
            pnlAd.PerformLayout();
            pnlSoyad.ResumeLayout(false);
            pnlSoyad.PerformLayout();
            pnlDogum.ResumeLayout(false);
            pnlDogum.PerformLayout();
            pnlListe.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBaslik;
        private Label lblAlt;
        private Panel pnlSol;
        private Panel pnlSag;
        private Label label4;
        private Label label1;
        private Panel pnlAd;
        private TextBox txtAd;
        private Label label2;
        private Panel pnlSoyad;
        private TextBox txtSoyad;
        private Label label3;
        private Panel pnlDogum;
        private MaskedTextBox mtbDogumTarihi;
        private Button btnKaydet;
        private Label label5;
        private Panel pnlListe;
        private ListBox lstKatilimcilar;
        private Button btnDevam;
    }
}