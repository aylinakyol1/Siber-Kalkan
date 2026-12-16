CREATE TRIGGER trg_TestKayitlari_IslemTakibi
ON dbo.TestKayitlari
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.IslemLoglari
        (TabloAdi, IslemTuru, IslemAciklamasi)
    SELECT
        N'TestKayitlari',
        CASE
            WHEN EXISTS (SELECT 1 FROM inserted)
             AND EXISTS (SELECT 1 FROM deleted) THEN N'UPDATE'
            WHEN EXISTS (SELECT 1 FROM inserted) THEN N'INSERT'
            ELSE N'DELETE'
        END,
        N'Test kaydı üzerinde işlem yapıldı.';
END;
GO
