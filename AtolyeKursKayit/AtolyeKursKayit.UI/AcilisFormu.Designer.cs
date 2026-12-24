namespace AtolyeKursKayit.UI
{
    partial class AcilisFormu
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
            btnCalisan = new Button();
            btnKatilimci = new Button();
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
            lblBaslik.Size = new Size(280, 67);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "Hoş geldiniz";
            // 
            // lblAlt
            // 
            lblAlt.AutoSize = true;
            lblAlt.BackColor = Color.Transparent;
            lblAlt.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            lblAlt.ForeColor = Color.FromArgb(10, 10, 12);
            lblAlt.Location = new Point(60, 104);
            lblAlt.Name = "lblAlt";
            lblAlt.Size = new Size(560, 28);
            lblAlt.TabIndex = 1;
            lblAlt.Text = "Atölye ve Kısa Kurs Kayıt Sistemi — lütfen kim olduğunuzu seçin.";
            // 
            // pnlKart
            // 
            pnlKart.BackColor = Color.Transparent;
            pnlKart.BackgroundImage = Properties.Resources.acilis_kart;
            pnlKart.BackgroundImageLayout = ImageLayout.Stretch;
            pnlKart.Controls.Add(btnCalisan);
            pnlKart.Controls.Add(btnKatilimci);
            pnlKart.Location = new Point(60, 180);
            pnlKart.Name = "pnlKart";
            pnlKart.Size = new Size(780, 320);
            pnlKart.TabIndex = 2;
            // 
            // btnCalisan
            // 
            btnCalisan.BackColor = Color.Transparent;
            btnCalisan.BackgroundImage = Properties.Resources.acilis_dugme_koyu;
            btnCalisan.BackgroundImageLayout = ImageLayout.Stretch;
            btnCalisan.Cursor = Cursors.Hand;
            btnCalisan.FlatAppearance.BorderSize = 0;
            btnCalisan.FlatAppearance.MouseDownBackColor = Color.Transparent;
            btnCalisan.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btnCalisan.FlatStyle = FlatStyle.Flat;
            btnCalisan.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            btnCalisan.ForeColor = Color.FromArgb(245, 247, 255);
            btnCalisan.Location = new Point(40, 50);
            btnCalisan.Name = "btnCalisan";
            btnCalisan.Size = new Size(340, 220);
            btnCalisan.TabIndex = 0;
            btnCalisan.Text = "Çalışanım / Eğitmenim\r\n\r\nSalon, kurs, grup ve yoklama";
            btnCalisan.UseVisualStyleBackColor = false;
            btnCalisan.Click += BtnCalisan_Click;
            btnCalisan.MouseEnter += Dugme_MouseEnter;
            btnCalisan.MouseLeave += Dugme_MouseLeave;
            // 
            // btnKatilimci
            // 
            btnKatilimci.BackColor = Color.Transparent;
            btnKatilimci.BackgroundImage = Properties.Resources.acilis_dugme_koyu;
            btnKatilimci.BackgroundImageLayout = ImageLayout.Stretch;
            btnKatilimci.Cursor = Cursors.Hand;
            btnKatilimci.FlatAppearance.BorderSize = 0;
            btnKatilimci.FlatAppearance.MouseDownBackColor = Color.Transparent;
            btnKatilimci.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btnKatilimci.FlatStyle = FlatStyle.Flat;
            btnKatilimci.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            btnKatilimci.ForeColor = Color.FromArgb(245, 247, 255);
            btnKatilimci.Location = new Point(400, 50);
            btnKatilimci.Name = "btnKatilimci";
            btnKatilimci.Size = new Size(340, 220);
            btnKatilimci.TabIndex = 1;
            btnKatilimci.Text = "Katılımcıyım\r\n\r\nKurslara göz at ve kayıt ol";
            btnKatilimci.UseVisualStyleBackColor = false;
            btnKatilimci.Click += btnKatilimci_Click;
            btnKatilimci.MouseEnter += Dugme_MouseEnter;
            btnKatilimci.MouseLeave += Dugme_MouseLeave;
            // 
            // AcilisFormu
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
            Name = "AcilisFormu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Atölye ve Kısa Kurs Kayıt Sistemi";
            pnlKart.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBaslik;
        private Label lblAlt;
        private Panel pnlKart;
        private Button btnCalisan;
        private Button btnKatilimci;
    }
}