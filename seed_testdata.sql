USE [KutuphaneOtomasyonu_Yeni];
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

BEGIN TRANSACTION;

DECLARE @AdminId INT = (SELECT TOP 1 UserId FROM dbo.Users ORDER BY UserId ASC);
DECLARE @TestPasswordHash NVARCHAR(256) = CONVERT(NVARCHAR(256), HASHBYTES('SHA2_256', N'Test1234!'), 2);

/* =========================================================
   1. TEST KULLANICILARI (Sifre: Test1234!)
   ========================================================= */
IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Email = N'ayse.yilmaz@isik.edu.tr')
    INSERT INTO dbo.Users (FullName, Email, PasswordHash, StudentOrStaffNo, Phone, RoleId, MemberRuleId, IsActive, MustChangePassword)
    VALUES (N'Ayse Yilmaz', N'ayse.yilmaz@isik.edu.tr', @TestPasswordHash, N'2023CS104', N'05321112233', 7, 1, 1, 0);

IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Email = N'mehmet.demir@isik.edu.tr')
    INSERT INTO dbo.Users (FullName, Email, PasswordHash, StudentOrStaffNo, Phone, RoleId, MemberRuleId, IsActive, MustChangePassword)
    VALUES (N'Mehmet Demir', N'mehmet.demir@isik.edu.tr', @TestPasswordHash, N'2025YL012', N'05332223344', 7, 2, 1, 0);

IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Email = N'prof.kaya@isikun.edu.tr')
    INSERT INTO dbo.Users (FullName, Email, PasswordHash, StudentOrStaffNo, Phone, RoleId, MemberRuleId, IsActive, MustChangePassword)
    VALUES (N'Prof. Dr. Zeynep Kaya', N'prof.kaya@isikun.edu.tr', @TestPasswordHash, N'AKD-108', N'05343334455', 8, 3, 1, 0);

IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Email = N'referans@isikun.edu.tr')
    INSERT INTO dbo.Users (FullName, Email, PasswordHash, StudentOrStaffNo, Phone, RoleId, MemberRuleId, IsActive, MustChangePassword)
    VALUES (N'Canan Ozturk', N'referans@isikun.edu.tr', @TestPasswordHash, N'PRS-201', N'02120000201', 2, 5, 1, 0);

IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Email = N'katalog@isikun.edu.tr')
    INSERT INTO dbo.Users (FullName, Email, PasswordHash, StudentOrStaffNo, Phone, RoleId, MemberRuleId, IsActive, MustChangePassword)
    VALUES (N'Emre Sahin', N'katalog@isikun.edu.tr', @TestPasswordHash, N'PRS-301', N'02120000301', 3, 5, 1, 0);

IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Email = N'arsiv@isikun.edu.tr')
    INSERT INTO dbo.Users (FullName, Email, PasswordHash, StudentOrStaffNo, Phone, RoleId, MemberRuleId, IsActive, MustChangePassword)
    VALUES (N'Selin Arslan', N'arsiv@isikun.edu.tr', @TestPasswordHash, N'PRS-401', N'02120000401', 4, 5, 1, 0);

IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Email = N'ekaynak@isikun.edu.tr')
    INSERT INTO dbo.Users (FullName, Email, PasswordHash, StudentOrStaffNo, Phone, RoleId, MemberRuleId, IsActive, MustChangePassword)
    VALUES (N'Burak Celik', N'ekaynak@isikun.edu.tr', @TestPasswordHash, N'PRS-501', N'02120000501', 5, 5, 1, 0);

IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Email = N'satinalma@isikun.edu.tr')
    INSERT INTO dbo.Users (FullName, Email, PasswordHash, StudentOrStaffNo, Phone, RoleId, MemberRuleId, IsActive, MustChangePassword)
    VALUES (N'Deniz Koc', N'satinalma@isikun.edu.tr', @TestPasswordHash, N'PRS-601', N'02120000601', 6, 5, 1, 0);

