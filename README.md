# YMH219 - Translator

## Proje Hakkında

Translator, C# ve Windows Forms kullanarak geliştirdiğim çok dilli çeviri uygulamasıdır.

Uygulama, kullanıcı tarafından seçilen kaynak ve hedef diller arasında metin çevirisi yapar. Çeviri işlemleri MyMemory Translation API üzerinden gerçekleştirilir.

## Kullanılan Teknolojiler

- C#
- .NET 8
- Windows Forms
- Visual Studio
- HttpClient
- async / await
- System.Text.Json
- MyMemory Translation API
- System.Speech

## Temel Özellikler

- Birden fazla dil arasında çeviri yapabilme.
- Kaynak ve hedef dil seçebilme.
- Dilleri tek tuşla değiştirebilme.
- Asenkron çeviri işlemi.
- API üzerinden otomatik çeviri.
- Çeviri sonuçlarını görüntüleme.
- Çeviri geçmişini listeleme.
- Geçmiş kayıtlarını otomatik olarak saklama.
- Geçmiş kayıtlarını JSON dosyasına aktarma.
- Önceki çevirileri tekrar görüntüleme.
- Çevrilen metni sesli okutma.
- Boş metin ve aynı dil kontrolleri.
- İnternet ve API hatalarını yönetme.

## Proje Yapısı

```text
Translator
│
├── Models
│   ├── DilSecenegi.cs
│   ├── CeviriCevabi.cs
│   └── CeviriKaydi.cs
│
├── Services
│   ├── CeviriServisi.cs
│   ├── GecmisServisi.cs
│   └── SeslendirmeServisi.cs
│
├── Form1.cs
├── Form1.Designer.cs
└── Program.cs
```

## Kullanılan API

Projede ücretsiz MyMemory Translation API kullanılmıştır.

API adresi:

https://api.mymemory.translated.net/get

API kullanımı için ayrıca bir API anahtarı gerekmemektedir.

## NuGet Paketleri

- System.Speech

## Kurulum ve Çalıştırma

1. Projeyi GitHub üzerinden bilgisayarınıza indirin veya klonlayın.
2. `CeviriUygulamasi.sln` dosyasını Visual Studio ile açın.
3. Gerekli NuGet paketlerinin yüklenmesini bekleyin.
4. İnternet bağlantınızın bulunduğundan emin olun.
5. Projeyi derleyin.
6. F5 tuşuyla uygulamayı çalıştırın.

## Çeviri Geçmişi

Çeviri geçmişi JSON formatında yerel olarak saklanmaktadır.

Varsayılan kayıt konumu:

```text
%LocalAppData%\Translator\CeviriGecmisi.json
```

Kullanıcı ayrıca geçmiş kayıtlarını istediği konuma JSON dosyası olarak aktarabilir.
Varsayılan kayıt konumunun LocalAppData içinde olması, uygulama her derlendiğinde geçmişin sıfırlanmasını önlemek için yapılmıştır.

## Ekran Görüntüleri

### 1. Ana Uygulama Ekranı

![Ana uygulama ekranı](screenshots/ana-ekran.png)

### 2. Dil Seçme

![Dil seçimi](screenshots/hazir-dil.png)

### 3. Çeviri Geçmişi

![Dosyaya kayıt](screenshots/gecmis.png)

### 4. Seslendirme 

![Çeviri sonucu](screenshots/seslendirme.png)

### 5. Dosyaya Kaydetme

![Dosyaya kayıt](screenshots/kaydet.png)

### 6. Hatalar

![Metin Girilmezse](screenshots/hata01.png)
![Çeviri yapmadan seslendirilirse](screenshots/hata01.png)
![İnternet bağlantısı yoksa ](screenshots/hata2.png)

## Bilinen Sınırlamalar ve Geliştirme Notları

- Çeviri işlemleri için internet bağlantısı gereklidir.
- MyMemory API'nin ücretsiz kullanım limitleri bulunmaktadır.
- Çeviri kalitesi kullanılan API'nin sonuçlarına bağlıdır.
- (!!)Seslendirme özelliği Windows'ta yüklü ses paketlerine bağlıdır.
- Her dil için seslendirme desteği bulunmayabilir.

## Geliştirici

**Ad Soyad:** Yusuf Tilli

**Öğrenci Numarası:** 260541301

**Ders:** Nesne Tabanlı Programlama (YMH 219)
