SET NOCOUNT ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO

-- WARNING: the database is put into SINGLE_USER mode only so it can be
-- dropped. If this script is stopped/interrupted at this point, the
-- database STAYS single-user: every later login (except the one pooled
-- app connection) fails with error 4060 "Cannot open database
-- 'SportsHubDB' ... The login failed". Recovery:
--   ALTER DATABASE [SportsHubDB] SET MULTI_USER WITH ROLLBACK IMMEDIATE;
-- (or KILL the blocking session first, then SET MULTI_USER).
IF DB_ID(N'SportsHubDB') IS NOT NULL
BEGIN
    ALTER DATABASE [SportsHubDB] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE [SportsHubDB];
END
GO

CREATE DATABASE [SportsHubDB];
GO

-- Safety: always leave the database MULTI_USER (see warning above).
ALTER DATABASE [SportsHubDB] SET MULTI_USER;
GO

USE [SportsHubDB];
GO

SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO

/* =========================
   Users
   ========================= */
CREATE TABLE dbo.Users
(
    UserId       INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Users PRIMARY KEY,
    FullName     NVARCHAR(100)     NOT NULL,
    Email        NVARCHAR(150)     NOT NULL,
    PasswordHash NVARCHAR(255)     NOT NULL,
    Phone        NVARCHAR(20)      NULL,
    Role         NVARCHAR(20)      NOT NULL,
    IsActive     BIT               NOT NULL CONSTRAINT DF_Users_IsActive DEFAULT (1),
    CreatedAt    DATETIME2(0)      NOT NULL CONSTRAINT DF_Users_CreatedAt DEFAULT (SYSDATETIME()),
    CONSTRAINT UQ_Users_Email UNIQUE (Email),
    CONSTRAINT CK_Users_Role CHECK (Role IN ('Admin', 'ShopOwner', 'Customer'))
);
GO

/* =========================
   Shops
   ========================= */
CREATE TABLE dbo.Shops
(
    ShopId      INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Shops PRIMARY KEY,
    OwnerId     INT               NOT NULL,
    ShopName    NVARCHAR(150)     NOT NULL,
    Description NVARCHAR(500)     NULL,
    Address     NVARCHAR(300)     NOT NULL,
    Phone       NVARCHAR(20)      NULL,
    Email       NVARCHAR(150)     NULL,
    IsApproved  BIT               NOT NULL CONSTRAINT DF_Shops_IsApproved DEFAULT (0),
    IsActive    BIT               NOT NULL CONSTRAINT DF_Shops_IsActive DEFAULT (1),
    CreatedAt   DATETIME2(0)      NOT NULL CONSTRAINT DF_Shops_CreatedAt DEFAULT (SYSDATETIME()),
    CONSTRAINT FK_Shops_Owner FOREIGN KEY (OwnerId) REFERENCES dbo.Users(UserId)
);
GO

CREATE INDEX IX_Shops_OwnerId ON dbo.Shops(OwnerId);
GO

/* =========================
   Categories
   ========================= */
CREATE TABLE dbo.Categories
(
    CategoryId   INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Categories PRIMARY KEY,
    CategoryName NVARCHAR(100)     NOT NULL,
    Description  NVARCHAR(500)     NULL,
    IsActive     BIT               NOT NULL CONSTRAINT DF_Categories_IsActive DEFAULT (1),
    CreatedAt    DATETIME2(0)      NOT NULL CONSTRAINT DF_Categories_CreatedAt DEFAULT (SYSDATETIME()),
    CONSTRAINT UQ_Categories_Name UNIQUE (CategoryName)
);
GO

/* =========================
   Products
   ========================= */
CREATE TABLE dbo.Products
(
    ProductId     INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Products PRIMARY KEY,
    ShopId        INT               NOT NULL,
    CategoryId    INT               NOT NULL,
    ProductName   NVARCHAR(150)     NOT NULL,
    Description   NVARCHAR(1000)    NULL,
    Price         DECIMAL(10,2)     NOT NULL,
    StockQuantity INT               NOT NULL CONSTRAINT DF_Products_Stock DEFAULT (0),
    IsActive      BIT               NOT NULL CONSTRAINT DF_Products_IsActive DEFAULT (1),
    CreatedAt     DATETIME2(0)      NOT NULL CONSTRAINT DF_Products_CreatedAt DEFAULT (SYSDATETIME()),
    UpdatedAt     DATETIME2(0)      NULL,
    CONSTRAINT FK_Products_Shop FOREIGN KEY (ShopId) REFERENCES dbo.Shops(ShopId),
    CONSTRAINT FK_Products_Category FOREIGN KEY (CategoryId) REFERENCES dbo.Categories(CategoryId),
    CONSTRAINT CK_Products_Price CHECK (Price >= 0),
    CONSTRAINT CK_Products_Stock CHECK (StockQuantity >= 0)
);
GO

