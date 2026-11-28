# YMH 219 - Yüz Algılama ve Tanıma Uygulaması

Bu proje, C# (.NET Windows Forms) ve OpenCvSharp kullanılarak geliştirilmiş bir yüz algılama ve şablon karşılaştırma tabanlı yüz tanıma uygulamasıdır.

## Özellikler
- **Kamera ve Görsel Desteği:** Web kamerası üzerinden canlı akış veya bilgisayar üzerinden görüntü seçerek test imkanı.
- **Yüz Algılama:** Haar Cascade (`haarcascade_frontalface_default.xml`) ile yüz bölgesi tespiti ve çerçeveleme.
- **Örnek Kayıt ve Tanıma:** Etiket girerek yüz örneklerini yerel veritabanına (`face_samples.bin`) kaydetme, kayıtlı örnekleri listede görüntüleme/temizleme ve gri tonlama/histogram eşitleme sonrası piksel farkına dayalı benzerlik oranı hesaplama.
- **Bilgi Kartları Paneli:** Algılanan yüz sayısı, tahmin edilen etiket, benzerlik/güven oranı ve kayıtlı örnek/etiket bilgisini ayrı kartlarda gösterme.

## Kullanım
1. `haarcascade_frontalface_default.xml` dosyasının uygulama çıktı klasöründe bulunduğundan emin olun.
2. Uygulamayı çalıştırın ve **Görüntü Seç** veya **Kamerayı Başlat** ile görüntü açın.
3. **Etiket** kutusuna isim girip **Örnek Kaydet** butonuna basarak en az iki farklı etiket kaydedin.

## Ekran Görüntüleri
![Marie Curie Test Ekranı](marie_curie.png)
![Barış Manço Test Ekranı](baris_manco.png)

## Öğrenci ve Ders Bilgileri
- **İsim - Soyisim:** Melike Keke
- **Öğrenci No:** 250541003
- **Ders Adı:** YMH 219 - Görsel Programlama / Yüz Algılama ve Tanıma
