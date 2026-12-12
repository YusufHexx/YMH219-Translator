using Translator.Models;
using Translator.Services;

namespace Translator
{
    public partial class Form1 : Form
    {

        private readonly CeviriServisi _ceviriServisi;
        private readonly GecmisServisi _gecmisServisi;
        private readonly SeslendirmeServisi _seslendirmeServisi;

        public Form1()
        {
            InitializeComponent();

            _ceviriServisi = new CeviriServisi();
            _gecmisServisi = new GecmisServisi();
            _seslendirmeServisi = new SeslendirmeServisi();

            DilleriYukle();

        }
        //ComboBox'lara dilleri yükle
        private void DilleriYukle()
        {
            List<DilSecenegi> diller = new List<DilSecenegi>()
            {
                 new DilSecenegi("Türkçe", "tr"),
                new DilSecenegi("İngilizce", "en"),
                new DilSecenegi("Almanca", "de"),
                new DilSecenegi("Fransızca", "fr"),
                new DilSecenegi("İspanyolca", "es"),
                new DilSecenegi("İtalyanca", "it"),
                new DilSecenegi("Arapça", "ar"),
                new DilSecenegi("Rusça", "ru"),
                new DilSecenegi("Japonca", "ja"),
                new DilSecenegi("Çince", "zh-CN"),
                new DilSecenegi("Portekizce", "pt"),
                new DilSecenegi("Hollandaca", "nl"),
                new DilSecenegi("Korece", "ko"),
                new DilSecenegi("Lehçe", "pl"),
                new DilSecenegi("Yunanca", "el"),
                new DilSecenegi("İsveççe", "sv")
            };

            cmbKaynakDil.DataSource = new List<DilSecenegi>(diller);
            cmbKaynakDil.DisplayMember = "Ad";
            cmbKaynakDil.ValueMember = "Kod";

            cmbHedefDil.DataSource = new List<DilSecenegi>(diller);
            cmbHedefDil.DisplayMember = "Ad";
            cmbHedefDil.ValueMember = "Kod";

            cmbKaynakDil.SelectedValue = "tr";
            cmbHedefDil.SelectedValue = "en";
        }