CREATE INDEX IX_Products_ShopId ON dbo.Products(ShopId);
CREATE INDEX IX_Products_CategoryId ON dbo.Products(CategoryId);
GO

/* =========================
   Cart Items
   ========================= */
CREATE TABLE dbo.CartItems
(
    CartItemId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_CartItems PRIMARY KEY,
    UserId     INT               NOT NULL,
    ProductId  INT               NOT NULL,
    Quantity   INT               NOT NULL CONSTRAINT DF_CartItems_Quantity DEFAULT (1),
    CreatedAt  DATETIME2(0)      NOT NULL CONSTRAINT DF_CartItems_CreatedAt DEFAULT (SYSDATETIME()),
    CONSTRAINT FK_CartItems_User FOREIGN KEY (UserId) REFERENCES dbo.Users(UserId),
    CONSTRAINT FK_CartItems_Product FOREIGN KEY (ProductId) REFERENCES dbo.Products(ProductId),
    CONSTRAINT CK_CartItems_Quantity CHECK (Quantity > 0),
    CONSTRAINT UQ_CartItems_User_Product UNIQUE (UserId, ProductId)
);
GO

CREATE INDEX IX_CartItems_UserId ON dbo.CartItems(UserId);
GO

/* =========================
   Orders
   ========================= */
CREATE TABLE dbo.Orders
(
    OrderId         INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Orders PRIMARY KEY,
    CustomerId      INT               NOT NULL,
    OrderDate       DATETIME2(0)      NOT NULL CONSTRAINT DF_Orders_OrderDate DEFAULT (SYSDATETIME()),
    SubTotal        DECIMAL(10,2)     NOT NULL CONSTRAINT DF_Orders_SubTotal DEFAULT (0),
    DeliveryCharge  DECIMAL(10,2)     NOT NULL CONSTRAINT DF_Orders_DeliveryCharge DEFAULT (0),
    DeliveryMethod  NVARCHAR(30)      NOT NULL CONSTRAINT DF_Orders_DeliveryMethod DEFAULT ('HomeDelivery'),
    DeliveryAddress NVARCHAR(300)     NULL,
    OrderStatus     NVARCHAR(30)      NOT NULL CONSTRAINT DF_Orders_OrderStatus DEFAULT ('Pending'),
    CreatedAt       DATETIME2(0)      NOT NULL CONSTRAINT DF_Orders_CreatedAt DEFAULT (SYSDATETIME()),
    CONSTRAINT FK_Orders_Customer FOREIGN KEY (CustomerId) REFERENCES dbo.Users(UserId)
);
GO

CREATE INDEX IX_Orders_CustomerId ON dbo.Orders(CustomerId);
GO

/* =========================
   Shop Orders (per-shop split)
   ========================= */
CREATE TABLE dbo.ShopOrders
(
    ShopOrderId      INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_ShopOrders PRIMARY KEY,
    OrderId          INT               NOT NULL,
    ShopId           INT               NOT NULL,
    ShopTotal        DECIMAL(10,2)     NOT NULL CONSTRAINT DF_ShopOrders_ShopTotal DEFAULT (0),
    CommissionRate   DECIMAL(5,2)      NOT NULL CONSTRAINT DF_ShopOrders_CommissionRate DEFAULT (10),
    CommissionAmount AS (CAST(ShopTotal * CommissionRate / 100.0 AS DECIMAL(10,2))) PERSISTED,
    ShopEarning      AS (CAST(ShopTotal - (ShopTotal * CommissionRate / 100.0) AS DECIMAL(10,2))) PERSISTED,
    DeliveryStatus   NVARCHAR(30)      NOT NULL CONSTRAINT DF_ShopOrders_DeliveryStatus DEFAULT ('Pending'),
    CreatedAt        DATETIME2(0)      NOT NULL CONSTRAINT DF_ShopOrders_CreatedAt DEFAULT (SYSDATETIME()),
    UpdatedAt        DATETIME2(0)      NULL,
    CONSTRAINT FK_ShopOrders_Order FOREIGN KEY (OrderId) REFERENCES dbo.Orders(OrderId),
    CONSTRAINT FK_ShopOrders_Shop FOREIGN KEY (ShopId) REFERENCES dbo.Shops(ShopId)
);
GO

