namespace YMH219_Translator
{
    /// <summary>
    /// Çeviri servisinden kaynaklanan, kullanıcıya gösterilebilecek hataları temsil eder.
    /// Kendi istisna (exception) sınıfımızı yazarak servis hatalarını
    /// ağ hatalarından (HttpRequestException) ayırt edebiliyoruz.
    /// </summary>
    public class CeviriHatasi : Exception
    {
        public CeviriHatasi(string mesaj) : base(mesaj)
        {
        }

        public CeviriHatasi(string mesaj, Exception icHata) : base(mesaj, icHata)
        {
        }
    }
}
