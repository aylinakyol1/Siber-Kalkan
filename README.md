# SiberKalkan

Bu proje, siber güvenlik eğitimi için yaptığım siber güvenlik farkındalık otomasyonu. SQL Server'da `SiberKalkan` adlı bir veritabanım var. Arayüzü C# WinForms ile hazırladım.

## Veritabanı

Tablolarım:

- Kullanicilar
- DolandiricilikTurleri
- Senaryolar_Vakalar
- TestKayitlari
- GunlukHatirlatmalar

İlişkiler: `DolandiricilikTurleri → Senaryolar_Vakalar → TestKayitlari`, ayrıca `Kullanicilar → TestKayitlari` ve `Kullanicilar → GunlukHatirlatmalar`.

Diyagramı `Diagrams/SiberKalkan_Iliski_Diyagrami.PNG` dosyasına koydum. SQL tarafında da `SiberKalkanDiyagram` kaydı var.

## Sırayla yaptıklarım

Her iş bitince yanına `[x]` koydum, böylece nerede olduğumu takip edebiliyorum.

- [x] 09.12 — Veritabanını oluşturdum.
- [x] 09.12 — Tabloları ve foreign key ilişkilerini kurdum.
- [x] 09.12 — Diyagramı hazırladım.
- [x] 10.12 — Özel sorguları yazdım (puan sıralaması, risk analizi, oltalama listesi vb.).
- [x] 10.12 — Trigger ve index dosyalarını ekledim.
- [x] 12.12 — Select sorgularını view olarak hazırladım (8 tane).
- [x] 16.12 — Her tablo için 4'er CRUD stored procedure yazdım (20 tane).
- [x] 16.12 — Trigger'ları bitirdim: 3 tane AFTER INSERT/UPDATE/DELETE, 1 tane INSTEAD OF DELETE.
- [x] 16.12 — Index'leri koydum: Kullanicilar(Eposta), Senaryolar(TurID), TestKayitlari'nde 3 index.
- [x] 16.12 — Kullanıcı prosedürlerini ve test kaydı trigger'ını düzelttim.
- [x] 17.12 — View'ları arayüzden çağırmak için 8 rapor SP'si ekledim. Arayüz query yazmayacak, sadece SP tipi seçecek.
- [x] 17.12 — İçeriği bozuk olan trigger dosyasını düzelttim.
- [x] 17.12 — Bu README'yi yazdım.
- [x] 17.12 — Projeyi GitHub'a yükledim. Commit'ler 09, 10, 16 ve 17 Aralık tarihlerinde.
- [x] 20.12 — C# arayüzünü bitirdim, çalışır halde sunuma götüreceğim.
- [x] 20.12 — Senaryo çözme ekranı, giriş/yetki, hata yönetimi ve form temizleme düzeltmelerini yaptım.
- [x] 20.12 — README'yi son haline getirdim.
- [x] 20.12 — README'ye görselleri ve çalıştırma adımlarını ekledim.

## C# arayüzü (WindowsFormsApp2)

- Ana sayfa: toplam kullanıcı, senaryo sayısı, doğru çözülen ve başarı oranı kartları; puan grafiği ve son işlemler listesi.
- Menü: Genel Bakış, Kullanıcılar, Dolandırıcılık Türleri, Senaryolar, Test Kayıtları, Hatırlatmalar, Raporlar, Senaryo Çöz, Çıkış Yap.
- Giriş: veritabanındaki kullanıcılardan biri seçilir. `Baş Muhafız` ve `Siber Uzman` rütbeleri yönetim yetkisine sahip; diğer rütbeler salt okunur ama senaryo çözebilir.
- Senaryo Çöz: vaka metni okunur, "oltalama mı / güvenli mi" cevabı verilir. Doğruluk senaryodan, puan doğru/yanlış durumundan otomatik hesaplanır ve `sp_TestKaydiEkle` ile kaydedilir. Puan, doğru/yanlış sayısı ve işlem logu trigger'larla güncellenir.
- Kullanıcı, tür, senaryo, test kaydı ve hatırlatma ekranlarında ekleme/güncelleme/silme var. Rapor ekranında 8 hazır rapor SP'si seçilip çalıştırılır.
- Tüm veri erişimi `CommandType.StoredProcedure` ile yapılır; C# tarafında SQL sorgusu yazılmadı.
- Bağlantı dizesi kodun içinde değil, `App.config` dosyasında. SQL Server kapalıysa ham hata yerine anlaşılır bir uyarı gösterilir.
- Koyu kırmızı tema kullanıldı. Windows %125 ölçeklemede de pencere ekranın dışına taşmıyor.

## Klasörler

- `Database` — tablolar
- `StoredProcedures` — 20 CRUD + 8 rapor SP'si
- `Triggers` — 4 trigger
- `View` — 8 view
- `Indexes` — index scriptleri
- `Özel Sorgular` — 6 özel sorgu
- `Diagrams` / `Screenshots` — diyagram ve trigger test ekranları
- `AutomationUI` — otomasyon arayüzü dosyaları

## Görseller

### İlişki diyagramı

![SiberKalkan ilişki diyagramı](Diagrams/SiberKalkan_Iliski_Diyagrami.PNG)

### Trigger testleri

INSERT:

![Trigger INSERT testi](Screenshots/rigger_Insert_Test.png)

UPDATE:

![Trigger UPDATE testi](Screenshots/Trigger_Update_Test.png)

DELETE:

![Trigger DELETE testi](Screenshots/Trigger_Delete_Test.png)

INSTEAD OF DELETE:

![Trigger INSTEAD OF DELETE testi](Screenshots/Trigger_InsteadOfDelete_Test.png)

## Nasıl çalıştırılır?

GitHub'dan sadece kaynak kod iner, exe doğrudan açılmaz.

1. Repoyu indir: **Code → Download ZIP** veya `git clone https://github.com/aylinakyol1/Siber-Kalkan.git`.
2. SQL Server'ı aç, SSMS'te boş bir `SiberKalkan` veritabanı oluştur.
3. Şunları sırayla çalıştır: `Database/SiberKalkan.sql`, `StoredProcedures/`, `Triggers/`, `View/`, `Indexes/`.
4. Visual Studio 2022'de `AutomationUI/WindowsFormsApp2/WindowsFormsApp2.slnx` dosyasını aç. Eski VS sürümü `.slnx` açmıyorsa `AutomationUI/WindowsFormsApp2/WindowsFormsApp2/WindowsFormsApp2.csproj` dosyasını aç.
5. NuGet paketleri otomatik iner, **F5** ile çalıştır.
6. Giriş ekranından bir kullanıcı seç, **Senaryo Çöz** ekranından bir senaryoya cevap ver.

`App.config` bağlantısı `Server=localhost;Database=SiberKalkan;Trusted_Connection=True` olduğu için SQL Server ve `SiberKalkan` veritabanı o bilgisayarda da kurulu olmalı. Kurulu değilse uygulama açılır ama veritabanı uyarısı gösterir.

Repo: https://github.com/aylinakyol1/Siber-Kalkan
