# galerici
# Galeri Defteri

iPhone için Türkçe, yatay ekranlı, tek oyunculu galeri yönetim simülasyonu. Oyun, yerel HTML/CSS/JavaScript dosyalarını bir iOS uygulamasında çalıştırır. Görseller paketle gelir. Kaydedilen oyun cihazda tutulur ve takvim **Günü bitir** düğmesiyle ilerler.

İlk araç için Piyasa'da Volkswagen Golf ilanını aç. Kasayı desteklemek için Banka → Krediler'den işletme kredisi kullanabilirsin. Ekspertiz raporundan sonra indirim iste, aracı al, Galeri'deki araç dosyasından onarımı başlat ve teslim gününü bekle. Daha sonra ilanı yayınla, alıcı teklifini değerlendir ve satıştan sonra banka ödemesini yap. İşletme sonucu Raporlar'da görünür.

Piyasa 48 açık araç ilanıyla başlar. **Siparişler** sekmesinde müşterinin istediği araç ve teslim tarihi görünür. **İhbarlar** sekmesinden süreli fırsatları açabilirsin. İlan kartlarından üç araç seçip alış, onarım ve finansman tahminlerini yan yana karşılaştırabilirsin.

Araç dosyasında onarım kapsamını ve servisi ayrı seçersin. Servisler fiyat, teslim süresi ve garanti bakımından farklıdır. Araç sekiz gündür stoktaysa piyasa alıcılarının fiyat baskısını görürsün. Mevcut ilanının fiyatını yeni paket ücreti ödemeden düşürebilir veya aracı alt sınır belirleyerek stok ihalesine çıkarabilirsin.

Galeri olayları oyun günleriyle açılır. Yeni bir olay geldiğinde yönetim kutusu açılır. Üst çubuktaki uyarı simgesinden açık olaylara ve geçmiş sonuçlara dönebilirsin. Doğrudan müdahale daha pahalıdır ama anında tamamlanır. Çalışana devredersen ücret başta ödenir ve iş takvimde görünür. Beklersen karar süresi dolmadan fikrini değiştirebilirsin. Süre geçtiğinde ek giderler, itibar değişimi, onarım gecikmesi veya alıcı tekliflerine geçici etki işletme kaydına yansır.

## iPhone derlemesi

GitHub Actions'ta **iOS IPA** iş akışı, `main` dalına yapılan gönderimlerde çalışır. Çıktı **GaleriDefteri-unsigned-ipa** adlı artifact içinde yer alır. Bu IPA imzasızdır. Normal cihaz kurulumu ve TestFlight için Apple imzalı dağıtım gerekir.

macOS'ta Xcode ve XcodeGen kuruluysa `xcodegen generate` komutuyla Xcode projesini oluştur. Xcode'da **GaleriDefteri** şemasını seç ve iPhone simülatöründe çalıştır.

## Testler

```sh
node --test test/*.test.js
```

Web arayüzünü yerelde denemek için `python3 -m http.server 3000 --directory Web` komutunu kullan ve `http://localhost:3000/` adresini aç.
