namespace AtolyeKursKayit.UI
{
    partial class KatilimciGirisFormu
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            txtAd = new TextBox();
            label2 = new Label();
            txtSoyad = new TextBox();
            label3 = new Label();
            dtpDogumTarihi = new DateTimePicker();
            btnKaydet = new Button();
            lblBaslik = new Label();
            lstKatilimcilar = new ListBox();
            btnDevam = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(48, 64);
            label1.Name = "label1";
            label1.Size = new Size(31, 20);
            label1.TabIndex = 0;
            label1.Text = "Ad:";
            // 
            // txtAd
            // 
            txtAd.Location = new Point(224, 72);
            txtAd.Name = "txtAd";
            txtAd.Size = new Size(125, 27);
            txtAd.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(48, 126);
            label2.Name = "label2";
            label2.Size = new Size(53, 20);
            label2.TabIndex = 2;
            label2.Text = "Soyad:";
            // 
            // txtSoyad
            // 
            txtSoyad.Location = new Point(224, 126);
            txtSoyad.Name = "txtSoyad";
            txtSoyad.Size = new Size(125, 27);
            txtSoyad.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(48, 176);
            label3.Name = "label3";
            label3.Size = new Size(100, 20);
            label3.TabIndex = 4;
            label3.Text = "Doğum tarihi:";
            // 
            // dtpDogumTarihi
            // 
            dtpDogumTarihi.Format = DateTimePickerFormat.Short;
            dtpDogumTarihi.Location = new Point(233, 169);
            dtpDogumTarihi.Name = "dtpDogumTarihi";
            dtpDogumTarihi.Size = new Size(250, 27);
            dtpDogumTarihi.TabIndex = 5;
            // 
            // btnKaydet
            // 
            btnKaydet.Location = new Point(48, 244);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(94, 29);
            btnKaydet.TabIndex = 6;
            btnKaydet.Text = "Kaydet";
            btnKaydet.UseVisualStyleBackColor = true;
            btnKaydet.Click += BtnKaydet_Click;
            // 
            // lblBaslik
            // 
            lblBaslik.AutoSize = true;
            lblBaslik.Location = new Point(48, 24);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(317, 20);
            lblBaslik.TabIndex = 7;
            lblBaslik.Text = "Listeden adınızı seçin veya yeni kayıt oluşturun.";
            // 
            // lstKatilimcilar
            // 
            lstKatilimcilar.FormattingEnabled = true;
            lstKatilimcilar.Location = new Point(535, 72);
            lstKatilimcilar.Name = "lstKatilimcilar";
            lstKatilimcilar.Size = new Size(185, 224);
            lstKatilimcilar.TabIndex = 8;
            // 
            // btnDevam
            // 
            btnDevam.Location = new Point(535, 314);
            btnDevam.Name = "btnDevam";
            btnDevam.Size = new Size(94, 29);
            btnDevam.TabIndex = 9;
            btnDevam.Text = "Devam et";
            btnDevam.UseVisualStyleBackColor = true;
            btnDevam.Click += BtnDevam_Click;
            // 
            // KatilimciGirisFormu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(732, 403);
            Controls.Add(btnDevam);
            Controls.Add(lstKatilimcilar);
            Controls.Add(lblBaslik);
            Controls.Add(btnKaydet);
            Controls.Add(dtpDogumTarihi);
            Controls.Add(label3);
            Controls.Add(txtSoyad);
            Controls.Add(label2);
            Controls.Add(txtAd);
            Controls.Add(label1);
            Name = "KatilimciGirisFormu";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Katılımcı Girişi";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtAd;
        private Label label2;
        private TextBox txtSoyad;
        private Label label3;
        private DateTimePicker dtpDogumTarihi;
        private Button btnKaydet;
        private Label lblBaslik;
        private ListBox lstKatilimcilar;
        private Button btnDevam;
    }
}