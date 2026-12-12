namespace Translator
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
            lblBaslik = new Label();
            lblKaynakDil = new Label();
            cmbKaynakDil = new ComboBox();
            lblHedefDil = new Label();
            cmbHedefDil = new ComboBox();
            lblGirdi = new Label();
            txtGirdi = new TextBox();
            btnCevir = new Button();
            lblSonucBaslik = new Label();
            txtSonuc = new TextBox();
            lblDurum = new Label();
            SuspendLayout();
            // 
            // lblBaslik
            // 
            lblBaslik.AutoSize = true;
            lblBaslik.Location = new Point(41, 17);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(117, 15);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "ÇEVİRİ UYGULAMASI";
            // 
            // lblKaynakDil
            // 
            lblKaynakDil.AutoSize = true;
            lblKaynakDil.Location = new Point(207, 44);
            lblKaynakDil.Name = "lblKaynakDil";
            lblKaynakDil.Size = new Size(62, 15);
            lblKaynakDil.TabIndex = 1;
            lblKaynakDil.Text = "Kaynak Dil";
            // 
            // cmbKaynakDil
            // 
            cmbKaynakDil.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKaynakDil.FormattingEnabled = true;
            cmbKaynakDil.Location = new Point(207, 75);
            cmbKaynakDil.Name = "cmbKaynakDil";
            cmbKaynakDil.Size = new Size(121, 23);
            cmbKaynakDil.TabIndex = 2;
            // 
            // lblHedefDil
            // 
            lblHedefDil.AutoSize = true;
            lblHedefDil.Location = new Point(42, 44);
            lblHedefDil.Name = "lblHedefDil";
            lblHedefDil.Size = new Size(56, 15);
            lblHedefDil.TabIndex = 3;
            lblHedefDil.Text = "Hedef Dil";
            // 
            // cmbHedefDil
            // 
            cmbHedefDil.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbHedefDil.FormattingEnabled = true;
            cmbHedefDil.Location = new Point(42, 75);
            cmbHedefDil.Name = "cmbHedefDil";
            cmbHedefDil.Size = new Size(121, 23);
            cmbHedefDil.TabIndex = 4;
            // 
            // lblGirdi
            // 
            lblGirdi.AutoSize = true;
            lblGirdi.Location = new Point(44, 119);
            lblGirdi.Name = "lblGirdi";
            lblGirdi.Size = new Size(95, 15);
            lblGirdi.TabIndex = 5;
            lblGirdi.Text = "Çevrilecek Metin";
            // 
            // txtGirdi
            // 
            txtGirdi.Location = new Point(39, 158);
            txtGirdi.Multiline = true;
            txtGirdi.Name = "txtGirdi";
            txtGirdi.ScrollBars = ScrollBars.Vertical;
            txtGirdi.Size = new Size(416, 101);
            txtGirdi.TabIndex = 6;
            // 
            // btnCevir
            // 
            btnCevir.Location = new Point(41, 277);
            btnCevir.Name = "btnCevir";
            btnCevir.Size = new Size(75, 23);
            btnCevir.TabIndex = 7;
            btnCevir.Text = "ÇEVİR";
            btnCevir.UseVisualStyleBackColor = true;
            btnCevir.Click += btnCevir_Click;
            // 
            // lblSonucBaslik
            // 
            lblSonucBaslik.AutoSize = true;
            lblSonucBaslik.Location = new Point(42, 303);
            lblSonucBaslik.Name = "lblSonucBaslik";
            lblSonucBaslik.Size = new Size(80, 15);
            lblSonucBaslik.TabIndex = 8;
            lblSonucBaslik.Text = "Çeviri Sonucu";
            // 
            // txtSonuc
            // 
            txtSonuc.Location = new Point(39, 329);
            txtSonuc.Multiline = true;
            txtSonuc.Name = "txtSonuc";
            txtSonuc.ScrollBars = ScrollBars.Vertical;
            txtSonuc.Size = new Size(418, 102);
            txtSonuc.TabIndex = 9;
            // 
            // lblDurum
            // 
            lblDurum.AutoSize = true;
            lblDurum.Location = new Point(44, 451);
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(34, 15);
            lblDurum.TabIndex = 10;
            lblDurum.Text = "Hazır";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(501, 494);
            Controls.Add(lblDurum);
            Controls.Add(txtSonuc);
            Controls.Add(lblSonucBaslik);
            Controls.Add(btnCevir);
            Controls.Add(txtGirdi);
            Controls.Add(lblGirdi);
            Controls.Add(cmbHedefDil);
            Controls.Add(lblHedefDil);
            Controls.Add(cmbKaynakDil);
            Controls.Add(lblKaynakDil);
            Controls.Add(lblBaslik);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBaslik;
        private Label lblKaynakDil;
        private ComboBox cmbKaynakDil;
        private Label lblHedefDil;
        private ComboBox cmbHedefDil;
        private Label lblGirdi;
        private TextBox txtGirdi;
        private Button btnCevir;
        private Label lblSonucBaslik;
        private TextBox txtSonuc;
        private Label lblDurum;
    }
}
