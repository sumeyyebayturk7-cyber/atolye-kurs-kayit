namespace AtolyeKursKayit.UI
{
    partial class YoklamaFormu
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
            cmbKurs = new ComboBox();
            lstKatilimcilar = new ListBox();
            btnGeldi = new Button();
            btnGelmedi = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(25, 29);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(50, 25);
            label1.TabIndex = 0;
            label1.Text = "Kurs:";
            // 
            // cmbKurs
            // 
            cmbKurs.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKurs.FormattingEnabled = true;
            cmbKurs.Location = new Point(100, 25);
            cmbKurs.Margin = new Padding(4, 4, 4, 4);
            cmbKurs.Name = "cmbKurs";
            cmbKurs.Size = new Size(624, 33);
            cmbKurs.TabIndex = 1;
            cmbKurs.SelectedIndexChanged += CmbKurs_SelectedIndexChanged;
            // 
            // lstKatilimcilar
            // 
            lstKatilimcilar.FormattingEnabled = true;
            lstKatilimcilar.Location = new Point(25, 81);
            lstKatilimcilar.Margin = new Padding(4, 4, 4, 4);
            lstKatilimcilar.Name = "lstKatilimcilar";
            lstKatilimcilar.Size = new Size(699, 354);
            lstKatilimcilar.TabIndex = 2;
            // 
            // btnGeldi
            // 
            btnGeldi.Location = new Point(750, 81);
            btnGeldi.Margin = new Padding(4, 4, 4, 4);
            btnGeldi.Name = "btnGeldi";
            btnGeldi.Size = new Size(175, 44);
            btnGeldi.TabIndex = 3;
            btnGeldi.Text = "Geldi";
            btnGeldi.UseVisualStyleBackColor = true;
            btnGeldi.Click += BtnGeldi_Click;
            // 
            // btnGelmedi
            // 
            btnGelmedi.Location = new Point(750, 138);
            btnGelmedi.Margin = new Padding(4, 4, 4, 4);
            btnGelmedi.Name = "btnGelmedi";
            btnGelmedi.Size = new Size(175, 44);
            btnGelmedi.TabIndex = 4;
            btnGelmedi.Text = "Gelmedi";
            btnGelmedi.UseVisualStyleBackColor = true;
            btnGelmedi.Click += BtnGelmedi_Click;
            // 
            // YoklamaFormu
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(950, 462);
            Controls.Add(btnGelmedi);
            Controls.Add(btnGeldi);
            Controls.Add(lstKatilimcilar);
            Controls.Add(cmbKurs);
            Controls.Add(label1);
            Margin = new Padding(4, 4, 4, 4);
            Name = "YoklamaFormu";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Yoklama";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ComboBox cmbKurs;
        private ListBox lstKatilimcilar;
        private Button btnGeldi;
        private Button btnGelmedi;
    }
}