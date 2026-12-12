using System;
using System.Collections.Generic;
using System.Linq;
using System.Speech.Synthesis;
using System.Text;
using System.Threading.Tasks;

namespace Translator.Services
{
    public class SeslendirmeServisi : IDisposable
    {
        private readonly SpeechSynthesizer _sesMotoru;

        public SeslendirmeServisi()
        {
            _sesMotoru = new SpeechSynthesizer();

            _sesMotoru.Volume = 100;
            _sesMotoru.Rate = 0;
        }

        public void Seslendir (string metin, string dilKodu)
        {
            if (string.IsNullOrWhiteSpace(metin)) throw new Exception("Seslendirilecek metin bulunamadı.");
            
            _sesMotoru.SpeakAsyncCancelAll();

            var uygunSes = _sesMotoru.GetInstalledVoices().FirstOrDefault(x => x.Enabled && x.VoiceInfo.Culture.Name.StartsWith(dilKodu, StringComparison.OrdinalIgnoreCase));

            if (uygunSes == null) throw new Exception($"{dilKodu} dili için yüklü bir Windows sesi bulunamadı.");

            _sesMotoru.SelectVoice(uygunSes.VoiceInfo.Name);
            _sesMotoru.SpeakAsync(metin);
        }

        public void Durdur()
        {
            _sesMotoru.SpeakAsyncCancelAll();
        }

        public void Dispose()
        {
            _sesMotoru.Dispose();
        }
    }
}
