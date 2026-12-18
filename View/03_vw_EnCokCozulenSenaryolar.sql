USE SiberKalkan;
GO
CREATE VIEW vw_EnCokCozulenSenaryolar
AS
SELECT
   S.SenaryoID,
   S.Baslik,
   COUNT(T.KayitID) AS CozulmeSayisi
   FROM Senaryolar_Vakalar AS S
   LEFT JOIN TestKayitlari AS T
   ON S.SenaryoID = T.SenaryoID
   GROUP BY
    S.SenaryoID,
    S.Baslik;
    GO
    SELECT *
FROM vw_EnCokCozulenSenaryolar;