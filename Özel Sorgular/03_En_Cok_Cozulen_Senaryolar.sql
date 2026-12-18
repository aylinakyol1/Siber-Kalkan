USE SiberKalkan;
GO

SELECT
    S.SenaryoID,
    S.Baslik,
    COUNT(T.KayitID) AS CozulmeSayisi
FROM Senaryolar_Vakalar AS S
LEFT JOIN TestKayitlari AS T
    ON S.SenaryoID = T.SenaryoID
GROUP BY
    S.SenaryoID,
    S.Baslik
ORDER BY CozulmeSayisi DESC;