USE SiberKalkan;
GO
CREATE VIEW vw_DolandiricilikTuruRaporu
AS
SELECT 
  D.TurID,
  D.TurAdi,
  D.RiskSeviyesi,
  S.SenaryoID,
  S.Baslik
  FROM DolandiricilikTurleri AS D
  INNER JOIN Senaryolar_Vakalar AS S
  ON D.TurID = S.TurID
  GO
  SELECT *
FROM vw_DolandiricilikTuruRaporu;
