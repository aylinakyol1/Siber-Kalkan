USE [SiberKalkan]
GO

SET NOCOUNT ON;
GO

-- Test kaydi eklendiginde / guncellenince / silinince kullanici rutbesini
-- toplam puana gore gunceller. Esikler:
--   0-24 Caylak, 25-49 Gozcu, 50-99 Koruyucu, 100-199 Siber Uzman, 200+ Bas Muhafiz
CREATE OR ALTER TRIGGER dbo.trg_TestKayitlari_RutbeGuncelle
ON dbo.TestKayitlari
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;

    ;WITH EtkilenenKullanicilar AS
    (
        SELECT KullaniciID FROM inserted
        UNION
        SELECT KullaniciID FROM deleted
    ),
    Puanlar AS
    (
        SELECT
            E.KullaniciID,
            ISNULL(SUM(T.KazanilanPuan), 0) AS ToplamPuan
        FROM EtkilenenKullanicilar AS E
        LEFT JOIN dbo.TestKayitlari AS T
            ON T.KullaniciID = E.KullaniciID
        GROUP BY E.KullaniciID
    ),
    YeniRutbeler AS
    (
        SELECT
            KullaniciID,
            CASE
                WHEN ToplamPuan >= 200 THEN N'Baş Muhafız'
                WHEN ToplamPuan >= 100 THEN N'Siber Uzman'
                WHEN ToplamPuan >= 50  THEN N'Koruyucu'
                WHEN ToplamPuan >= 25  THEN N'Gözcü'
                ELSE N'Çaylak'
            END AS YeniRutbe
        FROM Puanlar
    )
    UPDATE K
    SET K.Rutbe = Y.YeniRutbe
    FROM dbo.Kullanicilar AS K
    INNER JOIN YeniRutbeler AS Y
        ON K.KullaniciID = Y.KullaniciID
    WHERE K.Rutbe <> Y.YeniRutbe;
END;
GO

-- Tek seferlik: mevcut kullanıcıların rutbelerini de aynı eşiklere göre düzeltir.
;WITH Puanlar AS
(
    SELECT
        K.KullaniciID,
        ISNULL(SUM(T.KazanilanPuan), 0) AS ToplamPuan
    FROM dbo.Kullanicilar AS K
    LEFT JOIN dbo.TestKayitlari AS T
        ON T.KullaniciID = K.KullaniciID
    GROUP BY K.KullaniciID
),
YeniRutbeler AS
(
    SELECT
        KullaniciID,
        CASE
            WHEN ToplamPuan >= 200 THEN N'Baş Muhafız'
            WHEN ToplamPuan >= 100 THEN N'Siber Uzman'
            WHEN ToplamPuan >= 50  THEN N'Koruyucu'
            WHEN ToplamPuan >= 25  THEN N'Gözcü'
            ELSE N'Çaylak'
        END AS YeniRutbe
    FROM Puanlar
)
UPDATE K
SET K.Rutbe = Y.YeniRutbe
FROM dbo.Kullanicilar AS K
INNER JOIN YeniRutbeler AS Y
    ON K.KullaniciID = Y.KullaniciID
WHERE K.Rutbe <> Y.YeniRutbe;
GO

-- Kontrol: puan ile rutbe uyumu.
SELECT
    K.KullaniciAdi,
    K.Rutbe,
    ISNULL(SUM(T.KazanilanPuan), 0) AS ToplamPuan
FROM dbo.Kullanicilar AS K
LEFT JOIN dbo.TestKayitlari AS T
    ON T.KullaniciID = K.KullaniciID
GROUP BY K.KullaniciAdi, K.Rutbe
ORDER BY ToplamPuan DESC;
GO
