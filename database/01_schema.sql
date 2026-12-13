/* ============================================================================
   Kutuphane Otomasyonu - Veritabani Kurulum Semasi (01_schema.sql)
   Uyumluluk : SQL Server Express 2019 (15.x), 2022 (16.x), 2025 (17.x)
   Calistirma: 1) Bu betigi calistirin (01_schema.sql)
               2) Ardindan ornek veriler icin 02_seed.sql betigini calistirin
   ============================================================================ */

USE [master];
GO

IF DB_ID(N'KutuphaneOtomasyonu_Yeni') IS NULL
BEGIN
    CREATE DATABASE [KutuphaneOtomasyonu_Yeni];
END;
GO

USE [KutuphaneOtomasyonu_Yeni];
GO

SET ANSI_NULLS ON;
GO
SET QUOTED_IDENTIFIER ON;
GO

/* ============================================================================
   1. TABLOLAR (Bagimlilik sirasina gore)
   ============================================================================ */

IF OBJECT_ID(N'dbo.Roles', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Roles] (
        [RoleId]      INT IDENTITY(1,1) NOT NULL,
        [RoleName]    NVARCHAR(50)      NOT NULL,
        [Description] NVARCHAR(250)     NULL,
        CONSTRAINT [PK_Roles] PRIMARY KEY CLUSTERED ([RoleId] ASC),
        CONSTRAINT [UQ_Roles_RoleName] UNIQUE NONCLUSTERED ([RoleName] ASC)
    );
END;
GO