DECLARE @AyseId INT = (SELECT UserId FROM dbo.Users WHERE Email = N'ayse.yilmaz@isik.edu.tr');
DECLARE @MehmetId INT = (SELECT UserId FROM dbo.Users WHERE Email = N'mehmet.demir@isik.edu.tr');
DECLARE @KayaId INT = (SELECT UserId FROM dbo.Users WHERE Email = N'prof.kaya@isikun.edu.tr');
DECLARE @ReferansId INT = (SELECT UserId FROM dbo.Users WHERE Email = N'referans@isikun.edu.tr');
DECLARE @SatinAlmaId INT = (SELECT UserId FROM dbo.Users WHERE Email = N'satinalma@isikun.edu.tr');

/* =========================================================
   2. EK KATEGORILER
   ========================================================= */
DECLARE @CatBilgisayar INT = (SELECT CategoryId FROM dbo.Categories WHERE CategoryName = N'Bilgisayar ve Yazilim');
DECLARE @CatArsiv INT = (SELECT CategoryId FROM dbo.Categories WHERE CategoryName = N'Kurumsal Arsiv ve Sureli Yayinlar');

IF NOT EXISTS (SELECT 1 FROM dbo.Categories WHERE CategoryName = N'Yapay Zeka ve Veri Bilimi')
    INSERT INTO dbo.Categories (CategoryName, ParentCategoryId) VALUES (N'Yapay Zeka ve Veri Bilimi', @CatBilgisayar);

IF NOT EXISTS (SELECT 1 FROM dbo.Categories WHERE CategoryName = N'Veritabani ve Ag Sistemleri')
    INSERT INTO dbo.Categories (CategoryName, ParentCategoryId) VALUES (N'Veritabani ve Ag Sistemleri', @CatBilgisayar);

IF NOT EXISTS (SELECT 1 FROM dbo.Categories WHERE CategoryName = N'Edebiyat ve Felsefe')
    INSERT INTO dbo.Categories (CategoryName, ParentCategoryId) VALUES (N'Edebiyat ve Felsefe', NULL);

DECLARE @CatYZ INT = (SELECT CategoryId FROM dbo.Categories WHERE CategoryName = N'Yapay Zeka ve Veri Bilimi');
DECLARE @CatAg INT = (SELECT CategoryId FROM dbo.Categories WHERE CategoryName = N'Veritabani ve Ag Sistemleri');
DECLARE @CatEdebiyat INT = (SELECT CategoryId FROM dbo.Categories WHERE CategoryName = N'Edebiyat ve Felsefe');

/* =========================================================
   3. EK KAYNAKLAR VE KOPYALAR
   ========================================================= */
IF NOT EXISTS (SELECT 1 FROM dbo.Resources WHERE Title = N'Clean Code (Temiz Kod)')
    INSERT INTO dbo.Resources (Title, Author, Publisher, PublicationYear, ISBN_ISSN, CategoryId, ResourceType, EstimatedPrice, Description, CreatedByUserId)
    VALUES (N'Clean Code (Temiz Kod)', N'Robert C. Martin', N'Prentice Hall', 2008, N'978-0-13-235088-4', @CatBilgisayar, N'Fiziksel', 520.00, N'Cevik yazilim gelistirme ve temiz kod yazim ilkeleri.', @AdminId);

IF NOT EXISTS (SELECT 1 FROM dbo.Resources WHERE Title = N'Algoritmalara Giris (Introduction to Algorithms)')
    INSERT INTO dbo.Resources (Title, Author, Publisher, PublicationYear, ISBN_ISSN, CategoryId, ResourceType, EstimatedPrice, Description, CreatedByUserId)
    VALUES (N'Algoritmalara Giris (Introduction to Algorithms)', N'Thomas H. Cormen', N'MIT Press', 2022, N'978-0-262-04630-5', @CatYZ, N'Fiziksel', 1250.00, N'Veri yapilari, siralama, graf algoritmalari ve karmasiklik analizi.', @AdminId);

