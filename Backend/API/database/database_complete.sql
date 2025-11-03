-- =============================================
-- UTOTraGop - COMPLETE DATABASE SCHEMA
-- Merged from script.sql + database_simple_v2.sql
-- NO FOREIGN KEY CONSTRAINTS
-- =============================================

USE [UTOTraGop]
GO

-- ═══════════════════════════════════════════════════════════════
-- PART 1: USER & AUTHENTICATION TABLES (From script.sql)
-- ═══════════════════════════════════════════════════════════════

-- =============================================
-- 1. AspNetRoles
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[AspNetRoles]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[AspNetRoles](
        [Id] [nvarchar](128) NOT NULL,
        [Name] [nvarchar](256) NOT NULL,
        [Description] [nvarchar](500) NULL,
        [CreatedDate] [datetime2](7) NULL DEFAULT (getdate()),
        [UpdatedDate] [datetime2](7) NULL,
    PRIMARY KEY CLUSTERED ([Id] ASC),
    UNIQUE NONCLUSTERED ([Name] ASC)
    );
    PRINT 'Created table: AspNetRoles';
END
GO

-- =============================================
-- 2. AspNetUsers
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[AspNetUsers]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[AspNetUsers](
        [Id] [nvarchar](128) NOT NULL,
        [Email] [nvarchar](256) NULL,
        [EmailConfirmed] [bit] NOT NULL DEFAULT ((0)),
        [PasswordHash] [nvarchar](max) NULL,
        [PhoneNumber] [nvarchar](10) NULL,
        [PhoneNumberConfirmed] [bit] NOT NULL DEFAULT ((0)),
        [TwoFactorEnabled] [bit] NOT NULL DEFAULT ((0)),
        [UserName] [nvarchar](128) NOT NULL,
        [DateCreate] [datetime] NOT NULL DEFAULT (getdate()),
        [UpdatedDate] [datetime] NULL,
        [LastLoginDate] [datetime] NULL,
        [IsActive] [bit] NOT NULL DEFAULT ((1)),
        [IsDeleted] [bit] NOT NULL DEFAULT ((0)),
        [FullName] [nvarchar](200) NULL,
        [SponsorId] [nvarchar](128) NULL,
        [SponsorNode] [nvarchar](200) NULL,
        [SponsorFloor] [int] NULL,
        [ReferralCode] [nvarchar](50) NULL,
        [Avatar] [nvarchar](500) NULL,
        [CodeVerify] [nvarchar](50) NULL,
     CONSTRAINT [PK__AspNetUs__3214EC0716096BA1] PRIMARY KEY CLUSTERED ([Id] ASC)
    ) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY];
    PRINT 'Created table: AspNetUsers';
END
GO

-- =============================================
-- 3. AspNetUserRoles
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[AspNetUserRoles]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[AspNetUserRoles](
        [UserId] [nvarchar](128) NOT NULL,
        [RoleId] [nvarchar](128) NOT NULL,
    PRIMARY KEY CLUSTERED ([UserId] ASC, [RoleId] ASC)
    );
    PRINT 'Created table: AspNetUserRoles';
END
GO

-- =============================================
-- 4. AspNetUserClaims
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[AspNetUserClaims]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[AspNetUserClaims](
        [Id] [int] IDENTITY(1,1) NOT NULL,
        [UserId] [nvarchar](128) NOT NULL,
        [ClaimType] [nvarchar](max) NULL,
        [ClaimValue] [nvarchar](max) NULL,
     CONSTRAINT [PK_AspNetUserClaims] PRIMARY KEY CLUSTERED ([Id] ASC)
    ) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY];
    PRINT 'Created table: AspNetUserClaims';
END
GO

-- =============================================
-- 5. AspNetUserLogins
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[AspNetUserLogins]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[AspNetUserLogins](
        [Id] [int] IDENTITY(1,1) NOT NULL,
        [UserId] [nvarchar](128) NOT NULL,
        [IP] [nvarchar](100) NULL,
        [Location] [nvarchar](50) NULL,
     CONSTRAINT [PK_AspNetUserLogins] PRIMARY KEY CLUSTERED ([Id] ASC)
    );
    PRINT 'Created table: AspNetUserLogins';
END
GO

-- =============================================
-- 6. AspNetUserTokens
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[AspNetUserTokens]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[AspNetUserTokens](
        [UserId] [nvarchar](128) NOT NULL,
        [LoginProvider] [nvarchar](128) NOT NULL,
        [Name] [nvarchar](128) NOT NULL,
        [Value] [nvarchar](max) NULL,
    PRIMARY KEY CLUSTERED ([UserId] ASC, [LoginProvider] ASC, [Name] ASC)
    ) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY];
    PRINT 'Created table: AspNetUserTokens';
END
GO

