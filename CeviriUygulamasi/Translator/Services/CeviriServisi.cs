using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Translator.Models;

namespace Translator.Services
{
    public class CeviriServisi
    {
        private static readonly HttpClient _httpClient = new HttpClient();

        private const string ApiAdresi = "https://api.mymemory.translated.net/get";

        public async Task<String> CeviriYapAsync(string metin, string kaynakDil, string hedefDil)
        {
            try
            {
                string dilCifti = $"{kaynakDil}|{hedefDil}";

                string url = $"{ApiAdresi}?q={Uri.EscapeDataString(metin)}" + $"&langpair={dilCifti}";

                HttpResponseMessage cevap = await _httpClient.GetAsync(url);
                cevap.EnsureSuccessStatusCode();

                string json = await cevap.Content.ReadAsStringAsync();

                CeviriCevabi? sonuc = JsonSerializer.Deserialize<CeviriCevabi>(json);

                if(sonuc == null) throw new Exception("API'den geçerli cevap alınamadı.");
                
                if(sonuc.ResponseStatus != 200) throw new Exception(sonuc.ResponseDetails ?? "Çeviri servisi hata verdi.");

                string? cevrilmisMetin = sonuc.ResponseData?.TranslatedText;

                if (string.IsNullOrWhiteSpace(cevrilmisMetin)) throw new Exception("Çeviri sonucu boş döndü.");

                return cevrilmisMetin;     
            }
            catch (HttpRequestException)
            {
                throw new Exception("İnternet bağlantısı veya çeviri servisi kontrol edilemedi.");
            }
            catch (TaskCanceledException)
            {
                throw new Exception("İstek zaman aşımına uğradı. Tekrar deneyin.");
            }
            catch (JsonException)
            {
                throw new Exception("API cevabı okunamadı.");
            }
        }
    }
}
