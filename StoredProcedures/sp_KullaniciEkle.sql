ALTER PROCEDURE dbo.sp_KullaniciEkle
    @KullaniciAdi NVARCHAR(50),
    @Eposta NVARCHAR(100),
    @Rutbe NVARCHAR(50) = N'Çaylak',
    @KayİtTarihi DATETIME = NULL
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.Kullanicilar (
        KullaniciAdi,
        Eposta,
        Rutbe,
        KayİtTarihi
    )
    VALUES (
        @KullaniciAdi,
        @Eposta,
        @Rutbe,
        ISNULL(@KayİtTarihi, GETDATE())
    );
END;