-- =============================================
-- 7. UserKYC
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[UserKYC]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[UserKYC](
        [UserId] [nvarchar](128) NOT NULL,
        [FullName] [nvarchar](200) NULL,
        [FirstName] [nvarchar](100) NULL,
        [LastName] [nvarchar](100) NULL,
        [Gender] [nvarchar](10) NULL,
        [DateOfBirth] [date] NULL,
        [IdentityNumber] [nvarchar](50) NULL,
        [IdentityIssueDate] [date] NULL,
        [IdentityIssuePlace] [nvarchar](200) NULL,
        [Address] [nvarchar](500) NULL,
        [Ward] [nvarchar](100) NULL,
        [District] [nvarchar](100) NULL,
        [City] [nvarchar](100) NULL,
        [Country] [nvarchar](100) NULL DEFAULT (N'Việt Nam'),
        [AlternativePhone] [nvarchar](50) NULL,
        [EmergencyContact] [nvarchar](200) NULL,
        [EmergencyPhone] [nvarchar](50) NULL,
        [CreatedDate] [datetime] NOT NULL DEFAULT (getdate()),
        [UpdatedDate] [datetime] NULL,
        [FrontImage] [nvarchar](500) NULL,
        [BackImage] [nvarchar](500) NULL,
        [PortraitImage] [nvarchar](500) NULL,
        [Status] [int] NULL,
        [RejectReason] [nvarchar](500) NULL,
     CONSTRAINT [PK_UserKYC] PRIMARY KEY CLUSTERED ([UserId] ASC),
     CONSTRAINT [UQ__UserProf__1788CC4DCB00CD36] UNIQUE NONCLUSTERED ([UserId] ASC)
    );
    PRINT 'Created table: UserKYC';
END
GO

-- =============================================
-- 8. UserBalances
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[UserBalances]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[UserBalances](
        [Id] [uniqueidentifier] NOT NULL,
        [WalletType] [int] NULL,
        [UserId] [nvarchar](128) NULL,
        [Balance] [decimal](18, 0) NULL,
     CONSTRAINT [PK_UserBalances] PRIMARY KEY CLUSTERED ([Id] ASC)
    );
    PRINT 'Created table: UserBalances';
END
GO

-- =============================================
-- 9. UserTransactions
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[UserTransactions]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[UserTransactions](
        [Id] [uniqueidentifier] NOT NULL,
        [UserId] [nvarchar](128) NULL,
        [UserIdIncurred] [nvarchar](128) NULL,
        [TransactionType] [int] NULL,
        [WalletType] [int] NULL,
        [CommissionType] [int] NULL,
        [Amount] [decimal](18, 0) NULL,
        [Fee] [decimal](18, 0) NULL,
        [NetPay] [decimal](18, 0) NULL,
        [Code] [nvarchar](10) NULL,
        [Status] [bit] NULL,
        [IsConfirm] [bit] NULL,
        [DateCreate] [datetime] NULL,
     CONSTRAINT [PK_UserTransactions] PRIMARY KEY CLUSTERED ([Id] ASC)
    );
    PRINT 'Created table: UserTransactions';
END
GO

-- =============================================
-- 10. UserLoginHistory
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[UserLoginHistory]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[UserLoginHistory](
        [LoginHistoryId] [bigint] IDENTITY(1,1) NOT NULL,
        [UserId] [nvarchar](128) NOT NULL,
        [LoginDate] [datetime2](7) NOT NULL DEFAULT (getdate()),
        [LogoutDate] [datetime2](7) NULL,
        [LoginStatus] [nvarchar](50) NOT NULL,
        [FailureReason] [nvarchar](200) NULL,
        [IPAddress] [nvarchar](50) NULL,
        [UserAgent] [nvarchar](1000) NULL,
        [Browser] [nvarchar](100) NULL,
        [DeviceType] [nvarchar](50) NULL,
        [SessionId] [nvarchar](200) NULL,
        [IsActive] [bit] NOT NULL DEFAULT ((1)),
    PRIMARY KEY CLUSTERED ([LoginHistoryId] ASC)
    );
    PRINT 'Created table: UserLoginHistory';
END
GO

-- ═══════════════════════════════════════════════════════════════
-- PART 2: SYSTEM TABLES (From script.sql)
-- ═══════════════════════════════════════════════════════════════

-- =============================================
-- 11. Configs
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Configs]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Configs](
        [Id] [int] NOT NULL,
        [GmailAccount] [nvarchar](100) NULL,
        [GmailPassword] [nvarchar](100) NULL,
        [Port] [int] NULL,
        [SMTP] [nvarchar](100) NULL,
        [CompanyName] [nvarchar](500) NULL,
     CONSTRAINT [PK_Configs] PRIMARY KEY CLUSTERED ([Id] ASC)
    );
    PRINT 'Created table: Configs';
END
GO

