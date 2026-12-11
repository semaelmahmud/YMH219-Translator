namespace YMH219_Translator
{
    /// <summary>
    /// Çeviride kullanılabilecek bir dili temsil eder.
    /// Kod: API'ye gönderilen dil kodu (ör. "tr"), Ad: kullanıcıya gösterilen ad (ör. "Türkçe").
    /// </summary>
    public class Dil
    {
        public string Kod { get; }
        public string Ad { get; }

        public Dil(string kod, string ad)
        {
            Kod = kod;
            Ad = ad;
        }

        /// <summary>
        /// ComboBox bir nesneyi listelerken ToString() sonucunu gösterir.
        /// Bu yüzden ToString'i ezerek (override) listede dilin adının görünmesini sağlıyoruz.
        /// </summary>
        public override string ToString() => Ad;

        /// <summary>
        /// Uygulamanın menüsünde sunulan hazır dil listesi.
        /// </summary>
        public static IReadOnlyList<Dil> DesteklenenDiller { get; } = new List<Dil>
        {
            new Dil("tr", "Türkçe"),
            new Dil("en", "İngilizce"),
            new Dil("de", "Almanca"),
            new Dil("fr", "Fransızca"),
            new Dil("es", "İspanyolca"),
            new Dil("it", "İtalyanca"),
            new Dil("ru", "Rusça"),
            new Dil("ar", "Arapça"),
            new Dil("ja", "Japonca"),
            new Dil("zh-CN", "Çince")
        };
    }
}
