USE [SiberKalkan]
GO

SET NOCOUNT ON;
GO

-- SiberKalkan örnek verileri.
-- Tablolar, stored procedure'ler, trigger'lar ve view'lar kurulduktan sonra çalıştır.
-- Aynı betiği birden fazla kez çalıştırmak veri çoğaltmaz (IF NOT EXISTS kontrolü var).

-- 1) Kullanıcılar
IF NOT EXISTS (SELECT 1 FROM dbo.Kullanicilar WHERE KullaniciAdi = N'aylin_test')
    EXEC dbo.sp_KullaniciEkle @KullaniciAdi = N'aylin_test', @Eposta = N'aylin@example.com', @Rutbe = N'Çaylak';
IF NOT EXISTS (SELECT 1 FROM dbo.Kullanicilar WHERE KullaniciAdi = N'gözde_k')
    EXEC dbo.sp_KullaniciEkle @KullaniciAdi = N'gözde_k', @Eposta = N'guzde@example.com', @Rutbe = N'Gözcü';
IF NOT EXISTS (SELECT 1 FROM dbo.Kullanicilar WHERE KullaniciAdi = N'hüseyin_yilmaz')
    EXEC dbo.sp_KullaniciEkle @KullaniciAdi = N'hüseyin_yilmaz', @Eposta = N'huseyin@example.com', @Rutbe = N'Siber Uzman';
IF NOT EXISTS (SELECT 1 FROM dbo.Kullanicilar WHERE KullaniciAdi = N'zehranur_kaya')
    EXEC dbo.sp_KullaniciEkle @KullaniciAdi = N'zehranur_kaya', @Eposta = N'zehranur@example.com', @Rutbe = N'Koruyucu';
IF NOT EXISTS (SELECT 1 FROM dbo.Kullanicilar WHERE KullaniciAdi = N'hatice_demir')
    EXEC dbo.sp_KullaniciEkle @KullaniciAdi = N'hatice_demir', @Eposta = N'hatice@example.com', @Rutbe = N'Baş Muhafız';
IF NOT EXISTS (SELECT 1 FROM dbo.Kullanicilar WHERE KullaniciAdi = N'ela_sez')
    EXEC dbo.sp_KullaniciEkle @KullaniciAdi = N'ela_sez', @Eposta = N'ela@example.com', @Rutbe = N'Çaylak';
IF NOT EXISTS (SELECT 1 FROM dbo.Kullanicilar WHERE KullaniciAdi = N'mert_oz')
    EXEC dbo.sp_KullaniciEkle @KullaniciAdi = N'mert_oz', @Eposta = N'mert@example.com', @Rutbe = N'Koruyucu';
IF NOT EXISTS (SELECT 1 FROM dbo.Kullanicilar WHERE KullaniciAdi = N'selin_a')
    EXEC dbo.sp_KullaniciEkle @KullaniciAdi = N'selin_a', @Eposta = N'selin@example.com', @Rutbe = N'Çaylak';
GO

-- 2) Dolandırıcılık türleri
IF NOT EXISTS (SELECT 1 FROM dbo.DolandiricilikTurleri WHERE TurAdi = N'SMS Dolandırıcılığı')
    EXEC dbo.sp_DolandiricilikTuruEkle N'SMS Dolandırıcılığı', N'Yüksek',
         N'Tanımadığınız numaralardan gelen bağlantılara tıklamayın; kişisel bilgilerinizi SMS ile paylaşmayın.';
IF NOT EXISTS (SELECT 1 FROM dbo.DolandiricilikTurleri WHERE TurAdi = N'E-posta Oltalama')
    EXEC dbo.sp_DolandiricilikTuruEkle N'E-posta Oltalama', N'Yüksek',
         N'Gelen e-postalardaki bağlantılara tıklamadan önce göndereni ve adresi doğrulayın; şifrenizi e-posta ile paylaşmayın.';