-- =============================================
-- 12. Banners
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Banners]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Banners](
        [BannerId] [int] IDENTITY(1,1) NOT NULL,
        [Title] [nvarchar](500) NULL,
        [Description] [nvarchar](max) NULL,
        [ImageUrl] [nvarchar](1000) NOT NULL,
        [LinkUrl] [nvarchar](1000) NULL,
        [TargetType] [nvarchar](20) NULL DEFAULT ('_self'),
        [Position] [nvarchar](50) NULL,
        [DisplayOrder] [int] NULL DEFAULT ((0)),
        [StartDate] [datetime2](7) NULL,
        [EndDate] [datetime2](7) NULL,
        [IsActive] [bit] NULL DEFAULT ((1)),
        [ViewCount] [int] NULL DEFAULT ((0)),
        [ClickCount] [int] NULL DEFAULT ((0)),
        [CreatedDate] [datetime2](7) NULL DEFAULT (getdate()),
    PRIMARY KEY CLUSTERED ([BannerId] ASC)
    ) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY];
    PRINT 'Created table: Banners';
END
GO

-- ═══════════════════════════════════════════════════════════════
-- PART 3: PRODUCT TABLES (From database_simple_v2.sql - SIMPLIFIED)
-- ═══════════════════════════════════════════════════════════════

-- =============================================
-- 13. ProductCategories
-- 
-- ⚡ SỬ DỤNG NODE PATTERN ĐỂ TỐI ÁU QUERY (giống SponsorNode):
-- - CategoryNode: "001", "001.001", "001.001.002"
-- - Floor: Cấp độ (0=root, 1=level1, 2=level2...)
-- - Query nhanh: WHERE CategoryNode LIKE '001%' lấy tất cả con cháu
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[ProductCategories]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[ProductCategories] (
        [CategoryId] INT IDENTITY(1,1) PRIMARY KEY,
        [CategoryName] NVARCHAR(200) NOT NULL,
        [CategoryCode] NVARCHAR(50) NOT NULL UNIQUE,
        
        -- ⚡ NODE PATTERN (giống SponsorNode)
        [ParentCategoryId] INT NULL,                -- Chỉ để reference, KHÔNG dùng để query
        [CategoryNode] NVARCHAR(200) NULL,          -- ⚡ Node path: "001", "001.001", "001.001.002"
        [Floor] INT DEFAULT 0,                      -- Cấp độ: 0=root, 1=level1, 2=level2...
        
        [Description] NVARCHAR(MAX) NULL,
        [Icon] NVARCHAR(500) NULL,
        [DisplayOrder] INT DEFAULT 0,
        [IsActive] BIT DEFAULT 1,
        [CreatedDate] DATETIME DEFAULT GETDATE()
    );
    PRINT 'Created table: ProductCategories';
END
GO

-- =============================================
-- 14. Products (SIMPLIFIED VERSION)
-- 
-- ⚠️ WEBSITE CHỈ CÓ 3 LOẠI GIAO DỊCH (KHÔNG CÓ MUA BÁN THÔNG THƯỜNG):
-- 1. TRẢ GÓP (IsInstallment = 1)
-- 2. ĐỔI ĐIỂM (IsPointsExchange = 1)
-- 3. GIÁ SỈ (IsWholesale = 1)
-- 
-- → Mỗi sản phẩm PHẢI có ít nhất 1 trong 3 flags = 1
-- → Một sản phẩm có thể hỗ trợ cả 3 loại (ví dụ: vừa trả góp, vừa đổi điểm, vừa giá sỉ)
-- 
-- TRẢ GÓP - PHẦN TRĂM TRẢ TRƯỚC:
-- - HẦU HẾT SẢN PHẨM: Min=40%, Max=60% → Khách chọn: 40%, 50%, 60%
-- - SẢN PHẨM ĐẶC BIỆT: Min=20%, Max=50% → Khách chọn: 20%, 30%, 40%, 50%
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Products]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Products] (
        [ProductId] INT IDENTITY(1,1) PRIMARY KEY,
        [ProductCode] NVARCHAR(50) NOT NULL UNIQUE,
        [ProductName] NVARCHAR(500) NOT NULL,
        
        -- ⚡ SỬ DỤNG NODE PATTERN (không dùng CategoryId)
        [CategoryId] INT NULL,                      -- Chỉ để reference, KHÔNG dùng để query
        [CategoryNode] NVARCHAR(200) NOT NULL,      -- ⚡ Copy từ ProductCategories.CategoryNode
        
        -- Mô tả
        [Description] NVARCHAR(MAX) NULL,
        [ShortDescription] NVARCHAR(1000) NULL,
        
        -- Giá cả
        [Price] DECIMAL(18,2) NOT NULL,             -- Giá gốc
        [SalePrice] DECIMAL(18,2) NULL,             -- Giá khuyến mãi
        [CostPrice] DECIMAL(18,2) NULL,             -- Giá vốn
        
        -- Trả góp
        [InstallmentPrice] DECIMAL(18,2) NULL,      -- Giá trả góp hàng tháng
        [InstallmentMonths] INT NULL,               -- Số tháng trả góp (6, 12, 24, 36...)
        [IsInstallment] BIT DEFAULT 0,              -- Có hỗ trợ trả góp?
        [MinDownPaymentPercent] INT DEFAULT 40,     -- % trả trước tối thiểu (mặc định 40%)
        [MaxDownPaymentPercent] INT DEFAULT 60,     -- % trả trước tối đa (mặc định 60%)
        
        -- Đổi điểm
        [PointsPrice] INT NULL,                     -- Giá bằng điểm
        [IsPointsExchange] BIT DEFAULT 0,           -- Có hỗ trợ đổi điểm?
        
        -- Giá sỉ
        [WholesalePrice] DECIMAL(18,2) NULL,        -- Giá sỉ
        [MinWholesaleQty] INT NULL,                 -- Số lượng tối thiểu mua sỉ
        [IsWholesale] BIT DEFAULT 0,                -- Có bán sỉ?
        
        -- Hình ảnh (Đơn giản - lưu trực tiếp)
        [MainImage] NVARCHAR(1000) NULL,            -- Ảnh chính
        [Image2] NVARCHAR(1000) NULL,
        [Image3] NVARCHAR(1000) NULL,
        [Image4] NVARCHAR(1000) NULL,
        [Image5] NVARCHAR(1000) NULL,
        
        -- Thuộc tính (JSON - Đơn giản)
        [Attributes] NVARCHAR(MAX) NULL,            -- JSON: {"color":["Đỏ","Xanh"], "size":["M","L"]}
        
        -- Kho
        [StockQty] INT DEFAULT 0,
        [Unit] NVARCHAR(50) NULL,                   -- Đơn vị tính (cái, chiếc, bộ...)
        
        -- Khác
        [Brand] NVARCHAR(200) NULL,
        [Warranty] NVARCHAR(200) NULL,              -- Bảo hành
        [Weight] DECIMAL(18,2) NULL,                -- Cân nặng (kg)
        [ViewCount] INT DEFAULT 0,
        [SoldCount] INT DEFAULT 0,
        
        -- Trạng thái
        [IsActive] BIT DEFAULT 1,
        [IsFeatured] BIT DEFAULT 0,                 -- Sản phẩm nổi bật
        [IsHot] BIT DEFAULT 0,                      -- Sản phẩm hot
        [IsNew] BIT DEFAULT 0,                      -- Sản phẩm mới
        
        [CreatedDate] DATETIME DEFAULT GETDATE(),
        [UpdatedDate] DATETIME NULL
    );
    PRINT 'Created table: Products (Simplified)';
