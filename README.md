# YMH219-Translator — Çok Dilli Sözlük ve Çeviri Uygulaması

Kullanıcının girdiği metni seçtiği dile çeviren bir Windows Forms uygulaması. Uygulama, **MyMemory** çeviri web servisine (API) `HttpClient` ile asenkron istek gönderir ve servisten dönen JSON cevabını çözümleyerek çeviriyi ekranda gösterir.

> Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevi.

## Kullanılan Teknolojiler

- C# / .NET 10
- Windows Forms
- `System.Net.Http.HttpClient`: web API çağrısı
- `async` / `await`: arayüzü dondurmadan istek gönderme
- `System.Text.Json`: JSON cevabını çözümleme (.NET'in içinde gelir)
- Ek NuGet paketi **kullanılmamıştır**.

### Kullanılan API

[MyMemory Translation API](https://mymemory.translated.net/doc/spec.php). Ücretsizdir ve **API anahtarı gerektirmez**, bu yüzden depoda gizli bir anahtar bulunmaz.

Örnek istek:

```
https://api.mymemory.translated.net/get?q=Hello&langpair=en|tr
```

## Kurulum ve Çalıştırma

1. Gereksinimler: Windows, Visual Studio 2026 (".NET masaüstü geliştirme" iş yükü) ve .NET 10 SDK.
2. Depoyu klonlayın:
   ```bash
   git clone https://github.com/semaelmahmud/YMH219-Translator.git
   ```
3. `YMH219-Translator.slnx` dosyasını Visual Studio ile açın.
4. **F5** ile derleyip çalıştırın.
5. Uygulama çalışırken internet bağlantısı gereklidir.

## Temel Özellikler

- Hazır dil listesinden (Türkçe, İngilizce, Almanca, Fransızca, İspanyolca, İtalyanca, Rusça, Arapça, Japonca, Çince) kaynak ve hedef dil seçimi
- Çok satırlı metin girişi; **Enter** tuşu veya **Çevir** düğmesiyle çeviri
- İstek sürerken arayüz donmaz; düğme kilitlenir ve durum satırında "Çevriliyor..." yazar
- Hata yönetimi:
  - Boş metin, seçilmemiş dil veya aynı kaynak/hedef dil için uyarı
  - İnternet yoksa veya servise ulaşılamazsa anlaşılır bir hata mesajı (uygulama kapanmaz)
  - Servis 15 saniye içinde cevap vermezse zaman aşımı mesajı
  - Servisin döndürdüğü hatalar ve anlaşılamayan cevaplar için ayrı mesaj

## Proje Yapısı

| Dosya | Görevi |
|---|---|
| `Form1.cs` | Arayüz mantığı: girdileri doğrular, servisi çağırır, sonucu ve hataları gösterir |
| `Servisler/CeviriServisi.cs` | API ile iletişim kuran sınıf: HttpClient, async/await, JSON çözümleme |
| `Servisler/CeviriHatasi.cs` | Servis hataları için özel istisna (exception) sınıfı |
| `Modeller/Dil.cs` | Dil kodu ve adını tutan sınıf, hazır dil listesi |
| `Modeller/MyMemoryCevap.cs` | API'nin JSON cevabının C# karşılığı |

Çeviri işi `CeviriServisi` sınıfında **kapsüllenmiştir**: form, isteğin nasıl gönderildiğini veya JSON'un nasıl çözümlendiğini bilmez, yalnızca `CevirAsync` metodunu çağırır.

## Ekran Görüntüleri

**Başarılı çeviri:**

![Başarılı çeviri](docs/ekran1.png)

**İnternet bağlantısı yokken gösterilen hata mesajı:**

![Çevrimdışı hata mesajı](docs/ekran2.png)

## Bilinen Sınırlamalar ve Geliştirme Notları

- MyMemory tek istekte en fazla yaklaşık 500 karakter çevirir; bu yüzden metin kutusu 500 karakterle sınırlandırılmıştır.
- Anahtarsız kullanımda MyMemory'nin günlük bir kullanım kotası vardır; kota dolarsa servis hata mesajı döndürür ve uygulama bunu kullanıcıya gösterir.
- Çeviri kalitesi servise bağlıdır, özellikle uzun ve karmaşık cümlelerde hatalı olabilir.
- İleride eklenebilecekler: çeviri geçmişini listeleme ve dosyaya kaydetme, kaynak ile hedef dili tek tıkla yer değiştirme, sesli okutma.

## Öğrenci Bilgileri

- **Ad Soyad:** Sema Elmahmud
- **Öğrenci No:** 250541618
