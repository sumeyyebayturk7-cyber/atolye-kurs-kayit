namespace AtolyeKursKayit.UI
{
    partial class CalisanMenuFormu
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
            lblBaslik = new Label();
            btnSalonlar = new Button();
            btnKurslar = new Button();
            btnGruplar = new Button();
            btnYoklama = new Button();
            SuspendLayout();
            // 
            // lblBaslik
            // 
            lblBaslik.AutoSize = true;
            lblBaslik.Location = new Point(14, 10);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(209, 25);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "Ne yapmak istiyorsunuz?";
            // 
            // btnSalonlar
            // 
            btnSalonlar.Location = new Point(18, 55);
            btnSalonlar.Name = "btnSalonlar";
            btnSalonlar.Size = new Size(200, 45);
            btnSalonlar.TabIndex = 1;
            btnSalonlar.Text = "Salonlar";
            btnSalonlar.UseVisualStyleBackColor = true;
            btnSalonlar.Click += BtnSalonlar_Click;
            // 
            // btnKurslar
            // 
            btnKurslar.Location = new Point(19, 124);
            btnKurslar.Name = "btnKurslar";
            btnKurslar.Size = new Size(200, 45);
            btnKurslar.TabIndex = 2;
            btnKurslar.Text = "Kurslar";
            btnKurslar.UseVisualStyleBackColor = true;
            btnKurslar.Click += BtnKurslar_Click;
            // 
            // btnGruplar
            // 
            btnGruplar.Location = new Point(19, 194);
            btnGruplar.Name = "btnGruplar";
            btnGruplar.Size = new Size(200, 45);
            btnGruplar.TabIndex = 3;
            btnGruplar.Text = "Atölye Grupları";
            btnGruplar.UseVisualStyleBackColor = true;
            btnGruplar.Click += BtnGruplar_Click;
            // 
            // btnYoklama
            // 
            btnYoklama.Location = new Point(19, 260);
            btnYoklama.Name = "btnYoklama";
            btnYoklama.Size = new Size(200, 45);
            btnYoklama.TabIndex = 4;
            btnYoklama.Text = "Yoklama";
            btnYoklama.UseVisualStyleBackColor = true;
            btnYoklama.Click += BtnYoklama_Click;
            // 
            // CalisanMenuFormu
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(478, 394);
            Controls.Add(btnYoklama);
            Controls.Add(btnGruplar);
            Controls.Add(btnKurslar);
            Controls.Add(btnSalonlar);
            Controls.Add(lblBaslik);
            Name = "CalisanMenuFormu";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Çalışan Menüsü";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBaslik;
        private Button btnSalonlar;
        private Button btnKurslar;
        private Button btnGruplar;
        private Button btnYoklama;
    }
}