END
GO

-- ═══════════════════════════════════════════════════════════════
-- PART 4: E-COMMERCE TABLES (From database_simple_v2.sql)
-- ═══════════════════════════════════════════════════════════════

-- =============================================
-- 15. Cart
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Cart]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Cart] (
        [CartId] INT IDENTITY(1,1) PRIMARY KEY,
        [UserId] NVARCHAR(128) NOT NULL,            -- Link đến AspNetUsers (không FK)
        [ProductId] INT NOT NULL,                   -- Link đến Products (không FK)
        
        -- Thông tin sản phẩm (snapshot)
        [ProductName] NVARCHAR(500) NOT NULL,
        [ProductCode] NVARCHAR(50) NOT NULL,
        [ProductImage] NVARCHAR(1000) NULL,
        [Price] DECIMAL(18,2) NOT NULL,
        
        -- Số lượng
        [Quantity] INT NOT NULL DEFAULT 1,
        [TotalPrice] DECIMAL(18,2) NOT NULL,        -- Price * Quantity
        
        -- Thuộc tính đã chọn (nếu có)
        [SelectedAttributes] NVARCHAR(MAX) NULL,    -- JSON: {"color":"Đỏ", "size":"M"}
        
        -- Loại giỏ hàng (BẮT BUỘC - không có 'normal')
        [CartType] NVARCHAR(20) NOT NULL,           -- tragop, doidiem, giasi
        
        [CreatedDate] DATETIME DEFAULT GETDATE(),
        [UpdatedDate] DATETIME DEFAULT GETDATE()
    );
    PRINT 'Created table: Cart';
END
GO