IF NOT EXISTS (SELECT 1 FROM dbo.Resources WHERE Title = N'Suc ve Ceza')
    INSERT INTO dbo.Resources (Title, Author, Publisher, PublicationYear, ISBN_ISSN, CategoryId, ResourceType, EstimatedPrice, Description, CreatedByUserId)
    VALUES (N'Suc ve Ceza', N'Fyodor Dostoyevski', N'Is Bankasi Kultur Yayinlari', 2020, N'978-975-458-902-3', @CatEdebiyat, N'Fiziksel', 190.00, N'Dunya klasikleri koleksiyonu tam metin baski.', @AdminId);

IF NOT EXISTS (SELECT 1 FROM dbo.Resources WHERE Title = N'Derin Ogrenme Temelleri')
    INSERT INTO dbo.Resources (Title, Author, Publisher, PublicationYear, ISBN_ISSN, CategoryId, ResourceType, EstimatedPrice, Description, CreatedByUserId)
    VALUES (N'Derin Ogrenme Temelleri', N'Ian Goodfellow', N'MIT Press', 2019, N'978-975-0005-12-3', @CatYZ, N'Fiziksel', 680.00, N'Yapay sinir aglari ve makine ogrenmesi basvuru kitabi.', @AdminId);

IF NOT EXISTS (SELECT 1 FROM dbo.Resources WHERE Title = N'Bilgisayar Aglari Egitim Seti (DVD)')
    INSERT INTO dbo.Resources (Title, Author, Publisher, PublicationYear, ISBN_ISSN, CategoryId, ResourceType, EstimatedPrice, Description, CreatedByUserId)
    VALUES (N'Bilgisayar Aglari Egitim Seti (DVD)', N'Andrew Tanenbaum', N'Pearson', 2023, N'978-0-13-212695-3', @CatAg, N'Fiziksel', 310.00, N'TCP/IP ve ag protokolleri multimedya egitim seti.', @AdminId);

IF NOT EXISTS (SELECT 1 FROM dbo.Resources WHERE Title = N'ACM Digital Library')
    INSERT INTO dbo.Resources (Title, Author, Publisher, PublicationYear, ISBN_ISSN, CategoryId, ResourceType, EstimatedPrice, Description, CreatedByUserId)
    VALUES (N'ACM Digital Library', N'ACM', N'Association for Computing Machinery', 2026, N'0001-0782', @CatBilgisayar, N'Elektronik', 0.00, N'Bilgisayar bilimleri tam metin akademik veritabani.', @AdminId);

IF NOT EXISTS (SELECT 1 FROM dbo.Resources WHERE Title = N'Temiz Yazilim Mimarisi (E-Kitap)')
    INSERT INTO dbo.Resources (Title, Author, Publisher, PublicationYear, ISBN_ISSN, CategoryId, ResourceType, EstimatedPrice, Description, CreatedByUserId)
    VALUES (N'Temiz Yazilim Mimarisi (E-Kitap)', N'Robert C. Martin', N'Pearson', 2024, N'978-0-13-449416-6', @CatBilgisayar, N'Elektronik', 0.00, N'Yazilim mimarisi ve tasarim desenleri e-kitap erisimi.', @AdminId);

IF NOT EXISTS (SELECT 1 FROM dbo.Resources WHERE Title = N'1998 Akademik Kurul Karar Defteri')
    INSERT INTO dbo.Resources (Title, Author, Publisher, PublicationYear, ISBN_ISSN, CategoryId, ResourceType, EstimatedPrice, Description, CreatedByUserId)
    VALUES (N'1998 Akademik Kurul Karar Defteri', N'Universite Rektorlugu', N'Kurumsal Arsiv', 1998, NULL, @CatArsiv, N'Arsiv', 0.00, N'Ozel izinle incelenebilen kurum tarihi arsiv belgesi.', @AdminId);

