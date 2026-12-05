namespace odev2
{
    partial class Form1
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
            cmbHayvanTuru = new ComboBox();
            txtHayvanAdi = new TextBox();
            btnHayvanEkle = new Button();
            lstHayvanlar = new ListBox();
            btnSesCikar = new Button();
            btnTumunuCal = new Button();
            lstLoglar = new ListBox();
            label1 = new Label();
            label2 = new Label();
            SuspendLayout();
            // 
            // cmbHayvanTuru
            // 
            cmbHayvanTuru.FormattingEnabled = true;
            cmbHayvanTuru.Items.AddRange(new object[] { "Kopek", "Kedi", "Ordek" });
            cmbHayvanTuru.Location = new Point(95, 33);
            cmbHayvanTuru.Name = "cmbHayvanTuru";
            cmbHayvanTuru.Size = new Size(151, 28);
            cmbHayvanTuru.TabIndex = 0;
            // 
            // txtHayvanAdi
            // 
            txtHayvanAdi.Location = new Point(95, 72);
            txtHayvanAdi.Name = "txtHayvanAdi";
            txtHayvanAdi.Size = new Size(125, 27);
            txtHayvanAdi.TabIndex = 1;
            // 
            // btnHayvanEkle
            // 
            btnHayvanEkle.Location = new Point(90, 278);
            btnHayvanEkle.Name = "btnHayvanEkle";
            btnHayvanEkle.Size = new Size(130, 49);
            btnHayvanEkle.TabIndex = 2;
            btnHayvanEkle.Text = "HayvanEkle";
            btnHayvanEkle.UseVisualStyleBackColor = true;
            btnHayvanEkle.Click += btnHayvanEkle_Click;
            // 
            // lstHayvanlar
            // 
            lstHayvanlar.FormattingEnabled = true;
            lstHayvanlar.Location = new Point(95, 118);
            lstHayvanlar.Name = "lstHayvanlar";
            lstHayvanlar.Size = new Size(212, 124);
            lstHayvanlar.TabIndex = 3;
            // 
            // btnSesCikar
            // 
            btnSesCikar.Location = new Point(226, 278);
            btnSesCikar.Name = "btnSesCikar";
            btnSesCikar.Size = new Size(129, 49);
            btnSesCikar.TabIndex = 4;
            btnSesCikar.Text = "SesCikar";
            btnSesCikar.UseVisualStyleBackColor = true;
            btnSesCikar.Click += btnSesCikar_Click;
            // 
            // btnTumunuCal
            // 
            btnTumunuCal.Location = new Point(361, 278);
            btnTumunuCal.Name = "btnTumunuCal";
            btnTumunuCal.Size = new Size(119, 49);
            btnTumunuCal.TabIndex = 5;
            btnTumunuCal.Text = "TumunuCal";
            btnTumunuCal.UseVisualStyleBackColor = true;
            btnTumunuCal.Click += btnTumunuCal_Click;
            // 
            // lstLoglar
            // 
            lstLoglar.FormattingEnabled = true;
            lstLoglar.Location = new Point(361, 118);
            lstLoglar.Name = "lstLoglar";
            lstLoglar.Size = new Size(235, 124);
            lstLoglar.TabIndex = 6;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(25, 41);
            label1.Name = "label1";
            label1.Size = new Size(30, 20);
            label1.TabIndex = 7;
            label1.Text = "Tur";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(25, 75);
            label2.Name = "label2";
            label2.Size = new Size(36, 20);
            label2.TabIndex = 8;
            label2.Text = "İsim";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(lstLoglar);
            Controls.Add(btnTumunuCal);
            Controls.Add(btnSesCikar);
            Controls.Add(lstHayvanlar);
            Controls.Add(btnHayvanEkle);
            Controls.Add(txtHayvanAdi);
            Controls.Add(cmbHayvanTuru);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbHayvanTuru;
        private TextBox txtHayvanAdi;
        private Button btnHayvanEkle;
        private ListBox lstHayvanlar;
        private Button btnSesCikar;
        private Button btnTumunuCal;
        private ListBox lstLoglar;
        private Label label1;
        private Label label2;
    }
}
