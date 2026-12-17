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
            btnCalisan = new Button();
            btnKatilimci = new Button();
            SuspendLayout();
            // 
            // lblBaslik
            // 
            lblBaslik.AutoSize = true;
            lblBaslik.Location = new Point(12, 38);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(351, 25);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "Hoş geldiniz! Lütfen kim olduğunuzu seçin.";
            lblBaslik.Click += label1_Click;
            // 
            // btnCalisan
            // 
            btnCalisan.AutoSize = true;
            btnCalisan.Location = new Point(22, 140);
            btnCalisan.Name = "btnCalisan";
            btnCalisan.Size = new Size(199, 50);
            btnCalisan.TabIndex = 1;
            btnCalisan.Text = "Çalışanım / Eğitmenim";
            btnCalisan.UseVisualStyleBackColor = true;
            btnCalisan.Click += BtnCalisan_Click;
            // 
            // btnKatilimci
            // 
            btnKatilimci.Location = new Point(240, 140);
            btnKatilimci.Name = "btnKatilimci";
            btnKatilimci.Size = new Size(180, 50);
            btnKatilimci.TabIndex = 2;
            btnKatilimci.Text = "Katılımcıyım";
            btnKatilimci.UseVisualStyleBackColor = true;
            btnKatilimci.Click += btnKatilimci_Click;
            // 
            // AcilisFormu
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(578, 344);
            Controls.Add(btnKatilimci);
            Controls.Add(btnCalisan);
            Controls.Add(lblBaslik);
            Name = "AcilisFormu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Atölye ve Kısa Kurs Kayıt Sistemi\t";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBaslik;
        private Button btnCalisan;
        private Button btnKatilimci;
    }
}
