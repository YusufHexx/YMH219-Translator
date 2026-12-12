using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Translator.Models
{
    public class CeviriKaydi
    {
        public string KaynakDil { get; set; } = "";
        public string HedefDil { get; set; } = "";

        public string KaynakDilKodu { get; set; } = "";
        public string HedefDilKodu { get; set; } = "";

        public string GirilenMetin { get; set; } = "";
        public string CevrilenMetin { get; set; } = "";

        public DateTime Tarih { get; set; } = DateTime.Now;

        public override string ToString()
        {
            return $"{Tarih:dd.MM.yyyy HH:mm} | " + $"{KaynakDil} > {HedefDil} | " + $"{GirilenMetin}";
        }
    }
}
