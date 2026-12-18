USE SiberKalkan;
GO
CREATE VIEW vw_OltalamaTespitRaporu
AS
SELECT
    SenaryoID,
    Baslik,
    MesajVeyaVakaMetni,
    SupheliBaglanti,
    OltalamaMi
    FROM Senaryolar_Vakalar
     WHERE OltalamaMi = 1;
     GO
     SELECT *
FROM vw_OltalamaTespitRaporu;