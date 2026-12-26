namespace AtolyeKursKayit.UI
{
    partial class CalisanMenuFormu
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
            btnSalonlar = new DuzDugme();
            btnKurslar = new DuzDugme();
            btnGruplar = new DuzDugme();
            btnYoklama = new DuzDugme();
            pnlKart.SuspendLayout();
            SuspendLayout();
            // 
            // lblBaslik
            // 
            lblBaslik.AutoSize = true;
            lblBaslik.BackColor = Color.Transparent;
            lblBaslik.Font = new Font("Segoe UI Semibold", 30F, FontStyle.Bold);
            lblBaslik.ForeColor = Color.FromArgb(10, 10, 12);
            lblBaslik.Location = new Point(52, 28);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(330, 67);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "Çalışan Menüsü";
            // 
            // lblAlt
            // 
            lblAlt.AutoSize = true;
            lblAlt.BackColor = Color.Transparent;
            lblAlt.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            lblAlt.ForeColor = Color.FromArgb(10, 10, 12);
            lblAlt.Location = new Point(60, 104);
            lblAlt.Name = "lblAlt";
            lblAlt.Size = new Size(380, 28);
            lblAlt.TabIndex = 1;
            lblAlt.Text = "Ne yapmak istiyorsunuz? Bir işlem seçin.";
            // 
            // pnlKart
            // 
            pnlKart.BackColor = Color.Transparent;
            pnlKart.BackgroundImage = Properties.Resources.acilis_kart;
            pnlKart.BackgroundImageLayout = ImageLayout.Stretch;
            pnlKart.Controls.Add(btnSalonlar);
            pnlKart.Controls.Add(btnKurslar);
            pnlKart.Controls.Add(btnGruplar);
            pnlKart.Controls.Add(btnYoklama);
            pnlKart.Location = new Point(100, 190);
            pnlKart.Name = "pnlKart";
            pnlKart.Size = new Size(700, 250);
            pnlKart.TabIndex = 2;
            // 
            // btnSalonlar
            // 
            btnSalonlar.BackColor = Color.Transparent;
            btnSalonlar.BackgroundImage = Properties.Resources.menu_dugme_koyu;
            btnSalonlar.BackgroundImageLayout = ImageLayout.Stretch;
            btnSalonlar.Cursor = Cursors.Hand;
            btnSalonlar.FlatAppearance.BorderSize = 0;
            btnSalonlar.FlatAppearance.MouseDownBackColor = Color.Transparent;
            btnSalonlar.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btnSalonlar.FlatStyle = FlatStyle.Flat;
            btnSalonlar.Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold);
            btnSalonlar.ForeColor = Color.FromArgb(245, 247, 255);
            btnSalonlar.Location = new Point(40, 35);
            btnSalonlar.Name = "btnSalonlar";
            btnSalonlar.Size = new Size(300, 80);
            btnSalonlar.TabIndex = 0;
            btnSalonlar.Text = "Salonlar";
            btnSalonlar.UseVisualStyleBackColor = false;
            btnSalonlar.Click += BtnSalonlar_Click;
            btnSalonlar.MouseEnter += Dugme_MouseEnter;
            btnSalonlar.MouseLeave += Dugme_MouseLeave;
            // 
            // btnKurslar
            // 
            btnKurslar.BackColor = Color.Transparent;
            btnKurslar.BackgroundImage = Properties.Resources.menu_dugme_koyu;
            btnKurslar.BackgroundImageLayout = ImageLayout.Stretch;
            btnKurslar.Cursor = Cursors.Hand;
            btnKurslar.FlatAppearance.BorderSize = 0;
            btnKurslar.FlatAppearance.MouseDownBackColor = Color.Transparent;
            btnKurslar.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btnKurslar.FlatStyle = FlatStyle.Flat;
            btnKurslar.Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold);
            btnKurslar.ForeColor = Color.FromArgb(245, 247, 255);
            btnKurslar.Location = new Point(360, 35);
            btnKurslar.Name = "btnKurslar";
            btnKurslar.Size = new Size(300, 80);
            btnKurslar.TabIndex = 1;
            btnKurslar.Text = "Kurslar";
            btnKurslar.UseVisualStyleBackColor = false;
            btnKurslar.Click += BtnKurslar_Click;
            btnKurslar.MouseEnter += Dugme_MouseEnter;
            btnKurslar.MouseLeave += Dugme_MouseLeave;
            // 
            // btnGruplar
            // 
            btnGruplar.BackColor = Color.Transparent;
            btnGruplar.BackgroundImage = Properties.Resources.menu_dugme_koyu;
            btnGruplar.BackgroundImageLayout = ImageLayout.Stretch;
            btnGruplar.Cursor = Cursors.Hand;
            btnGruplar.FlatAppearance.BorderSize = 0;
            btnGruplar.FlatAppearance.MouseDownBackColor = Color.Transparent;
            btnGruplar.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btnGruplar.FlatStyle = FlatStyle.Flat;
            btnGruplar.Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold);
            btnGruplar.ForeColor = Color.FromArgb(245, 247, 255);
            btnGruplar.Location = new Point(40, 135);
            btnGruplar.Name = "btnGruplar";
            btnGruplar.Size = new Size(300, 80);
            btnGruplar.TabIndex = 2;
            btnGruplar.Text = "Atölye Grupları";
            btnGruplar.UseVisualStyleBackColor = false;
            btnGruplar.Click += BtnGruplar_Click;
            btnGruplar.MouseEnter += Dugme_MouseEnter;
            btnGruplar.MouseLeave += Dugme_MouseLeave;
            // 
            // btnYoklama
            // 
            btnYoklama.BackColor = Color.Transparent;
            btnYoklama.BackgroundImage = Properties.Resources.menu_dugme_koyu;
            btnYoklama.BackgroundImageLayout = ImageLayout.Stretch;
            btnYoklama.Cursor = Cursors.Hand;
            btnYoklama.FlatAppearance.BorderSize = 0;
            btnYoklama.FlatAppearance.MouseDownBackColor = Color.Transparent;
            btnYoklama.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btnYoklama.FlatStyle = FlatStyle.Flat;
            btnYoklama.Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold);
            btnYoklama.ForeColor = Color.FromArgb(245, 247, 255);
            btnYoklama.Location = new Point(360, 135);
            btnYoklama.Name = "btnYoklama";
            btnYoklama.Size = new Size(300, 80);
            btnYoklama.TabIndex = 3;
            btnYoklama.Text = "Yoklama";
            btnYoklama.UseVisualStyleBackColor = false;
            btnYoklama.Click += BtnYoklama_Click;
            btnYoklama.MouseEnter += Dugme_MouseEnter;
            btnYoklama.MouseLeave += Dugme_MouseLeave;
            // 
            // CalisanMenuFormu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(8, 9, 13);
            BackgroundImage = Properties.Resources.acilis_arkaplan;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(900, 560);
            Controls.Add(pnlKart);
            Controls.Add(lblAlt);
            Controls.Add(lblBaslik);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "CalisanMenuFormu";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Çalışan Menüsü";
            pnlKart.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBaslik;
        private Label lblAlt;
        private Panel pnlKart;
        private DuzDugme btnSalonlar;
        private DuzDugme btnKurslar;
        private DuzDugme btnGruplar;
        private DuzDugme btnYoklama;
    }
}