-- =============================================
-- 16. Invoices (Replaces Orders)
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Invoices]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Invoices] (
        [InvoiceId] INT IDENTITY(1,1) PRIMARY KEY,
        [InvoiceCode] NVARCHAR(50) NOT NULL UNIQUE, -- Mã hóa đơn: INV20251008001
        [UserId] NVARCHAR(128) NOT NULL,            -- Link đến AspNetUsers (không FK)
        
        -- Loại đơn hàng (BẮT BUỘC - không có 'normal')
        [InvoiceType] NVARCHAR(20) NOT NULL,        -- tragop, doidiem, giasi
        
        -- Thông tin khách hàng
        [CustomerName] NVARCHAR(200) NOT NULL,
        [CustomerPhone] NVARCHAR(20) NOT NULL,
        [CustomerEmail] NVARCHAR(256) NULL,
        [ShippingAddress] NVARCHAR(500) NOT NULL,
        [Ward] NVARCHAR(100) NULL,
        [District] NVARCHAR(100) NULL,
        [City] NVARCHAR(100) NULL,
        
        -- Giá tiền
        [SubTotal] DECIMAL(18,2) NOT NULL,          -- Tổng tiền hàng
        [ShippingFee] DECIMAL(18,2) DEFAULT 0,      -- Phí ship
        [Discount] DECIMAL(18,2) DEFAULT 0,         -- Giảm giá
        [TotalAmount] DECIMAL(18,2) NOT NULL,       -- Tổng cộng
        
        -- Trả góp (nếu là đơn trả góp)
        [InstallmentMonths] INT NULL,               -- Số tháng trả góp
        [MonthlyPayment] DECIMAL(18,2) NULL,        -- Tiền trả hàng tháng
        [DownPayment] DECIMAL(18,2) NULL,           -- Tiền đặt cọc
        
        -- Điểm (nếu là đơn đổi điểm)
        [PointsUsed] INT NULL,
        
        -- Thanh toán
        [PaymentMethod] NVARCHAR(50) NULL,          -- COD, Banking, Wallet...
        [PaymentStatus] NVARCHAR(50) DEFAULT 'Pending', -- Pending, Paid, Partial, Failed
        [PaidAmount] DECIMAL(18,2) DEFAULT 0,
        
        -- Trạng thái đơn hàng
        [OrderStatus] NVARCHAR(50) DEFAULT 'Pending', -- Pending, Confirmed, Shipping, Delivered, Completed, Cancelled
        
        -- Giao hàng
        [ShippingProvider] NVARCHAR(100) NULL,      -- Giao hàng nhanh, Viettel Post...
        [TrackingNumber] NVARCHAR(100) NULL,
        [ShippedDate] DATETIME NULL,
        [DeliveredDate] DATETIME NULL,
        
        -- Ghi chú
        [CustomerNote] NVARCHAR(MAX) NULL,
        [AdminNote] NVARCHAR(MAX) NULL,
        
        -- Audit
        [CreatedDate] DATETIME DEFAULT GETDATE(),
        [UpdatedDate] DATETIME NULL,
        [CreatedBy] NVARCHAR(128) NULL,
        [UpdatedBy] NVARCHAR(128) NULL
    );
    PRINT 'Created table: Invoices';
END
GO

-- =============================================
-- 17. InvoiceProducts (Replaces OrderItems)
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[InvoiceProducts]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[InvoiceProducts] (
        [InvoiceProductId] INT IDENTITY(1,1) PRIMARY KEY,
        [InvoiceId] INT NOT NULL,                   -- Link đến Invoices (không FK)
        [ProductId] INT NOT NULL,                   -- Link đến Products (không FK)
        
        -- Thông tin sản phẩm (snapshot tại thời điểm mua)
        [ProductCode] NVARCHAR(50) NOT NULL,
        [ProductName] NVARCHAR(500) NOT NULL,
        [ProductImage] NVARCHAR(1000) NULL,
        
        -- Giá và số lượng
        [Price] DECIMAL(18,2) NOT NULL,             -- Giá tại thời điểm mua
        [Quantity] INT NOT NULL,
        [TotalPrice] DECIMAL(18,2) NOT NULL,        -- Price * Quantity
        
        -- Thuộc tính đã chọn
        [SelectedAttributes] NVARCHAR(MAX) NULL,    -- JSON: {"color":"Đỏ", "size":"M"}
        
        -- Điểm (nếu dùng điểm)
        [PointsUsed] INT NULL,
        
        [CreatedDate] DATETIME DEFAULT GETDATE()
    );
    PRINT 'Created table: InvoiceProducts';
END
GO

-- =============================================
-- 18. Installments (NEW - Links to InvoiceId)
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Installments]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Installments] (
        [InstallmentId] INT IDENTITY(1,1) PRIMARY KEY,
        [InvoiceId] INT NOT NULL,                   -- Link đến Invoices (không FK)
        [UserId] NVARCHAR(128) NOT NULL,            -- Link đến AspNetUsers (không FK)
        
        -- Kỳ trả góp
        [InstallmentNumber] INT NOT NULL,           -- Kỳ thứ mấy (1, 2, 3...)
        [TotalInstallments] INT NOT NULL,           -- Tổng số kỳ (6, 12, 24...)
        
        -- Số tiền
        [Amount] DECIMAL(18,2) NOT NULL,            -- Số tiền phải trả kỳ này
        [LateFee] DECIMAL(18,2) DEFAULT 0,          -- Phí trễ hạn
        [PaidAmount] DECIMAL(18,2) DEFAULT 0,       -- Số tiền đã trả
        
        -- Ngày hạn
        [DueDate] DATETIME NOT NULL,                -- Ngày đến hạn
        [PaidDate] DATETIME NULL,                   -- Ngày thực tế đã trả
        
        -- Trạng thái
        [Status] NVARCHAR(50) DEFAULT 'Pending',    -- Pending, Paid, Late, Overdue
        
        -- Thanh toán
        [PaymentMethod] NVARCHAR(50) NULL,          -- Cách thức thanh toán
        [TransactionRef] NVARCHAR(200) NULL,        -- Mã giao dịch
        
        -- Ghi chú
        [Note] NVARCHAR(MAX) NULL,
        
        [CreatedDate] DATETIME DEFAULT GETDATE(),
        [UpdatedDate] DATETIME NULL
    );
    PRINT 'Created table: Installments';