IF NOT EXISTS (SELECT 1 FROM dbo.DolandiricilikTurleri WHERE TurAdi = N'Sahte Teknik Destek')
    EXEC dbo.sp_DolandiricilikTuruEkle N'Sahte Teknik Destek', N'Orta',
         N'Tanımadığınız kişilere uzaktan erişim vermeyin; destek taleplerini resmi kanallardan iletin.';
IF NOT EXISTS (SELECT 1 FROM dbo.DolandiricilikTurleri WHERE TurAdi = N'Online Alışveriş Dolandırıcılığı')
    EXEC dbo.sp_DolandiricilikTuruEkle N'Online Alışveriş Dolandırıcılığı', N'Yüksek',
         N'Çok ucuz ürünlere ve bilinmeyen satıcılara dikkat edin; ödemeyi güvenli ödeme yöntemleriyle yapın.';
IF NOT EXISTS (SELECT 1 FROM dbo.DolandiricilikTurleri WHERE TurAdi = N'Sosyal Medya Dolandırıcılığı')
    EXEC dbo.sp_DolandiricilikTuruEkle N'Sosyal Medya Dolandırıcılığı', N'Orta',
         N'Tanımadığınız hesaplardan gelen bağlantı ve para isteklerine inanmayın; iki adımlı doğrulamayı açın.';
IF NOT EXISTS (SELECT 1 FROM dbo.DolandiricilikTurleri WHERE TurAdi = N'Kripto Yatırım Dolandırıcılığı')
    EXEC dbo.sp_DolandiricilikTuruEkle N'Kripto Yatırım Dolandırıcılığı', N'Yüksek',
         N'Kısa sürede yüksek kazanç vaat eden tekliflere itibar etmeyin; yatırım öncesi resmi kayıtları kontrol edin.';
GO

DECLARE @sms INT = (SELECT TOP 1 TurID FROM dbo.DolandiricilikTurleri WHERE TurAdi = N'SMS Dolandırıcılığı');
DECLARE @eposta INT = (SELECT TOP 1 TurID FROM dbo.DolandiricilikTurleri WHERE TurAdi = N'E-posta Oltalama');
DECLARE @destek INT = (SELECT TOP 1 TurID FROM dbo.DolandiricilikTurleri WHERE TurAdi = N'Sahte Teknik Destek');
DECLARE @alisveris INT = (SELECT TOP 1 TurID FROM dbo.DolandiricilikTurleri WHERE TurAdi = N'Online Alışveriş Dolandırıcılığı');
DECLARE @sosyal INT = (SELECT TOP 1 TurID FROM dbo.DolandiricilikTurleri WHERE TurAdi = N'Sosyal Medya Dolandırıcılığı');
DECLARE @kripto INT = (SELECT TOP 1 TurID FROM dbo.DolandiricilikTurleri WHERE TurAdi = N'Kripto Yatırım Dolandırıcılığı');

-- 3) Senaryolar / vakalar
IF NOT EXISTS (SELECT 1 FROM dbo.Senaryolar_Vakalar WHERE Baslik = N'Sahte Kargo SMSi')
    EXEC dbo.sp_SenaryoEkle @sms, N'Sahte Kargo SMSi',
         N'Kargonuz dağıtıma çıktı. Ücret ödemek için bağlantıya tıklayın.',
         N'https://kargo-takip-sorgulama.example', 1, 10,
         N'Vatandaşa sahte kargo bildirimi gönderilerek ödeme alınmaya çalışılmıştır.';
IF NOT EXISTS (SELECT 1 FROM dbo.Senaryolar_Vakalar WHERE Baslik = N'Banka Giriş Sayfası E-postası')
    EXEC dbo.sp_SenaryoEkle @eposta, N'Banka Giriş Sayfası E-postası',
         N'Hesabınız geçici olarak kilitlendi. Giriş yapmak için aşağıdaki sayfayı ziyaret edin.',
         N'https://guvenli-banka-giris.example', 1, 15,
         N'Gerçek banka görünümünde bir e-posta ile kullanıcı bilgileri istenmiştir.';
