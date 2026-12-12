
namespace Translator
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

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
            btnDilleriDegistir = new Button();
            btnTemizle = new Button();
            btnSesliOku = new Button();
            lstGecmis = new ListBox();
            btnGecmisiKaydet = new Button();
            btnGecmisiTemizle = new Button();
            lblGecmisBaslik = new Label();
            SuspendLayout();
            // 
            // lblBaslik
            // 
            lblBaslik.AutoSize = true;
            lblBaslik.Font = new Font("Segoe UI", 23F, FontStyle.Bold);
            lblBaslik.ForeColor = Color.FromArgb(30, 55, 85);
            lblBaslik.Location = new Point(30, 20);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(217, 42);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "TRANSLATOR";
            // 
            // lblKaynakDil
            // 
            lblKaynakDil.AutoSize = true;
            lblKaynakDil.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblKaynakDil.Location = new Point(30, 85);
            lblKaynakDil.Name = "lblKaynakDil";
            lblKaynakDil.Size = new Size(80, 19);
            lblKaynakDil.TabIndex = 1;
            lblKaynakDil.Text = "Kaynak Dil";
            // 
            // cmbKaynakDil
            // 
            cmbKaynakDil.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKaynakDil.Font = new Font("Segoe UI", 11F);
            cmbKaynakDil.Location = new Point(30, 115);
            cmbKaynakDil.Name = "cmbKaynakDil";
            cmbKaynakDil.Size = new Size(490, 28);
            cmbKaynakDil.TabIndex = 2;
            // 
            // lblHedefDil
            // 
            lblHedefDil.AutoSize = true;
            lblHedefDil.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblHedefDil.Location = new Point(620, 85);
            lblHedefDil.Name = "lblHedefDil";
            lblHedefDil.Size = new Size(72, 19);
            lblHedefDil.TabIndex = 3;
            lblHedefDil.Text = "Hedef Dil";
            // 
            // cmbHedefDil
            // 
            cmbHedefDil.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbHedefDil.Font = new Font("Segoe UI", 11F);
            cmbHedefDil.Location = new Point(620, 115);
            cmbHedefDil.Name = "cmbHedefDil";
            cmbHedefDil.Size = new Size(490, 28);
            cmbHedefDil.TabIndex = 4;
            // 
            // lblGirdi
            // 
            lblGirdi.AutoSize = true;
            lblGirdi.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblGirdi.Location = new Point(30, 175);
            lblGirdi.Name = "lblGirdi";
            lblGirdi.Size = new Size(124, 20);
            lblGirdi.TabIndex = 6;
            lblGirdi.Text = "Çevrilecek Metin";
            // 
            // txtGirdi
            // 
            txtGirdi.BackColor = Color.White;
            txtGirdi.BorderStyle = BorderStyle.FixedSingle;
            txtGirdi.Font = new Font("Segoe UI", 12F);
            txtGirdi.ForeColor = Color.FromArgb(35, 45, 60);
            txtGirdi.Location = new Point(30, 210);
            txtGirdi.Multiline = true;
            txtGirdi.Name = "txtGirdi";
            txtGirdi.ScrollBars = ScrollBars.Vertical;
            txtGirdi.Size = new Size(520, 160);
            txtGirdi.TabIndex = 7;
            // 
            // btnCevir
            // 
            btnCevir.BackColor = Color.FromArgb(37, 99, 235);
            btnCevir.Cursor = Cursors.Hand;
            btnCevir.FlatAppearance.BorderSize = 0;
            btnCevir.FlatStyle = FlatStyle.Flat;
            btnCevir.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnCevir.ForeColor = Color.White;
            btnCevir.Location = new Point(400, 445);
            btnCevir.Name = "btnCevir";
            btnCevir.Size = new Size(350, 50);
            btnCevir.TabIndex = 10;
            btnCevir.Text = "ÇEVİR";
            btnCevir.UseVisualStyleBackColor = false;
            btnCevir.Click += btnCevir_Click;
            // 
            // lblSonucBaslik
            // 
            lblSonucBaslik.AutoSize = true;
            lblSonucBaslik.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblSonucBaslik.Location = new Point(590, 175);
            lblSonucBaslik.Name = "lblSonucBaslik";
            lblSonucBaslik.Size = new Size(103, 20);
            lblSonucBaslik.TabIndex = 8;
            lblSonucBaslik.Text = "Çeviri Sonucu";
            // 
            // txtSonuc
            // 
            txtSonuc.BackColor = Color.White;
            txtSonuc.BorderStyle = BorderStyle.FixedSingle;
            txtSonuc.Font = new Font("Segoe UI", 12F);
            txtSonuc.ForeColor = Color.FromArgb(35, 45, 60);
            txtSonuc.Location = new Point(590, 210);
            txtSonuc.Multiline = true;
            txtSonuc.Name = "txtSonuc";
            txtSonuc.ReadOnly = true;
            txtSonuc.ScrollBars = ScrollBars.Vertical;
            txtSonuc.Size = new Size(520, 160);
            txtSonuc.TabIndex = 9;
            // 
            // lblDurum
            // 
            lblDurum.AutoSize = true;
            lblDurum.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lblDurum.ForeColor = Color.FromArgb(65, 80, 100);
            lblDurum.Location = new Point(590, 675);
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(56, 25);
            lblDurum.TabIndex = 17;
            lblDurum.Text = "Hazır";
            // 
            // btnDilleriDegistir
            // 
            btnDilleriDegistir.BackColor = Color.FromArgb(71, 85, 105);
            btnDilleriDegistir.Cursor = Cursors.Hand;
            btnDilleriDegistir.FlatAppearance.BorderSize = 0;
            btnDilleriDegistir.FlatStyle = FlatStyle.Flat;
            btnDilleriDegistir.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            btnDilleriDegistir.ForeColor = Color.White;
            btnDilleriDegistir.Location = new Point(535, 112);
            btnDilleriDegistir.Name = "btnDilleriDegistir";
            btnDilleriDegistir.Size = new Size(65, 35);
            btnDilleriDegistir.TabIndex = 5;
            btnDilleriDegistir.Text = "⇄";
            btnDilleriDegistir.UseVisualStyleBackColor = false;
            btnDilleriDegistir.Click += btnDilleriDegistir_Click;
            // 
            // btnTemizle
            // 
            btnTemizle.BackColor = Color.FromArgb(100, 116, 139);
            btnTemizle.Cursor = Cursors.Hand;
            btnTemizle.FlatAppearance.BorderSize = 0;
            btnTemizle.FlatStyle = FlatStyle.Flat;
            btnTemizle.ForeColor = Color.White;
            btnTemizle.Location = new Point(30, 385);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(150, 40);
            btnTemizle.TabIndex = 11;
            btnTemizle.Text = "TEMİZLE";
            btnTemizle.UseVisualStyleBackColor = false;
            btnTemizle.Click += btnTemizle_Click;
            // 
            // btnSesliOku
            // 
            btnSesliOku.BackColor = Color.FromArgb(16, 145, 120);
            btnSesliOku.Cursor = Cursors.Hand;
            btnSesliOku.FlatAppearance.BorderSize = 0;
            btnSesliOku.FlatStyle = FlatStyle.Flat;
            btnSesliOku.ForeColor = Color.White;
            btnSesliOku.Location = new Point(590, 385);
            btnSesliOku.Name = "btnSesliOku";
            btnSesliOku.Size = new Size(180, 40);
            btnSesliOku.TabIndex = 12;
            btnSesliOku.Text = "SESLİ OKU";
            btnSesliOku.UseVisualStyleBackColor = false;
            btnSesliOku.Click += btnSesliOku_Click;
            // 
            // lstGecmis
            // 
            lstGecmis.BackColor = Color.White;
            lstGecmis.BorderStyle = BorderStyle.FixedSingle;
            lstGecmis.Font = new Font("Segoe UI", 9.5F);
            lstGecmis.ForeColor = Color.FromArgb(40, 55, 75);
            lstGecmis.FormattingEnabled = true;
            lstGecmis.ItemHeight = 17;
            lstGecmis.Location = new Point(30, 550);
            lstGecmis.Name = "lstGecmis";
            lstGecmis.Size = new Size(1080, 87);
            lstGecmis.TabIndex = 14;
            lstGecmis.SelectedIndexChanged += lstGecmis_SelectedIndexChanged;
            // 
            // btnGecmisiKaydet
            // 
            btnGecmisiKaydet.BackColor = Color.FromArgb(37, 99, 235);
            btnGecmisiKaydet.Cursor = Cursors.Hand;
            btnGecmisiKaydet.FlatAppearance.BorderSize = 0;
            btnGecmisiKaydet.FlatStyle = FlatStyle.Flat;
            btnGecmisiKaydet.ForeColor = Color.White;
            btnGecmisiKaydet.Location = new Point(30, 665);
            btnGecmisiKaydet.Name = "btnGecmisiKaydet";
            btnGecmisiKaydet.Size = new Size(200, 40);
            btnGecmisiKaydet.TabIndex = 15;
            btnGecmisiKaydet.Text = "GEÇMİŞİ KAYDET";
            btnGecmisiKaydet.UseVisualStyleBackColor = false;
            btnGecmisiKaydet.Click += btnGecmisiKaydet_Click;
            // 
            // btnGecmisiTemizle
            // 
            btnGecmisiTemizle.BackColor = Color.FromArgb(190, 60, 60);
            btnGecmisiTemizle.Cursor = Cursors.Hand;
            btnGecmisiTemizle.FlatAppearance.BorderSize = 0;
            btnGecmisiTemizle.FlatStyle = FlatStyle.Flat;
            btnGecmisiTemizle.ForeColor = Color.White;
            btnGecmisiTemizle.Location = new Point(250, 665);
            btnGecmisiTemizle.Name = "btnGecmisiTemizle";
            btnGecmisiTemizle.Size = new Size(200, 40);
            btnGecmisiTemizle.TabIndex = 16;
            btnGecmisiTemizle.Text = "GEÇMİŞİ TEMİZLE";
            btnGecmisiTemizle.UseVisualStyleBackColor = false;
            btnGecmisiTemizle.Click += btnGecmisiTemizle_Click;
            // 
            // lblGecmisBaslik
            // 
            lblGecmisBaslik.AutoSize = true;
            lblGecmisBaslik.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblGecmisBaslik.Location = new Point(30, 515);
            lblGecmisBaslik.Name = "lblGecmisBaslik";
            lblGecmisBaslik.Size = new Size(107, 20);
            lblGecmisBaslik.TabIndex = 13;
            lblGecmisBaslik.Text = "Çeviri Geçmişi";
            // 
            // Form1
            // 
            AcceptButton = btnCevir;
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(240, 244, 249);
            ClientSize = new Size(1150, 760);
            Controls.Add(lblBaslik);
            Controls.Add(lblKaynakDil);
            Controls.Add(cmbKaynakDil);
            Controls.Add(lblHedefDil);
            Controls.Add(cmbHedefDil);
            Controls.Add(btnDilleriDegistir);
            Controls.Add(lblGirdi);
            Controls.Add(txtGirdi);
            Controls.Add(lblSonucBaslik);
            Controls.Add(txtSonuc);
            Controls.Add(btnCevir);
            Controls.Add(btnTemizle);
            Controls.Add(btnSesliOku);
            Controls.Add(lblGecmisBaslik);
            Controls.Add(lstGecmis);
            Controls.Add(btnGecmisiKaydet);
            Controls.Add(btnGecmisiTemizle);
            Controls.Add(lblDurum);
            Font = new Font("Segoe UI", 10F);
            MinimumSize = new Size(950, 650);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Yusuf HEX Çeviri Uygulaması";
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
        private Button btnDilleriDegistir;
        private Button btnTemizle;
        private Button btnSesliOku;
        private ListBox lstGecmis;
        private Button btnGecmisiKaydet;
        private Button btnGecmisiTemizle;
        private Label lblGecmisBaslik;
    }
}