END
GO

-- ═══════════════════════════════════════════════════════════════
-- INDEXES (Performance Optimization)
-- 
-- ⚡ QUY TẮC TẠO INDEX:
-- 1. Thứ tự column trong index PHẢI MATCH với thứ tự trong WHERE clause
-- 2. Tất cả Date columns phải có index DESC (để sắp xếp mới nhất)
-- 3. Node pattern: WHERE CategoryNode LIKE '001%' → cần index trên CategoryNode
-- 4. Composite index: (Column1, Column2) phù hợp với WHERE Column1 = x AND Column2 = y
-- ═══════════════════════════════════════════════════════════════

PRINT 'Creating indexes...';

-- ═══════════════════════════════════════════════════════════════
-- ⚡ ProductCategories - NODE PATTERN
-- ═══════════════════════════════════════════════════════════════
-- Query: WHERE CategoryNode LIKE '001%' AND IsActive = 1
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_ProductCategories_CategoryNode_IsActive')
    CREATE INDEX IX_ProductCategories_CategoryNode_IsActive ON ProductCategories(CategoryNode, IsActive);

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_ProductCategories_CreatedDate')
    CREATE INDEX IX_ProductCategories_CreatedDate ON ProductCategories(CreatedDate DESC);

-- ═══════════════════════════════════════════════════════════════
-- ⚡ Products - NODE PATTERN + COMPOSITE INDEXES
-- ═══════════════════════════════════════════════════════════════
-- Query: WHERE CategoryNode LIKE '001%' AND IsActive = 1 ORDER BY CreatedDate DESC
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Products_CategoryNode_IsActive_CreatedDate')
    CREATE INDEX IX_Products_CategoryNode_IsActive_CreatedDate ON Products(CategoryNode, IsActive, CreatedDate DESC);

-- Query: WHERE IsInstallment = 1 AND IsActive = 1 ORDER BY CreatedDate DESC
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Products_IsInstallment_IsActive_CreatedDate')
    CREATE INDEX IX_Products_IsInstallment_IsActive_CreatedDate ON Products(IsInstallment, IsActive, CreatedDate DESC);

-- Query: WHERE IsPointsExchange = 1 AND IsActive = 1 ORDER BY CreatedDate DESC
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Products_IsPointsExchange_IsActive_CreatedDate')
    CREATE INDEX IX_Products_IsPointsExchange_IsActive_CreatedDate ON Products(IsPointsExchange, IsActive, CreatedDate DESC);

-- Query: WHERE IsWholesale = 1 AND IsActive = 1 ORDER BY CreatedDate DESC
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Products_IsWholesale_IsActive_CreatedDate')
    CREATE INDEX IX_Products_IsWholesale_IsActive_CreatedDate ON Products(IsWholesale, IsActive, CreatedDate DESC);

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Products_IsFeatured_IsActive')
    CREATE INDEX IX_Products_IsFeatured_IsActive ON Products(IsFeatured, IsActive);

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Products_UpdatedDate')
    CREATE INDEX IX_Products_UpdatedDate ON Products(UpdatedDate DESC);

-- ═══════════════════════════════════════════════════════════════
-- ⚡ Cart - COMPOSITE INDEXES
-- ═══════════════════════════════════════════════════════════════
-- Query: WHERE UserId = x AND CartType = 'tragop' ORDER BY CreatedDate DESC
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Cart_UserId_CartType_CreatedDate')
    CREATE INDEX IX_Cart_UserId_CartType_CreatedDate ON Cart(UserId, CartType, CreatedDate DESC);

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Cart_ProductId')
    CREATE INDEX IX_Cart_ProductId ON Cart(ProductId);

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Cart_UpdatedDate')
    CREATE INDEX IX_Cart_UpdatedDate ON Cart(UpdatedDate DESC);

-- ═══════════════════════════════════════════════════════════════
-- ⚡ Invoices - COMPOSITE INDEXES
-- ═══════════════════════════════════════════════════════════════
-- Query: WHERE UserId = x AND InvoiceType = 'tragop' ORDER BY CreatedDate DESC
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Invoices_UserId_InvoiceType_CreatedDate')
    CREATE INDEX IX_Invoices_UserId_InvoiceType_CreatedDate ON Invoices(UserId, InvoiceType, CreatedDate DESC);