DECLARE @ResDb INT = (SELECT ResourceId FROM dbo.Resources WHERE Title = N'Veritabani Sistemleri Tasarimi');
DECLARE @ResCleanCode INT = (SELECT ResourceId FROM dbo.Resources WHERE Title = N'Clean Code (Temiz Kod)');
DECLARE @ResAlgo INT = (SELECT ResourceId FROM dbo.Resources WHERE Title = N'Algoritmalara Giris (Introduction to Algorithms)');
DECLARE @ResSucCeza INT = (SELECT ResourceId FROM dbo.Resources WHERE Title = N'Suc ve Ceza');
DECLARE @ResDerin INT = (SELECT ResourceId FROM dbo.Resources WHERE Title = N'Derin Ogrenme Temelleri');
DECLARE @ResAgDvd INT = (SELECT ResourceId FROM dbo.Resources WHERE Title = N'Bilgisayar Aglari Egitim Seti (DVD)');
DECLARE @ResAcm INT = (SELECT ResourceId FROM dbo.Resources WHERE Title = N'ACM Digital Library');
DECLARE @ResCleanArch INT = (SELECT ResourceId FROM dbo.Resources WHERE Title = N'Temiz Yazilim Mimarisi (E-Kitap)');
DECLARE @ResArsiv1998 INT = (SELECT ResourceId FROM dbo.Resources WHERE Title = N'1998 Akademik Kurul Karar Defteri');
DECLARE @ResIeee INT = (SELECT ResourceId FROM dbo.Resources WHERE Title = N'IEEE Xplore Digital Library');
DECLARE @ResCSharpEbook INT = (SELECT ResourceId FROM dbo.Resources WHERE Title = N'C# ile Kurumsal Uygulama Gelistirme (E-Kitap)');

-- Fiziksel Kopyalar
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

-- Elektronik Kaynaklar
IF NOT EXISTS (SELECT 1 FROM dbo.ElectronicResources WHERE ResourceId = @ResAcm)
    INSERT INTO dbo.ElectronicResources (ResourceId, SubType, AccessUrl, LicenseStartDate, LicenseEndDate, IsActive)
    VALUES (@ResAcm, N'Veritabani', N'https://dl.acm.org', CAST(N'2026-01-01' AS DATE), CAST(N'2026-12-31' AS DATE), 1);

IF NOT EXISTS (SELECT 1 FROM dbo.ElectronicResources WHERE ResourceId = @ResCleanArch)
    INSERT INTO dbo.ElectronicResources (ResourceId, SubType, AccessUrl, LicenseStartDate, LicenseEndDate, IsActive)
    VALUES (@ResCleanArch, N'E-Kitap', N'https://example.edu.tr/ekitap/temiz-mimari', CAST(N'2026-01-01' AS DATE), CAST(N'2026-12-31' AS DATE), 1);

-- Arsiv Kaydi
IF NOT EXISTS (SELECT 1 FROM dbo.ArchiveItems WHERE ArchiveCode = N'ARS-1998-002')
    INSERT INTO dbo.ArchiveItems (ResourceId, ArchiveCode, CollectionName, DocumentDateStr, PhysicalLocation, DigitalFilePath, AccessCondition)
    VALUES (@ResArsiv1998, N'ARS-1998-002', N'Kurumsal Yonetim Arsivi', N'1998', N'Arsiv Dolap-04 / Kutu-02', NULL, N'Izinle');

/* =========================================================
   4. ODUNC ISLEMLERI (Aktif, Gecikmis ve Iade Gecmisi)
   ========================================================= */
