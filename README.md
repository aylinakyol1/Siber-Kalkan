# SiberKalkan

Bu proje, siber güvenlik eğitimi için yaptığım veritabanı otomasyonu. SQL Server'da `SiberKalkan` adlı bir veritabanım var.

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
- [ ] Arayüzü bitirip çalışır halde sunuma götüreceğim.

## Klasörler

- `Database` — tablolar
- `StoredProcedures` — 20 CRUD + 8 rapor SP'si
- `Triggers` — 4 trigger
- `View` — 8 view
- `Indexes` — index scriptleri
- `Özel Sorgular` — 6 özel sorgu
- `Diagrams` / `Screenshots` — diyagram ve trigger test ekranları

## Sunum öncesi

SQL Server açık olacak. SSMS'te `SiberKalkan` veritabanının Tables, Stored Procedures, View ve Database Diagrams klasörleri açık duracak. Uygulama da çalışır halde olacak.

Repo: https://github.com/aylinakyol1/Siber-Kalkan
