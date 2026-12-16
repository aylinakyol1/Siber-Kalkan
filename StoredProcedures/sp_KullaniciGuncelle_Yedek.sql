CREATE PROCEDURE dbo.sp_KullaniciGuncelle
    @KullaniciID INT,
    @KullaniciAdi NVARCHAR(50),
    @Eposta NVARCHAR(100),
    @ToplamPuan INT,
    @Rutbe NVARCHAR(50),
    @DogruSayisi INT,
    @YanlisSayisi INT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.Kullanicilar
    SET
        KullaniciAdi = @KullaniciAdi,
        Eposta = @Eposta,
        ToplamPuan = @ToplamPuan,
        Rutbe = @Rutbe,
        DogruSayisi = @DogruSayisi,
        YanlisSayisi = @YanlisSayisi
    WHERE KullaniciID = @KullaniciID;
END;