DECLARE @Copy10001 INT = (SELECT CopyId FROM dbo.PhysicalCopies WHERE Barcode = N'BRK-10001');
DECLARE @Copy10003 INT = (SELECT CopyId FROM dbo.PhysicalCopies WHERE Barcode = N'BRK-10003');
DECLARE @Copy10004 INT = (SELECT CopyId FROM dbo.PhysicalCopies WHERE Barcode = N'BRK-10004');
DECLARE @Copy10005 INT = (SELECT CopyId FROM dbo.PhysicalCopies WHERE Barcode = N'BRK-10005');
DECLARE @Copy10006 INT = (SELECT CopyId FROM dbo.PhysicalCopies WHERE Barcode = N'BRK-10006');
DECLARE @Copy10007 INT = (SELECT CopyId FROM dbo.PhysicalCopies WHERE Barcode = N'BRK-10007');
DECLARE @Copy10008 INT = (SELECT CopyId FROM dbo.PhysicalCopies WHERE Barcode = N'BRK-10008');
DECLARE @Copy10009 INT = (SELECT CopyId FROM dbo.PhysicalCopies WHERE Barcode = N'BRK-10009');
DECLARE @Copy30002 INT = (SELECT CopyId FROM dbo.PhysicalCopies WHERE Barcode = N'BRK-30002');

-- Ayse: Aktif uzatilabilir kitap (25 gun kalmis)
IF NOT EXISTS (SELECT 1 FROM dbo.Loans WHERE CopyId = @Copy10003 AND ReturnDate IS NULL)
BEGIN
    INSERT INTO dbo.Loans (CopyId, UserId, IssuedByUserId, LoanDate, DueDate, RenewalCount)
    VALUES (@Copy10003, @AyseId, @ReferansId, DATEADD(DAY, -5, SYSDATETIME()), DATEADD(DAY, 25, SYSDATETIME()), 0);
    UPDATE dbo.PhysicalCopies SET Status = N'Oduncte' WHERE CopyId = @Copy10003;
END

-- Ayse: Aktif multimedya (2 gun kalmis)
IF NOT EXISTS (SELECT 1 FROM dbo.Loans WHERE CopyId = @Copy30002 AND ReturnDate IS NULL)
BEGIN
    INSERT INTO dbo.Loans (CopyId, UserId, IssuedByUserId, LoanDate, DueDate, RenewalCount)
    VALUES (@Copy30002, @AyseId, @ReferansId, DATEADD(DAY, -1, SYSDATETIME()), DATEADD(DAY, 2, SYSDATETIME()), 0);
    UPDATE dbo.PhysicalCopies SET Status = N'Oduncte' WHERE CopyId = @Copy30002;
END

-- Ayse: Aktif 4 gun gecikmis kitap (canli gecikme cezasi gorunur)
IF NOT EXISTS (SELECT 1 FROM dbo.Loans WHERE CopyId = @Copy10001 AND ReturnDate IS NULL)
BEGIN
    INSERT INTO dbo.Loans (CopyId, UserId, IssuedByUserId, LoanDate, DueDate, RenewalCount)
    VALUES (@Copy10001, @AyseId, @ReferansId, DATEADD(DAY, -34, SYSDATETIME()), DATEADD(DAY, -4, SYSDATETIME()), 0);
    UPDATE dbo.PhysicalCopies SET Status = N'Oduncte' WHERE CopyId = @Copy10001;
END

-- Mehmet: Aktif 12 gun gecikmis kitap
IF NOT EXISTS (SELECT 1 FROM dbo.Loans WHERE CopyId = @Copy10005 AND ReturnDate IS NULL)
BEGIN
    INSERT INTO dbo.Loans (CopyId, UserId, IssuedByUserId, LoanDate, DueDate, RenewalCount)
    VALUES (@Copy10005, @MehmetId, @ReferansId, DATEADD(DAY, -42, SYSDATETIME()), DATEADD(DAY, -12, SYSDATETIME()), 1);
    UPDATE dbo.PhysicalCopies SET Status = N'Oduncte' WHERE CopyId = @Copy10005;
END