        private async void btnCevir_Click(object? sender, EventArgs e)
        {
            string metin = txtGirdi.Text.Trim();

            //txtGirdi textbox u dolu mu boş mu.
            if (string.IsNullOrWhiteSpace(metin))
            {
                MessageBox.Show("Lütfen çevrilecek bir metin girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string kaynakDil = cmbKaynakDil.SelectedValue?.ToString() ?? "";

            string hedefDil = cmbHedefDil.SelectedValue?.ToString() ?? "";

            if (kaynakDil == hedefDil)
            {
                MessageBox.Show("Kaynak dil ve hedef dil aynı olamaz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DilSecenegi? kaynak =
                cmbKaynakDil.SelectedItem as DilSecenegi;

            DilSecenegi? hedef =
                cmbHedefDil.SelectedItem as DilSecenegi;

            try
            {
                //İşlem sırasında buton tıklanmasın ve çevrildiğini yazsın.
                btnCevir.Enabled = false;
                btnCevir.Text = "Çevriliyor...";
                lblDurum.Text = "Çeviri işlemi devam ediyor...";
                txtSonuc.Clear();

                string sonuc = await _ceviriServisi.CeviriYapAsync(metin, kaynakDil, hedefDil);

                txtSonuc.Text = sonuc;

                CeviriKaydi yeniKayit = new CeviriKaydi()
                {
                    KaynakDil = kaynak?.Ad ?? "",
                    HedefDil = hedef?.Ad ?? "",
                    KaynakDilKodu = kaynakDil,
                    HedefDilKodu = hedefDil,
                    GirilenMetin = metin,
                    CevrilenMetin = sonuc,
                    Tarih = DateTime.Now
                };

                try
                {
                    _gecmisServisi.KayitEkle(yeniKayit);
                    GecmisiGoster();

                    lblDurum.Text = "Çeviri tamamlandı ve geçmişe kaydedildi.";
                }
                catch (Exception ex)
                {
                    lblDurum.Text = "Çeviri tamamlandı, geçmiş kaydedilemedi.";

                    MessageBox.Show("Çeviri başarılı ancak geçmiş kaydedilemedi.\n" + ex.Message, "Kayıt Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                lblDurum.Text = "Çeviri başarısız.";

                MessageBox.Show(ex.Message, "Çeviri Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnCevir.Enabled = true;
                btnCevir.Text = "Çevir";
            }
        }

        private void GecmisiGoster()
        {
            lstGecmis.Items.Clear();

            foreach (CeviriKaydi kayit in _gecmisServisi.KayitlariGetir())
                  lstGecmis.Items.Add(kayit);
            
        }

        private void btnDilleriDegistir_Click(object? sender, EventArgs e)
        {
            string kaynak = cmbKaynakDil.SelectedValue?.ToString() ?? "";

            string hedef = cmbHedefDil.SelectedValue?.ToString() ?? "";

            string girisMetni = txtGirdi.Text;
            string sonucMetni = txtSonuc.Text;

            cmbKaynakDil.SelectedValue = hedef;
            cmbHedefDil.SelectedValue = kaynak;

            txtGirdi.Text = sonucMetni;
            txtSonuc.Text = girisMetni;

            lblDurum.Text = "Diller değiştirildi.";
        }

        private void btnTemizle_Click(object? sender, EventArgs e)
        {
            txtGirdi.Clear();
            txtSonuc.Clear();

            lstGecmis.ClearSelected();

            lblDurum.Text = "Metin alanları temizlendi.";
        }

        private void btnSesliOku_Click(object? sender, EventArgs e)
        {
            try
            {
                string metin = txtSonuc.Text.Trim();

                string dilKodu = cmbHedefDil.SelectedValue?.ToString() ?? "";

                if (string.IsNullOrWhiteSpace(metin))
                {
                    MessageBox.Show("Önce bir çeviri yapmalısınız.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                    return;
                }

                _seslendirmeServisi.Seslendir(metin, dilKodu);

                lblDurum.Text = "Seslendirme başlatıldı.";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Seslendirme Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        
        private void btnGecmisiKaydet_Click(object? sender, EventArgs e)
        {
            if (lstGecmis.Items.Count == 0)
            {
                MessageBox.Show("Kaydedilecek çeviri geçmişi bulunmuyor.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog kaydet = new SaveFileDialog())
            {
                kaydet.Title = "Çeviri Geçmişini Kaydet";
                kaydet.Filter = "JSON Dosyası (*.json)|*.json";
                kaydet.FileName = "CeviriGecmisi.json";

                if (kaydet.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        _gecmisServisi.DisariAktar(kaydet.FileName);

                        MessageBox.Show("Çeviri geçmişi başarıyla kaydedildi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        lblDurum.Text = "Geçmiş dışarı aktarıldı.";
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Dosya kaydedilemedi: " + ex.Message, "Kayıt Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnGecmisiTemizle_Click(object? sender, EventArgs e)
        {
            DialogResult cevap = MessageBox.Show("Bütün çeviri geçmişini silmek istiyor musunuz?", "Geçmişi Temizle", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (cevap == DialogResult.Yes)
            {
                try
                {
                    _gecmisServisi.GecmisiTemizle();

                    GecmisiGoster();

                    lblDurum.Text = "Çeviri geçmişi temizlendi.";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Geçmiş silinemedi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        
        private void lstGecmis_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (lstGecmis.SelectedItem is CeviriKaydi kayit)
            {
                txtGirdi.Text = kayit.GirilenMetin;
                txtSonuc.Text = kayit.CevrilenMetin;

                cmbKaynakDil.SelectedValue = kayit.KaynakDilKodu;

                cmbHedefDil.SelectedValue = kayit.HedefDilKodu;

                lblDurum.Text = "Geçmiş kaydı yüklendi.";
            }
        }

        //Ses motorunu bellekten silmek için ekledim
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _seslendirmeServisi.Dispose();

            base.OnFormClosed(e);
        }
    }
}