IF NOT EXISTS (SELECT 1 FROM dbo.Senaryolar_Vakalar WHERE Baslik = N'Ücret İadesi E-postası')
    EXEC dbo.sp_SenaryoEkle @eposta, N'Ücret İadesi E-postası',
         N'Siparişiniz için iade işleminiz tamamlandı. İade tutarını almak için bilgilerinizi doğrulayın.',
         N'https://iade-islem-merkezi.example', 1, 10,
         N'İade vaadiyle kart bilgilerinin toplanması hedeflenmiştir.';
IF NOT EXISTS (SELECT 1 FROM dbo.Senaryolar_Vakalar WHERE Baslik = N'Şifre Sıfırlama Bağlantısı')
    EXEC dbo.sp_SenaryoEkle @eposta, N'Şifre Sıfırlama Bağlantısı',
         N'Şifreniz sıfırlandı. Yeni şifrenizi belirlemek için bağlantıyı kullanın.',
         N'https://sifre-sifirlama.example', 1, 10,
         N'Kurum adı kullanılarak sahte şifre sıfırlama sayfasına yönlendirme yapılmıştır.';
IF NOT EXISTS (SELECT 1 FROM dbo.Senaryolar_Vakalar WHERE Baslik = N'Sahte Teknik Destek Çağrısı')
    EXEC dbo.sp_SenaryoEkle @destek, N'Sahte Teknik Destek Çağrısı',
         N'Bilgisayarınızda virüs tespit ettik. Sorunu çözmek için uzaktan bağlantı kurmamıza izin verin.',
         NULL, 1, 15,
         N'Destekçi kimliği altında uzaktan erişim ve ödeme istenmiştir.';
IF NOT EXISTS (SELECT 1 FROM dbo.Senaryolar_Vakalar WHERE Baslik = N'Çok Ucuz Ürün İlanı')
    EXEC dbo.sp_SenaryoEkle @alisveris, N'Çok Ucuz Ürün İlanı',
         N'Sıfır telefon sadece 500 TL. Ödemeyi havale ile yaparsanız hemen kargoya veriyoruz.',
         N'https://ucuz-urunler-market.example', 1, 10,
         N'Piyasa fiyatının çok altındaki ilan ile ön ödeme istenmiştir.';
IF NOT EXISTS (SELECT 1 FROM dbo.Senaryolar_Vakalar WHERE Baslik = N'Sosyal Medya Yarışma Bağlantısı')
    EXEC dbo.sp_SenaryoEkle @sosyal, N'Sosyal Medya Yarışma Bağlantısı',
         N'Yarışmayı kazandınız! Ödülü almak için profil bilgilerinizi girin.',
         N'https://hediye-kazan.example', 1, 10,
         N'Sahte yarışma duyurusu ile kişisel bilgiler toplanmaya çalışılmıştır.';
IF NOT EXISTS (SELECT 1 FROM dbo.Senaryolar_Vakalar WHERE Baslik = N'Yüksek Kazanç Vaadli Yatırım')
    EXEC dbo.sp_SenaryoEkle @kripto, N'Yüksek Kazanç Vaadli Yatırım',
         N'Günlük yüzde 20 kazanç garantisi. Hemen yatırım yapın, geri ödeme yok.',
         N'https://hizli-kazanc-yatirim.example', 1, 15,
         N'Gerçek dışı kazanç vaadiyle yatırımcıların parası alınmaya çalışılmıştır.';
GO