-- Query: WHERE UserId = x AND OrderStatus = 'Pending' ORDER BY CreatedDate DESC
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Invoices_UserId_OrderStatus_CreatedDate')
    CREATE INDEX IX_Invoices_UserId_OrderStatus_CreatedDate ON Invoices(UserId, OrderStatus, CreatedDate DESC);

-- Query: WHERE OrderStatus = 'Pending' ORDER BY CreatedDate DESC (admin)
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Invoices_OrderStatus_CreatedDate')
    CREATE INDEX IX_Invoices_OrderStatus_CreatedDate ON Invoices(OrderStatus, CreatedDate DESC);

-- Query: WHERE PaymentStatus = 'Pending' ORDER BY CreatedDate DESC (admin)
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Invoices_PaymentStatus_CreatedDate')
    CREATE INDEX IX_Invoices_PaymentStatus_CreatedDate ON Invoices(PaymentStatus, CreatedDate DESC);

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Invoices_UpdatedDate')
    CREATE INDEX IX_Invoices_UpdatedDate ON Invoices(UpdatedDate DESC);

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Invoices_ShippedDate')
    CREATE INDEX IX_Invoices_ShippedDate ON Invoices(ShippedDate DESC);

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Invoices_DeliveredDate')
    CREATE INDEX IX_Invoices_DeliveredDate ON Invoices(DeliveredDate DESC);

-- ═══════════════════════════════════════════════════════════════
-- ⚡ InvoiceProducts
-- ═══════════════════════════════════════════════════════════════
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_InvoiceProducts_InvoiceId')
    CREATE INDEX IX_InvoiceProducts_InvoiceId ON InvoiceProducts(InvoiceId);

-- Query: WHERE ProductId = x ORDER BY CreatedDate DESC (tracking sản phẩm bán chạy)
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_InvoiceProducts_ProductId_CreatedDate')
    CREATE INDEX IX_InvoiceProducts_ProductId_CreatedDate ON InvoiceProducts(ProductId, CreatedDate DESC);

-- ═══════════════════════════════════════════════════════════════
-- ⚡ Installments - COMPOSITE INDEXES
-- ═══════════════════════════════════════════════════════════════
-- Query: WHERE InvoiceId = x ORDER BY InstallmentNumber
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Installments_InvoiceId_InstallmentNumber')
    CREATE INDEX IX_Installments_InvoiceId_InstallmentNumber ON Installments(InvoiceId, InstallmentNumber);

-- Query: WHERE UserId = x AND Status = 'Pending' ORDER BY DueDate
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Installments_UserId_Status_DueDate')
    CREATE INDEX IX_Installments_UserId_Status_DueDate ON Installments(UserId, Status, DueDate);

-- Query: WHERE Status = 'Overdue' AND DueDate < GETDATE() (admin check quá hạn)
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Installments_Status_DueDate')
    CREATE INDEX IX_Installments_Status_DueDate ON Installments(Status, DueDate);

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Installments_DueDate')
    CREATE INDEX IX_Installments_DueDate ON Installments(DueDate);

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Installments_PaidDate')
    CREATE INDEX IX_Installments_PaidDate ON Installments(PaidDate DESC);

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Installments_CreatedDate')
    CREATE INDEX IX_Installments_CreatedDate ON Installments(CreatedDate DESC);

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Installments_UpdatedDate')
    CREATE INDEX IX_Installments_UpdatedDate ON Installments(UpdatedDate DESC);

PRINT 'Created all indexes';
GO

-- ═══════════════════════════════════════════════════════════════
-- SAMPLE DATA
-- ═══════════════════════════════════════════════════════════════

-- Roles
IF NOT EXISTS (SELECT * FROM AspNetRoles WHERE Id = 'admin')
BEGIN
    INSERT INTO AspNetRoles (Id, Name, Description) VALUES
    ('admin', 'Admin', N'Quản trị viên hệ thống'),
    ('user', 'User', N'Người dùng thường'),
    ('staff', 'Staff', N'Nhân viên');
    PRINT 'Inserted sample Roles';
END
GO

-- Categories with NODE PATTERN
IF NOT EXISTS (SELECT * FROM ProductCategories WHERE CategoryCode = 'dien-thoai')
BEGIN
    INSERT INTO ProductCategories (CategoryName, CategoryCode, CategoryNode, Floor, ParentCategoryId, DisplayOrder, IsActive) VALUES
    -- Root categories (Floor = 0)
    (N'Điện thoại', 'dien-thoai', '001', 0, NULL, 1, 1),
    (N'Laptop', 'laptop', '002', 0, NULL, 2, 1),
    (N'Tablet', 'tablet', '003', 0, NULL, 3, 1),
    (N'Phụ kiện', 'phu-kien', '004', 0, NULL, 4, 1),
    (N'Đồng hồ', 'dong-ho', '005', 0, NULL, 5, 1);
    PRINT 'Inserted sample ProductCategories with CategoryNode';
END
GO

