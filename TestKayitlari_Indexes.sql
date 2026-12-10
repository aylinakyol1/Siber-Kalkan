USE SiberKalkan;
GO

CREATE NONCLUSTERED INDEX IX_TestKayitlari_KullaniciID
ON dbo.TestKayitlari (KullaniciID);
GO


CREATE NONCLUSTERED INDEX IX_TestKayitlari_SenaryoID
ON dbo.TestKayitlari (SenaryoID);
GO


CREATE NONCLUSTERED INDEX IX_TestKayitlari_CozumTarihi
ON dbo.TestKayitlari (CozumTarihi);
GO