DECLARE @u1 INT = (SELECT TOP 1 KullaniciID FROM dbo.Kullanicilar WHERE KullaniciAdi = N'aylin_test');
DECLARE @u2 INT = (SELECT TOP 1 KullaniciID FROM dbo.Kullanicilar WHERE KullaniciAdi = N'gözde_k');
DECLARE @u3 INT = (SELECT TOP 1 KullaniciID FROM dbo.Kullanicilar WHERE KullaniciAdi = N'hüseyin_yilmaz');
DECLARE @u4 INT = (SELECT TOP 1 KullaniciID FROM dbo.Kullanicilar WHERE KullaniciAdi = N'zehranur_kaya');
DECLARE @u5 INT = (SELECT TOP 1 KullaniciID FROM dbo.Kullanicilar WHERE KullaniciAdi = N'hatice_demir');
DECLARE @u6 INT = (SELECT TOP 1 KullaniciID FROM dbo.Kullanicilar WHERE KullaniciAdi = N'ela_sez');
DECLARE @u7 INT = (SELECT TOP 1 KullaniciID FROM dbo.Kullanicilar WHERE KullaniciAdi = N'mert_oz');
DECLARE @u8 INT = (SELECT TOP 1 KullaniciID FROM dbo.Kullanicilar WHERE KullaniciAdi = N'selin_a');

DECLARE @s1 INT = (SELECT TOP 1 SenaryoID FROM dbo.Senaryolar_Vakalar WHERE Baslik = N'Sahte Kargo SMSi');
DECLARE @s2 INT = (SELECT TOP 1 SenaryoID FROM dbo.Senaryolar_Vakalar WHERE Baslik = N'Banka Giriş Sayfası E-postası');
DECLARE @s3 INT = (SELECT TOP 1 SenaryoID FROM dbo.Senaryolar_Vakalar WHERE Baslik = N'Ücret İadesi E-postası');
DECLARE @s4 INT = (SELECT TOP 1 SenaryoID FROM dbo.Senaryolar_Vakalar WHERE Baslik = N'Şifre Sıfırlama Bağlantısı');
DECLARE @s5 INT = (SELECT TOP 1 SenaryoID FROM dbo.Senaryolar_Vakalar WHERE Baslik = N'Sahte Teknik Destek Çağrısı');
DECLARE @s6 INT = (SELECT TOP 1 SenaryoID FROM dbo.Senaryolar_Vakalar WHERE Baslik = N'Çok Ucuz Ürün İlanı');
DECLARE @s7 INT = (SELECT TOP 1 SenaryoID FROM dbo.Senaryolar_Vakalar WHERE Baslik = N'Sosyal Medya Yarışma Bağlantısı');
DECLARE @s8 INT = (SELECT TOP 1 SenaryoID FROM dbo.Senaryolar_Vakalar WHERE Baslik = N'Yüksek Kazanç Vaadli Yatırım');

-- 4) Test kayıtları (trigger'lar puanı, doğru/yanlış sayısını ve işlem logunu yazar)
IF NOT EXISTS (SELECT 1 FROM dbo.TestKayitlari WHERE KullaniciID=@u1 AND SenaryoID=@s1 AND CozumTarihi='2026-12-06 09:15:00')
    EXEC dbo.sp_TestKaydiEkle @u1, @s1, 1, 1, 10, '2026-12-06 09:15:00';
IF NOT EXISTS (SELECT 1 FROM dbo.TestKayitlari WHERE KullaniciID=@u2 AND SenaryoID=@s2 AND CozumTarihi='2026-12-07 11:20:00')
    EXEC dbo.sp_TestKaydiEkle @u2, @s2, 1, 1, 10, '2026-12-07 11:20:00';
IF NOT EXISTS (SELECT 1 FROM dbo.TestKayitlari WHERE KullaniciID=@u3 AND SenaryoID=@s3 AND CozumTarihi='2026-12-08 14:05:00')
    EXEC dbo.sp_TestKaydiEkle @u3, @s3, 1, 1, 15, '2026-12-08 14:05:00';
IF NOT EXISTS (SELECT 1 FROM dbo.TestKayitlari WHERE KullaniciID=@u4 AND SenaryoID=@s5 AND CozumTarihi='2026-12-09 10:30:00')
    EXEC dbo.sp_TestKaydiEkle @u4, @s5, 0, 0, 0, '2026-12-09 10:30:00';
IF NOT EXISTS (SELECT 1 FROM dbo.TestKayitlari WHERE KullaniciID=@u5 AND SenaryoID=@s6 AND CozumTarihi='2026-12-10 16:45:00')
    EXEC dbo.sp_TestKaydiEkle @u5, @s6, 1, 1, 10, '2026-12-10 16:45:00';
IF NOT EXISTS (SELECT 1 FROM dbo.TestKayitlari WHERE KullaniciID=@u6 AND SenaryoID=@s7 AND CozumTarihi='2026-12-11 13:10:00')
    EXEC dbo.sp_TestKaydiEkle @u6, @s7, 0, 0, 0, '2026-12-11 13:10:00';
IF NOT EXISTS (SELECT 1 FROM dbo.TestKayitlari WHERE KullaniciID=@u7 AND SenaryoID=@s8 AND CozumTarihi='2026-12-12 09:50:00')
    EXEC dbo.sp_TestKaydiEkle @u7, @s8, 1, 1, 15, '2026-12-12 09:50:00';
IF NOT EXISTS (SELECT 1 FROM dbo.TestKayitlari WHERE KullaniciID=@u8 AND SenaryoID=@s4 AND CozumTarihi='2026-12-13 15:25:00')
    EXEC dbo.sp_TestKaydiEkle @u8, @s4, 1, 1, 10, '2026-12-13 15:25:00';
IF NOT EXISTS (SELECT 1 FROM dbo.TestKayitlari WHERE KullaniciID=@u1 AND SenaryoID=@s3 AND CozumTarihi='2026-12-14 12:00:00')
    EXEC dbo.sp_TestKaydiEkle @u1, @s3, 0, 0, 0, '2026-12-14 12:00:00';
IF NOT EXISTS (SELECT 1 FROM dbo.TestKayitlari WHERE KullaniciID=@u2 AND SenaryoID=@s6 AND CozumTarihi='2026-12-15 17:40:00')
    EXEC dbo.sp_TestKaydiEkle @u2, @s6, 1, 1, 10, '2026-12-15 17:40:00';
IF NOT EXISTS (SELECT 1 FROM dbo.TestKayitlari WHERE KullaniciID=@u3 AND SenaryoID=@s8 AND CozumTarihi='2026-12-16 11:15:00')
    EXEC dbo.sp_TestKaydiEkle @u3, @s8, 1, 1, 15, '2026-12-16 11:15:00';
IF NOT EXISTS (SELECT 1 FROM dbo.TestKayitlari WHERE KullaniciID=@u4 AND SenaryoID=@s2 AND CozumTarihi='2026-12-17 08:45:00')
    EXEC dbo.sp_TestKaydiEkle @u4, @s2, 0, 0, 0, '2026-12-17 08:45:00';
IF NOT EXISTS (SELECT 1 FROM dbo.TestKayitlari WHERE KullaniciID=@u5 AND SenaryoID=@s7 AND CozumTarihi='2026-12-18 14:30:00')
    EXEC dbo.sp_TestKaydiEkle @u5, @s7, 1, 1, 10, '2026-12-18 14:30:00';
IF NOT EXISTS (SELECT 1 FROM dbo.TestKayitlari WHERE KullaniciID=@u6 AND SenaryoID=@s1 AND CozumTarihi='2026-12-18 16:00:00')
    EXEC dbo.sp_TestKaydiEkle @u6, @s1, 1, 1, 10, '2026-12-18 16:00:00';
IF NOT EXISTS (SELECT 1 FROM dbo.TestKayitlari WHERE KullaniciID=@u7 AND SenaryoID=@s5 AND CozumTarihi='2026-12-19 10:05:00')
    EXEC dbo.sp_TestKaydiEkle @u7, @s5, 0, 0, 0, '2026-12-19 10:05:00';

-- 5) Günlük hatırlatmalar
IF NOT EXISTS (SELECT 1 FROM dbo.GunlukHatirlatmalar WHERE KullaniciID=@u1 AND Baslik=N'Günlük Güvenlik Kontrolü' AND GonderimTarihi='2026-12-19 08:00:00')
    EXEC dbo.sp_GunlukHatirlatmaEkle @u1, N'Günlük Güvenlik Kontrolü', N'Şifrelerinizi güncelleyin ve iki adımlı doğrulamayı kontrol edin.', '2026-12-19 08:00:00', 0;
