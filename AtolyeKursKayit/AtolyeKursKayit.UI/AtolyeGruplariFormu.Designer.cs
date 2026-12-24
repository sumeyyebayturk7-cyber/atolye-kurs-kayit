namespace AtolyeKursKayit.UI
{
    partial class AtolyeGruplariFormu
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
            pnlTarih = new Panel();
            mtbTarih = new MaskedTextBox();
            pnlListe = new Panel();
            lstGruplar = new ListBox();
            lblOzet = new Label();
            pnlKart.SuspendLayout();
            pnlTarih.SuspendLayout();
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
            lblBaslik.Text = "Atölye Grupları";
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
            lblAlt.Text = "Seçtiğiniz günün kursları ve kaç kişinin geleceği.";
            // 
            // pnlKart
            // 
            pnlKart.BackColor = Color.Transparent;
            pnlKart.BackgroundImage = Properties.Resources.kart_tam;
            pnlKart.BackgroundImageLayout = ImageLayout.Stretch;
            pnlKart.Controls.Add(label1);
            pnlKart.Controls.Add(pnlTarih);
            pnlKart.Controls.Add(pnlListe);
            pnlKart.Controls.Add(lblOzet);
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
            label1.Text = "Tarih";
            // 
            // pnlTarih
            // 
            pnlTarih.BackColor = Color.Transparent;
            pnlTarih.BackgroundImage = Properties.Resources.kutu_dar;
            pnlTarih.BackgroundImageLayout = ImageLayout.Stretch;
            pnlTarih.Controls.Add(mtbTarih);
            pnlTarih.Location = new Point(40, 58);
            pnlTarih.Name = "pnlTarih";
            pnlTarih.Size = new Size(200, 48);
            pnlTarih.TabIndex = 4;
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
            mtbTarih.TabIndex = 5;
            mtbTarih.TextMaskFormat = MaskFormat.ExcludePromptAndLiterals;
            mtbTarih.TextChanged += MtbTarih_TextChanged;
            // 
            // pnlListe
            // 
            pnlListe.BackColor = Color.Transparent;
            pnlListe.BackgroundImage = Properties.Resources.liste_tam;
            pnlListe.BackgroundImageLayout = ImageLayout.Stretch;
            pnlListe.Controls.Add(lstGruplar);
            pnlListe.Location = new Point(40, 124);
            pnlListe.Name = "pnlListe";
            pnlListe.Size = new Size(880, 300);
            pnlListe.TabIndex = 6;
            // 
            // lstGruplar
            // 
            lstGruplar.BackColor = Color.FromArgb(15, 16, 20);
            lstGruplar.BorderStyle = BorderStyle.None;
            lstGruplar.Font = new Font("Segoe UI", 11F);
            lstGruplar.ForeColor = Color.FromArgb(245, 247, 255);
            lstGruplar.FormattingEnabled = true;
            lstGruplar.HorizontalScrollbar = true;
            lstGruplar.IntegralHeight = false;
            lstGruplar.ItemHeight = 25;
            lstGruplar.Location = new Point(14, 14);
            lstGruplar.Name = "lstGruplar";
            lstGruplar.Size = new Size(852, 272);
            lstGruplar.TabIndex = 7;
            // 
            // lblOzet
            // 
            lblOzet.AutoSize = true;
            lblOzet.BackColor = Color.Transparent;
            lblOzet.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            lblOzet.ForeColor = Color.FromArgb(216, 227, 255);
            lblOzet.Location = new Point(44, 440);
            lblOzet.Name = "lblOzet";
            lblOzet.TabIndex = 8;
            lblOzet.Text = "Özet";
            // 
            // AtolyeGruplariFormu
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
            Name = "AtolyeGruplariFormu";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Atölye Grupları";
            pnlKart.ResumeLayout(false);
            pnlTarih.ResumeLayout(false);
            pnlTarih.PerformLayout();
            pnlListe.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBaslik;
        private Label lblAlt;
        private Panel pnlKart;
        private Label label1;
        private Panel pnlTarih;
        private MaskedTextBox mtbTarih;
        private Panel pnlListe;
        private ListBox lstGruplar;
        private Label lblOzet;
    }
}