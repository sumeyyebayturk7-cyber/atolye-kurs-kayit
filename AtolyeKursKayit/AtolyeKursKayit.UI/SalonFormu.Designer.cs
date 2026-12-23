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
            lstSalonlar = new ListBox();
            label1 = new Label();
            txtSalonAdi = new TextBox();
            btnEkle = new Button();
            btnGuncelle = new Button();
            btnSil = new Button();
            SuspendLayout();
            // 
            // lstSalonlar
            // 
            lstSalonlar.FormattingEnabled = true;
            lstSalonlar.Location = new Point(25, 25);
            lstSalonlar.Margin = new Padding(4, 4, 4, 4);
            lstSalonlar.Name = "lstSalonlar";
            lstSalonlar.Size = new Size(312, 354);
            lstSalonlar.TabIndex = 0;
            lstSalonlar.SelectedIndexChanged += LstSalonlar_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(375, 25);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(89, 25);
            label1.TabIndex = 1;
            label1.Text = "Salon adı:";
            // 
            // txtSalonAdi
            // 
            txtSalonAdi.Location = new Point(375, 62);
            txtSalonAdi.Margin = new Padding(4, 4, 4, 4);
            txtSalonAdi.Name = "txtSalonAdi";
            txtSalonAdi.Size = new Size(312, 31);
            txtSalonAdi.TabIndex = 2;
            // 
            // btnEkle
            // 
            btnEkle.Location = new Point(375, 125);
            btnEkle.Margin = new Padding(4, 4, 4, 4);
            btnEkle.Name = "btnEkle";
            btnEkle.Size = new Size(150, 44);
            btnEkle.TabIndex = 3;
            btnEkle.Text = "Ekle";
            btnEkle.UseVisualStyleBackColor = true;
            btnEkle.Click += BtnEkle_Click;
            // 
            // btnGuncelle
            // 
            btnGuncelle.Location = new Point(375, 188);
            btnGuncelle.Margin = new Padding(4, 4, 4, 4);
            btnGuncelle.Name = "btnGuncelle";
            btnGuncelle.Size = new Size(150, 44);
            btnGuncelle.TabIndex = 4;
            btnGuncelle.Text = "Güncelle";
            btnGuncelle.UseVisualStyleBackColor = true;
            btnGuncelle.Click += BtnGuncelle_Click;
            // 
            // btnSil
            // 
            btnSil.Location = new Point(375, 250);
            btnSil.Margin = new Padding(4, 4, 4, 4);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(150, 44);
            btnSil.TabIndex = 5;
            btnSil.Text = "Sil";
            btnSil.UseVisualStyleBackColor = true;
            btnSil.Click += BtnSil_Click;
            // 
            // SalonFormu
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(728, 441);
            Controls.Add(btnSil);
            Controls.Add(btnGuncelle);
            Controls.Add(btnEkle);
            Controls.Add(txtSalonAdi);
            Controls.Add(label1);
            Controls.Add(lstSalonlar);
            Margin = new Padding(4, 4, 4, 4);
            Name = "SalonFormu";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Salonlar";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox lstSalonlar;
        private Label label1;
        private TextBox txtSalonAdi;
        private Button btnEkle;
        private Button btnGuncelle;
        private Button btnSil;
    }
}