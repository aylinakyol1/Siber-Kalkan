USE SiberKalkan;
GO
CREATE VIEW vw_RiskSeviyesiAnalizi
AS
SELECT
    TurID,
    TurAdi,
    RiskSeviyesi
    FROM DolandiricilikTurleri
    GO
    SELECT *
    FROM vw_RiskSeviyesiAnalizi
    ORDER BY
    CASE RiskSeviyesi
      WHEN N'Düşük' THEN 1
      WHEN N'ORTA' THEN 2
      WHEN N'Yüksek' THEN 3
      ELSE 4
      END ASC;