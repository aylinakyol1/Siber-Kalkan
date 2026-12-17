# SiberKalkan 🛡️

Siber farkındalık eğitimi için geliştirilmiş, SQL Server tabanlı ilişkisel veritabanı ve otomasyon projesi.

**Veritabanı:** `SiberKalkan` (SQL Server / `DESKTOP-4EUB0VA`)  
**GitHub:** https://github.com/aylinakyol1/Siber-Kalkan  
**Araçlar:** SQL Server 2022, SSMS 22, Visual Studio / .NET (görsel programlama)

---

## 1. Proje amacı

Kullanıcılar, siber saldırı senaryolarını (oltalama vb.) çözer; her doğru/yanlış cevap kullanıcının puanını, doğru ve yanlış sayısını günceller. Günlük hatırlatmalar ve dolandırıcılık türü risk seviyeleri de veritabanında tutulur.

### Ana tablolar (3NF)

| Tablo | Açıklama |
|---|---|
| `Kullanicilar` | Kullanıcı, puan, rutbe, doğru/yanlış sayısı |
| `DolandiricilikTurleri` | Dolandırıcılık türü ve risk seviyesi |
| `Senaryolar_Vakalar` | Senaryo / vaka metni, şüpheli bağlantı |
| `TestKayitlari` | Kullanıcı–senaryo çözüm kaydı |
| `GunlukHatirlatmalar` | Kullanıcıya gönderilen günlük hatırlatmalar |

İlişkiler:
- `DolandiricilikTurleri (1) → (N) Senaryolar_Vakalar`
- `Kullanicilar (1) → (N) TestKayitlari`
- `Senaryolar_Vakalar (1) → (N) TestKayitlari`
- `Kullanicilar (1) → (N) GunlukHatirlatmalar`

---

## 2. Kurulum / çalıştırma sırası

Veritabanı zaten sunucuda hazırdır. Sıfırdan kurmak için dosyalar şu sırayla çalıştırılır:

1. `Database/SiberKalkan.sql`
2. `Indexes/*.sql`
3. `StoredProcedures/SiberKalkan.sql`
4. `StoredProcedures/sp_Raporlar.sql`
5. `Triggers/*.sql`
6. `View/*.sql`
7. `Özel Sorgular/*.sql`

Diyagram: `Diagrams/SiberKalkan_Iliski_Diyagrami.PNG` ve SQL Server üzerinde `SiberKalkanDiyagram` kaydı (`sysdiagrams`).

---

## 3. Aşama aşama plan — anlık “yapıldı” takibi

| # | Aşama | Durum | Tarih | Not |
|---|---|---|---|---|
| 1 | SQL Server’da `SiberKalkan` veritabanını oluşturma | ✅ **YAPILDI** | 09.12.2026 | Varsayılan instance |
| 2 | Tabloları ve Primary/Foreign Key ilişkilerini kurma (3NF) | ✅ **YAPILDI** | 09.12.2026 | 5 ana tablo |
| 3 | İlişki diyagramını hazırlama | ✅ **YAPILDI** | 09.12.2026 | PNG + `sysdiagrams` kaydı |
| 4 | Her tablo için 4’er CRUD stored procedure (20 adet) | ✅ **YAPILDI** | 09–16.12.2026 | Ekle / Güncelle / Sil / Listele |
| 5 | 3 tabloda INSERT–UPDATE–DELETE trigger | ✅ **YAPILDI** | 16.12.2026 | Kullanicilar, Senaryolar, TestKayitlari |
| 6 | 1 tabloda `INSTEAD OF DELETE` trigger | ✅ **YAPILDI** | 16.12.2026 | `trg_DolandiricilikTuru_SilmeKontrol` |
| 7 | Seçilen 3 tabloda PK dışı index | ✅ **YAPILDI** | 10–16.12.2026 | Eposta, TurID, KullaniciID/SenaryoID/CozumTarihi |
| 8 | Özel sorgular (6 adet) | ✅ **YAPILDI** | 10.12.2026 | Puan sıralaması, risk analizi, oltalama raporu vb. |
| 9 | Select sorgularını View olarak hazırlama | ✅ **YAPILDI** | 12.12.2026 | 8 view |
| 10 | View/özel sorguları arayüzün çağırabileceği SP’ye sarma | ✅ **YAPILDI** | 17.12.2026 | 8 rapor SP’si; arayüz query yazmaz |
| 11 | C# görsel otomasyon arayüzü | ⏳ **SENİN ADIMIN** | — | `AutomationUI/` klasörü; SP tipi seçilerek çalıştırılacak |
| 12 | README.md aşama takibi | ✅ **YAPILDI** | 17.12.2026 | Bu dosya |
| 13 | GitHub’a yükleme + 3 farklı günde commit | ✅ **YAPILDI** | 09 / 16 / 17.12.2026 | Aşağıda commit listesi |

