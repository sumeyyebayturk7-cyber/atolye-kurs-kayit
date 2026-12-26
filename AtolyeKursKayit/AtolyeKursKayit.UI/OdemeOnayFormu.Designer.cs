namespace AtolyeKursKayit.UI
{
    partial class OdemeOnayFormu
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
            pnlKart = new Panel();
            lblKartBaslik = new Label();
            lblKurs = new Label();
            lblHesap = new Label();
            lblToplam = new Label();
            lblNot = new Label();
            btnVazgec = new DuzDugme();
            btnOnayla = new DuzDugme();
            pnlKart.SuspendLayout();
            SuspendLayout();
            // 
            // pnlKart
            // 
            pnlKart.Name = "pnlKart";
            pnlKart.TabIndex = 1;
            pnlKart.BackColor = Color.Transparent;
            pnlKart.Location = new Point(20, 14);
            pnlKart.Size = new Size(480, 310);
            pnlKart.BackgroundImage = Properties.Resources.kart_yarim;
            pnlKart.BackgroundImageLayout = ImageLayout.Stretch;
            pnlKart.Controls.Add(lblKartBaslik);
            pnlKart.Controls.Add(lblKurs);
            pnlKart.Controls.Add(lblHesap);
            pnlKart.Controls.Add(lblToplam);
            pnlKart.Controls.Add(lblNot);
            pnlKart.Controls.Add(btnVazgec);
            pnlKart.Controls.Add(btnOnayla);
            // 
            // lblKartBaslik
            // 
            lblKartBaslik.Name = "lblKartBaslik";
            lblKartBaslik.TabIndex = 2;
            lblKartBaslik.BackColor = Color.Transparent;
            lblKartBaslik.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            lblKartBaslik.ForeColor = Color.FromArgb(245, 247, 255);
            lblKartBaslik.Location = new Point(30, 26);
            lblKartBaslik.Text = "Ödeme onayı";
            lblKartBaslik.AutoSize = true;
            // 
            // lblKurs
            // 
            lblKurs.Name = "lblKurs";
            lblKurs.TabIndex = 3;
            lblKurs.BackColor = Color.Transparent;
            lblKurs.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            lblKurs.ForeColor = Color.FromArgb(200, 205, 220);
            lblKurs.Location = new Point(30, 64);
            lblKurs.Text = "";
            lblKurs.AutoSize = true;
            // 
            // lblHesap
            // 
            lblHesap.Name = "lblHesap";
            lblHesap.TabIndex = 4;
            lblHesap.BackColor = Color.Transparent;
            lblHesap.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            lblHesap.ForeColor = Color.FromArgb(154, 160, 174);
            lblHesap.Location = new Point(30, 92);
            lblHesap.Text = "";
            lblHesap.AutoSize = true;
            // 
            // lblToplam
            // 
            lblToplam.Name = "lblToplam";
            lblToplam.TabIndex = 5;
            lblToplam.BackColor = Color.Transparent;
            lblToplam.Font = new Font("Segoe UI Semibold", 20F, FontStyle.Bold);
            lblToplam.ForeColor = Color.FromArgb(245, 247, 255);
            lblToplam.Location = new Point(28, 118);
            lblToplam.Text = "";
            lblToplam.AutoSize = true;
            // 
            // lblNot
            // 
            lblNot.Name = "lblNot";
            lblNot.TabIndex = 6;
            lblNot.BackColor = Color.Transparent;
            lblNot.Font = new Font("Segoe UI", 8F);
            lblNot.ForeColor = Color.FromArgb(154, 160, 174);
            lblNot.Location = new Point(30, 170);
            lblNot.Text = "Gerçek para alınmaz; ödeme kaydı tutulur.";
            lblNot.AutoSize = true;
            // 
            // btnVazgec
            // 
            btnVazgec.Name = "btnVazgec";
            btnVazgec.TabIndex = 7;
            btnVazgec.BackColor = Color.Transparent;
            btnVazgec.Cursor = Cursors.Hand;
            btnVazgec.FlatAppearance.BorderSize = 0;
            btnVazgec.FlatAppearance.MouseDownBackColor = Color.Transparent;
            btnVazgec.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btnVazgec.FlatStyle = FlatStyle.Flat;
            btnVazgec.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            btnVazgec.ForeColor = Color.FromArgb(245, 247, 255);
            btnVazgec.Location = new Point(24, 198);
            btnVazgec.Size = new Size(210, 64);
            btnVazgec.Text = "Vazgeç";
            btnVazgec.UseVisualStyleBackColor = false;
            btnVazgec.Click += BtnVazgec_Click;
            btnVazgec.BackgroundImage = Properties.Resources.dugme_orta_koyu;
            btnVazgec.BackgroundImageLayout = ImageLayout.Stretch;
            btnVazgec.MouseEnter += OrtaDugme_MouseEnter;
            btnVazgec.MouseLeave += OrtaDugme_MouseLeave;
            // 
            // btnOnayla
            // 
            btnOnayla.Name = "btnOnayla";
            btnOnayla.TabIndex = 8;
            btnOnayla.BackColor = Color.Transparent;
            btnOnayla.Cursor = Cursors.Hand;
            btnOnayla.FlatAppearance.BorderSize = 0;
            btnOnayla.FlatAppearance.MouseDownBackColor = Color.Transparent;
            btnOnayla.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btnOnayla.FlatStyle = FlatStyle.Flat;
            btnOnayla.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            btnOnayla.ForeColor = Color.FromArgb(245, 247, 255);
            btnOnayla.Location = new Point(246, 198);
            btnOnayla.Size = new Size(210, 64);
            btnOnayla.Text = "Onayla";
            btnOnayla.UseVisualStyleBackColor = false;
            btnOnayla.Click += BtnOnayla_Click;
            btnOnayla.BackgroundImage = Properties.Resources.dugme_orta_koyu;
            btnOnayla.BackgroundImageLayout = ImageLayout.Stretch;
            btnOnayla.MouseEnter += OrtaDugme_MouseEnter;
            btnOnayla.MouseLeave += OrtaDugme_MouseLeave;
            // 
            // OdemeOnayFormu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(8, 9, 13);
            BackgroundImage = Properties.Resources.ortak_arkaplan;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(520, 340);
            Controls.Add(pnlKart);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "OdemeOnayFormu";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Ödeme onayı";
            pnlKart.ResumeLayout(false);
            pnlKart.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlKart;
        private Label lblKartBaslik;
        private Label lblKurs;
        private Label lblHesap;
        private Label lblToplam;
        private Label lblNot;
        private DuzDugme btnVazgec;
        private DuzDugme btnOnayla;
    }
}
