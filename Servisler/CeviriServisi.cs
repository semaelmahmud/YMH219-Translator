using System.Net;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace YMH219_Translator
{
    /// <summary>
    /// MyMemory çeviri API'si ile konuşan sınıf.
    /// Form bu sınıfın içinde ne olduğunu bilmez; sadece CevirAsync metodunu çağırır (kapsülleme).
    /// MyMemory ücretsizdir ve API anahtarı gerektirmez.
    /// </summary>
    public class CeviriServisi
    {
        private const string ApiAdresi = "https://api.mymemory.translated.net/get";

        /// <summary>
        /// HttpClient her istekte yeniden oluşturulmamalı; tek bir örnek tüm uygulama boyunca paylaşılır.
        /// Timeout: servis 15 saniye içinde cevap vermezse istek iptal edilir.
        /// </summary>
        private static readonly HttpClient httpClient = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(15)
        };

        /// <summary>
        /// MyMemory bazen "responseStatus" değerini sayı (200), bazen metin ("403") olarak gönderiyor.
        /// AllowReadingFromString ile iki durumda da int olarak okuyabiliyoruz.
        /// </summary>
        private static readonly JsonSerializerOptions jsonAyarlari = new JsonSerializerOptions
        {
            NumberHandling = JsonNumberHandling.AllowReadingFromString
        };

        /// <summary>
        /// Metni kaynak dilden hedef dile çevirir.
        /// async/await sayesinde istek sürerken arayüz donmaz.
        /// </summary>
        /// <exception cref="HttpRequestException">İnternet yoksa veya servise ulaşılamazsa.</exception>
        /// <exception cref="TaskCanceledException">Servis zamanında cevap vermezse.</exception>
        /// <exception cref="CeviriHatasi">Servis çeviriyi yapamazsa veya cevap anlaşılamazsa.</exception>
        public async Task<string> CevirAsync(string metin, Dil kaynakDil, Dil hedefDil)
        {
            if (string.IsNullOrWhiteSpace(metin))
            {
                throw new ArgumentException("Çevrilecek metin boş olamaz.", nameof(metin));
            }

            // Örnek adres: https://api.mymemory.translated.net/get?q=Hello&langpair=en|tr
            // EscapeDataString, boşluk ve Türkçe karakterleri adreste güvenle taşınacak biçime çevirir.
            string dilCifti = $"{kaynakDil.Kod}|{hedefDil.Kod}";
            string adres = $"{ApiAdresi}?q={Uri.EscapeDataString(metin)}&langpair={Uri.EscapeDataString(dilCifti)}";

            using HttpResponseMessage cevap = await httpClient.GetAsync(adres);

            if (!cevap.IsSuccessStatusCode)
            {
                throw new CeviriHatasi($"Çeviri servisi hata döndürdü (HTTP {(int)cevap.StatusCode}).");
            }

            string json = await cevap.Content.ReadAsStringAsync();
            return CevaptanCeviriyiAl(json);
        }

        /// <summary>
        /// Servisten gelen JSON metnini nesneye çevirir ve çeviriyi döndürür.
        /// </summary>
        private static string CevaptanCeviriyiAl(string json)
        {
            MyMemoryCevap? sonuc;
            try
            {
                sonuc = JsonSerializer.Deserialize<MyMemoryCevap>(json, jsonAyarlari);
            }
            catch (JsonException ex)
            {
                throw new CeviriHatasi("Servisten gelen cevap anlaşılamadı.", ex);
            }

            string? ceviri = sonuc?.ResponseData?.TranslatedText;

            if (sonuc == null || sonuc.ResponseStatus != 200)
            {
                // Hata durumunda MyMemory hata açıklamasını translatedText alanına yazar.
                string detay = string.IsNullOrWhiteSpace(ceviri) ? "bilinmeyen hata" : ceviri;
                throw new CeviriHatasi($"Servis çeviriyi yapamadı: {detay}");
            }

            if (string.IsNullOrWhiteSpace(ceviri))
            {
                throw new CeviriHatasi("Servis boş bir çeviri döndürdü.");
            }

            // Servis bazı karakterleri HTML kodu olarak gönderebiliyor (ör. &#39; yerine ').
            return WebUtility.HtmlDecode(ceviri);
        }
    }
}