-- Prof. Kaya: Aktif 60 gunluk akademisyen oduncu
IF NOT EXISTS (SELECT 1 FROM dbo.Loans WHERE CopyId = @Copy10007 AND ReturnDate IS NULL)
BEGIN
    INSERT INTO dbo.Loans (CopyId, UserId, IssuedByUserId, LoanDate, DueDate, RenewalCount)
    VALUES (@Copy10007, @KayaId, @ReferansId, DATEADD(DAY, -10, SYSDATETIME()), DATEADD(DAY, 50, SYSDATETIME()), 0);
    UPDATE dbo.PhysicalCopies SET Status = N'Oduncte' WHERE CopyId = @Copy10007;
END

-- Ayse: Iade edilmis odunc gecmisi
IF NOT EXISTS (SELECT 1 FROM dbo.Loans WHERE CopyId = @Copy10004 AND UserId = @AyseId AND ReturnDate IS NOT NULL)
    INSERT INTO dbo.Loans (CopyId, UserId, IssuedByUserId, ReturnedByUserId, LoanDate, DueDate, ReturnDate, RenewalCount)
    VALUES (@Copy10004, @AyseId, @ReferansId, @ReferansId, DATEADD(DAY, -45, SYSDATETIME()), DATEADD(DAY, -15, SYSDATETIME()), DATEADD(DAY, -18, SYSDATETIME()), 0);

IF NOT EXISTS (SELECT 1 FROM dbo.Loans WHERE CopyId = @Copy10009 AND UserId = @AyseId AND ReturnDate IS NOT NULL)
    INSERT INTO dbo.Loans (CopyId, UserId, IssuedByUserId, ReturnedByUserId, LoanDate, DueDate, ReturnDate, RenewalCount)
    VALUES (@Copy10009, @AyseId, @ReferansId, @ReferansId, DATEADD(DAY, -53, SYSDATETIME()), DATEADD(DAY, -23, SYSDATETIME()), DATEADD(DAY, -20, SYSDATETIME()), 0);

DECLARE @AyseLateLoanId INT = (SELECT TOP 1 LoanId FROM dbo.Loans WHERE CopyId = @Copy10009 AND UserId = @AyseId AND ReturnDate IS NOT NULL ORDER BY LoanId DESC);

/* =========================================================
   5. CEZALAR VE HASAR KAYITLARI
   ========================================================= */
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
    VALUES (@Copy10008, NULL, @ReferansId, N'Cilt sirtinda acilma ve ilk sayfalarda yirtilma tespit edildi.', N'Orta', 0);

/* =========================================================
   6. REZERVASYONLAR
   ========================================================= */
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

/* =========================================================
   7. OKUMA LISTELERI VE OGRENCI / AKADEMISYEN TALEPLERI
   ========================================================= */
IF NOT EXISTS (SELECT 1 FROM dbo.UserReadingLists WHERE UserId = @AyseId AND ListName = N'Vize Hazirlik Kaynaklari')
    INSERT INTO dbo.UserReadingLists (UserId, ListName) VALUES (@AyseId, N'Vize Hazirlik Kaynaklari');

IF NOT EXISTS (SELECT 1 FROM dbo.UserReadingLists WHERE UserId = @AyseId AND ListName = N'Yazilim Muhendisligi')
    INSERT INTO dbo.UserReadingLists (UserId, ListName) VALUES (@AyseId, N'Yazilim Muhendisligi');

IF NOT EXISTS (SELECT 1 FROM dbo.UserReadingLists WHERE UserId = @KayaId AND ListName = N'Ders Okuma Listesi')
    INSERT INTO dbo.UserReadingLists (UserId, ListName) VALUES (@KayaId, N'Ders Okuma Listesi');

