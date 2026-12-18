USE SiberKalkan;
GO
CREATE VIEW vw_KullaniciPuanSiralamasi
AS
   SELECT
       KullaniciID,
       KullaniciAdi,
       ToplamPuan
    FROM  Kullanicilar;
    GO

    SELECT *
FROM vw_KullaniciPuanSiralamasi
ORDER BY ToplamPuan DESC;