> Her işlem bittiğinde ilgili satır **YAPILDI** olarak güncellenir; böylece ilerleme anlık olarak takip edilebilir.

---

## 4. Stored Procedure’ler

### CRUD (5 tablo × 4 = 20)

| Tablo | Prosedürler |
|---|---|
| DolandiricilikTurleri | `sp_DolandiricilikTuruEkle`, `sp_DolandiricilikTuruGuncelle`, `sp_DolandiricilikTuruSil`, `sp_DolandiricilikTuruListele` |
| GunlukHatirlatmalar | `sp_GunlukHatirlatmaEkle`, `sp_GunlukHatirlatmaGuncelle`, `sp_GunlukHatirlatmaSil`, `sp_GunlukHatirlatmaListele` |
| Kullanicilar | `sp_KullaniciEkle`, `sp_KullaniciGuncelle`, `sp_KullaniciSil`, `sp_KullaniciListele` |
| Senaryolar_Vakalar | `sp_SenaryoEkle`, `sp_SenaryoGuncelle`, `sp_SenaryoSil`, `sp_SenaryoListele` |
| TestKayitlari | `sp_TestKaydiEkle`, `sp_TestKaydiGuncelle`, `sp_TestKaydiSil`, `sp_TestKaydiListele` |

### Rapor / özel sorgu SP’leri (8)

`sp_Rapor_KullaniciPuanSiralamasi`, `sp_Rapor_DolandiricilikTuruRaporu`, `sp_Rapor_EnCokCozulenSenaryolar`, `sp_Rapor_RiskSeviyesiAnalizi`, `sp_Rapor_KullaniciBasariYuzdesi`, `sp_Rapor_OltalamaTespitRaporu`, `sp_Rapor_KullaniciIstatistikleri`, `sp_IslemLoglariListele`.

Arayüz bu prosedürleri **tip olarak** seçer; kodda `SELECT` / `query` yazılmaz (`CommandType.StoredProcedure`).

---

## 5. Trigger’lar

| Trigger | Tür | Tablo |
|---|---|---|
| `trg_Kullanicilar_IslemTakibi` | AFTER INSERT/UPDATE/DELETE | Kullanicilar |
| `trg_Senaryolar_IslemTakibi` | AFTER INSERT/UPDATE/DELETE | Senaryolar_Vakalar |
| `trg_TestKayitlari_IslemTakibi` | AFTER INSERT/UPDATE/DELETE | TestKayitlari |
| `trg_DolandiricilikTuru_SilmeKontrol` | **INSTEAD OF DELETE** | DolandiricilikTurleri |

Tüm işlemler `IslemLoglari` tablosuna kaydedilir.

---

## 6. Index’ler (PK dışı)

| Tablo | Index |
|---|---|
| Kullanicilar | `IX_Kullanicilar_Eposta` |
| Senaryolar_Vakalar | `IX_Senaryolar_Vakalar_TurID` |
| TestKayitlari | `IX_TestKayitlari_KullaniciID`, `IX_TestKayitlari_SenaryoID`, `IX_TestKayitlari_CozumTarihi` |

---

## 7. View’lar

`vw_KullaniciPuanSiralamasi`, `vw_DolandiricilikTuruRaporu`, `vw_EnCokCozulenSenaryolar`, `vw_RiskSeviyesiAnalizi`, `vw_KullaniciBasariYuzdesi`, `vw_OltalamaTespitRaporu`, `vw_KullaniciIstatistikleri`, `vw__EnCokCozulenSenaryolar`.

---

## 8. Ekran görüntüleri

- `Screenshots/rigger_Insert_Test.png`
- `Screenshots/Trigger_Update_Test.png`
- `Screenshots/Trigger_Delete_Test.png`
- `Screenshots/Trigger_InsteadOfDelete_Test.png`

---

## 9. Sunum öncesi kontrol listesi

- [x] SQL Server servisi çalışıyor
- [x] Veritabanı, tablolar, SP’ler, view’lar, trigger’lar ve diyagram hazır
- [x] README aşama takibi güncel
- [ ] SSMS’te `SiberKalkan` → **Tables / Stored Procedures / Views / Database Diagrams** klasörleri açık/genişletilmiş
- [ ] Görsel uygulama açık ve çalışır halde

---

## 10. GitHub commit’leri

| Commit | Tarih | Açıklama |
|---|---|---|
| `58a3b89` | 09.12.2026 | Initial commit |
| `d3aa273` | 09.12.2026 | Proje dokümantasyonu eklendi |
| `7ff2dc4` | 10.12.2026 | Trigger ve indeks dosyalarının eklenmesi |
| `6dc5096` | 16.12.2026 | Kullanıcı prosedürleri ve test kayıtları triggerı güncellendi |
| `_` | 16.12.2026 | Rapor SP’leri, trigger dosyası düzeltmesi, klasör düzeni |
| `_` | 17.12.2026 | README aşama takibi |

> En az 3 commit ve her commit farklı bir günde atılmıştır.
