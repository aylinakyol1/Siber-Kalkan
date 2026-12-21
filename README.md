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

Tablolar, SP'ler, trigger'lar ve view'lar kurulduktan sonra `Database/OrnekVeri.sql` dosyasını çalıştırınca örnek kullanıcılar, senaryolar, test kayıtları ve hatırlatmalar gelir. Betiği tekrar çalıştırmak veri çoğaltmaz.

Rütbe artık puana göre otomatik güncelleniyor: 0-24 Çaylak, 25-49 Gözcü, 50-99 Koruyucu, 100-199 Siber Uzman, 200 ve üstü Baş Muhafız. `trg_TestKayitlari_RutbeGuncelle` trigger'ı test kaydı eklenince/güncellenince/silinince çalışır; rütbe değişimi de işlem loguna yazılır.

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
- [x] 20.12 — Örnek veri betiğini ekledim.
- [x] 20.12 — Arayüz ekran görüntülerini README'ye ekledim.
- [x] 21.12 — Puana göre otomatik rütbe yükseltme trigger'ını ekledim.

## C# arayüzü (WindowsFormsApp2)

- Ana sayfa: toplam kullanıcı, senaryo sayısı, doğru çözülen ve başarı oranı kartları; puan grafiği ve son işlemler listesi.
- Menü: Genel Bakış, Kullanıcılar, Dolandırıcılık Türleri, Senaryolar, Test Kayıtları, Hatırlatmalar, Raporlar, Senaryo Çöz, Çıkış Yap.
- Giriş: veritabanındaki kullanıcılardan biri seçilir. Giriş yapan her kullanıcı ekleme/güncelleme/silme ve senaryo çözme butonlarını kullanabilir.
- Senaryo Çöz: vaka metni okunur, "oltalama mı / güvenli mi" cevabı verilir. Doğruluk senaryodan, puan doğru/yanlış durumundan otomatik hesaplanır ve `sp_TestKaydiEkle` ile kaydedilir. Toplam puan ve doğru/yanlış sayısı view'da hesaplanır; işlem logu ve rütbe güncellemesi trigger'larla yapılır.
- Kullanıcı, tür, senaryo, test kaydı ve hatırlatma ekranlarında ekleme/güncelleme/silme var. Rapor ekranında 8 hazır rapor SP'si seçilip çalıştırılır.
- Tüm veri erişimi `CommandType.StoredProcedure` ile yapılır; C# tarafında SQL sorgusu yazılmadı.
- Bağlantı dizesi kodun içinde değil, `App.config` dosyasında. SQL Server kapalıysa ham hata yerine anlaşılır bir uyarı gösterilir.
- Windows %125 ölçeklemede de pencere ekranın dışına taşmıyor.

## Arayüz ekran görüntüleri

- Giriş Ekranı: ![Giriş Ekranı](Screenshots/GirisEkrani.png)
- Genel Bakış: ![Genel Bakış](Screenshots/AnaSayfa.png)
- Kullanıcı Yönetimi: ![Kullanıcı Yönetimi](Screenshots/KullaniciYonetimi.png)
- Dolandırıcılık Türleri: ![Dolandırıcılık Türleri](Screenshots/DolandiricilikTurleri.png)
- Senaryolar / Vakalar: ![Senaryolar](Screenshots/Senaryolar.png)
- Test Kayıtları: ![Test Kayıtları](Screenshots/TestKayitlari.png)
- Günlük Hatırlatmalar: ![Günlük Hatırlatmalar](Screenshots/Hatirlatmalar.png)
- Raporlar: ![Raporlar](Screenshots/Raporlar.png)
- Senaryo Çözme: ![Senaryo Çözme](Screenshots/SenaryoCozme.png)

## Klasörler

- `Database` — tablolar ve örnek veri (`OrnekVeri.sql`)
- `StoredProcedures` — 20 CRUD + 8 rapor SP'si
- `Triggers` — 5 trigger
- `View` — 8 view
- `Indexes` — index scriptleri
- `Özel Sorgular` — 6 özel sorgu
- `Diagrams` / `Screenshots` — diyagram, trigger test ekranları ve arayüz ekran görüntüleri
- `AutomationUI` — otomasyon arayüzü dosyaları

Repo: https://github.com/aylinakyol1/Siber-Kalkan
