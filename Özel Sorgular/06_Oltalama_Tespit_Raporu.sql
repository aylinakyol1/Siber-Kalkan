USE SiberKalkan;
GO
SELECT
    SenaryoID,
    Baslik,
    MesajVeyaVakaMetni,
    SupheliBaglanti,
    OltalamaMi
    FROM Senaryolar_Vakalar
    WHERE OltalamaMi = 1;