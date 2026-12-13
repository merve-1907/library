/* ============================================================================
   TEHLIKE / DANGER: Veritabanini Tamamen Sifirlama Betigi (99_reset_DANGER.sql)
   ----------------------------------------------------------------------------
   BU BETIK [KutuphaneOtomasyonu_Yeni] VERITABANINI VE ICINDEKI TUM VERILERI
   KALICI OLARAK SILER! Test oncesi temiz kurulum yapmak icin kullanilir.

   Guvenlik Kilidi:
   Varsayilan olarak @ConfirmReset = N'NO' ayarlidir; yanlislikla calistirirsaniz
   veritabani SILINMEZ. Sifirlama islemini gerceklestirmek icin asagidaki satiri
   N'RESET' olarak degistirip calistirin, ardindan sirayla 01_schema.sql ve
   02_seed.sql betiklerini calistirin.
   ============================================================================ */

USE [master];
GO

SET NOCOUNT ON;
GO

DECLARE @ConfirmReset NVARCHAR(10) = N'NO'; -- Sifirlamak icin 'NO' yerine 'RESET' yazin

IF @ConfirmReset <> N'RESET'
BEGIN
    RAISERROR(N'ISLEM DURDURULDU: Veritabani silinmedi. Onaylamak icin @ConfirmReset degerini ''RESET'' yapin.', 16, 1);
    RETURN;
END;

IF DB_ID(N'KutuphaneOtomasyonu_Yeni') IS NULL
BEGIN
    PRINT N'KutuphaneOtomasyonu_Yeni veritabani zaten bulunmuyor. 01_schema.sql ve 02_seed.sql ile kurabilirsiniz.';
    RETURN;
END;

-- Acik SSMS sekmeleri veya uygulama baglanti havuzlari varsa dusurup veritabanini sil
EXEC(N'
    ALTER DATABASE [KutuphaneOtomasyonu_Yeni] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE [KutuphaneOtomasyonu_Yeni];
');

PRINT N'KutuphaneOtomasyonu_Yeni veritabani tamamen silindi. Yeniden kurmak icin once 01_schema.sql, sonra 02_seed.sql calistirin.';
GO
