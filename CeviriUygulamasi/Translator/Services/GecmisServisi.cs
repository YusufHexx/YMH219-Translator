using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Translator.Models;

namespace Translator.Services
{
    internal class GecmisServisi
    {
        private readonly string _dosyaYolu;

        private readonly List<CeviriKaydi> _kayitlar;

        public GecmisServisi()
        {
            string klasor = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Translator");

            Directory.CreateDirectory(klasor);

            _dosyaYolu = Path.Combine(klasor, "CeviriGecmisi.json");

            _kayitlar = GecmisiYukle();
        }

        public List<CeviriKaydi> KayitlariGetir()
        {
            return _kayitlar.OrderByDescending(x => x.Tarih).ToList();
        }

        public void KayitEkle(CeviriKaydi kayit)
        {
            _kayitlar.Add(kayit);
            DosyayaKaydet();
        }

        public void GecmisiTemizle()
        {
            _kayitlar.Clear();
            DosyayaKaydet();
        }
       
        private List<CeviriKaydi> GecmisiYukle()
        {
            try
            {
                if (!File.Exists(_dosyaYolu)) return new List<CeviriKaydi>();

                string json = File.ReadAllText(_dosyaYolu);

                return JsonSerializer.Deserialize<List<CeviriKaydi>>(json) ?? new List<CeviriKaydi>();
            }
            catch
            {
                return new List<CeviriKaydi>();
            }
        }

        private void DosyayaKaydet()
        {
            string json = JsonSerializer.Serialize(_kayitlar, new JsonSerializerOptions { WriteIndented = true });

            File.WriteAllText(_dosyaYolu, json);
        }

        public void DisariAktar(string dosyaYolu)
        {
            string json = JsonSerializer.Serialize(KayitlariGetir(), new JsonSerializerOptions { WriteIndented = true });

            File.WriteAllText(dosyaYolu, json);
        }
    }
}