-- Products with CategoryNode
IF NOT EXISTS (SELECT * FROM Products WHERE ProductCode = 'IP15PRO')
BEGIN
    INSERT INTO Products (
        ProductCode, ProductName, CategoryId, CategoryNode, Price, SalePrice,
        InstallmentPrice, InstallmentMonths, IsInstallment,
        MinDownPaymentPercent, MaxDownPaymentPercent,
        PointsPrice, IsPointsExchange,
        WholesalePrice, MinWholesaleQty, IsWholesale,
        MainImage, StockQty, Brand, Warranty, IsActive, IsFeatured, IsHot
    ) VALUES
    -- ⚠️ SẢN PHẨM ĐẶC BIỆT - Chỉ TRẢ GÓP (Max 50%)
    ('IP15PRO', N'iPhone 15 Pro Max 256GB', 1, '001', 32990000, 31990000,  -- CategoryNode = '001' (Điện thoại)
     1400000, 24, 1, 20, 50,  -- TRẢ GÓP: Max 50% (đặc biệt)
     65980, 1, 31000000, 10, 1, 
     '/images/products/iphone-15-pro.jpg', 50, 'Apple', N'12 tháng', 1, 1, 1),
    
    -- ✅ SẢN PHẨM ĐẦY ĐỦ - Cả 3 loại: TRẢ GÓP + ĐỔI ĐIỂM + GIÁ SỈ
    ('SS23ULTRA', N'Samsung Galaxy S23 Ultra 512GB', 1, '001', 29990000, 28990000,  -- CategoryNode = '001' (Điện thoại)
     1250000, 24, 1, 40, 60,  -- TRẢ GÓP: Max 60%
     57980, 1, 28000000, 10, 1,
     '/images/products/samsung-s23-ultra.jpg', 30, 'Samsung', N'12 tháng', 1, 1, 1),
    
    -- ✅ SẢN PHẨM ĐẦY ĐỦ - Cả 3 loại: TRẢ GÓP + ĐỔI ĐIỂM + GIÁ SỈ
    ('MBP16M3', N'MacBook Pro 16" M3 Max', 2, '002', 89990000, NULL,  -- CategoryNode = '002' (Laptop)
     3750000, 24, 1, 40, 60,  -- TRẢ GÓP: Max 60%
     179980, 1, 87000000, 5, 1,
     '/images/products/macbook-pro-16.jpg', 10, 'Apple', N'12 tháng', 1, 1, 0),
    
    -- 🎁 SẢN PHẨM PHỤ KIỆN - CHỈ ĐỔI ĐIỂM + GIÁ SỈ (không trả góp)
    ('AIRTAG', N'Apple AirTag (4 Pack)', 4, '004', 2990000, 2790000,  -- CategoryNode = '004' (Phụ kiện)
     NULL, NULL, 0, 0, 0,  -- Không trả góp
     5580, 1, 2500000, 50, 1,  -- ĐỔI ĐIỂM + GIÁ SỈ
     '/images/products/airtag.jpg', 100, 'Apple', N'12 tháng', 1, 0, 0);
    
    PRINT 'Inserted sample Products';
END
GO

-- ═══════════════════════════════════════════════════════════════
-- COMPLETION MESSAGE
-- ═══════════════════════════════════════════════════════════════

PRINT '================================================';
PRINT 'DATABASE SETUP COMPLETED SUCCESSFULLY!';
PRINT '================================================';
PRINT 'Total Tables: 18';
PRINT '';
PRINT 'USER & AUTHENTICATION (10 tables):';
PRINT '  1. AspNetRoles';
PRINT '  2. AspNetUsers';
PRINT '  3. AspNetUserRoles';
PRINT '  4. AspNetUserClaims';
PRINT '  5. AspNetUserLogins';
PRINT '  6. AspNetUserTokens';
PRINT '  7. UserKYC';
PRINT '  8. UserBalances';
PRINT '  9. UserTransactions';
PRINT ' 10. UserLoginHistory';
PRINT '';
PRINT 'SYSTEM (2 tables):';
PRINT ' 11. Configs';
PRINT ' 12. Banners';
PRINT '';
PRINT 'PRODUCTS (2 tables):';
PRINT ' 13. ProductCategories';
PRINT ' 14. Products (Simplified with MainImage & JSON Attributes)';
PRINT '';
PRINT 'E-COMMERCE (4 tables):';
PRINT ' 15. Cart';
PRINT ' 16. Invoices (Replaces Orders)';
PRINT ' 17. InvoiceProducts (Replaces OrderItems)';
PRINT ' 18. Installments (Links to InvoiceId)';
PRINT '';
PRINT 'Features:';
PRINT '  ✓ NO Foreign Key Constraints';
PRINT '  ✓ Simplified Products (Images & Attributes in same table)';
PRINT '  ✓ Invoices instead of Orders';
PRINT '  ✓ Support: Installment, Points Exchange, Wholesale';
PRINT '  ✓ Performance indexes included';
PRINT '  ✓ Sample data included';
PRINT '================================================';
GO

