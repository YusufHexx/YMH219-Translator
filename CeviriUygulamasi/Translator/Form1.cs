using Translator.Models;
using Translator.Services;

namespace Translator
{
    public partial class Form1 : Form
    {

        private readonly CeviriServisi _ceviriServisi;
        public Form1()
        {
            InitializeComponent();

            _ceviriServisi = new CeviriServisi();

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
                new DilSecenegi("Rusça", "ru")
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

            if(kaynakDil == hedefDil)
            {
                MessageBox.Show("Kaynak dil ve hedef dil aynı olamaz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                //İşlem sırasında buton tıklanmasın ve çevrildiğini yazsın.
                btnCevir.Enabled = false;
                btnCevir.Text = "Çevriliyor...";
                lblDurum.Text = "Çeviri işlemi devam ediyor...";
                txtSonuc.Clear();

                string sonuc = await _ceviriServisi.CeviriYapAsync(metin, kaynakDil, hedefDil);

                txtSonuc.Text = sonuc;
                lblDurum.Text = "Çeviri başarıyla tamamlandı.";
            }
            catch(Exception ex)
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
    }
}
