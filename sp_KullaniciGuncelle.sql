ALTER PROCEDURE dbo.sp_KullaniciGuncelle
    @KullaniciID INT,
    @KullaniciAdi NVARCHAR(50),
    @Eposta NVARCHAR(100),
    @Rutbe NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.Kullanicilar
    SET
        KullaniciAdi = @KullaniciAdi,
        Eposta = @Eposta,
        Rutbe = @Rutbe
    WHERE KullaniciID = @KullaniciID;
END;