IF OBJECT_ID(N'dbo.MemberRules', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[MemberRules] (
        [MemberRuleId]            INT IDENTITY(1,1) NOT NULL,
        [RuleName]                NVARCHAR(60)      NOT NULL,
        [MaxBookLoans]            INT               NOT NULL,
        [BookLoanDays]            INT               NOT NULL,
        [BookRenewalDays]         INT               NOT NULL,
        [MaxMultimediaLoans]      INT               NOT NULL,
        [MultimediaLoanDays]      INT               NOT NULL,
        [MultimediaRenewalDays]   INT               NOT NULL,
        [MaxReserveLoans]         INT               NOT NULL,
        [ReserveLoanHours]        INT               NOT NULL,
        [ReserveRenewalHours]     INT               NOT NULL,
        [MaxRenewalsPerItem]      INT               NOT NULL CONSTRAINT [DF_MemberRules_MaxRenewals] DEFAULT (1),
        [RecallAfterDays]         INT               NOT NULL CONSTRAINT [DF_MemberRules_RecallAfterDays] DEFAULT (7),
        [ProcessingFeeAmount]     DECIMAL(10, 2)    NOT NULL CONSTRAINT [DF_MemberRules_ProcessingFee] DEFAULT (20.00),
        [BookLostAfterDays]       INT               NOT NULL CONSTRAINT [DF_MemberRules_BookLostAfter] DEFAULT (30),
        [MultimediaLostAfterDays] INT               NOT NULL CONSTRAINT [DF_MemberRules_MultiLostAfter] DEFAULT (15),
        CONSTRAINT [PK_MemberRules] PRIMARY KEY CLUSTERED ([MemberRuleId] ASC),
        CONSTRAINT [UQ_MemberRules_RuleName] UNIQUE NONCLUSTERED ([RuleName] ASC),
        CONSTRAINT [CK_MemberRules_BookLoanDays] CHECK ([BookLoanDays] >= 1),
        CONSTRAINT [CK_MemberRules_BookLostAfterDays] CHECK ([BookLostAfterDays] >= 1),
        CONSTRAINT [CK_MemberRules_BookRenewalDays] CHECK ([BookRenewalDays] >= 1),
        CONSTRAINT [CK_MemberRules_MaxBookLoans] CHECK ([MaxBookLoans] >= 0),
        CONSTRAINT [CK_MemberRules_MaxMultimediaLoans] CHECK ([MaxMultimediaLoans] >= 0),
        CONSTRAINT [CK_MemberRules_MaxReserveLoans] CHECK ([MaxReserveLoans] >= 0),
        CONSTRAINT [CK_MemberRules_MaxRenewalsPerItem] CHECK ([MaxRenewalsPerItem] >= 0),
        CONSTRAINT [CK_MemberRules_MultimediaLoanDays] CHECK ([MultimediaLoanDays] >= 1),
        CONSTRAINT [CK_MemberRules_MultimediaRenewalDays] CHECK ([MultimediaRenewalDays] >= 1),
        CONSTRAINT [CK_MemberRules_MultimediaLostAfterDays] CHECK ([MultimediaLostAfterDays] >= 1),
        CONSTRAINT [CK_MemberRules_ProcessingFeeAmount] CHECK ([ProcessingFeeAmount] >= 0),
        CONSTRAINT [CK_MemberRules_RecallAfterDays] CHECK ([RecallAfterDays] >= 1),
        CONSTRAINT [CK_MemberRules_ReserveLoanHours] CHECK ([ReserveLoanHours] >= 1),
        CONSTRAINT [CK_MemberRules_ReserveRenewalHours] CHECK ([ReserveRenewalHours] >= 1)
    );
END;
GO

IF OBJECT_ID(N'dbo.EmailDomainRules', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[EmailDomainRules] (
        [DomainRuleId]              INT IDENTITY(1,1) NOT NULL,
        [DomainName]                NVARCHAR(100)     NOT NULL,
        [DefaultRoleId]             INT               NOT NULL,
        [DefaultMemberRuleId]       INT               NOT NULL,
        [IsSelfRegistrationAllowed] BIT               NOT NULL CONSTRAINT [DF_DomainRules_SelfReg] DEFAULT (1),
        [IsActive]                  BIT               NOT NULL CONSTRAINT [DF_DomainRules_IsActive] DEFAULT (1),
        CONSTRAINT [PK_EmailDomainRules] PRIMARY KEY CLUSTERED ([DomainRuleId] ASC),
        CONSTRAINT [UQ_EmailDomainRules_DomainName] UNIQUE NONCLUSTERED ([DomainName] ASC),
        CONSTRAINT [FK_DomainRules_Roles] FOREIGN KEY ([DefaultRoleId]) REFERENCES [dbo].[Roles] ([RoleId]),
        CONSTRAINT [FK_DomainRules_MemberRules] FOREIGN KEY ([DefaultMemberRuleId]) REFERENCES [dbo].[MemberRules] ([MemberRuleId])
    );
END;
GO

IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Users] (
        [UserId]             INT IDENTITY(1,1) NOT NULL,
        [FullName]           NVARCHAR(120)     NOT NULL,
        [Email]              NVARCHAR(150)     NOT NULL,
        [PasswordHash]       NVARCHAR(256)     NOT NULL,
        [StudentOrStaffNo]   NVARCHAR(50)      NULL,
        [Phone]              NVARCHAR(30)      NULL,
        [RoleId]             INT               NOT NULL,
        [MemberRuleId]       INT               NOT NULL,
        [IsActive]           BIT               NOT NULL CONSTRAINT [DF_Users_IsActive] DEFAULT (1),
        [MustChangePassword] BIT               NOT NULL CONSTRAINT [DF_Users_MustChangePassword] DEFAULT (0),
        [CreatedAt]          DATETIME2(7)      NOT NULL CONSTRAINT [DF_Users_CreatedAt] DEFAULT (SYSDATETIME()),
        [UpdatedAt]          DATETIME2(7)      NULL,
        CONSTRAINT [PK_Users] PRIMARY KEY CLUSTERED ([UserId] ASC),
        CONSTRAINT [UQ_Users_Email] UNIQUE NONCLUSTERED ([Email] ASC),
        CONSTRAINT [FK_Users_Roles] FOREIGN KEY ([RoleId]) REFERENCES [dbo].[Roles] ([RoleId]),
        CONSTRAINT [FK_Users_MemberRules] FOREIGN KEY ([MemberRuleId]) REFERENCES [dbo].[MemberRules] ([MemberRuleId])
    );
END;
GO

IF OBJECT_ID(N'dbo.Categories', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Categories] (
        [CategoryId]       INT IDENTITY(1,1) NOT NULL,
        [CategoryName]     NVARCHAR(100)     NOT NULL,
        [ParentCategoryId] INT               NULL,
        CONSTRAINT [PK_Categories] PRIMARY KEY CLUSTERED ([CategoryId] ASC),
        CONSTRAINT [UQ_Categories_CategoryName] UNIQUE NONCLUSTERED ([CategoryName] ASC),
        CONSTRAINT [FK_Categories_Parent] FOREIGN KEY ([ParentCategoryId]) REFERENCES [dbo].[Categories] ([CategoryId])
    );
END;
GO

IF OBJECT_ID(N'dbo.Resources', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Resources] (
        [ResourceId]      INT IDENTITY(1,1) NOT NULL,
        [Title]           NVARCHAR(250)     NOT NULL,
        [Author]          NVARCHAR(200)     NULL,
        [Publisher]       NVARCHAR(150)     NULL,
        [PublicationYear] INT               NULL,
        [ISBN_ISSN]       NVARCHAR(50)      NULL,
        [CategoryId]      INT               NOT NULL,
        [ResourceType]    NVARCHAR(30)      NOT NULL,
        [EstimatedPrice]  DECIMAL(10, 2)    NOT NULL CONSTRAINT [DF_Resources_EstimatedPrice] DEFAULT (0),
        [Description]     NVARCHAR(1000)    NULL,
        [CreatedByUserId] INT               NULL,
        [CreatedAt]       DATETIME2(7)      NOT NULL CONSTRAINT [DF_Resources_CreatedAt] DEFAULT (SYSDATETIME()),
        [UpdatedAt]       DATETIME2(7)      NULL,
        CONSTRAINT [PK_Resources] PRIMARY KEY CLUSTERED ([ResourceId] ASC),
        CONSTRAINT [FK_Resources_Categories] FOREIGN KEY ([CategoryId]) REFERENCES [dbo].[Categories] ([CategoryId]),
        CONSTRAINT [FK_Resources_CreatedBy] FOREIGN KEY ([CreatedByUserId]) REFERENCES [dbo].[Users] ([UserId]),
        CONSTRAINT [CK_Resources_EstimatedPrice] CHECK ([EstimatedPrice] >= 0),
        CONSTRAINT [CK_Resources_PublicationYear] CHECK ([PublicationYear] IS NULL OR ([PublicationYear] >= 1000 AND [PublicationYear] <= 2100)),
        CONSTRAINT [CK_Resources_ResourceType] CHECK ([ResourceType] IN (N'Arsiv', N'Elektronik', N'Fiziksel'))
    );
END;
GO

IF OBJECT_ID(N'dbo.PhysicalCopies', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[PhysicalCopies] (
        [CopyId]       INT IDENTITY(1,1) NOT NULL,
        [ResourceId]   INT               NOT NULL,
        [Barcode]      NVARCHAR(60)      NOT NULL,
        [ShelfCode]    NVARCHAR(50)      NOT NULL,
        [MaterialKind] NVARCHAR(30)      NOT NULL CONSTRAINT [DF_PhysicalCopies_MaterialKind] DEFAULT (N'Kitap'),
        [IsLoanable]   BIT               NOT NULL CONSTRAINT [DF_PhysicalCopies_IsLoanable] DEFAULT (1),
        [Status]       NVARCHAR(20)      NOT NULL CONSTRAINT [DF_PhysicalCopies_Status] DEFAULT (N'Rafta'),
        [CreatedAt]    DATETIME2(7)      NOT NULL CONSTRAINT [DF_PhysicalCopies_CreatedAt] DEFAULT (SYSDATETIME()),
        CONSTRAINT [PK_PhysicalCopies] PRIMARY KEY CLUSTERED ([CopyId] ASC),
        CONSTRAINT [UQ_PhysicalCopies_Barcode] UNIQUE NONCLUSTERED ([Barcode] ASC),
        CONSTRAINT [FK_PhysicalCopies_Resources] FOREIGN KEY ([ResourceId]) REFERENCES [dbo].[Resources] ([ResourceId]),
        CONSTRAINT [CK_PhysicalCopies_MaterialKind] CHECK ([MaterialKind] IN (N'DevletDokumani', N'CiltliDergi', N'Referans', N'RezervMateryal', N'Multimedya', N'Kitap')),
        CONSTRAINT [CK_PhysicalCopies_Status] CHECK ([Status] IN (N'Kayip', N'Onarimda', N'Hasarli', N'Rezerve', N'Oduncte', N'Rafta'))
    );
END;
GO

IF OBJECT_ID(N'dbo.ElectronicResources', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[ElectronicResources] (
        [ElectronicResourceId] INT IDENTITY(1,1) NOT NULL,
        [ResourceId]           INT               NOT NULL,
        [SubType]              NVARCHAR(40)      NOT NULL,
        [AccessUrl]            NVARCHAR(500)     NOT NULL,
        [LicenseStartDate]     DATE              NOT NULL,
        [LicenseEndDate]       DATE              NOT NULL,
        [IsActive]             BIT               NOT NULL CONSTRAINT [DF_ElectronicResources_IsActive] DEFAULT (1),
        CONSTRAINT [PK_ElectronicResources] PRIMARY KEY CLUSTERED ([ElectronicResourceId] ASC),
        CONSTRAINT [UQ_ElectronicResources_ResourceId] UNIQUE NONCLUSTERED ([ResourceId] ASC),
        CONSTRAINT [FK_ElectronicResources_Resources] FOREIGN KEY ([ResourceId]) REFERENCES [dbo].[Resources] ([ResourceId]),
        CONSTRAINT [CK_ElectronicResources_SubType] CHECK ([SubType] IN (N'Sureli Yayin', N'Veritabani', N'E-Dergi', N'E-Kitap')),
        CONSTRAINT [CK_ElectronicResources_Dates] CHECK ([LicenseEndDate] >= [LicenseStartDate])
    );
END;
GO

IF OBJECT_ID(N'dbo.ArchiveItems', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[ArchiveItems] (
        [ArchiveItemId]    INT IDENTITY(1,1) NOT NULL,
        [ResourceId]       INT               NOT NULL,
        [ArchiveCode]      NVARCHAR(60)      NOT NULL,
        [CollectionName]   NVARCHAR(150)     NOT NULL,
        [DocumentDateStr]  NVARCHAR(50)      NULL,
        [PhysicalLocation] NVARCHAR(100)     NULL,
        [DigitalFilePath]  NVARCHAR(500)     NULL,
        [AccessCondition]  NVARCHAR(40)      NOT NULL CONSTRAINT [DF_ArchiveItems_AccessCondition] DEFAULT (N'Kutuphane Ici'),
        CONSTRAINT [PK_ArchiveItems] PRIMARY KEY CLUSTERED ([ArchiveItemId] ASC),
        CONSTRAINT [UQ_ArchiveItems_ResourceId] UNIQUE NONCLUSTERED ([ResourceId] ASC),
        CONSTRAINT [UQ_ArchiveItems_ArchiveCode] UNIQUE NONCLUSTERED ([ArchiveCode] ASC),
        CONSTRAINT [FK_ArchiveItems_Resources] FOREIGN KEY ([ResourceId]) REFERENCES [dbo].[Resources] ([ResourceId]),
        CONSTRAINT [CK_ArchiveItems_AccessCondition] CHECK ([AccessCondition] IN (N'Dijital Erisim', N'Izinle', N'Kutuphane Ici'))
    );
END;
GO

IF OBJECT_ID(N'dbo.Loans', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Loans] (
        [LoanId]            INT IDENTITY(1,1) NOT NULL,
        [CopyId]            INT               NOT NULL,
        [UserId]            INT               NOT NULL,
        [IssuedByUserId]    INT               NOT NULL,
        [ReturnedByUserId]  INT               NULL,
        [LoanDate]          DATETIME2(7)      NOT NULL CONSTRAINT [DF_Loans_LoanDate] DEFAULT (SYSDATETIME()),
        [DueDate]           DATETIME2(7)      NOT NULL,
        [ReturnDate]        DATETIME2(7)      NULL,
        [RenewalCount]      INT               NOT NULL CONSTRAINT [DF_Loans_RenewalCount] DEFAULT (0),
        [IsRecalled]        BIT               NOT NULL CONSTRAINT [DF_Loans_IsRecalled] DEFAULT (0),
        [RecalledAt]        DATETIME2(7)      NULL,
        [ReminderSent]      BIT               NOT NULL CONSTRAINT [DF_Loans_ReminderSent] DEFAULT (0),
        [OverdueNotifiedAt] DATETIME2(7)      NULL,
        CONSTRAINT [PK_Loans] PRIMARY KEY CLUSTERED ([LoanId] ASC),
        CONSTRAINT [FK_Loans_Copy] FOREIGN KEY ([CopyId]) REFERENCES [dbo].[PhysicalCopies] ([CopyId]),
        CONSTRAINT [FK_Loans_User] FOREIGN KEY ([UserId]) REFERENCES [dbo].[Users] ([UserId]),
        CONSTRAINT [FK_Loans_IssuedBy] FOREIGN KEY ([IssuedByUserId]) REFERENCES [dbo].[Users] ([UserId]),
        CONSTRAINT [FK_Loans_ReturnedBy] FOREIGN KEY ([ReturnedByUserId]) REFERENCES [dbo].[Users] ([UserId]),
        CONSTRAINT [CK_Loans_RenewalCount] CHECK ([RenewalCount] >= 0),
        CONSTRAINT [CK_Loans_Dates] CHECK ([DueDate] >= [LoanDate])
    );
END;
GO

IF OBJECT_ID(N'dbo.Reservations', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Reservations] (
        [ReservationId]  INT IDENTITY(1,1) NOT NULL,
        [ResourceId]     INT               NOT NULL,
        [AssignedCopyId] INT               NULL,
        [UserId]         INT               NOT NULL,
        [ReservedAt]     DATETIME2(7)      NOT NULL CONSTRAINT [DF_Reservations_ReservedAt] DEFAULT (SYSDATETIME()),
        [ReadyUntil]     DATETIME2(7)      NULL,
        [Status]         NVARCHAR(20)      NOT NULL CONSTRAINT [DF_Reservations_Status] DEFAULT (N'Beklemede'),
        CONSTRAINT [PK_Reservations] PRIMARY KEY CLUSTERED ([ReservationId] ASC),
        CONSTRAINT [FK_Reservations_Resource] FOREIGN KEY ([ResourceId]) REFERENCES [dbo].[Resources] ([ResourceId]),
        CONSTRAINT [FK_Reservations_Copy] FOREIGN KEY ([AssignedCopyId]) REFERENCES [dbo].[PhysicalCopies] ([CopyId]),
        CONSTRAINT [FK_Reservations_User] FOREIGN KEY ([UserId]) REFERENCES [dbo].[Users] ([UserId]),
        CONSTRAINT [CK_Reservations_Status] CHECK ([Status] IN (N'SuresiDoldu', N'Iptal', N'Tamamlandi', N'Hazir', N'Beklemede'))
    );
END;
GO

IF OBJECT_ID(N'dbo.Fines', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Fines] (
        [FineId]    INT IDENTITY(1,1) NOT NULL,
        [LoanId]    INT               NULL,
        [UserId]    INT               NOT NULL,
        [FineType]  NVARCHAR(30)      NOT NULL CONSTRAINT [DF_Fines_FineType] DEFAULT (N'Gecikme'),
        [LateDays]  INT               NOT NULL CONSTRAINT [DF_Fines_LateDays] DEFAULT (0),
        [Amount]    DECIMAL(10, 2)    NOT NULL,
        [IsPaid]    BIT               NOT NULL CONSTRAINT [DF_Fines_IsPaid] DEFAULT (0),
        [PaidAt]    DATETIME2(7)      NULL,
        [CreatedAt] DATETIME2(7)      NOT NULL CONSTRAINT [DF_Fines_CreatedAt] DEFAULT (SYSDATETIME()),
        CONSTRAINT [PK_Fines] PRIMARY KEY CLUSTERED ([FineId] ASC),
        CONSTRAINT [FK_Fines_Loan] FOREIGN KEY ([LoanId]) REFERENCES [dbo].[Loans] ([LoanId]),
        CONSTRAINT [FK_Fines_User] FOREIGN KEY ([UserId]) REFERENCES [dbo].[Users] ([UserId]),
        CONSTRAINT [CK_Fines_Amount] CHECK ([Amount] >= 0),
        CONSTRAINT [CK_Fines_LateDays] CHECK ([LateDays] >= 0),
        CONSTRAINT [CK_Fines_FineType] CHECK ([FineType] IN (N'Kayip', N'Hasar', N'Gecikme'))
    );
END;
GO

IF OBJECT_ID(N'dbo.DamagedItemReports', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[DamagedItemReports] (
        [DamageReportId]    INT IDENTITY(1,1) NOT NULL,
        [CopyId]            INT               NOT NULL,
        [LoanId]            INT               NULL,
        [ReportedByUserId]  INT               NOT NULL,
        [DamageDescription] NVARCHAR(500)     NOT NULL,
        [Severity]          NVARCHAR(20)      NOT NULL CONSTRAINT [DF_Damage_Severity] DEFAULT (N'Orta'),
        [ReportedAt]        DATETIME2(7)      NOT NULL CONSTRAINT [DF_Damage_ReportedAt] DEFAULT (SYSDATETIME()),
        [IsResolved]        BIT               NOT NULL CONSTRAINT [DF_Damage_IsResolved] DEFAULT (0),
        CONSTRAINT [PK_DamagedItemReports] PRIMARY KEY CLUSTERED ([DamageReportId] ASC),
        CONSTRAINT [FK_Damage_Copy] FOREIGN KEY ([CopyId]) REFERENCES [dbo].[PhysicalCopies] ([CopyId]),
        CONSTRAINT [FK_Damage_Loan] FOREIGN KEY ([LoanId]) REFERENCES [dbo].[Loans] ([LoanId]),
        CONSTRAINT [FK_Damage_ReportedBy] FOREIGN KEY ([ReportedByUserId]) REFERENCES [dbo].[Users] ([UserId]),
        CONSTRAINT [CK_Damage_Severity] CHECK ([Severity] IN (N'Agir', N'Orta', N'Hafif'))
    );
END;
GO

IF OBJECT_ID(N'dbo.UserReadingLists', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[UserReadingLists] (
        [ReadingListId] INT IDENTITY(1,1) NOT NULL,
        [UserId]        INT               NOT NULL,
        [ListName]      NVARCHAR(120)     NOT NULL,
        [CreatedAt]     DATETIME2(7)      NOT NULL CONSTRAINT [DF_ReadingLists_CreatedAt] DEFAULT (SYSDATETIME()),
        CONSTRAINT [PK_UserReadingLists] PRIMARY KEY CLUSTERED ([ReadingListId] ASC),
        CONSTRAINT [FK_ReadingLists_User] FOREIGN KEY ([UserId]) REFERENCES [dbo].[Users] ([UserId]) ON DELETE CASCADE
    );
END;
GO

IF OBJECT_ID(N'dbo.ReadingListItems', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[ReadingListItems] (
        [ReadingListItemId] INT IDENTITY(1,1) NOT NULL,
        [ReadingListId]     INT               NOT NULL,
        [ResourceId]        INT               NOT NULL,
        [AddedAt]           DATETIME2(7)      NOT NULL CONSTRAINT [DF_ListItems_AddedAt] DEFAULT (SYSDATETIME()),
        CONSTRAINT [PK_ReadingListItems] PRIMARY KEY CLUSTERED ([ReadingListItemId] ASC),
        CONSTRAINT [UQ_List_Resource] UNIQUE NONCLUSTERED ([ReadingListId] ASC, [ResourceId] ASC),
        CONSTRAINT [FK_ListItems_List] FOREIGN KEY ([ReadingListId]) REFERENCES [dbo].[UserReadingLists] ([ReadingListId]) ON DELETE CASCADE,
        CONSTRAINT [FK_ListItems_Resource] FOREIGN KEY ([ResourceId]) REFERENCES [dbo].[Resources] ([ResourceId])
    );
END;
GO

IF OBJECT_ID(N'dbo.ResourceRequests', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[ResourceRequests] (
        [RequestId]         INT IDENTITY(1,1) NOT NULL,
        [RequestedByUserId] INT               NOT NULL,
        [Title]             NVARCHAR(250)     NOT NULL,
        [Author]            NVARCHAR(200)     NULL,
        [Publisher]         NVARCHAR(150)     NULL,
        [ISBN_ISSN]         NVARCHAR(50)      NULL,
        [SuggestedType]     NVARCHAR(30)      NOT NULL CONSTRAINT [DF_Requests_SuggestedType] DEFAULT (N'Fiziksel'),
        [Justification]     NVARCHAR(500)     NULL,
        [Status]            NVARCHAR(25)      NOT NULL CONSTRAINT [DF_Requests_Status] DEFAULT (N'Beklemede'),
        [CreatedAt]         DATETIME2(7)      NOT NULL CONSTRAINT [DF_Requests_CreatedAt] DEFAULT (SYSDATETIME()),
        CONSTRAINT [PK_ResourceRequests] PRIMARY KEY CLUSTERED ([RequestId] ASC),
        CONSTRAINT [FK_Requests_User] FOREIGN KEY ([RequestedByUserId]) REFERENCES [dbo].[Users] ([UserId]),
        CONSTRAINT [CK_Requests_SuggestedType] CHECK ([SuggestedType] IN (N'Arsiv', N'Elektronik', N'Fiziksel')),
        CONSTRAINT [CK_Requests_Status] CHECK ([Status] IN (N'Tamamlandi', N'Satinalmada', N'Reddedildi', N'Onaylandi', N'Beklemede'))
    );
END;
GO

IF OBJECT_ID(N'dbo.PurchaseOrders', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[PurchaseOrders] (
        [OrderId]         INT IDENTITY(1,1) NOT NULL,
        [RequestId]       INT               NULL,
        [CreatedByUserId] INT               NOT NULL,
        [SupplierName]    NVARCHAR(200)     NOT NULL,
        [ResourceTitle]   NVARCHAR(250)     NOT NULL,
        [Quantity]        INT               NOT NULL,
        [UnitPrice]       DECIMAL(10, 2)    NOT NULL CONSTRAINT [DF_Orders_UnitPrice] DEFAULT (0),
        [OrderDate]       DATETIME2(7)      NOT NULL CONSTRAINT [DF_Orders_OrderDate] DEFAULT (SYSDATETIME()),
        [DeliveredDate]   DATETIME2(7)      NULL,
        [Status]          NVARCHAR(25)      NOT NULL CONSTRAINT [DF_Orders_Status] DEFAULT (N'SiparisVerildi'),
        CONSTRAINT [PK_PurchaseOrders] PRIMARY KEY CLUSTERED ([OrderId] ASC),
        CONSTRAINT [FK_Orders_Request] FOREIGN KEY ([RequestId]) REFERENCES [dbo].[ResourceRequests] ([RequestId]),
        CONSTRAINT [FK_Orders_CreatedBy] FOREIGN KEY ([CreatedByUserId]) REFERENCES [dbo].[Users] ([UserId]),
        CONSTRAINT [CK_Orders_Quantity] CHECK ([Quantity] >= 1),
        CONSTRAINT [CK_Orders_UnitPrice] CHECK ([UnitPrice] >= 0),
        CONSTRAINT [CK_Orders_Status] CHECK ([Status] IN (N'Iptal', N'TeslimAlindi', N'SiparisVerildi'))
    );
END;
GO

IF OBJECT_ID(N'dbo.MailQueue', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[MailQueue] (
        [MailId]       INT IDENTITY(1,1) NOT NULL,
        [UserId]       INT               NULL,
        [ToEmail]      NVARCHAR(150)     NOT NULL,
        [MailType]     NVARCHAR(30)      NOT NULL,
        [Subject]      NVARCHAR(200)     NOT NULL,
        [Body]         NVARCHAR(MAX)     NOT NULL,
        [IsSent]       BIT               NOT NULL CONSTRAINT [DF_MailQueue_IsSent] DEFAULT (0),
        [ErrorMessage] NVARCHAR(500)     NULL,
        [CreatedAt]    DATETIME2(7)      NOT NULL CONSTRAINT [DF_MailQueue_CreatedAt] DEFAULT (SYSDATETIME()),
        [SentAt]       DATETIME2(7)      NULL,
        CONSTRAINT [PK_MailQueue] PRIMARY KEY CLUSTERED ([MailId] ASC),
        CONSTRAINT [FK_MailQueue_User] FOREIGN KEY ([UserId]) REFERENCES [dbo].[Users] ([UserId]),
        CONSTRAINT [CK_MailQueue_MailType] CHECK ([MailType] IN (N'Bilgi', N'SifreSifirlama', N'Rezervasyon', N'Ceza', N'Hatirlatma'))
    );
END;
GO

IF OBJECT_ID(N'dbo.PasswordResetCodes', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[PasswordResetCodes] (
        [ResetCodeId] INT IDENTITY(1,1) NOT NULL,
        [UserId]      INT               NOT NULL,
        [CodeHash]    NVARCHAR(256)     NOT NULL,
        [ExpiresAt]   DATETIME2(7)      NOT NULL,
        [IsUsed]      BIT               NOT NULL CONSTRAINT [DF_ResetCodes_IsUsed] DEFAULT (0),
        [CreatedAt]   DATETIME2(7)      NOT NULL CONSTRAINT [DF_ResetCodes_CreatedAt] DEFAULT (SYSDATETIME()),
        CONSTRAINT [PK_PasswordResetCodes] PRIMARY KEY CLUSTERED ([ResetCodeId] ASC),
        CONSTRAINT [FK_ResetCodes_Users] FOREIGN KEY ([UserId]) REFERENCES [dbo].[Users] ([UserId])
    );
END;
GO

/* ============================================================================
   2. GORUNUMLER (VIEWS)
   ============================================================================ */

CREATE OR ALTER VIEW [dbo].[vw_CatalogSearch]
AS
SELECT
    r.ResourceId,
    r.Title,
    r.Author,
    r.Publisher,
    r.PublicationYear,
    r.ISBN_ISSN,
    r.CategoryId,
    c.CategoryName,
    r.ResourceType,
    r.EstimatedPrice,
    r.Description,
    pc.CopyId,
    pc.Barcode,
    pc.ShelfCode,
    pc.MaterialKind,
    pc.IsLoanable,
    pc.Status AS CopyStatus,
    er.SubType AS ElectronicSubType,
    er.AccessUrl,
    er.LicenseStartDate,
    er.LicenseEndDate,
    CASE WHEN er.ElectronicResourceId IS NOT NULL THEN er.IsActive ELSE NULL END AS ElectronicIsActive,
    ai.ArchiveCode,
    ai.CollectionName,
    ai.DocumentDateStr,
    ai.PhysicalLocation,
    ai.DigitalFilePath,
    ai.AccessCondition
FROM dbo.Resources r
INNER JOIN dbo.Categories c ON r.CategoryId = c.CategoryId
LEFT JOIN dbo.PhysicalCopies pc ON r.ResourceId = pc.ResourceId
LEFT JOIN dbo.ElectronicResources er ON r.ResourceId = er.ResourceId
LEFT JOIN dbo.ArchiveItems ai ON r.ResourceId = ai.ResourceId;
GO

CREATE OR ALTER VIEW [dbo].[vw_LoansCalculation]
AS
SELECT
    l.LoanId,
    l.CopyId,
    pc.Barcode,
    pc.MaterialKind,
    r.ResourceId,
    r.Title,
    r.EstimatedPrice,
    l.UserId,
    u.FullName,
    u.Email,
    mr.RuleName,
    mr.ProcessingFeeAmount,
    mr.BookLostAfterDays,
    mr.MultimediaLostAfterDays,
    l.LoanDate,
    l.DueDate,
    l.ReturnDate,
    l.RenewalCount,
    l.IsRecalled,
    CASE WHEN SYSDATETIME() > l.DueDate THEN DATEDIFF(DAY, l.DueDate, SYSDATETIME()) ELSE 0 END AS OverdueDays,
    CASE WHEN SYSDATETIME() > l.DueDate THEN DATEDIFF(HOUR, l.DueDate, SYSDATETIME()) ELSE 0 END AS OverdueHours,
    CASE
        WHEN SYSDATETIME() <= l.DueDate THEN CAST(0.00 AS DECIMAL(10, 2))
        WHEN pc.MaterialKind = N'RezervMateryal' THEN CAST(DATEDIFF(HOUR, l.DueDate, SYSDATETIME()) * 1.00 AS DECIMAL(10, 2))
        WHEN pc.MaterialKind = N'Multimedya' THEN CAST(DATEDIFF(DAY, l.DueDate, SYSDATETIME()) * 2.00 AS DECIMAL(10, 2))
        ELSE CAST(
            (CASE WHEN DATEDIFF(DAY, l.DueDate, SYSDATETIME()) >= 1 THEN (CASE WHEN DATEDIFF(DAY, l.DueDate, SYSDATETIME()) < 10 THEN DATEDIFF(DAY, l.DueDate, SYSDATETIME()) ELSE 10 END) * 1.00 ELSE 0.00 END) +
            (CASE WHEN DATEDIFF(DAY, l.DueDate, SYSDATETIME()) > 10 THEN ((CASE WHEN DATEDIFF(DAY, l.DueDate, SYSDATETIME()) < 20 THEN DATEDIFF(DAY, l.DueDate, SYSDATETIME()) ELSE 20 END) - 10) * 2.00 ELSE 0.00 END) +
            (CASE WHEN DATEDIFF(DAY, l.DueDate, SYSDATETIME()) > 20 THEN (DATEDIFF(DAY, l.DueDate, SYSDATETIME()) - 20) * 3.00 ELSE 0.00 END)
        AS DECIMAL(10, 2))
    END AS CalculatedLateFine
FROM dbo.Loans l
INNER JOIN dbo.PhysicalCopies pc ON l.CopyId = pc.CopyId
INNER JOIN dbo.Resources r ON pc.ResourceId = r.ResourceId
INNER JOIN dbo.Users u ON l.UserId = u.UserId
INNER JOIN dbo.MemberRules mr ON u.MemberRuleId = mr.MemberRuleId;
GO

/* ============================================================================
   3. SAKLI YORDAMLAR (STORED PROCEDURES)
   ============================================================================ */

CREATE OR ALTER PROCEDURE [dbo].[sp_CreateLoan]
    @Barcode        NVARCHAR(60),
    @UserId         INT,
    @IssuedByUserId INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @CopyId INT, @ResourceId INT, @MaterialKind NVARCHAR(30), @CopyStatus NVARCHAR(20), @IsLoanable BIT;
        SELECT
            @CopyId = pc.CopyId,
            @ResourceId = pc.ResourceId,
            @MaterialKind = pc.MaterialKind,
            @CopyStatus = pc.Status,
            @IsLoanable = pc.IsLoanable
        FROM dbo.PhysicalCopies pc WITH (UPDLOCK, HOLDLOCK)
        WHERE pc.Barcode = @Barcode;

        IF @CopyId IS NULL THROW 50001, N'Barkod sistemde bulunamadi.', 1;
        IF @IsLoanable = 0 OR @MaterialKind IN (N'Referans', N'CiltliDergi', N'DevletDokumani')
            THROW 50002, N'Bu materyal odunc verilemez.', 1;

        IF @CopyStatus = N'Rezerve'
        BEGIN
            IF NOT EXISTS (SELECT 1 FROM dbo.Reservations WHERE ResourceId = @ResourceId AND UserId = @UserId AND Status = N'Hazir')
                THROW 50003, N'Bu materyal baska bir okuyucu icin rezerve edilmistir.', 1;
        END
        ELSE IF @CopyStatus <> N'Rafta'
            THROW 50004, N'Materyal odunc verilebilir durumda degil.', 1;

        DECLARE @IsActive BIT, @MemberRuleId INT;
        SELECT @IsActive = IsActive, @MemberRuleId = MemberRuleId FROM dbo.Users WHERE UserId = @UserId;
        IF @IsActive IS NULL OR @IsActive = 0 THROW 50005, N'Kullanici bulunamadi veya hesabi pasif.', 1;

        DECLARE @MaxBookLoans INT, @BookLoanDays INT, @MaxMultimediaLoans INT, @MultimediaLoanDays INT, @MaxReserveLoans INT, @ReserveLoanHours INT;
        SELECT
            @MaxBookLoans = MaxBookLoans,
            @BookLoanDays = BookLoanDays,
            @MaxMultimediaLoans = MaxMultimediaLoans,
            @MultimediaLoanDays = MultimediaLoanDays,
            @MaxReserveLoans = MaxReserveLoans,
            @ReserveLoanHours = ReserveLoanHours
        FROM dbo.MemberRules
        WHERE MemberRuleId = @MemberRuleId;

        DECLARE @ActiveSameKindCount INT;
        SELECT @ActiveSameKindCount = COUNT(*)
        FROM dbo.Loans l
        INNER JOIN dbo.PhysicalCopies pc ON l.CopyId = pc.CopyId
        WHERE l.UserId = @UserId AND l.ReturnDate IS NULL AND pc.MaterialKind = @MaterialKind;

        DECLARE @DueDate DATETIME2;
        IF @MaterialKind = N'Multimedya'
        BEGIN
            IF @ActiveSameKindCount >= @MaxMultimediaLoans THROW 50006, N'Multimedya odunc alma limitiniz doldu.', 1;
            SET @DueDate = DATEADD(DAY, @MultimediaLoanDays, SYSDATETIME());
        END
        ELSE IF @MaterialKind = N'RezervMateryal'
        BEGIN
            IF @ActiveSameKindCount >= @MaxReserveLoans THROW 50007, N'Rezerv materyal odunc alma limitiniz doldu.', 1;
            IF CAST(SYSDATETIME() AS TIME) >= '16:00:00'
                SET @DueDate = DATEADD(MINUTE, 570, CAST(CAST(DATEADD(DAY, 1, SYSDATETIME()) AS DATE) AS DATETIME2));
            ELSE
                SET @DueDate = DATEADD(HOUR, @ReserveLoanHours, SYSDATETIME());
        END
        ELSE
        BEGIN
            IF @ActiveSameKindCount >= @MaxBookLoans THROW 50008, N'Kitap odunc alma limitiniz doldu.', 1;
            SET @DueDate = DATEADD(DAY, @BookLoanDays, SYSDATETIME());
        END

        INSERT INTO dbo.Loans (CopyId, UserId, IssuedByUserId, LoanDate, DueDate)
        VALUES (@CopyId, @UserId, @IssuedByUserId, SYSDATETIME(), @DueDate);

        UPDATE dbo.PhysicalCopies SET Status = N'Oduncte' WHERE CopyId = @CopyId;
        UPDATE dbo.Reservations SET Status = N'Tamamlandi' WHERE ResourceId = @ResourceId AND UserId = @UserId AND Status = N'Hazir';

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE [dbo].[sp_ReturnLoan]
    @LoanId           INT,
    @ReturnedByUserId INT,
    @IsDamaged        BIT = 0,
    @DamageNote       NVARCHAR(500) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @CopyId INT, @UserId INT, @ResourceId INT;
        SELECT @CopyId = l.CopyId, @UserId = l.UserId, @ResourceId = pc.ResourceId
        FROM dbo.Loans l WITH (UPDLOCK, HOLDLOCK)
        INNER JOIN dbo.PhysicalCopies pc ON l.CopyId = pc.CopyId
        WHERE l.LoanId = @LoanId AND l.ReturnDate IS NULL;

        IF @CopyId IS NULL THROW 50020, N'Iade edilecek aktif odunc kaydi bulunamadi.', 1;

        UPDATE dbo.Loans SET ReturnDate = SYSDATETIME(), ReturnedByUserId = @ReturnedByUserId WHERE LoanId = @LoanId;

        DECLARE @LateFine DECIMAL(10, 2), @LateDays INT, @UserEmail NVARCHAR(150), @Title NVARCHAR(250);
        SELECT @LateFine = CalculatedLateFine, @LateDays = OverdueDays, @UserEmail = Email, @Title = Title
        FROM dbo.vw_LoansCalculation
        WHERE LoanId = @LoanId;

        IF @LateFine > 0
        BEGIN
            INSERT INTO dbo.Fines (LoanId, UserId, FineType, LateDays, Amount, IsPaid)
            VALUES (@LoanId, @UserId, N'Gecikme', @LateDays, @LateFine, 0);

            INSERT INTO dbo.MailQueue (UserId, ToEmail, MailType, Subject, Body)
            VALUES (
                @UserId,
                @UserEmail,
                N'Ceza',
                N'Kutuphane Gecikme Cezasi Bildirimi',
                N'"' + @Title + N'" yayininin gecikmesi nedeniyle olusan ceza tutari: ' + CAST(@LateFine AS NVARCHAR(20)) + N' TL.'
            );
        END

        IF @IsDamaged = 1
        BEGIN
            INSERT INTO dbo.DamagedItemReports (CopyId, LoanId, ReportedByUserId, DamageDescription, Severity)
            VALUES (@CopyId, @LoanId, @ReturnedByUserId, ISNULL(@DamageNote, N'Iade sirasinda hasar tespit edildi.'), N'Orta');

            UPDATE dbo.PhysicalCopies SET Status = N'Hasarli' WHERE CopyId = @CopyId;
        END
        ELSE
        BEGIN
            DECLARE @NextResId INT, @NextUserId INT, @NextEmail NVARCHAR(150);
            SELECT TOP 1 @NextResId = r.ReservationId, @NextUserId = r.UserId, @NextEmail = u.Email
            FROM dbo.Reservations r
            INNER JOIN dbo.Users u ON r.UserId = u.UserId
            WHERE r.ResourceId = @ResourceId AND r.Status = N'Beklemede'
            ORDER BY r.ReservedAt ASC;

            IF @NextResId IS NOT NULL
            BEGIN
                UPDATE dbo.Reservations
                SET Status = N'Hazir', AssignedCopyId = @CopyId, ReadyUntil = DATEADD(DAY, 2, SYSDATETIME())
                WHERE ReservationId = @NextResId;

                UPDATE dbo.PhysicalCopies SET Status = N'Rezerve' WHERE CopyId = @CopyId;

                INSERT INTO dbo.MailQueue (UserId, ToEmail, MailType, Subject, Body)
                VALUES (
                    @NextUserId,
                    @NextEmail,
                    N'Rezervasyon',
                    N'Rezerve Ettiginiz Kaynak Hazir',
                    N'"' + @Title + N'" kaynagi bankoda ayrilmistir. 2 gun icinde teslim alabilirsiniz.'
                );
            END
            ELSE
            BEGIN
                UPDATE dbo.PhysicalCopies SET Status = N'Rafta' WHERE CopyId = @CopyId;
            END
        END

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE [dbo].[sp_RenewLoan]
    @LoanId INT,
    @UserId INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @CopyId INT, @ResourceId INT, @MaterialKind NVARCHAR(30), @DueDate DATETIME2, @RenewalCount INT, @MemberRuleId INT;
        SELECT
            @CopyId = l.CopyId,
            @ResourceId = pc.ResourceId,
            @MaterialKind = pc.MaterialKind,
            @DueDate = l.DueDate,
            @RenewalCount = l.RenewalCount,
            @MemberRuleId = u.MemberRuleId
        FROM dbo.Loans l WITH (UPDLOCK, HOLDLOCK)
        INNER JOIN dbo.PhysicalCopies pc ON l.CopyId = pc.CopyId
        INNER JOIN dbo.Users u ON l.UserId = u.UserId
        WHERE l.LoanId = @LoanId AND l.UserId = @UserId AND l.ReturnDate IS NULL;

        IF @CopyId IS NULL THROW 50010, N'Aktif odunc kaydi bulunamadi.', 1;
        IF SYSDATETIME() > @DueDate THROW 50011, N'Suresi gecmis yayin uzatilamaz.', 1;

        IF EXISTS (SELECT 1 FROM dbo.Reservations WHERE ResourceId = @ResourceId AND UserId <> @UserId AND Status IN (N'Beklemede', N'Hazir'))
            THROW 50012, N'Yayin baska bir okuyucu tarafindan istendigi icin uzatilamaz.', 1;

        DECLARE @MaxRenewals INT, @BookRenewalDays INT, @MultimediaRenewalDays INT, @ReserveRenewalHours INT;
        SELECT
            @MaxRenewals = MaxRenewalsPerItem,
            @BookRenewalDays = BookRenewalDays,
            @MultimediaRenewalDays = MultimediaRenewalDays,
            @ReserveRenewalHours = ReserveRenewalHours
        FROM dbo.MemberRules
        WHERE MemberRuleId = @MemberRuleId;

        IF @RenewalCount >= @MaxRenewals THROW 50013, N'Uzatma hakkiniz dolmus.', 1;

        DECLARE @NewDueDate DATETIME2;
        IF @MaterialKind = N'Multimedya'
            SET @NewDueDate = DATEADD(DAY, @MultimediaRenewalDays, @DueDate);
        ELSE IF @MaterialKind = N'RezervMateryal'
            SET @NewDueDate = DATEADD(HOUR, @ReserveRenewalHours, @DueDate);
        ELSE
            SET @NewDueDate = DATEADD(DAY, @BookRenewalDays, @DueDate);

        UPDATE dbo.Loans
        SET DueDate = @NewDueDate, RenewalCount = RenewalCount + 1, ReminderSent = 0
        WHERE LoanId = @LoanId;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE [dbo].[sp_RegisterMember]
    @FullName         NVARCHAR(120),
    @Email            NVARCHAR(150),
    @PasswordHash     NVARCHAR(256),
    @StudentOrStaffNo NVARCHAR(50) = NULL,
    @Phone            NVARCHAR(30) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @NormalizedEmail NVARCHAR(150) = LOWER(LTRIM(RTRIM(@Email)));
    DECLARE @AtPos INT = CHARINDEX(N'@', @NormalizedEmail);
    IF @AtPos <= 1 THROW 50030, N'Gecerli bir okul e-posta adresi giriniz.', 1;

    DECLARE @Domain NVARCHAR(100) = SUBSTRING(@NormalizedEmail, @AtPos, LEN(@NormalizedEmail) - @AtPos + 1);
    DECLARE @RoleId INT, @MemberRuleId INT, @Allowed BIT, @Active BIT;
    SELECT
        @RoleId = DefaultRoleId,
        @MemberRuleId = DefaultMemberRuleId,
        @Allowed = IsSelfRegistrationAllowed,
        @Active = IsActive
    FROM dbo.EmailDomainRules
    WHERE DomainName = @Domain;

    IF @RoleId IS NULL OR @Active = 0 OR @Allowed = 0
        THROW 50031, N'Bu e-posta alan adi ile bireysel kayit izni bulunmamaktadir.', 1;

    IF EXISTS (SELECT 1 FROM dbo.Users WHERE Email = @NormalizedEmail)
        THROW 50032, N'Bu e-posta adresi zaten sistemde kayitli.', 1;

    INSERT INTO dbo.Users (FullName, Email, PasswordHash, StudentOrStaffNo, Phone, RoleId, MemberRuleId, IsActive, MustChangePassword)
    VALUES (@FullName, @NormalizedEmail, @PasswordHash, @StudentOrStaffNo, @Phone, @RoleId, @MemberRuleId, 1, 0);

    SELECT SCOPE_IDENTITY() AS NewUserId, @RoleId AS RoleId, @MemberRuleId AS MemberRuleId;
END;
GO

CREATE OR ALTER PROCEDURE [dbo].[sp_UpdateAccountCredentials]
    @UserId              INT,
    @CurrentPasswordHash NVARCHAR(256),
    @NewEmail            NVARCHAR(150) = NULL,
    @NewPasswordHash     NVARCHAR(256) = NULL,
    @Phone               NVARCHAR(30) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @ExistingHash NVARCHAR(256), @RoleName NVARCHAR(50);
    SELECT @ExistingHash = u.PasswordHash, @RoleName = r.RoleName
    FROM dbo.Users u
    INNER JOIN dbo.Roles r ON u.RoleId = r.RoleId
    WHERE u.UserId = @UserId AND u.IsActive = 1;

    IF @ExistingHash IS NULL THROW 50040, N'Aktif kullanici bulunamadi.', 1;
    IF @ExistingHash <> @CurrentPasswordHash THROW 50041, N'Mevcut sifre hatali.', 1;

    DECLARE @FinalEmail NVARCHAR(150) = NULL;
    IF @NewEmail IS NOT NULL AND LTRIM(RTRIM(@NewEmail)) <> N''
    BEGIN
        SET @FinalEmail = LOWER(LTRIM(RTRIM(@NewEmail)));
        IF CHARINDEX(N'@', @FinalEmail) <= 1 THROW 50042, N'Gecerli bir e-posta adresi giriniz.', 1;

        IF EXISTS (SELECT 1 FROM dbo.Users WHERE Email = @FinalEmail AND UserId <> @UserId)
            THROW 50043, N'Bu e-posta adresi baska bir hesapta kullaniliyor.', 1;

        IF @RoleName IN (N'Ogrenci', N'Akademisyen')
        BEGIN
            DECLARE @AtPos INT = CHARINDEX(N'@', @FinalEmail);
            DECLARE @Domain NVARCHAR(100) = SUBSTRING(@FinalEmail, @AtPos, LEN(@FinalEmail) - @AtPos + 1);
            IF NOT EXISTS (SELECT 1 FROM dbo.EmailDomainRules WHERE DomainName = @Domain AND IsActive = 1)
                THROW 50044, N'Gecerli bir okul e-posta uzantisi giriniz.', 1;
        END
    END

    UPDATE dbo.Users
    SET
        Email = ISNULL(@FinalEmail, Email),
        PasswordHash = ISNULL(@NewPasswordHash, PasswordHash),
        Phone = ISNULL(@Phone, Phone),
        MustChangePassword = CASE WHEN @NewPasswordHash IS NOT NULL THEN 0 ELSE MustChangePassword END,
        UpdatedAt = SYSDATETIME()
    WHERE UserId = @UserId;
END;
GO

CREATE OR ALTER PROCEDURE [dbo].[sp_RequestPasswordReset]
    @Email        NVARCHAR(150),
    @CodeHash     NVARCHAR(256),
    @ValidMinutes INT = 5
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @NormalizedEmail NVARCHAR(150) = LOWER(LTRIM(RTRIM(@Email)));
    DECLARE @UserId INT;
    SELECT @UserId = UserId FROM dbo.Users WHERE Email = @NormalizedEmail AND IsActive = 1;
    IF @UserId IS NULL THROW 50045, N'Bu e-posta adresiyle aktif hesap bulunamadi.', 1;

    UPDATE dbo.PasswordResetCodes SET IsUsed = 1 WHERE UserId = @UserId AND IsUsed = 0;
    INSERT INTO dbo.PasswordResetCodes (UserId, CodeHash, ExpiresAt, IsUsed)
    VALUES (@UserId, @CodeHash, DATEADD(MINUTE, @ValidMinutes, SYSDATETIME()), 0);
END;
GO

CREATE OR ALTER PROCEDURE [dbo].[sp_ResetPasswordByCode]
    @Email           NVARCHAR(150),
    @CodeHash        NVARCHAR(256),
    @NewPasswordHash NVARCHAR(256)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @NormalizedEmail NVARCHAR(150) = LOWER(LTRIM(RTRIM(@Email)));
        DECLARE @UserId INT, @ResetCodeId INT;
        SELECT @UserId = u.UserId, @ResetCodeId = prc.ResetCodeId
        FROM dbo.Users u
        INNER JOIN dbo.PasswordResetCodes prc ON u.UserId = prc.UserId
        WHERE u.Email = @NormalizedEmail
          AND u.IsActive = 1
          AND prc.CodeHash = @CodeHash
          AND prc.IsUsed = 0
          AND prc.ExpiresAt > SYSDATETIME();

        IF @ResetCodeId IS NULL THROW 50046, N'Dogrulama kodu gecersiz veya suresi dolmus.', 1;

        UPDATE dbo.PasswordResetCodes SET IsUsed = 1 WHERE ResetCodeId = @ResetCodeId;
        UPDATE dbo.Users SET PasswordHash = @NewPasswordHash, MustChangePassword = 0, UpdatedAt = SYSDATETIME() WHERE UserId = @UserId;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE [dbo].[sp_ProcessNotificationsAndLostItems]
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        INSERT INTO dbo.MailQueue (UserId, ToEmail, MailType, Subject, Body)
        SELECT
            l.UserId,
            u.Email,
            N'Hatirlatma',
            N'Kutuphane Teslim Tarih Hatirlatmasi',
            N'"' + r.Title + N'" yayininin son teslim tarihi: ' + CONVERT(NVARCHAR(20), l.DueDate, 120)
        FROM dbo.Loans l
        INNER JOIN dbo.Users u ON l.UserId = u.UserId
        INNER JOIN dbo.PhysicalCopies pc ON l.CopyId = pc.CopyId
        INNER JOIN dbo.Resources r ON pc.ResourceId = r.ResourceId
        WHERE l.ReturnDate IS NULL
          AND l.ReminderSent = 0
          AND DATEDIFF(DAY, SYSDATETIME(), l.DueDate) BETWEEN 0 AND 2;

        UPDATE l
        SET l.ReminderSent = 1
        FROM dbo.Loans l
        WHERE l.ReturnDate IS NULL
          AND l.ReminderSent = 0
          AND DATEDIFF(DAY, SYSDATETIME(), l.DueDate) BETWEEN 0 AND 2;

        INSERT INTO dbo.MailQueue (UserId, ToEmail, MailType, Subject, Body)
        SELECT
            v.UserId,
            v.Email,
            N'Ceza',
            N'Kutuphane Gecikme ve Ceza Bilgilendirmesi',
            N'"' + v.Title + N'" yayini gecikmistir. Guncel hesaplanan gecikme tutari: ' + CAST(v.CalculatedLateFine AS NVARCHAR(20)) + N' TL.'
        FROM dbo.vw_LoansCalculation v
        INNER JOIN dbo.Loans l ON v.LoanId = l.LoanId
        WHERE l.ReturnDate IS NULL
          AND v.CalculatedLateFine > 0
          AND (l.OverdueNotifiedAt IS NULL OR CAST(l.OverdueNotifiedAt AS DATE) < CAST(SYSDATETIME() AS DATE));

        UPDATE l
        SET l.OverdueNotifiedAt = SYSDATETIME()
        FROM dbo.Loans l
        INNER JOIN dbo.vw_LoansCalculation v ON l.LoanId = v.LoanId
        WHERE l.ReturnDate IS NULL
          AND v.CalculatedLateFine > 0
          AND (l.OverdueNotifiedAt IS NULL OR CAST(l.OverdueNotifiedAt AS DATE) < CAST(SYSDATETIME() AS DATE));

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO
