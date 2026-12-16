USE [SiberKalkan];
GO
SET ANSI_NULLS ON;
GO
SET QUOTED_IDENTIFIER ON;
GO

/***************************************************************************
  RAPOR / OZEL SORGU STORED PROCEDURE'LERI
  Arayuz hicbir yerde SELECT/query yazmaz; yalnizca bu SP'leri tip olarak secer.
***************************************************************************/

-- Yazim hatasi olan yinelenen SP'yi temizle (dogru olan: sp_DolandiricilikTuruListele)
IF OBJECT_ID(N'dbo.sp_DolandiriciclikTuruListele', N'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_DolandiriciclikTuruListele;
GO

CREATE OR ALTER PROCEDURE dbo.sp_Rapor_KullaniciPuanSiralamasi
AS
BEGIN
    SET NOCOUNT ON;
    SELECT KullaniciID, KullaniciAdi, ToplamPuan
    FROM dbo.vw_KullaniciPuanSiralamasi
    ORDER BY ToplamPuan DESC;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_Rapor_DolandiricilikTuruRaporu
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TurID, TurAdi, RiskSeviyesi, SenaryoID, Baslik
    FROM dbo.vw_DolandiricilikTuruRaporu;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_Rapor_EnCokCozulenSenaryolar
AS
BEGIN
    SET NOCOUNT ON;
    SELECT SenaryoID, Baslik, CozulmeSayisi
    FROM dbo.vw_EnCokCozulenSenaryolar
    ORDER BY CozulmeSayisi DESC;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_Rapor_RiskSeviyesiAnalizi
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TurID, TurAdi, RiskSeviyesi
    FROM dbo.vw_RiskSeviyesiAnalizi
    ORDER BY CASE RiskSeviyesi
                 WHEN N'Düşük' THEN 1
                 WHEN N'Orta' THEN 2
                 WHEN N'Yüksek' THEN 3
                 ELSE 4
             END;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_Rapor_KullaniciBasariYuzdesi
AS
BEGIN
    SET NOCOUNT ON;
    SELECT KullaniciID, KullaniciAdi, ToplamTest, DogruCevap, BasariYuzdesi
    FROM dbo.vw_KullaniciBasariYuzdesi
    ORDER BY BasariYuzdesi DESC;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_Rapor_OltalamaTespitRaporu
AS
BEGIN
    SET NOCOUNT ON;
    SELECT SenaryoID, Baslik, MesajVeyaVakaMetni, SupheliBaglanti, OltalamaMi
    FROM dbo.vw_OltalamaTespitRaporu;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_Rapor_KullaniciIstatistikleri
AS
BEGIN
    SET NOCOUNT ON;
    SELECT KullaniciID, KullaniciAdi, ToplamPuan, DogruSayisi, YanlisSayisi
    FROM dbo.vw_KullaniciIstatistikleri
    ORDER BY ToplamPuan DESC;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_IslemLoglariListele
    @TabloAdi NVARCHAR(50) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT LogID, TabloAdi, IslemTuru, KayitID, IslemAciklamasi, IslemTarihi
    FROM dbo.IslemLoglari
    WHERE (@TabloAdi IS NULL OR TabloAdi = @TabloAdi)
    ORDER BY LogID DESC;
END;
GO