CREATE INDEX IX_ShopOrders_OrderId ON dbo.ShopOrders(OrderId);
CREATE INDEX IX_ShopOrders_ShopId ON dbo.ShopOrders(ShopId);
GO

/* =========================
   Order Items
   ========================= */
CREATE TABLE dbo.OrderItems
(
    OrderItemId    INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_OrderItems PRIMARY KEY,
    ShopOrderId    INT               NOT NULL,
    ProductId      INT               NOT NULL,
    Quantity       INT               NOT NULL,
    UnitPrice      DECIMAL(10,2)     NOT NULL,
    DiscountAmount DECIMAL(10,2)     NOT NULL CONSTRAINT DF_OrderItems_Discount DEFAULT (0),
    LineTotal      AS (CAST((Quantity * UnitPrice) - DiscountAmount AS DECIMAL(10,2))) PERSISTED,
    CONSTRAINT FK_OrderItems_ShopOrder FOREIGN KEY (ShopOrderId) REFERENCES dbo.ShopOrders(ShopOrderId),
    CONSTRAINT FK_OrderItems_Product FOREIGN KEY (ProductId) REFERENCES dbo.Products(ProductId),
    CONSTRAINT CK_OrderItems_Quantity CHECK (Quantity > 0)
);
GO

CREATE INDEX IX_OrderItems_ShopOrderId ON dbo.OrderItems(ShopOrderId);
GO

/* =========================
   Offers
   ========================= */
CREATE TABLE dbo.Offers
(
    OfferId            INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Offers PRIMARY KEY,
    ProductId          INT               NOT NULL,
    OfferTitle         NVARCHAR(150)     NOT NULL,
    DiscountPercentage DECIMAL(5,2)      NOT NULL,
    StartDate          DATETIME2(0)      NOT NULL CONSTRAINT DF_Offers_StartDate DEFAULT (SYSDATETIME()),
    EndDate            DATETIME2(0)      NOT NULL,
    IsActive           BIT               NOT NULL CONSTRAINT DF_Offers_IsActive DEFAULT (1),
    CreatedAt          DATETIME2(0)      NOT NULL CONSTRAINT DF_Offers_CreatedAt DEFAULT (SYSDATETIME()),
    CONSTRAINT FK_Offers_Product FOREIGN KEY (ProductId) REFERENCES dbo.Products(ProductId),
    CONSTRAINT CK_Offers_Discount CHECK (DiscountPercentage >= 0 AND DiscountPercentage <= 100)
);
GO

CREATE INDEX IX_Offers_ProductId ON dbo.Offers(ProductId);
GO

/* =========================
   Reviews
   ========================= */
CREATE TABLE dbo.Reviews
(
    ReviewId  INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Reviews PRIMARY KEY,
    ProductId INT               NOT NULL,
    UserId    INT               NOT NULL,
    Rating    INT               NOT NULL,
    Comment   NVARCHAR(1000)    NULL,
    CreatedAt DATETIME2(0)      NOT NULL CONSTRAINT DF_Reviews_CreatedAt DEFAULT (SYSDATETIME()),
    CONSTRAINT FK_Reviews_Product FOREIGN KEY (ProductId) REFERENCES dbo.Products(ProductId),
    CONSTRAINT FK_Reviews_User FOREIGN KEY (UserId) REFERENCES dbo.Users(UserId),
    CONSTRAINT CK_Reviews_Rating CHECK (Rating BETWEEN 1 AND 5)
);
GO

CREATE INDEX IX_Reviews_ProductId ON dbo.Reviews(ProductId);
GO

/* =========================
   Seed: default categories
   ========================= */
INSERT INTO dbo.Categories (CategoryName, Description, IsActive)
VALUES
    (N'Cricket',      N'Cricket equipment and accessories', 1),
    (N'Football',     N'Football gear and accessories',     1),
    (N'Badminton',    N'Badminton rackets, shuttles, etc.',1),
    (N'Fitness',      N'Fitness and gym equipment',         1),
    (N'Sports Wear',  N'Jerseys, shoes, and apparel',       1);
GO

PRINT 'SportsHubDB created successfully.';
GO