DECLARE @ListVize INT = (SELECT TOP 1 ReadingListId FROM dbo.UserReadingLists WHERE UserId = @AyseId AND ListName = N'Vize Hazirlik Kaynaklari');
DECLARE @ListYazilim INT = (SELECT TOP 1 ReadingListId FROM dbo.UserReadingLists WHERE UserId = @AyseId AND ListName = N'Yazilim Muhendisligi');
DECLARE @ListDers INT = (SELECT TOP 1 ReadingListId FROM dbo.UserReadingLists WHERE UserId = @KayaId AND ListName = N'Ders Okuma Listesi');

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
    VALUES (@AyseId, N'Designing Data-Intensive Applications', N'Martin Kleppmann', N'O''Reilly', N'978-1-449-37332-0', N'Fiziksel', N'Dagitik sistemler ve veritabani dersi icin temel kaynak.', N'Onaylandi');

IF NOT EXISTS (SELECT 1 FROM dbo.ResourceRequests WHERE RequestedByUserId = @AyseId AND Title = N'The Pragmatic Programmer (E-Kitap)')
    INSERT INTO dbo.ResourceRequests (RequestedByUserId, Title, Author, Publisher, ISBN_ISSN, SuggestedType, Justification, Status)
    VALUES (@AyseId, N'The Pragmatic Programmer (E-Kitap)', N'David Thomas', N'Addison-Wesley', N'978-0-13-595705-9', N'Elektronik', N'Yazilim muhendisligi projeleri icin uzaktan erisim.', N'Beklemede');

IF NOT EXISTS (SELECT 1 FROM dbo.ResourceRequests WHERE RequestedByUserId = @KayaId AND Title = N'Yapay Zeka: Modern Bir Yaklasim')
    INSERT INTO dbo.ResourceRequests (RequestedByUserId, Title, Author, Publisher, ISBN_ISSN, SuggestedType, Justification, Status)
    VALUES (@KayaId, N'Yapay Zeka: Modern Bir Yaklasim', N'Stuart Russell', N'Pearson', N'978-0-13-461099-3', N'Fiziksel', N'Yapay zeka dersi icin 3 kopya talep edilmektedir.', N'Satinalmada');

DECLARE @ReqKayaId INT = (SELECT TOP 1 RequestId FROM dbo.ResourceRequests WHERE RequestedByUserId = @KayaId AND Title = N'Yapay Zeka: Modern Bir Yaklasim');

IF NOT EXISTS (SELECT 1 FROM dbo.PurchaseOrders WHERE RequestId = @ReqKayaId)
    INSERT INTO dbo.PurchaseOrders (RequestId, CreatedByUserId, SupplierName, ResourceTitle, Quantity, UnitPrice, Status)
    VALUES (@ReqKayaId, @SatinAlmaId, N'Akademi Kitap Dagitim', N'Yapay Zeka: Modern Bir Yaklasim', 3, 890.00, N'SiparisVerildi');

/* =========================================================
   8. ORNEK MAIL KUYRUGU BILDIRIMLERI
   ========================================================= */
IF NOT EXISTS (SELECT 1 FROM dbo.MailQueue WHERE UserId = @AyseId AND MailType = N'Rezervasyon')
    INSERT INTO dbo.MailQueue (UserId, ToEmail, MailType, Subject, Body, IsSent)
    VALUES (@AyseId, N'ayse.yilmaz@isik.edu.tr', N'Rezervasyon', N'Rezerve Ettiginiz Kaynak Hazir', N'"Algoritmalara Giris (Introduction to Algorithms)" kaynagi bankoda ayrilmistir. 2 gun icinde teslim alabilirsiniz.', 0);

IF NOT EXISTS (SELECT 1 FROM dbo.MailQueue WHERE UserId = @AyseId AND MailType = N'Bilgi')
    INSERT INTO dbo.MailQueue (UserId, ToEmail, MailType, Subject, Body, IsSent)
    VALUES (@AyseId, N'ayse.yilmaz@isik.edu.tr', N'Bilgi', N'Kutuphane Hesabiniz Aktif', N'Kutuphane otomasyon sistemi test hesabiniza hos geldiniz.', 1);

COMMIT TRANSACTION;
GO
