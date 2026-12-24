namespace AtolyeKursKayit.UI
{
    partial class KayitlarimFormu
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
            lstKayitlar = new ListBox();
            btnIptal = new Button();
            btnKatiliyorum = new Button();
            btnVazgectim = new Button();
            SuspendLayout();
            // 
            // lblBaslik
            // 
            lblBaslik.AutoSize = true;
            lblBaslik.Location = new Point(20, 15);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(82, 20);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "Kayıtlarınız";
            // 
            // lstKayitlar
            // 
            lstKayitlar.FormattingEnabled = true;
            lstKayitlar.HorizontalScrollbar = true;
            lstKayitlar.Location = new Point(20, 50);
            lstKayitlar.Name = "lstKayitlar";
            lstKayitlar.Size = new Size(740, 284);
            lstKayitlar.TabIndex = 1;
            // 
            // btnIptal
            // 
            btnIptal.Location = new Point(20, 350);
            btnIptal.Name = "btnIptal";
            btnIptal.Size = new Size(180, 35);
            btnIptal.TabIndex = 2;
            btnIptal.Text = "Kaydı iptal et";
            btnIptal.UseVisualStyleBackColor = true;
            btnIptal.Click += BtnIptal_Click;
            // 
            // btnKatiliyorum
            // 
            btnKatiliyorum.Location = new Point(220, 350);
            btnKatiliyorum.Name = "btnKatiliyorum";
            btnKatiliyorum.Size = new Size(180, 35);
            btnKatiliyorum.TabIndex = 3;
            btnKatiliyorum.Text = "Katılıyorum";
            btnKatiliyorum.UseVisualStyleBackColor = true;
            btnKatiliyorum.Click += BtnKatiliyorum_Click;
            // 
            // btnVazgectim
            // 
            btnVazgectim.Location = new Point(420, 350);
            btnVazgectim.Name = "btnVazgectim";
            btnVazgectim.Size = new Size(180, 35);
            btnVazgectim.TabIndex = 4;
            btnVazgectim.Text = "Vazgeçtim";
            btnVazgectim.UseVisualStyleBackColor = true;
            btnVazgectim.Click += BtnVazgectim_Click;
            // 
            // KayitlarimFormu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(780, 405);
            Controls.Add(btnVazgectim);
            Controls.Add(btnKatiliyorum);
            Controls.Add(btnIptal);
            Controls.Add(lstKayitlar);
            Controls.Add(lblBaslik);
            Name = "KayitlarimFormu";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Kayıtlarım";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBaslik;
        private ListBox lstKayitlar;
        private Button btnIptal;
        private Button btnKatiliyorum;
        private Button btnVazgectim;
    }
}