IF NOT EXISTS (SELECT 1 FROM dbo.GunlukHatirlatmalar WHERE KullaniciID=@u2 AND Baslik=N'Oltalama Uyarısı' AND GonderimTarihi='2026-12-19 09:00:00')
    EXEC dbo.sp_GunlukHatirlatmaEkle @u2, N'Oltalama Uyarısı', N'Bilinmeyen gönderenlerin e-postalarındaki bağlantılara tıklamayın.', '2026-12-19 09:00:00', 1;
IF NOT EXISTS (SELECT 1 FROM dbo.GunlukHatirlatmalar WHERE KullaniciID=@u3 AND Baslik=N'Haftalık Güvenlik Notu' AND GonderimTarihi='2026-12-18 10:00:00')
    EXEC dbo.sp_GunlukHatirlatmaEkle @u3, N'Haftalık Güvenlik Notu', N'İş e-postanızda gelen ekleri açmadan önce göndereni doğrulayın.', '2026-12-18 10:00:00', 0;
IF NOT EXISTS (SELECT 1 FROM dbo.GunlukHatirlatmalar WHERE KullaniciID=@u4 AND Baslik=N'Şifre Hatırlatması' AND GonderimTarihi='2026-12-17 11:00:00')
    EXEC dbo.sp_GunlukHatirlatmaEkle @u4, N'Şifre Hatırlatması', N'Aynı şifreyi birden fazla sitede kullanmayın.', '2026-12-17 11:00:00', 1;
IF NOT EXISTS (SELECT 1 FROM dbo.GunlukHatirlatmalar WHERE KullaniciID=@u5 AND Baslik=N'Güvenli Alışveriş' AND GonderimTarihi='2026-12-16 12:00:00')
    EXEC dbo.sp_GunlukHatirlatmaEkle @u5, N'Güvenli Alışveriş', N'Alışveriş yapmadan önce satıcının güvenilirliğini ve site adresini kontrol edin.', '2026-12-16 12:00:00', 0;
IF NOT EXISTS (SELECT 1 FROM dbo.GunlukHatirlatmalar WHERE KullaniciID=@u6 AND Baslik=N'Senaryo Çözümü' AND GonderimTarihi='2026-12-15 13:00:00')
    EXEC dbo.sp_GunlukHatirlatmaEkle @u6, N'Senaryo Çözümü', N'Bölümünüzdeki senaryoları çözerek puanınızı artırın.', '2026-12-15 13:00:00', 1;

SELECT 'Kullanicilar' AS Tablo, COUNT(*) AS Adet FROM dbo.Kullanicilar
UNION ALL SELECT 'DolandiricilikTurleri', COUNT(*) FROM dbo.DolandiricilikTurleri
UNION ALL SELECT 'Senaryolar_Vakalar', COUNT(*) FROM dbo.Senaryolar_Vakalar
UNION ALL SELECT 'TestKayitlari', COUNT(*) FROM dbo.TestKayitlari
UNION ALL SELECT 'GunlukHatirlatmalar', COUNT(*) FROM dbo.GunlukHatirlatmalar;
GO
