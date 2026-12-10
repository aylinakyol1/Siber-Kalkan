USE SiberKalkan;
GO

CREATE TRIGGER trg_TestKayitlari_ToplamPuan
ON dbo.TestKayitlari
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;

    ;WITH PuanHareketleri AS
    (
        SELECT KullaniciID, SUM(PuanDegisimi) AS PuanDegisimi
        FROM
        (
            SELECT KullaniciID, KazanilanPuan AS PuanDegisimi
            FROM inserted

            UNION ALL

            SELECT KullaniciID, -KazanilanPuan AS PuanDegisimi
            FROM deleted
        ) AS Hareketler
        GROUP BY KullaniciID
    )

    UPDATE K
    SET ToplamPuan = ISNULL(K.ToplamPuan, 0) + P.PuanDegisimi
    FROM dbo.Kullanicilar AS K
    INNER JOIN PuanHareketleri AS P
        ON K.KullaniciID = P.KullaniciID
    WHERE P.PuanDegisimi <> 0;
END;