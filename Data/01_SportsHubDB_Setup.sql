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

/* ---------- Feature: (see table name below) ---------- */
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

/* ---------- Feature: (see table name below) ---------- */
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

/* ---------- Feature: (see table name below) ---------- */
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

/* ---------- Feature: (see table name below) ---------- */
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

/* ---------- Feature: (see table name below) ---------- */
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

/* ---------- Feature: (see table name below) ---------- */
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

/* ---------- Feature: (see table name below) ---------- */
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

/* ---------- Feature: (see table name below) ---------- */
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

/* ---------- Feature: (see table name below) ---------- */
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

/* ---------- Feature: (see table name below) ---------- */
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

/* ---------- Feature: (see table name below) ---------- */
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

/* ---------- Feature: (see table name below) ---------- */
/* ============================================================
   SEED + DEMO QUERIES
   Everything below is plain runnable SQL (SSMS / sqlcmd).
   Passwords are PBKDF2 hashes from Helpers\PasswordHelper.cs
   (legacy PBKDF2$ format; the app also accepts the newer
   PBKDF2v2 SHA256 format for passwords it creates itself).
   ============================================================ */

/* ---------- Feature: seed accounts — 1 Super Admin ---------- */
INSERT INTO dbo.Users (FullName, Email, PasswordHash, Phone, Role, IsActive)
VALUES
    (N'Admin', N'admin@sportshub.demo',
     N'PBKDF2$100000$K0un7545/JCN1/9gE4yFkg==$9UKbBB8hYKCVCFgdYUAUUOj/8kCGhizEfifh7fMmdTU=',
     N'01700000000', N'Admin', 1);

/* ---------- Feature: seed accounts — 2 Shop Owners ---------- */
INSERT INTO dbo.Users (FullName, Email, PasswordHash, Phone, Role, IsActive)
VALUES
    (N'Demo Shop Owner', N'owner@sportshub.demo',
     N'PBKDF2$100000$x4LXwvqwdVURsRmPWUTTpw==$rpsCHtz3UVsz1iqFz8dMJIsG9NgQu7lDxMlBiKM811k=',
     N'01700000001', N'ShopOwner', 1),
    (N'Pending Demo Owner', N'pending@sportshub.demo',
     N'PBKDF2$100000$x4LXwvqwdVURsRmPWUTTpw==$rpsCHtz3UVsz1iqFz8dMJIsG9NgQu7lDxMlBiKM811k=',
     N'01700000003', N'ShopOwner', 1);

/* ---------- Feature: seed accounts — 3 Customers ---------- */
INSERT INTO dbo.Users (FullName, Email, PasswordHash, Phone, Role, IsActive)
VALUES
    (N'Demo Customer', N'customer@sportshub.demo',
     N'PBKDF2$100000$CZlYwYmbCoubQchIw65+Pw==$2jbGJ7fO7TKtTVVaJPyXUQfzTGUBniWYFm8OBxkZBYo=',
     N'01700000002', N'Customer', 1),
    (N'Rahim Uddin', N'rahim@example.com',
     N'PBKDF2$100000$xeEd7gIR18uRhjYzrfoy8w==$SdiVZd2iku0uVsnfZrHlmzEcfmi+7I8u0/roL7WzeVs=',
     N'01711111111', N'Customer', 1),
    (N'Karim Ahmed', N'karim@example.com',
     N'PBKDF2$100000$DEpsB0Nr4vR4c7GFq/q/WA==$mFw1KrgPZbA+vPX2wX1fuSlxLlExys3zQinMHLbSJjs=',
     N'01722222222', N'Customer', 1);
GO

/* ---------- Feature: seed shops (approved + pending for admin approval demo) ---------- */
INSERT INTO dbo.Shops (OwnerId, ShopName, Description, Address, Phone, Email, IsApproved, IsActive)
VALUES
    ((SELECT UserId FROM dbo.Users WHERE Email = N'owner@sportshub.demo'),
     N'Dhaka Sports Arena', N'Everything a sports lover needs',
     N'House 12, Road 5, Dhanmondi, Dhaka', N'01700000001',
     N'owner@sportshub.demo', 1, 1),
    ((SELECT UserId FROM dbo.Users WHERE Email = N'owner@sportshub.demo'),
     N'Sylhet Sports Corner', N'Second demo shop of the same owner',
     N'Zindabazar, Sylhet', N'01700000001',
     N'owner@sportshub.demo', 1, 1),
    ((SELECT UserId FROM dbo.Users WHERE Email = N'pending@sportshub.demo'),
     N'Riverside Sports', N'New shop waiting for admin approval',
     N'Lake Road, Chattogram', N'01700000003',
     N'pending@sportshub.demo', 0, 1);
