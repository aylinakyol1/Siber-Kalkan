USE SiberKalkan;
GO
SELECT
    TurID,
    TurAdi,
    RiskSeviyesi
FROM DolandiricilikTurleri
ORDER BY
    CASE RiskSeviyesi
        WHEN N'Düşük' THEN 1
        WHEN N'Orta' THEN 2
        WHEN N'Yüksek' THEN 3
        ELSE 4
    END ASC;
