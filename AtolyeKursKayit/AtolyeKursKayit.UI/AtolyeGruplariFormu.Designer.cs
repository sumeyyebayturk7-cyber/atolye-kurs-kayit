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
            label1 = new Label();
            dtpTarih = new DateTimePicker();
            lstGruplar = new ListBox();
            lblOzet = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(25, 29);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(52, 25);
            label1.TabIndex = 0;
            label1.Text = "Tarih:";
            // 
            // dtpTarih
            // 
            dtpTarih.Format = DateTimePickerFormat.Short;
            dtpTarih.Location = new Point(100, 25);
            dtpTarih.Margin = new Padding(4, 4, 4, 4);
            dtpTarih.Name = "dtpTarih";
            dtpTarih.Size = new Size(199, 31);
            dtpTarih.TabIndex = 1;
            dtpTarih.ValueChanged += DtpTarih_ValueChanged;
            // 
            // lstGruplar
            // 
            lstGruplar.FormattingEnabled = true;
            lstGruplar.HorizontalScrollbar = true;
            lstGruplar.Location = new Point(25, 81);
            lstGruplar.Margin = new Padding(4, 4, 4, 4);
            lstGruplar.Name = "lstGruplar";
            lstGruplar.Size = new Size(1049, 404);
            lstGruplar.TabIndex = 2;
            // 
            // lblOzet
            // 
            lblOzet.AutoSize = true;
            lblOzet.Location = new Point(25, 500);
            lblOzet.Margin = new Padding(4, 0, 4, 0);
            lblOzet.Name = "lblOzet";
            lblOzet.Size = new Size(49, 25);
            lblOzet.TabIndex = 3;
            lblOzet.Text = "Özet";
            // 
            // AtolyeGruplariFormu
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1100, 550);
            Controls.Add(lblOzet);
            Controls.Add(lstGruplar);
            Controls.Add(dtpTarih);
            Controls.Add(label1);
            Margin = new Padding(4, 4, 4, 4);
            Name = "AtolyeGruplariFormu";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Atölye Grupları";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private DateTimePicker dtpTarih;
        private ListBox lstGruplar;
        private Label lblOzet;
    }
}