GO

/* ---------- Feature: sample products (at least 3 per shop where shown) ---------- */
INSERT INTO dbo.Products (ShopId, CategoryId, ProductName, Description, Price, StockQuantity, IsActive)
SELECT S.ShopId, v.CategoryId, v.ProductName, v.Description, v.Price, v.StockQuantity, 1
FROM dbo.Shops S
JOIN (VALUES
    (1, N'Cricket Bat English Willow', N'Hand-knocked English willow bat, size Harrow', 4500.00, 20),
    (1, N'Cricket Ball Leather',       N'4-piece leather cricket ball, red',              650.00, 120),
    (2, N'Football Size 5 Pro',        N'FIFA-quality machine-stitched football',        2200.00, 35),
    (3, N'Badminton Racket Carbon',    N'Carbon shaft racket, strung',                   1800.00, 40),
    (3, N'Shuttle Cock Pack 12 pcs',   N'Goose feather shuttlecocks, pack of 12',         550.00, 200),
    (4, N'Dumbbell Set 10kg Pair',     N'Adjustable cast-iron dumbbell pair',            3200.00, 15),
    (4, N'Yoga Mat Pro 6mm',           N'Anti-slip TPE yoga mat with strap',              1200.00, 60),
    (5, N'Sports Jersey 2026',         N'Breathable match jersey, all sizes',             950.00, 80)
) AS v(CategoryId, ProductName, Description, Price, StockQuantity) ON 1 = 1
WHERE S.ShopName = N'Dhaka Sports Arena';
GO

/* ---------- Feature: sample products for the second shop ---------- */
INSERT INTO dbo.Products (ShopId, CategoryId, ProductName, Description, Price, StockQuantity, IsActive)
SELECT S.ShopId, v.CategoryId, v.ProductName, v.Description, v.Price, v.StockQuantity, 1
FROM dbo.Shops S
JOIN (VALUES
    (1, N'Cricket Gloves',      N'Premium batting gloves, pair',        1450.00, 45),
    (5, N'Running Shoes',       N'Lightweight running shoes',           3400.00, 22),
    (4, N'Resistance Band Set', N'3-piece resistance band set',          850.00, 70)
) AS v(CategoryId, ProductName, Description, Price, StockQuantity) ON 1 = 1
WHERE S.ShopName = N'Sylhet Sports Corner';
GO

/* ---------- Feature: sample products for the pending shop ---------- */
INSERT INTO dbo.Products (ShopId, CategoryId, ProductName, Description, Price, StockQuantity, IsActive)
SELECT S.ShopId, v.CategoryId, v.ProductName, v.Description, v.Price, v.StockQuantity, 1
FROM dbo.Shops S
JOIN (VALUES
    (2, N'Volleyball Pro', N'Official size 5 volleyball',       1600.00, 30),
    (4, N'Treadmill X200', N'Plug-in treadmill, max 12 km/h', 45000.00,  4)
) AS v(CategoryId, ProductName, Description, Price, StockQuantity) ON 1 = 1
WHERE S.ShopName = N'Riverside Sports';
GO

/* ---------- Feature: discount offer on an approved-shop product ---------- */
INSERT INTO dbo.Offers (ProductId, OfferTitle, DiscountPercentage, StartDate, EndDate, IsActive)
SELECT P.ProductId, N'Eid Sale - 10% Off', 10, DATEADD(DAY, -1, SYSDATETIME()), DATEADD(DAY, 14, SYSDATETIME()), 1
FROM dbo.Products P
JOIN dbo.Shops S ON P.ShopId = S.ShopId
WHERE S.ShopName = N'Dhaka Sports Arena' AND P.ProductName = N'Cricket Bat English Willow';
GO

/* ---------- Feature: sample cart rows for the demo customer ---------- */
INSERT INTO dbo.CartItems (UserId, ProductId, Quantity)
SELECT U.UserId, P.ProductId, v.Quantity
FROM dbo.Users U
JOIN (VALUES
    (N'Cricket Ball Leather', 2),
    (N'Yoga Mat Pro 6mm', 1)
) AS v(ProductName, Quantity) ON 1 = 1
JOIN dbo.Products P ON P.ProductName = v.ProductName
WHERE U.Email = N'customer@sportshub.demo';
GO

