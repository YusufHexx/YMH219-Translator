using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Translator.Models
{
    public class CeviriCevabi
    {
        [JsonPropertyName("responseStatus")]
        public int ResponseStatus { get; set; }

        [JsonPropertyName("responseDetails")]
        public string? ResponseDetails {  get; set; }

        [JsonPropertyName("responseData")]

        public CeviriVerisi? ResponseData { get; set; }
    }

    public class CeviriVerisi
    {
        [JsonPropertyName("translatedText")]
        public string? TranslatedText { get; set; }
    }
}
