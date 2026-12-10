using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Translator.Models
{
    public class DilSecenegi
    {
        public string Ad {  get; set; }
        public string Kod { get; set; }

        public DilSecenegi(string ad, string kod)
        {
            Ad = ad;
            Kod = kod;
        }
    }
}