/* ---------- Feature: sample completed order (junction: OrderItems) ---------- */
BEGIN TRANSACTION;
    INSERT INTO dbo.Orders (CustomerId, OrderDate, SubTotal, DeliveryCharge, DeliveryMethod, DeliveryAddress, OrderStatus)
    SELECT UserId, DATEADD(DAY, -3, SYSDATETIME()), 5150.00, 100.00, N'HomeDelivery', N'Dhaka', N'Completed'
    FROM dbo.Users WHERE Email = N'customer@sportshub.demo';

    DECLARE @DemoShopOrderId INT = CAST(SCOPE_IDENTITY() AS INT);
    INSERT INTO dbo.ShopOrders (OrderId, ShopId, ShopTotal, CommissionRate, DeliveryStatus, CreatedAt, UpdatedAt)
    SELECT @DemoShopOrderId, ShopId, 5150.00, 10, N'Delivered', DATEADD(DAY, -3, SYSDATETIME()), SYSDATETIME()
    FROM dbo.Shops WHERE ShopName = N'Dhaka Sports Arena';
    SET @DemoShopOrderId = CAST(SCOPE_IDENTITY() AS INT);

    INSERT INTO dbo.OrderItems (ShopOrderId, ProductId, Quantity, UnitPrice, DiscountAmount)
    SELECT @DemoShopOrderId, P.ProductId, v.Quantity, v.UnitPrice, v.DiscountAmount
    FROM dbo.Products P
    JOIN (VALUES
        (N'Cricket Bat English Willow', 1, 4500.00, 450.00),
        (N'Shuttle Cock Pack 12 pcs',   2,  550.00,   0.00)
    ) AS v(ProductName, Quantity, UnitPrice, DiscountAmount) ON P.ProductName = v.ProductName;
COMMIT TRANSACTION;
GO

/* ---------- Feature: sample review for the completed order product ---------- */
INSERT INTO dbo.Reviews (ProductId, UserId, Rating, Comment)
SELECT P.ProductId, U.UserId, 5, N'Excellent bat, great pickup and delivery!'
FROM dbo.Products P
JOIN dbo.Shops S ON P.ShopId = S.ShopId
CROSS JOIN dbo.Users U
WHERE S.ShopName = N'Dhaka Sports Arena'
  AND P.ProductName = N'Cricket Bat English Willow'
  AND U.Email = N'customer@sportshub.demo';
GO

/* ---------- Feature: JOIN demo — storefront product list with shop + category ---------- */
SELECT P.ProductId, P.ProductName, S.ShopName, C.CategoryName, P.Price, P.StockQuantity
FROM dbo.Products P
INNER JOIN dbo.Shops S ON P.ShopId = S.ShopId
INNER JOIN dbo.Categories C ON P.CategoryId = C.CategoryId
WHERE P.IsActive = 1 AND S.IsApproved = 1 AND S.IsActive = 1
ORDER BY P.ProductName;
GO

/* ---------- Feature: GROUP BY + aggregates — products sold per shop ---------- */
SELECT S.ShopName, COUNT(DISTINCT SO.ShopOrderId) AS TotalShopOrders,
       SUM(OI.Quantity) AS UnitsSold,
       CAST(SUM(OI.LineTotal) AS DECIMAL(12,2)) AS Revenue
FROM dbo.ShopOrders SO
INNER JOIN dbo.Shops S ON SO.ShopId = S.ShopId
INNER JOIN dbo.OrderItems OI ON OI.ShopOrderId = SO.ShopOrderId
GROUP BY S.ShopName
ORDER BY Revenue DESC;
GO

/* ---------- Feature: GROUP BY + HAVING — shops with more than 100 units sold ---------- */
SELECT S.ShopName, SUM(OI.Quantity) AS UnitsSold
FROM dbo.OrderItems OI
INNER JOIN dbo.ShopOrders SO ON OI.ShopOrderId = SO.ShopOrderId
INNER JOIN dbo.Shops S ON SO.ShopId = S.ShopId
GROUP BY S.ShopName
HAVING SUM(OI.Quantity) > 100;
GO

/* ---------- Feature: AVG — average rating per product ---------- */
SELECT P.ProductName, CAST(AVG(CAST(R.Rating AS DECIMAL(4,2))) AS DECIMAL(4,2)) AS AvgRating, COUNT(*) AS ReviewCount
FROM dbo.Reviews R
INNER JOIN dbo.Products P ON R.ProductId = P.ProductId
GROUP BY P.ProductName;
GO

/* ---------- Feature: low-stock query — products at or below a threshold ---------- */
SELECT P.ProductId, P.ProductName, P.StockQuantity,
       CASE WHEN P.StockQuantity <= 10 THEN N'LOW STOCK' ELSE N'OK' END AS StockStatus
FROM dbo.Products P
WHERE P.IsActive = 1
ORDER BY P.StockQuantity ASC;
GO

PRINT 'Seed data inserted: 1 admin, 2 shop owners, 3 customers, 3 shops, products, offer, cart, order, review.';
GO
