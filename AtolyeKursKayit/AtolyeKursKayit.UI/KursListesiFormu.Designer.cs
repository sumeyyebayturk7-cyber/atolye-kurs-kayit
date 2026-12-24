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
            label1 = new Label();
            cmbTur = new ComboBox();
            lstKurslar = new ListBox();
            btnKayitOl = new Button();
            btnKayitlarim = new Button();
            SuspendLayout();
            // 
            // lblBaslik
            // 
            lblBaslik.AutoSize = true;
            lblBaslik.Location = new Point(20, 15);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(54, 20);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "Kurslar";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(20, 55);
            label1.Name = "label1";
            label1.Size = new Size(70, 20);
            label1.TabIndex = 1;
            label1.Text = "Kurs türü:";
            // 
            // cmbTur
            // 
            cmbTur.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTur.FormattingEnabled = true;
            cmbTur.Items.AddRange(new object[] { "Tümü", "Seramik Atölyesi", "Suluboya Resim", "Takı Tasarımı", "Fotoğrafçılık", "Ahşap İşleri", "Ekmek ve Hamur İşleri" });
            cmbTur.Location = new Point(110, 52);
            cmbTur.Name = "cmbTur";
            cmbTur.Size = new Size(250, 28);
            cmbTur.TabIndex = 2;
            cmbTur.SelectedIndexChanged += CmbTur_SelectedIndexChanged;
            // 
            // lstKurslar
            // 
            lstKurslar.FormattingEnabled = true;
            lstKurslar.HorizontalScrollbar = true;
            lstKurslar.Location = new Point(20, 95);
            lstKurslar.Name = "lstKurslar";
            lstKurslar.Size = new Size(740, 304);
            lstKurslar.TabIndex = 3;
            // 
            // btnKayitOl
            // 
            btnKayitOl.Location = new Point(20, 410);
            btnKayitOl.Name = "btnKayitOl";
            btnKayitOl.Size = new Size(180, 35);
            btnKayitOl.TabIndex = 4;
            btnKayitOl.Text = "Kayıt ol";
            btnKayitOl.UseVisualStyleBackColor = true;
            btnKayitOl.Click += BtnKayitOl_Click;
            // 
            // btnKayitlarim
            // 
            btnKayitlarim.Location = new Point(220, 410);
            btnKayitlarim.Name = "btnKayitlarim";
            btnKayitlarim.Size = new Size(180, 35);
            btnKayitlarim.TabIndex = 5;
            btnKayitlarim.Text = "Kayıtlarım";
            btnKayitlarim.UseVisualStyleBackColor = true;
            btnKayitlarim.Click += BtnKayitlarim_Click;
            // 
            // KursListesiFormu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(780, 460);
            Controls.Add(btnKayitlarim);
            Controls.Add(btnKayitOl);
            Controls.Add(lstKurslar);
            Controls.Add(cmbTur);
            Controls.Add(label1);
            Controls.Add(lblBaslik);
            Name = "KursListesiFormu";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Kurs Listesi";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBaslik;
        private Label label1;
        private ComboBox cmbTur;
        private ListBox lstKurslar;
        private Button btnKayitOl;
        private Button btnKayitlarim;
    }
}