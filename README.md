# YMH219-Translator

Lecto API ile metni seçilen dile çeviren Windows Forms uygulaması.

## Teknolojiler
C#, .NET 8, Windows Forms, HttpClient, async/await, System.Text.Json. Ek NuGet paketi yok.
API olarak [Lecto](https://lecto.ai/docs) kullanılır. Metin ve dil kodları HTTPS üzerinden Lecto’ya gönderilir.

## Kurulum ve çalıştırma
1. Windows üzerinde Visual Studio 2022 (.NET masaüstü geliştirme ve .NET 8 SDK) ile `YMH219-Translator.csproj` dosyasını açın.
2. [Lecto](https://lecto.ai/) üzerinden hesap oluşturun ve e-postanıza gelen bağlantıyla hesabınızı doğrulayın.
3. Dashboard bölümünden kendi API anahtarınızı kopyalayın.
4. Visual Studio’da F5 ile uygulamayı başlatın. Anahtarı en üstteki kutuya yapıştırın. Anahtar dosyaya kaydedilmediği için her açılışta yeniden girmeniz gerekir.
5. Kaynak ve hedef dili seçin, metni yazın ve Çevir düğmesine basın. Çeviri için internet bağlantısı gerekir.

## Özellikler
- Hazır dil listesi ve dilleri yer değiştirme
- Arayüzü dondurmayan asenkron çeviri
- Anlaşılır hata mesajları
- Oturum boyunca çeviri geçmişi

## Ekran görüntüleri

Türkçeden İspanyolcaya çeviri ve oturum geçmişi

![Türkçeden İspanyolcaya](screenshots/ceviri1.png)

İngilizceden Türkçeye çeviri

![İngilizceden Türkçeye](screenshots/ceviri2.png)

İstek zaman aşımına uğradığında gösterilen uyarı

![Zaman aşımı](screenshots/hata.png)

## Sınırlamalar
- Tek seferde en fazla 5000 karakter metin; servis istekleri sınırlayabilir veya yanıt biçimini değiştirebilir.
- Geçmiş uygulama kapanınca silinir.
- Çeviri kalitesi servise bağlıdır.

## Yapay zekâ kullanımı
Projenin geliştirilmesi sırasında Claude ve ChatGPT'den destek aldım. Uygulamanın işlevsel testlerini ve hata kontrollerini kendim gerçekleştirdim.

## Öğrenci
Nursena Karaduman — Öğrenci No: 250541046
