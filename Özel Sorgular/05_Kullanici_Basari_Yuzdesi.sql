USE SiberKalkan;
GO

SELECT
    K.KullaniciID,
    K.KullaniciAdi,
    COUNT(T.KayitID) AS ToplamTest,
    SUM(CASE WHEN T.DogruMu = 1 THEN 1 ELSE 0 END) AS DogruCevap,
    CASE
        WHEN COUNT(T.KayitID) = 0 THEN 0
        ELSE
            CAST(
                SUM(CASE WHEN T.DogruMu = 1 THEN 1 ELSE 0 END) * 100.0
                / COUNT(T.KayitID)
                AS DECIMAL(5,2)
            )
    END AS BasariYuzdesi
FROM Kullanicilar AS K
LEFT JOIN TestKayitlari AS T
    ON K.KullaniciID = T.KullaniciID
GROUP BY
    K.KullaniciID,
    K.KullaniciAdi
ORDER BY BasariYuzdesi DESC;