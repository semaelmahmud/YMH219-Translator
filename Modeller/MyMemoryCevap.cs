using System.Text.Json.Serialization;

namespace YMH219_Translator
{
    /// <summary>
    /// MyMemory API'sinin döndürdüğü JSON cevabının C# karşılığı.
    /// Örnek cevap:
    /// { "responseData": { "translatedText": "Merhaba" }, "responseStatus": 200 }
    /// JSON'daki diğer alanlara ihtiyacımız olmadığı için onları tanımlamadık; çözümleyici onları yok sayar.
    /// </summary>
    public class MyMemoryCevap
    {
        [JsonPropertyName("responseData")]
        public MyMemoryCeviriVerisi? ResponseData { get; set; }

        /// <summary>200 ise çeviri başarılıdır; diğer değerler bir hata olduğunu gösterir.</summary>
        [JsonPropertyName("responseStatus")]
        public int ResponseStatus { get; set; }
    }

    /// <summary>
    /// Cevabın içindeki "responseData" nesnesi.
    /// </summary>
    public class MyMemoryCeviriVerisi
    {
        [JsonPropertyName("translatedText")]
        public string? TranslatedText { get; set; }
    }
}
