/* ============================================================================
   Kütüphane Otomasyonu - Tam Sistem ve Test Verisi Tohumlayıcısı (02_seed.sql)
   Önkoşul  : Öncelikle 01_schema.sql betiği çalıştırılmış olmalıdır.
   Özellik  : Tek başına çalışır ve tekrar çalıştırmaya uygundur (idempotent).
   Hesaplar : Yönetici -> admin@isikun.edu.tr / 123456 (İlk girişte şifre değişimi)
              Diğer 8 demo hesap (öğrenci, akademisyen, personel) -> Test1234!
   ============================================================================ */

USE [KutuphaneOtomasyonu_Yeni];
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;
SET ANSI_NULLS ON;
GO
SET QUOTED_IDENTIFIER ON;
GO

BEGIN TRY
    BEGIN TRANSACTION;

    /* ========================================================================
       1. ZORUNLU SİSTEM ROLLERİ (RoleId 1..8 uygulama yönlendirmesiyle eşleşir)
       ======================================================================== */
    SET IDENTITY_INSERT [dbo].[Roles] ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.Roles WHERE RoleId = 1)
        INSERT INTO dbo.Roles (RoleId, RoleName, Description) VALUES (1, N'Yonetici', N'Personel/rol yönetimi, üyelik kuralları, genel raporlar ve sistem ayarları');
    IF NOT EXISTS (SELECT 1 FROM dbo.Roles WHERE RoleId = 2)
        INSERT INTO dbo.Roles (RoleId, RoleName, Description) VALUES (2, N'Referans', N'Banko / Referans: ödünç verme, iade, uzatma, hasar, rezervasyon ve istek listeleme');
    IF NOT EXISTS (SELECT 1 FROM dbo.Roles WHERE RoleId = 3)
        INSERT INTO dbo.Roles (RoleId, RoleName, Description) VALUES (3, N'Katalogcu', N'Fiziksel kaynak ve barkod/raf kaydı, güncelleme ve silme');
    IF NOT EXISTS (SELECT 1 FROM dbo.Roles WHERE RoleId = 4)
        INSERT INTO dbo.Roles (RoleId, RoleName, Description) VALUES (4, N'Arsivci', N'Kurumsal belgeler ve arşiv kayıtları ekleme, güncelleme ve silme');
    IF NOT EXISTS (SELECT 1 FROM dbo.Roles WHERE RoleId = 5)
        INSERT INTO dbo.Roles (RoleId, RoleName, Description) VALUES (5, N'ElektronikKaynaklar', N'E-kitap, e-dergi, veritabanı ve süreli dijital kaynak yönetimi');
    IF NOT EXISTS (SELECT 1 FROM dbo.Roles WHERE RoleId = 6)
        INSERT INTO dbo.Roles (RoleId, RoleName, Description) VALUES (6, N'SatinAlma', N'Talep edilen kaynakların yayınevi/tedarikçi ile satın alma süreci');
    IF NOT EXISTS (SELECT 1 FROM dbo.Roles WHERE RoleId = 7)
        INSERT INTO dbo.Roles (RoleId, RoleName, Description) VALUES (7, N'Ogrenci', N'Öğrenci hesabı (@isik.edu.tr)');
    IF NOT EXISTS (SELECT 1 FROM dbo.Roles WHERE RoleId = 8)
        INSERT INTO dbo.Roles (RoleId, RoleName, Description) VALUES (8, N'Akademisyen', N'Akademisyen hesabı (@isikun.edu.tr)');

    SET IDENTITY_INSERT [dbo].[Roles] OFF;

    /* ========================================================================
       2. ÜYELİK KURALLARI (MemberRuleId 1..6)
       ======================================================================== */
    SET IDENTITY_INSERT [dbo].[MemberRules] ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.MemberRules WHERE MemberRuleId = 1)
        INSERT INTO dbo.MemberRules (MemberRuleId, RuleName, MaxBookLoans, BookLoanDays, BookRenewalDays, MaxMultimediaLoans, MultimediaLoanDays, MultimediaRenewalDays, MaxReserveLoans, ReserveLoanHours, ReserveRenewalHours, MaxRenewalsPerItem, RecallAfterDays, ProcessingFeeAmount, BookLostAfterDays, MultimediaLostAfterDays)
        VALUES (1, N'Lisans', 10, 30, 30, 3, 3, 3, 5, 3, 3, 1, 7, 20.00, 30, 15);
    IF NOT EXISTS (SELECT 1 FROM dbo.MemberRules WHERE MemberRuleId = 2)
        INSERT INTO dbo.MemberRules (MemberRuleId, RuleName, MaxBookLoans, BookLoanDays, BookRenewalDays, MaxMultimediaLoans, MultimediaLoanDays, MultimediaRenewalDays, MaxReserveLoans, ReserveLoanHours, ReserveRenewalHours, MaxRenewalsPerItem, RecallAfterDays, ProcessingFeeAmount, BookLostAfterDays, MultimediaLostAfterDays)
        VALUES (2, N'YuksekLisansDoktora', 20, 30, 30, 3, 3, 3, 5, 3, 3, 1, 7, 20.00, 30, 15);
    IF NOT EXISTS (SELECT 1 FROM dbo.MemberRules WHERE MemberRuleId = 3)
        INSERT INTO dbo.MemberRules (MemberRuleId, RuleName, MaxBookLoans, BookLoanDays, BookRenewalDays, MaxMultimediaLoans, MultimediaLoanDays, MultimediaRenewalDays, MaxReserveLoans, ReserveLoanHours, ReserveRenewalHours, MaxRenewalsPerItem, RecallAfterDays, ProcessingFeeAmount, BookLostAfterDays, MultimediaLostAfterDays)
        VALUES (3, N'OgretimUyesi', 30, 60, 60, 3, 3, 3, 5, 3, 3, 1, 7, 20.00, 30, 15);
    IF NOT EXISTS (SELECT 1 FROM dbo.MemberRules WHERE MemberRuleId = 4)
        INSERT INTO dbo.MemberRules (MemberRuleId, RuleName, MaxBookLoans, BookLoanDays, BookRenewalDays, MaxMultimediaLoans, MultimediaLoanDays, MultimediaRenewalDays, MaxReserveLoans, ReserveLoanHours, ReserveRenewalHours, MaxRenewalsPerItem, RecallAfterDays, ProcessingFeeAmount, BookLostAfterDays, MultimediaLostAfterDays)
        VALUES (4, N'OgretimUyesiYariZamanli', 10, 30, 30, 3, 3, 3, 5, 3, 3, 1, 7, 20.00, 30, 15);
    IF NOT EXISTS (SELECT 1 FROM dbo.MemberRules WHERE MemberRuleId = 5)
        INSERT INTO dbo.MemberRules (MemberRuleId, RuleName, MaxBookLoans, BookLoanDays, BookRenewalDays, MaxMultimediaLoans, MultimediaLoanDays, MultimediaRenewalDays, MaxReserveLoans, ReserveLoanHours, ReserveRenewalHours, MaxRenewalsPerItem, RecallAfterDays, ProcessingFeeAmount, BookLostAfterDays, MultimediaLostAfterDays)
        VALUES (5, N'IdariPersonel', 10, 30, 30, 3, 3, 3, 0, 3, 3, 1, 7, 20.00, 30, 15);
    IF NOT EXISTS (SELECT 1 FROM dbo.MemberRules WHERE MemberRuleId = 6)
        INSERT INTO dbo.MemberRules (MemberRuleId, RuleName, MaxBookLoans, BookLoanDays, BookRenewalDays, MaxMultimediaLoans, MultimediaLoanDays, MultimediaRenewalDays, MaxReserveLoans, ReserveLoanHours, ReserveRenewalHours, MaxRenewalsPerItem, RecallAfterDays, ProcessingFeeAmount, BookLostAfterDays, MultimediaLostAfterDays)
        VALUES (6, N'ILL', 20, 30, 30, 0, 3, 3, 0, 3, 3, 1, 7, 20.00, 30, 15);

    SET IDENTITY_INSERT [dbo].[MemberRules] OFF;

    /* ========================================================================
       3. E-POSTA ALAN ADI KURALLARI
       ======================================================================== */
    IF NOT EXISTS (SELECT 1 FROM dbo.EmailDomainRules WHERE DomainName = N'@isik.edu.tr')
        INSERT INTO dbo.EmailDomainRules (DomainName, DefaultRoleId, DefaultMemberRuleId, IsSelfRegistrationAllowed, IsActive)
        VALUES (N'@isik.edu.tr', 7, 1, 1, 1);

    IF NOT EXISTS (SELECT 1 FROM dbo.EmailDomainRules WHERE DomainName = N'@isikun.edu.tr')
        INSERT INTO dbo.EmailDomainRules (DomainName, DefaultRoleId, DefaultMemberRuleId, IsSelfRegistrationAllowed, IsActive)
        VALUES (N'@isikun.edu.tr', 8, 3, 1, 1);

    /* ========================================================================
       4. VARSAYILAN YÖNETİCİ + 8 TEST KULLANICISI
       ======================================================================== */
    DECLARE @AdminPasswordHash NVARCHAR(256) = CONVERT(NVARCHAR(256), HASHBYTES('SHA2_256', N'123456'), 2);
    DECLARE @TestPasswordHash  NVARCHAR(256) = CONVERT(NVARCHAR(256), HASHBYTES('SHA2_256', N'Test1234!'), 2);

    IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Email = N'admin@isikun.edu.tr')
        INSERT INTO dbo.Users (FullName, Email, PasswordHash, StudentOrStaffNo, Phone, RoleId, MemberRuleId, IsActive, MustChangePassword)
        VALUES (N'Sistem Yöneticisi', N'admin@isikun.edu.tr', @AdminPasswordHash, N'ADM-001', N'02120000000', 1, 5, 1, 1);

    IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Email = N'ayse.yilmaz@isik.edu.tr')
        INSERT INTO dbo.Users (FullName, Email, PasswordHash, StudentOrStaffNo, Phone, RoleId, MemberRuleId, IsActive, MustChangePassword)
        VALUES (N'Ayşe Yılmaz', N'ayse.yilmaz@isik.edu.tr', @TestPasswordHash, N'2023CS104', N'05321112233', 7, 1, 1, 0);

    IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Email = N'mehmet.demir@isik.edu.tr')
        INSERT INTO dbo.Users (FullName, Email, PasswordHash, StudentOrStaffNo, Phone, RoleId, MemberRuleId, IsActive, MustChangePassword)
        VALUES (N'Mehmet Demir', N'mehmet.demir@isik.edu.tr', @TestPasswordHash, N'2025YL012', N'05332223344', 7, 2, 1, 0);

    IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Email = N'prof.kaya@isikun.edu.tr')
        INSERT INTO dbo.Users (FullName, Email, PasswordHash, StudentOrStaffNo, Phone, RoleId, MemberRuleId, IsActive, MustChangePassword)
        VALUES (N'Prof. Dr. Zeynep Kaya', N'prof.kaya@isikun.edu.tr', @TestPasswordHash, N'AKD-108', N'05343334455', 8, 3, 1, 0);

    IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Email = N'referans@isikun.edu.tr')
        INSERT INTO dbo.Users (FullName, Email, PasswordHash, StudentOrStaffNo, Phone, RoleId, MemberRuleId, IsActive, MustChangePassword)
        VALUES (N'Canan Öztürk', N'referans@isikun.edu.tr', @TestPasswordHash, N'PRS-201', N'02120000201', 2, 5, 1, 0);

    IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Email = N'katalog@isikun.edu.tr')
        INSERT INTO dbo.Users (FullName, Email, PasswordHash, StudentOrStaffNo, Phone, RoleId, MemberRuleId, IsActive, MustChangePassword)
        VALUES (N'Emre Şahin', N'katalog@isikun.edu.tr', @TestPasswordHash, N'PRS-301', N'02120000301', 3, 5, 1, 0);

    IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Email = N'arsiv@isikun.edu.tr')
        INSERT INTO dbo.Users (FullName, Email, PasswordHash, StudentOrStaffNo, Phone, RoleId, MemberRuleId, IsActive, MustChangePassword)
        VALUES (N'Selin Arslan', N'arsiv@isikun.edu.tr', @TestPasswordHash, N'PRS-401', N'02120000401', 4, 5, 1, 0);

    IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Email = N'ekaynak@isikun.edu.tr')
        INSERT INTO dbo.Users (FullName, Email, PasswordHash, StudentOrStaffNo, Phone, RoleId, MemberRuleId, IsActive, MustChangePassword)
        VALUES (N'Burak Çelik', N'ekaynak@isikun.edu.tr', @TestPasswordHash, N'PRS-501', N'02120000501', 5, 5, 1, 0);

    IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Email = N'satinalma@isikun.edu.tr')
        INSERT INTO dbo.Users (FullName, Email, PasswordHash, StudentOrStaffNo, Phone, RoleId, MemberRuleId, IsActive, MustChangePassword)
        VALUES (N'Deniz Koç', N'satinalma@isikun.edu.tr', @TestPasswordHash, N'PRS-601', N'02120000601', 6, 5, 1, 0);

    DECLARE @AdminId     INT = (SELECT UserId FROM dbo.Users WHERE Email = N'admin@isikun.edu.tr');
    DECLARE @AyseId      INT = (SELECT UserId FROM dbo.Users WHERE Email = N'ayse.yilmaz@isik.edu.tr');
    DECLARE @MehmetId    INT = (SELECT UserId FROM dbo.Users WHERE Email = N'mehmet.demir@isik.edu.tr');
    DECLARE @KayaId      INT = (SELECT UserId FROM dbo.Users WHERE Email = N'prof.kaya@isikun.edu.tr');
    DECLARE @ReferansId  INT = (SELECT UserId FROM dbo.Users WHERE Email = N'referans@isikun.edu.tr');
    DECLARE @SatinAlmaId INT = (SELECT UserId FROM dbo.Users WHERE Email = N'satinalma@isikun.edu.tr');

    /* ========================================================================
       5. KATEGORİLER (4 Ana + 3 Alt/Ek Kategori)
       ======================================================================== */
    IF NOT EXISTS (SELECT 1 FROM dbo.Categories WHERE CategoryName = N'Bilgisayar ve Yazılım')
        INSERT INTO dbo.Categories (CategoryName, ParentCategoryId) VALUES (N'Bilgisayar ve Yazılım', NULL);
    IF NOT EXISTS (SELECT 1 FROM dbo.Categories WHERE CategoryName = N'Mühendislik ve Temel Bilimler')
        INSERT INTO dbo.Categories (CategoryName, ParentCategoryId) VALUES (N'Mühendislik ve Temel Bilimler', NULL);
    IF NOT EXISTS (SELECT 1 FROM dbo.Categories WHERE CategoryName = N'Sosyal Bilimler ve Tarih')
        INSERT INTO dbo.Categories (CategoryName, ParentCategoryId) VALUES (N'Sosyal Bilimler ve Tarih', NULL);
    IF NOT EXISTS (SELECT 1 FROM dbo.Categories WHERE CategoryName = N'Kurumsal Arşiv ve Süreli Yayınlar')
        INSERT INTO dbo.Categories (CategoryName, ParentCategoryId) VALUES (N'Kurumsal Arşiv ve Süreli Yayınlar', NULL);

    DECLARE @CatBilgisayar INT = (SELECT CategoryId FROM dbo.Categories WHERE CategoryName = N'Bilgisayar ve Yazılım');
    DECLARE @CatMuh        INT = (SELECT CategoryId FROM dbo.Categories WHERE CategoryName = N'Mühendislik ve Temel Bilimler');
    DECLARE @CatSosyal     INT = (SELECT CategoryId FROM dbo.Categories WHERE CategoryName = N'Sosyal Bilimler ve Tarih');
    DECLARE @CatArsiv      INT = (SELECT CategoryId FROM dbo.Categories WHERE CategoryName = N'Kurumsal Arşiv ve Süreli Yayınlar');

    IF NOT EXISTS (SELECT 1 FROM dbo.Categories WHERE CategoryName = N'Yapay Zeka ve Veri Bilimi')
        INSERT INTO dbo.Categories (CategoryName, ParentCategoryId) VALUES (N'Yapay Zeka ve Veri Bilimi', @CatBilgisayar);
    IF NOT EXISTS (SELECT 1 FROM dbo.Categories WHERE CategoryName = N'Veritabanı ve Ağ Sistemleri')
        INSERT INTO dbo.Categories (CategoryName, ParentCategoryId) VALUES (N'Veritabanı ve Ağ Sistemleri', @CatBilgisayar);
    IF NOT EXISTS (SELECT 1 FROM dbo.Categories WHERE CategoryName = N'Edebiyat ve Felsefe')
        INSERT INTO dbo.Categories (CategoryName, ParentCategoryId) VALUES (N'Edebiyat ve Felsefe', NULL);

    DECLARE @CatYZ       INT = (SELECT CategoryId FROM dbo.Categories WHERE CategoryName = N'Yapay Zeka ve Veri Bilimi');
    DECLARE @CatAg       INT = (SELECT CategoryId FROM dbo.Categories WHERE CategoryName = N'Veritabanı ve Ağ Sistemleri');
    DECLARE @CatEdebiyat INT = (SELECT CategoryId FROM dbo.Categories WHERE CategoryName = N'Edebiyat ve Felsefe');

    /* ========================================================================
       6. KAYNAKLAR (19 Kaynak: Fiziksel, Elektronik ve Arşiv)
       ======================================================================== */
    IF NOT EXISTS (SELECT 1 FROM dbo.Resources WHERE Title = N'Veritabanı Sistemleri Tasarımı')
        INSERT INTO dbo.Resources (Title, Author, Publisher, PublicationYear, ISBN_ISSN, CategoryId, ResourceType, EstimatedPrice, Description, CreatedByUserId)
        VALUES (N'Veritabanı Sistemleri Tasarımı', N'Raghu Ramakrishnan', N'Akademi Yayınları', 2022, N'978-975-0001-01-1', @CatBilgisayar, N'Fiziksel', 450.00, N'İlişkisel veritabanı ve sorgu optimizasyonu.', @AdminId);

    IF NOT EXISTS (SELECT 1 FROM dbo.Resources WHERE Title = N'Görsel Programlama Ders Rezerv Kitabı')
        INSERT INTO dbo.Resources (Title, Author, Publisher, PublicationYear, ISBN_ISSN, CategoryId, ResourceType, EstimatedPrice, Description, CreatedByUserId)
        VALUES (N'Görsel Programlama Ders Rezerv Kitabı', N'İ. Ü. Bilgisayar Bölümü', N'Üniversite Yayını', 2025, N'978-975-0001-09-7', @CatBilgisayar, N'Fiziksel', 320.00, N'Rezerv koleksiyonu ders kaynağı.', @AdminId);

    IF NOT EXISTS (SELECT 1 FROM dbo.Resources WHERE Title = N'Yazılım Mühendisliği Belgesel Blu-Ray')
        INSERT INTO dbo.Resources (Title, Author, Publisher, PublicationYear, ISBN_ISSN, CategoryId, ResourceType, EstimatedPrice, Description, CreatedByUserId)
        VALUES (N'Yazılım Mühendisliği Belgesel Blu-Ray', N'TechMedia', N'TechMedia', 2024, NULL, @CatBilgisayar, N'Fiziksel', 280.00, N'Multimedya koleksiyonu kaydı.', @AdminId);

    IF NOT EXISTS (SELECT 1 FROM dbo.Resources WHERE Title = N'Mühendislik Terimleri Ansiklopedisi')
        INSERT INTO dbo.Resources (Title, Author, Publisher, PublicationYear, ISBN_ISSN, CategoryId, ResourceType, EstimatedPrice, Description, CreatedByUserId)
        VALUES (N'Mühendislik Terimleri Ansiklopedisi', N'Komisyon', N'Bilim Yayınları', 2021, N'978-975-0002-01-8', @CatMuh, N'Fiziksel', 900.00, N'Kütüphane içi referans kaynağı.', @AdminId);

    IF NOT EXISTS (SELECT 1 FROM dbo.Resources WHERE Title = N'Bilgisayar Bilimleri Dergisi Cilt 14')
        INSERT INTO dbo.Resources (Title, Author, Publisher, PublicationYear, ISBN_ISSN, CategoryId, ResourceType, EstimatedPrice, Description, CreatedByUserId)
        VALUES (N'Bilgisayar Bilimleri Dergisi Cilt 14', N'Akademik Kurul', N'Üniversite Basımevi', 2023, N'1304-9911', @CatArsiv, N'Fiziksel', 250.00, N'Ciltli basılı dergi koleksiyonu.', @AdminId);

    IF NOT EXISTS (SELECT 1 FROM dbo.Resources WHERE Title = N'Resmi Gazete ve Yükseköğretim Mevzuatı Derlemesi')
        INSERT INTO dbo.Resources (Title, Author, Publisher, PublicationYear, ISBN_ISSN, CategoryId, ResourceType, EstimatedPrice, Description, CreatedByUserId)
        VALUES (N'Resmi Gazete ve Yükseköğretim Mevzuatı Derlemesi', N'T.C. Resmi Yayınlar', N'Devlet Basımevi', 2024, NULL, @CatSosyal, N'Fiziksel', 300.00, N'Devlet dokümanı, ödünç verilemez.', @AdminId);

    IF NOT EXISTS (SELECT 1 FROM dbo.Resources WHERE Title = N'IEEE Xplore Digital Library')
        INSERT INTO dbo.Resources (Title, Author, Publisher, PublicationYear, ISBN_ISSN, CategoryId, ResourceType, EstimatedPrice, Description, CreatedByUserId)
        VALUES (N'IEEE Xplore Digital Library', N'IEEE', N'IEEE', 2026, N'1558-2590', @CatBilgisayar, N'Elektronik', 0.00, N'Mühendislik ve bilgisayar bilimleri veritabanı.', @AdminId);

    IF NOT EXISTS (SELECT 1 FROM dbo.Resources WHERE Title = N'Tarih ve Toplum Süreli Dergisi')
        INSERT INTO dbo.Resources (Title, Author, Publisher, PublicationYear, ISBN_ISSN, CategoryId, ResourceType, EstimatedPrice, Description, CreatedByUserId)
        VALUES (N'Tarih ve Toplum Süreli Dergisi', N'Kurum Yayınları', N'Tarih Vakfı', 2025, N'1300-7009', @CatSosyal, N'Elektronik', 0.00, N'Dönemsel süreli yayın.', @AdminId);

    IF NOT EXISTS (SELECT 1 FROM dbo.Resources WHERE Title = N'C# ile Kurumsal Uygulama Geliştirme (E-Kitap)')
        INSERT INTO dbo.Resources (Title, Author, Publisher, PublicationYear, ISBN_ISSN, CategoryId, ResourceType, EstimatedPrice, Description, CreatedByUserId)
        VALUES (N'C# ile Kurumsal Uygulama Geliştirme (E-Kitap)', N'Andrew Troelsen', N'Apress', 2024, N'978-1-4842-0001-0', @CatMuh, N'Elektronik', 0.00, N'Tam metin erişimli elektronik kitap.', @AdminId);

    IF NOT EXISTS (SELECT 1 FROM dbo.Resources WHERE Title = N'Eski Dönem Ekonomi E-Dergisi (Süresi Dolmuş)')
        INSERT INTO dbo.Resources (Title, Author, Publisher, PublicationYear, ISBN_ISSN, CategoryId, ResourceType, EstimatedPrice, Description, CreatedByUserId)
        VALUES (N'Eski Dönem Ekonomi E-Dergisi (Süresi Dolmuş)', N'Ekonomi Enstitüsü', N'Enstitü Yayınları', 2022, N'2148-0001', @CatSosyal, N'Elektronik', 0.00, N'Lisans süresi bitmiş test kaydı.', @AdminId);

    IF NOT EXISTS (SELECT 1 FROM dbo.Resources WHERE Title = N'Kuruluş Dönemi Senato Tutanakları')
        INSERT INTO dbo.Resources (Title, Author, Publisher, PublicationYear, ISBN_ISSN, CategoryId, ResourceType, EstimatedPrice, Description, CreatedByUserId)
        VALUES (N'Kuruluş Dönemi Senato Tutanakları', N'Üniversite Senatosu', N'Kurumsal Arşiv', 1996, NULL, @CatArsiv, N'Arsiv', 0.00, N'Kurumsal arşiv belgesi.', @AdminId);

    IF NOT EXISTS (SELECT 1 FROM dbo.Resources WHERE Title = N'Clean Code (Temiz Kod)')
        INSERT INTO dbo.Resources (Title, Author, Publisher, PublicationYear, ISBN_ISSN, CategoryId, ResourceType, EstimatedPrice, Description, CreatedByUserId)
        VALUES (N'Clean Code (Temiz Kod)', N'Robert C. Martin', N'Prentice Hall', 2008, N'978-0-13-235088-4', @CatBilgisayar, N'Fiziksel', 520.00, N'Çevik yazılım geliştirme ve temiz kod yazım ilkeleri.', @AdminId);

    IF NOT EXISTS (SELECT 1 FROM dbo.Resources WHERE Title = N'Algoritmalara Giriş (Introduction to Algorithms)')
        INSERT INTO dbo.Resources (Title, Author, Publisher, PublicationYear, ISBN_ISSN, CategoryId, ResourceType, EstimatedPrice, Description, CreatedByUserId)
        VALUES (N'Algoritmalara Giriş (Introduction to Algorithms)', N'Thomas H. Cormen', N'MIT Press', 2022, N'978-0-262-04630-5', @CatYZ, N'Fiziksel', 1250.00, N'Veri yapıları, sıralama, graf algoritmaları ve karmaşıklık analizi.', @AdminId);

    IF NOT EXISTS (SELECT 1 FROM dbo.Resources WHERE Title = N'Suç ve Ceza')
        INSERT INTO dbo.Resources (Title, Author, Publisher, PublicationYear, ISBN_ISSN, CategoryId, ResourceType, EstimatedPrice, Description, CreatedByUserId)
        VALUES (N'Suç ve Ceza', N'Fyodor Dostoyevski', N'İş Bankası Kültür Yayınları', 2020, N'978-975-458-902-3', @CatEdebiyat, N'Fiziksel', 190.00, N'Dünya klasikleri koleksiyonu tam metin baskı.', @AdminId);

    IF NOT EXISTS (SELECT 1 FROM dbo.Resources WHERE Title = N'Derin Öğrenme Temelleri')
        INSERT INTO dbo.Resources (Title, Author, Publisher, PublicationYear, ISBN_ISSN, CategoryId, ResourceType, EstimatedPrice, Description, CreatedByUserId)
        VALUES (N'Derin Öğrenme Temelleri', N'Ian Goodfellow', N'MIT Press', 2019, N'978-975-0005-12-3', @CatYZ, N'Fiziksel', 680.00, N'Yapay sinir ağları ve makine öğrenmesi başvuru kitabı.', @AdminId);

    IF NOT EXISTS (SELECT 1 FROM dbo.Resources WHERE Title = N'Bilgisayar Ağları Eğitim Seti (DVD)')
        INSERT INTO dbo.Resources (Title, Author, Publisher, PublicationYear, ISBN_ISSN, CategoryId, ResourceType, EstimatedPrice, Description, CreatedByUserId)
        VALUES (N'Bilgisayar Ağları Eğitim Seti (DVD)', N'Andrew Tanenbaum', N'Pearson', 2023, N'978-0-13-212695-3', @CatAg, N'Fiziksel', 310.00, N'TCP/IP ve ağ protokolleri multimedya eğitim seti.', @AdminId);

    IF NOT EXISTS (SELECT 1 FROM dbo.Resources WHERE Title = N'ACM Digital Library')
        INSERT INTO dbo.Resources (Title, Author, Publisher, PublicationYear, ISBN_ISSN, CategoryId, ResourceType, EstimatedPrice, Description, CreatedByUserId)
        VALUES (N'ACM Digital Library', N'ACM', N'Association for Computing Machinery', 2026, N'0001-0782', @CatBilgisayar, N'Elektronik', 0.00, N'Bilgisayar bilimleri tam metin akademik veritabanı.', @AdminId);

    IF NOT EXISTS (SELECT 1 FROM dbo.Resources WHERE Title = N'Temiz Yazılım Mimarisi (E-Kitap)')
        INSERT INTO dbo.Resources (Title, Author, Publisher, PublicationYear, ISBN_ISSN, CategoryId, ResourceType, EstimatedPrice, Description, CreatedByUserId)
        VALUES (N'Temiz Yazılım Mimarisi (E-Kitap)', N'Robert C. Martin', N'Pearson', 2024, N'978-0-13-449416-6', @CatBilgisayar, N'Elektronik', 0.00, N'Yazılım mimarisi ve tasarım desenleri e-kitap erişimi.', @AdminId);

    IF NOT EXISTS (SELECT 1 FROM dbo.Resources WHERE Title = N'1998 Akademik Kurul Karar Defteri')
        INSERT INTO dbo.Resources (Title, Author, Publisher, PublicationYear, ISBN_ISSN, CategoryId, ResourceType, EstimatedPrice, Description, CreatedByUserId)
        VALUES (N'1998 Akademik Kurul Karar Defteri', N'Üniversite Rektörlüğü', N'Kurumsal Arşiv', 1998, NULL, @CatArsiv, N'Arsiv', 0.00, N'Özel izinle incelenebilen kurum tarihi arşiv belgesi.', @AdminId);

    DECLARE @ResDb          INT = (SELECT ResourceId FROM dbo.Resources WHERE Title = N'Veritabanı Sistemleri Tasarımı');
    DECLARE @ResRezerv      INT = (SELECT ResourceId FROM dbo.Resources WHERE Title = N'Görsel Programlama Ders Rezerv Kitabı');
    DECLARE @ResBluRay      INT = (SELECT ResourceId FROM dbo.Resources WHERE Title = N'Yazılım Mühendisliği Belgesel Blu-Ray');
    DECLARE @ResAnsiklopedi INT = (SELECT ResourceId FROM dbo.Resources WHERE Title = N'Mühendislik Terimleri Ansiklopedisi');
    DECLARE @ResDergiCilt   INT = (SELECT ResourceId FROM dbo.Resources WHERE Title = N'Bilgisayar Bilimleri Dergisi Cilt 14');
    DECLARE @ResResmiGazete INT = (SELECT ResourceId FROM dbo.Resources WHERE Title = N'Resmi Gazete ve Yükseköğretim Mevzuatı Derlemesi');
    DECLARE @ResIeee        INT = (SELECT ResourceId FROM dbo.Resources WHERE Title = N'IEEE Xplore Digital Library');
    DECLARE @ResTarihDergi  INT = (SELECT ResourceId FROM dbo.Resources WHERE Title = N'Tarih ve Toplum Süreli Dergisi');
    DECLARE @ResCSharpEbook INT = (SELECT ResourceId FROM dbo.Resources WHERE Title = N'C# ile Kurumsal Uygulama Geliştirme (E-Kitap)');
    DECLARE @ResEskiEdergi  INT = (SELECT ResourceId FROM dbo.Resources WHERE Title = N'Eski Dönem Ekonomi E-Dergisi (Süresi Dolmuş)');
    DECLARE @ResArsiv1996   INT = (SELECT ResourceId FROM dbo.Resources WHERE Title = N'Kuruluş Dönemi Senato Tutanakları');
    DECLARE @ResCleanCode   INT = (SELECT ResourceId FROM dbo.Resources WHERE Title = N'Clean Code (Temiz Kod)');
    DECLARE @ResAlgo        INT = (SELECT ResourceId FROM dbo.Resources WHERE Title = N'Algoritmalara Giriş (Introduction to Algorithms)');
    DECLARE @ResSucCeza     INT = (SELECT ResourceId FROM dbo.Resources WHERE Title = N'Suç ve Ceza');
    DECLARE @ResDerin       INT = (SELECT ResourceId FROM dbo.Resources WHERE Title = N'Derin Öğrenme Temelleri');
    DECLARE @ResAgDvd       INT = (SELECT ResourceId FROM dbo.Resources WHERE Title = N'Bilgisayar Ağları Eğitim Seti (DVD)');
    DECLARE @ResAcm         INT = (SELECT ResourceId FROM dbo.Resources WHERE Title = N'ACM Digital Library');
    DECLARE @ResCleanArch   INT = (SELECT ResourceId FROM dbo.Resources WHERE Title = N'Temiz Yazılım Mimarisi (E-Kitap)');
    DECLARE @ResArsiv1998   INT = (SELECT ResourceId FROM dbo.Resources WHERE Title = N'1998 Akademik Kurul Karar Defteri');

    /* ========================================================================
       7. FİZİKSEL KOPYALAR (15 Barkod)
       ======================================================================== */
    IF NOT EXISTS (SELECT 1 FROM dbo.PhysicalCopies WHERE Barcode = N'BRK-10001')
        INSERT INTO dbo.PhysicalCopies (ResourceId, Barcode, ShelfCode, MaterialKind, IsLoanable, Status)
        VALUES (@ResDb, N'BRK-10001', N'A-01-04', N'Kitap', 1, N'Rafta');
    IF NOT EXISTS (SELECT 1 FROM dbo.PhysicalCopies WHERE Barcode = N'BRK-10002')
        INSERT INTO dbo.PhysicalCopies (ResourceId, Barcode, ShelfCode, MaterialKind, IsLoanable, Status)
        VALUES (@ResDb, N'BRK-10002', N'A-01-04', N'Kitap', 1, N'Rafta');
    IF NOT EXISTS (SELECT 1 FROM dbo.PhysicalCopies WHERE Barcode = N'BRK-20001')
        INSERT INTO dbo.PhysicalCopies (ResourceId, Barcode, ShelfCode, MaterialKind, IsLoanable, Status)
        VALUES (@ResRezerv, N'BRK-20001', N'RZV-01-01', N'RezervMateryal', 1, N'Rafta');
    IF NOT EXISTS (SELECT 1 FROM dbo.PhysicalCopies WHERE Barcode = N'BRK-30001')
        INSERT INTO dbo.PhysicalCopies (ResourceId, Barcode, ShelfCode, MaterialKind, IsLoanable, Status)
        VALUES (@ResBluRay, N'BRK-30001', N'MMD-01-02', N'Multimedya', 1, N'Rafta');
    IF NOT EXISTS (SELECT 1 FROM dbo.PhysicalCopies WHERE Barcode = N'BRK-40001')
        INSERT INTO dbo.PhysicalCopies (ResourceId, Barcode, ShelfCode, MaterialKind, IsLoanable, Status)
        VALUES (@ResAnsiklopedi, N'BRK-40001', N'REF-01-01', N'Referans', 0, N'Rafta');
    IF NOT EXISTS (SELECT 1 FROM dbo.PhysicalCopies WHERE Barcode = N'BRK-40002')
        INSERT INTO dbo.PhysicalCopies (ResourceId, Barcode, ShelfCode, MaterialKind, IsLoanable, Status)
        VALUES (@ResDergiCilt, N'BRK-40002', N'DRG-02-05', N'CiltliDergi', 0, N'Rafta');
    IF NOT EXISTS (SELECT 1 FROM dbo.PhysicalCopies WHERE Barcode = N'BRK-40003')
        INSERT INTO dbo.PhysicalCopies (ResourceId, Barcode, ShelfCode, MaterialKind, IsLoanable, Status)
        VALUES (@ResResmiGazete, N'BRK-40003', N'DVL-01-03', N'DevletDokumani', 0, N'Rafta');
    IF NOT EXISTS (SELECT 1 FROM dbo.PhysicalCopies WHERE Barcode = N'BRK-10003')
        INSERT INTO dbo.PhysicalCopies (ResourceId, Barcode, ShelfCode, MaterialKind, IsLoanable, Status)
        VALUES (@ResCleanCode, N'BRK-10003', N'A-02-01', N'Kitap', 1, N'Rafta');
    IF NOT EXISTS (SELECT 1 FROM dbo.PhysicalCopies WHERE Barcode = N'BRK-10004')
        INSERT INTO dbo.PhysicalCopies (ResourceId, Barcode, ShelfCode, MaterialKind, IsLoanable, Status)
        VALUES (@ResCleanCode, N'BRK-10004', N'A-02-01', N'Kitap', 1, N'Rafta');
    IF NOT EXISTS (SELECT 1 FROM dbo.PhysicalCopies WHERE Barcode = N'BRK-10005')
        INSERT INTO dbo.PhysicalCopies (ResourceId, Barcode, ShelfCode, MaterialKind, IsLoanable, Status)
        VALUES (@ResAlgo, N'BRK-10005', N'A-03-02', N'Kitap', 1, N'Rafta');
    IF NOT EXISTS (SELECT 1 FROM dbo.PhysicalCopies WHERE Barcode = N'BRK-10006')
        INSERT INTO dbo.PhysicalCopies (ResourceId, Barcode, ShelfCode, MaterialKind, IsLoanable, Status)
        VALUES (@ResAlgo, N'BRK-10006', N'A-03-02', N'Kitap', 1, N'Rafta');
    IF NOT EXISTS (SELECT 1 FROM dbo.PhysicalCopies WHERE Barcode = N'BRK-10007')
        INSERT INTO dbo.PhysicalCopies (ResourceId, Barcode, ShelfCode, MaterialKind, IsLoanable, Status)
        VALUES (@ResSucCeza, N'BRK-10007', N'B-01-01', N'Kitap', 1, N'Rafta');
    IF NOT EXISTS (SELECT 1 FROM dbo.PhysicalCopies WHERE Barcode = N'BRK-10008')
        INSERT INTO dbo.PhysicalCopies (ResourceId, Barcode, ShelfCode, MaterialKind, IsLoanable, Status)
        VALUES (@ResSucCeza, N'BRK-10008', N'B-01-01', N'Kitap', 1, N'Hasarli');
    IF NOT EXISTS (SELECT 1 FROM dbo.PhysicalCopies WHERE Barcode = N'BRK-10009')
        INSERT INTO dbo.PhysicalCopies (ResourceId, Barcode, ShelfCode, MaterialKind, IsLoanable, Status)
        VALUES (@ResDerin, N'BRK-10009', N'A-04-01', N'Kitap', 1, N'Rafta');
    IF NOT EXISTS (SELECT 1 FROM dbo.PhysicalCopies WHERE Barcode = N'BRK-30002')
        INSERT INTO dbo.PhysicalCopies (ResourceId, Barcode, ShelfCode, MaterialKind, IsLoanable, Status)
        VALUES (@ResAgDvd, N'BRK-30002', N'MMD-01-03', N'Multimedya', 1, N'Rafta');

    /* ========================================================================
       8. ELEKTRONİK KAYNAKLAR VE ARŞİV KAYITLARI
       ======================================================================== */
    IF NOT EXISTS (SELECT 1 FROM dbo.ElectronicResources WHERE ResourceId = @ResIeee)
        INSERT INTO dbo.ElectronicResources (ResourceId, SubType, AccessUrl, LicenseStartDate, LicenseEndDate, IsActive)
        VALUES (@ResIeee, N'Veritabani', N'https://ieeexplore.ieee.org', CAST(N'2026-01-01' AS DATE), CAST(N'2026-12-31' AS DATE), 1);

    IF NOT EXISTS (SELECT 1 FROM dbo.ElectronicResources WHERE ResourceId = @ResTarihDergi)
        INSERT INTO dbo.ElectronicResources (ResourceId, SubType, AccessUrl, LicenseStartDate, LicenseEndDate, IsActive)
        VALUES (@ResTarihDergi, N'Sureli Yayin', N'https://example.edu.tr/sureli-yayinlar/tarih-toplum', CAST(N'2026-01-01' AS DATE), CAST(N'2026-12-31' AS DATE), 1);

    IF NOT EXISTS (SELECT 1 FROM dbo.ElectronicResources WHERE ResourceId = @ResCSharpEbook)
        INSERT INTO dbo.ElectronicResources (ResourceId, SubType, AccessUrl, LicenseStartDate, LicenseEndDate, IsActive)
        VALUES (@ResCSharpEbook, N'E-Kitap', N'https://example.edu.tr/ekitap/csharp-kurumsal', CAST(N'2026-01-01' AS DATE), CAST(N'2026-12-31' AS DATE), 1);

    IF NOT EXISTS (SELECT 1 FROM dbo.ElectronicResources WHERE ResourceId = @ResEskiEdergi)
        INSERT INTO dbo.ElectronicResources (ResourceId, SubType, AccessUrl, LicenseStartDate, LicenseEndDate, IsActive)
        VALUES (@ResEskiEdergi, N'E-Dergi', N'https://example.edu.tr/edergi/ekonomi-arsiv', CAST(N'2025-01-01' AS DATE), CAST(N'2025-12-31' AS DATE), 0);

    IF NOT EXISTS (SELECT 1 FROM dbo.ElectronicResources WHERE ResourceId = @ResAcm)
        INSERT INTO dbo.ElectronicResources (ResourceId, SubType, AccessUrl, LicenseStartDate, LicenseEndDate, IsActive)
        VALUES (@ResAcm, N'Veritabani', N'https://dl.acm.org', CAST(N'2026-01-01' AS DATE), CAST(N'2026-12-31' AS DATE), 1);

    IF NOT EXISTS (SELECT 1 FROM dbo.ElectronicResources WHERE ResourceId = @ResCleanArch)
        INSERT INTO dbo.ElectronicResources (ResourceId, SubType, AccessUrl, LicenseStartDate, LicenseEndDate, IsActive)
        VALUES (@ResCleanArch, N'E-Kitap', N'https://example.edu.tr/ekitap/temiz-mimari', CAST(N'2026-01-01' AS DATE), CAST(N'2026-12-31' AS DATE), 1);

    IF NOT EXISTS (SELECT 1 FROM dbo.ArchiveItems WHERE ArchiveCode = N'ARS-1996-001')
        INSERT INTO dbo.ArchiveItems (ResourceId, ArchiveCode, CollectionName, DocumentDateStr, PhysicalLocation, DigitalFilePath, AccessCondition)
        VALUES (@ResArsiv1996, N'ARS-1996-001', N'Kurumsal Yönetim Arşivi', N'1996', N'Arşiv Dolap-03 / Kutu-12', NULL, N'Kutuphane Ici');

    IF NOT EXISTS (SELECT 1 FROM dbo.ArchiveItems WHERE ArchiveCode = N'ARS-1998-002')
        INSERT INTO dbo.ArchiveItems (ResourceId, ArchiveCode, CollectionName, DocumentDateStr, PhysicalLocation, DigitalFilePath, AccessCondition)
        VALUES (@ResArsiv1998, N'ARS-1998-002', N'Kurumsal Yönetim Arşivi', N'1998', N'Arşiv Dolap-04 / Kutu-02', NULL, N'Izinle');

    /* ========================================================================
       9. ÖDÜNÇ İŞLEMLERİ (5 Aktif + 2 Geçmiş İade)
       ======================================================================== */
    DECLARE @Copy10001 INT = (SELECT CopyId FROM dbo.PhysicalCopies WHERE Barcode = N'BRK-10001');
    DECLARE @Copy10003 INT = (SELECT CopyId FROM dbo.PhysicalCopies WHERE Barcode = N'BRK-10003');
    DECLARE @Copy10004 INT = (SELECT CopyId FROM dbo.PhysicalCopies WHERE Barcode = N'BRK-10004');
    DECLARE @Copy10005 INT = (SELECT CopyId FROM dbo.PhysicalCopies WHERE Barcode = N'BRK-10005');
    DECLARE @Copy10006 INT = (SELECT CopyId FROM dbo.PhysicalCopies WHERE Barcode = N'BRK-10006');
    DECLARE @Copy10007 INT = (SELECT CopyId FROM dbo.PhysicalCopies WHERE Barcode = N'BRK-10007');
    DECLARE @Copy10008 INT = (SELECT CopyId FROM dbo.PhysicalCopies WHERE Barcode = N'BRK-10008');
    DECLARE @Copy10009 INT = (SELECT CopyId FROM dbo.PhysicalCopies WHERE Barcode = N'BRK-10009');
    DECLARE @Copy30002 INT = (SELECT CopyId FROM dbo.PhysicalCopies WHERE Barcode = N'BRK-30002');

    IF NOT EXISTS (SELECT 1 FROM dbo.Loans WHERE CopyId = @Copy10003 AND ReturnDate IS NULL)
    BEGIN
        INSERT INTO dbo.Loans (CopyId, UserId, IssuedByUserId, LoanDate, DueDate, RenewalCount)
        VALUES (@Copy10003, @AyseId, @ReferansId, DATEADD(DAY, -5, SYSDATETIME()), DATEADD(DAY, 25, SYSDATETIME()), 0);
        UPDATE dbo.PhysicalCopies SET Status = N'Oduncte' WHERE CopyId = @Copy10003;
    END

    IF NOT EXISTS (SELECT 1 FROM dbo.Loans WHERE CopyId = @Copy30002 AND ReturnDate IS NULL)
    BEGIN
        INSERT INTO dbo.Loans (CopyId, UserId, IssuedByUserId, LoanDate, DueDate, RenewalCount)
        VALUES (@Copy30002, @AyseId, @ReferansId, DATEADD(DAY, -1, SYSDATETIME()), DATEADD(DAY, 2, SYSDATETIME()), 0);
        UPDATE dbo.PhysicalCopies SET Status = N'Oduncte' WHERE CopyId = @Copy30002;
    END

    IF NOT EXISTS (SELECT 1 FROM dbo.Loans WHERE CopyId = @Copy10001 AND ReturnDate IS NULL)
    BEGIN
        INSERT INTO dbo.Loans (CopyId, UserId, IssuedByUserId, LoanDate, DueDate, RenewalCount)
        VALUES (@Copy10001, @AyseId, @ReferansId, DATEADD(DAY, -34, SYSDATETIME()), DATEADD(DAY, -4, SYSDATETIME()), 0);
        UPDATE dbo.PhysicalCopies SET Status = N'Oduncte' WHERE CopyId = @Copy10001;
    END

    IF NOT EXISTS (SELECT 1 FROM dbo.Loans WHERE CopyId = @Copy10005 AND ReturnDate IS NULL)
    BEGIN
        INSERT INTO dbo.Loans (CopyId, UserId, IssuedByUserId, LoanDate, DueDate, RenewalCount)
        VALUES (@Copy10005, @MehmetId, @ReferansId, DATEADD(DAY, -42, SYSDATETIME()), DATEADD(DAY, -12, SYSDATETIME()), 1);
        UPDATE dbo.PhysicalCopies SET Status = N'Oduncte' WHERE CopyId = @Copy10005;
    END

    IF NOT EXISTS (SELECT 1 FROM dbo.Loans WHERE CopyId = @Copy10007 AND ReturnDate IS NULL)
    BEGIN
        INSERT INTO dbo.Loans (CopyId, UserId, IssuedByUserId, LoanDate, DueDate, RenewalCount)
        VALUES (@Copy10007, @KayaId, @ReferansId, DATEADD(DAY, -10, SYSDATETIME()), DATEADD(DAY, 50, SYSDATETIME()), 0);
        UPDATE dbo.PhysicalCopies SET Status = N'Oduncte' WHERE CopyId = @Copy10007;
    END

    IF NOT EXISTS (SELECT 1 FROM dbo.Loans WHERE CopyId = @Copy10004 AND UserId = @AyseId AND ReturnDate IS NOT NULL)
        INSERT INTO dbo.Loans (CopyId, UserId, IssuedByUserId, ReturnedByUserId, LoanDate, DueDate, ReturnDate, RenewalCount)
        VALUES (@Copy10004, @AyseId, @ReferansId, @ReferansId, DATEADD(DAY, -45, SYSDATETIME()), DATEADD(DAY, -15, SYSDATETIME()), DATEADD(DAY, -18, SYSDATETIME()), 0);

    IF NOT EXISTS (SELECT 1 FROM dbo.Loans WHERE CopyId = @Copy10009 AND UserId = @AyseId AND ReturnDate IS NOT NULL)
        INSERT INTO dbo.Loans (CopyId, UserId, IssuedByUserId, ReturnedByUserId, LoanDate, DueDate, ReturnDate, RenewalCount)
        VALUES (@Copy10009, @AyseId, @ReferansId, @ReferansId, DATEADD(DAY, -53, SYSDATETIME()), DATEADD(DAY, -23, SYSDATETIME()), DATEADD(DAY, -20, SYSDATETIME()), 0);

    DECLARE @AyseLateLoanId INT = (SELECT TOP 1 LoanId FROM dbo.Loans WHERE CopyId = @Copy10009 AND UserId = @AyseId AND ReturnDate IS NOT NULL ORDER BY LoanId DESC);

    /* ========================================================================
       10. CEZALAR VE HASAR RAPORLARI
       ======================================================================== */
    IF NOT EXISTS (SELECT 1 FROM dbo.Fines WHERE UserId = @AyseId AND LoanId = @AyseLateLoanId)
        INSERT INTO dbo.Fines (LoanId, UserId, FineType, LateDays, Amount, IsPaid, PaidAt)
        VALUES (@AyseLateLoanId, @AyseId, N'Gecikme', 3, 3.00, 0, NULL);

    IF NOT EXISTS (SELECT 1 FROM dbo.Fines WHERE UserId = @AyseId AND IsPaid = 1 AND Amount = 5.00)
        INSERT INTO dbo.Fines (LoanId, UserId, FineType, LateDays, Amount, IsPaid, PaidAt)
        VALUES (NULL, @AyseId, N'Gecikme', 5, 5.00, 1, DATEADD(DAY, -10, SYSDATETIME()));

    IF NOT EXISTS (SELECT 1 FROM dbo.Fines WHERE UserId = @MehmetId AND FineType = N'Hasar' AND IsPaid = 0)
        INSERT INTO dbo.Fines (LoanId, UserId, FineType, LateDays, Amount, IsPaid, PaidAt)
        VALUES (NULL, @MehmetId, N'Hasar', 0, 45.00, 0, NULL);

    IF NOT EXISTS (SELECT 1 FROM dbo.DamagedItemReports WHERE CopyId = @Copy10008 AND IsResolved = 0)
        INSERT INTO dbo.DamagedItemReports (CopyId, LoanId, ReportedByUserId, DamageDescription, Severity, IsResolved)
        VALUES (@Copy10008, NULL, @ReferansId, N'Cilt sırtında açılma ve ilk sayfalarda yırtılma tespit edildi.', N'Orta', 0);

    /* ========================================================================
       11. REZERVASYONLAR (1 Hazır + 3 Beklemede)
       ======================================================================== */
    IF NOT EXISTS (SELECT 1 FROM dbo.Reservations WHERE ResourceId = @ResAlgo AND UserId = @AyseId AND Status IN (N'Beklemede', N'Hazir'))
    BEGIN
        INSERT INTO dbo.Reservations (ResourceId, AssignedCopyId, UserId, ReservedAt, ReadyUntil, Status)
        VALUES (@ResAlgo, @Copy10006, @AyseId, DATEADD(DAY, -2, SYSDATETIME()), DATEADD(DAY, 2, SYSDATETIME()), N'Hazir');
        UPDATE dbo.PhysicalCopies SET Status = N'Rezerve' WHERE CopyId = @Copy10006;
    END

    IF NOT EXISTS (SELECT 1 FROM dbo.Reservations WHERE ResourceId = @ResSucCeza AND UserId = @AyseId AND Status IN (N'Beklemede', N'Hazir'))
        INSERT INTO dbo.Reservations (ResourceId, AssignedCopyId, UserId, ReservedAt, ReadyUntil, Status)
        VALUES (@ResSucCeza, NULL, @AyseId, DATEADD(HOUR, -6, SYSDATETIME()), NULL, N'Beklemede');

    IF NOT EXISTS (SELECT 1 FROM dbo.Reservations WHERE ResourceId = @ResAgDvd AND UserId = @KayaId AND Status IN (N'Beklemede', N'Hazir'))
        INSERT INTO dbo.Reservations (ResourceId, AssignedCopyId, UserId, ReservedAt, ReadyUntil, Status)
        VALUES (@ResAgDvd, NULL, @KayaId, DATEADD(DAY, -1, SYSDATETIME()), NULL, N'Beklemede');

    IF NOT EXISTS (SELECT 1 FROM dbo.Reservations WHERE ResourceId = @ResDb AND UserId = @MehmetId AND Status IN (N'Beklemede', N'Hazir'))
        INSERT INTO dbo.Reservations (ResourceId, AssignedCopyId, UserId, ReservedAt, ReadyUntil, Status)
        VALUES (@ResDb, NULL, @MehmetId, DATEADD(HOUR, -3, SYSDATETIME()), NULL, N'Beklemede');

    /* ========================================================================
       12. OKUMA LİSTELERİ VE KAYNAK TALEPLERİ / SATIN ALMA
       ======================================================================== */
    IF NOT EXISTS (SELECT 1 FROM dbo.UserReadingLists WHERE UserId = @AyseId AND ListName = N'Vize Hazırlık Kaynakları')
        INSERT INTO dbo.UserReadingLists (UserId, ListName) VALUES (@AyseId, N'Vize Hazırlık Kaynakları');

    IF NOT EXISTS (SELECT 1 FROM dbo.UserReadingLists WHERE UserId = @AyseId AND ListName = N'Yazılım Mühendisliği')
        INSERT INTO dbo.UserReadingLists (UserId, ListName) VALUES (@AyseId, N'Yazılım Mühendisliği');

    IF NOT EXISTS (SELECT 1 FROM dbo.UserReadingLists WHERE UserId = @KayaId AND ListName = N'Ders Okuma Listesi')
        INSERT INTO dbo.UserReadingLists (UserId, ListName) VALUES (@KayaId, N'Ders Okuma Listesi');

    DECLARE @ListVize    INT = (SELECT TOP 1 ReadingListId FROM dbo.UserReadingLists WHERE UserId = @AyseId AND ListName = N'Vize Hazırlık Kaynakları');
    DECLARE @ListYazilim INT = (SELECT TOP 1 ReadingListId FROM dbo.UserReadingLists WHERE UserId = @AyseId AND ListName = N'Yazılım Mühendisliği');
    DECLARE @ListDers    INT = (SELECT TOP 1 ReadingListId FROM dbo.UserReadingLists WHERE UserId = @KayaId AND ListName = N'Ders Okuma Listesi');

    IF NOT EXISTS (SELECT 1 FROM dbo.ReadingListItems WHERE ReadingListId = @ListVize AND ResourceId = @ResDb)
        INSERT INTO dbo.ReadingListItems (ReadingListId, ResourceId) VALUES (@ListVize, @ResDb);
    IF NOT EXISTS (SELECT 1 FROM dbo.ReadingListItems WHERE ReadingListId = @ListVize AND ResourceId = @ResCleanCode)
        INSERT INTO dbo.ReadingListItems (ReadingListId, ResourceId) VALUES (@ListVize, @ResCleanCode);
    IF NOT EXISTS (SELECT 1 FROM dbo.ReadingListItems WHERE ReadingListId = @ListVize AND ResourceId = @ResCSharpEbook)
        INSERT INTO dbo.ReadingListItems (ReadingListId, ResourceId) VALUES (@ListVize, @ResCSharpEbook);

    IF NOT EXISTS (SELECT 1 FROM dbo.ReadingListItems WHERE ReadingListId = @ListYazilim AND ResourceId = @ResIeee)
        INSERT INTO dbo.ReadingListItems (ReadingListId, ResourceId) VALUES (@ListYazilim, @ResIeee);
    IF NOT EXISTS (SELECT 1 FROM dbo.ReadingListItems WHERE ReadingListId = @ListYazilim AND ResourceId = @ResCleanArch)
        INSERT INTO dbo.ReadingListItems (ReadingListId, ResourceId) VALUES (@ListYazilim, @ResCleanArch);

    IF NOT EXISTS (SELECT 1 FROM dbo.ReadingListItems WHERE ReadingListId = @ListDers AND ResourceId = @ResAlgo)
        INSERT INTO dbo.ReadingListItems (ReadingListId, ResourceId) VALUES (@ListDers, @ResAlgo);
    IF NOT EXISTS (SELECT 1 FROM dbo.ReadingListItems WHERE ReadingListId = @ListDers AND ResourceId = @ResDerin)
        INSERT INTO dbo.ReadingListItems (ReadingListId, ResourceId) VALUES (@ListDers, @ResDerin);

    IF NOT EXISTS (SELECT 1 FROM dbo.ResourceRequests WHERE RequestedByUserId = @AyseId AND Title = N'Designing Data-Intensive Applications')
        INSERT INTO dbo.ResourceRequests (RequestedByUserId, Title, Author, Publisher, ISBN_ISSN, SuggestedType, Justification, Status)
        VALUES (@AyseId, N'Designing Data-Intensive Applications', N'Martin Kleppmann', N'O''Reilly', N'978-1-449-37332-0', N'Fiziksel', N'Dağıtık sistemler ve veritabanı dersi için temel kaynak.', N'Onaylandi');

    IF NOT EXISTS (SELECT 1 FROM dbo.ResourceRequests WHERE RequestedByUserId = @AyseId AND Title = N'The Pragmatic Programmer (E-Kitap)')
        INSERT INTO dbo.ResourceRequests (RequestedByUserId, Title, Author, Publisher, ISBN_ISSN, SuggestedType, Justification, Status)
        VALUES (@AyseId, N'The Pragmatic Programmer (E-Kitap)', N'David Thomas', N'Addison-Wesley', N'978-0-13-595705-9', N'Elektronik', N'Yazılım mühendisliği projeleri için uzaktan erişim.', N'Beklemede');

    IF NOT EXISTS (SELECT 1 FROM dbo.ResourceRequests WHERE RequestedByUserId = @KayaId AND Title = N'Yapay Zeka: Modern Bir Yaklaşım')
        INSERT INTO dbo.ResourceRequests (RequestedByUserId, Title, Author, Publisher, ISBN_ISSN, SuggestedType, Justification, Status)
        VALUES (@KayaId, N'Yapay Zeka: Modern Bir Yaklaşım', N'Stuart Russell', N'Pearson', N'978-0-13-461099-3', N'Fiziksel', N'Yapay zeka dersi için 3 kopya talep edilmektedir.', N'Satinalmada');

    DECLARE @ReqKayaId INT = (SELECT TOP 1 RequestId FROM dbo.ResourceRequests WHERE RequestedByUserId = @KayaId AND Title = N'Yapay Zeka: Modern Bir Yaklaşım');

    IF NOT EXISTS (SELECT 1 FROM dbo.PurchaseOrders WHERE RequestId = @ReqKayaId)
        INSERT INTO dbo.PurchaseOrders (RequestId, CreatedByUserId, SupplierName, ResourceTitle, Quantity, UnitPrice, Status)
        VALUES (@ReqKayaId, @SatinAlmaId, N'Akademi Kitap Dağıtım', N'Yapay Zeka: Modern Bir Yaklaşım', 3, 890.00, N'SiparisVerildi');

    /* ========================================================================
       13. ÖRNEK MAİL KUYRUĞU BİLDİRİMLERİ
       ======================================================================== */
    IF NOT EXISTS (SELECT 1 FROM dbo.MailQueue WHERE UserId = @AyseId AND MailType = N'Rezervasyon')
        INSERT INTO dbo.MailQueue (UserId, ToEmail, MailType, Subject, Body, IsSent)
        VALUES (@AyseId, N'ayse.yilmaz@isik.edu.tr', N'Rezervasyon', N'Rezerve Ettiğiniz Kaynak Hazır', N'"Algoritmalara Giriş (Introduction to Algorithms)" kaynağı bankoda ayrılmıştır. 2 gün içinde teslim alabilirsiniz.', 0);

    IF NOT EXISTS (SELECT 1 FROM dbo.MailQueue WHERE UserId = @AyseId AND MailType = N'Bilgi')
        INSERT INTO dbo.MailQueue (UserId, ToEmail, MailType, Subject, Body, IsSent)
        VALUES (@AyseId, N'ayse.yilmaz@isik.edu.tr', N'Bilgi', N'Kütüphane Hesabınız Aktif', N'Kütüphane otomasyon sistemi test hesabınıza hoş geldiniz.', 1);

    COMMIT TRANSACTION;
    PRINT N'Veritabanı tohumlama işlemi başarıyla tamamlandı.';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
GO
