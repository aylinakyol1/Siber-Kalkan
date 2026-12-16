CREATE PROCEDURE [dbo].[sp_KullaniciEkle]
    @KullaniciAdi NVARCHAR(50),
    @Eposta NVARCHAR(100),
    @ToplamPuan INT = 0,
    @Rutbe NVARCHAR(50) = N'Çaylak',
    @DogruSayisi INT = 0,
    @YanlisSayisi INT = 0,
    @KayıtTarihi DATETIME = NULL
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.Kullanicilar (
        KullaniciAdi,
        Eposta,
        ToplamPuan,
        Rutbe,
        DogruSayisi,
        YanlisSayisi,
        KayıtTarihi
    )
    VALUES (
        @KullaniciAdi,
        @Eposta,
        @ToplamPuan,
        @Rutbe,
        @DogruSayisi,
        @YanlisSayisi,
        ISNULL(@KayıtTarihi, GETDATE())
    );
END;