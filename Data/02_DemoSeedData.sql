-- =====================================================================
-- SportsHub demo seed data (run AFTER 01_SportsHubDB_Setup.sql)
-- Safe to run more than once: every insert is guarded by NOT EXISTS.
--
-- Demo logins (created here):
--   Admin      : admin@sportshub.demo    / Admin@123
--   Shop Owner : owner@sportshub.demo    / Owner@123
--   Customer   : customer@sportshub.demo / Customer@123
-- Shop products are also added to any approved shop owned by
-- antor@gmail.com so the storefront is never empty after a fresh setup.
-- =====================================================================
SET NOCOUNT ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO

USE [SportsHubDB];
GO

DECLARE @OwnerId INT, @CustomerId INT, @DemoShopId INT, @ExistingShopId INT,
        @PendingOwnerId INT, @PendingShopId INT, @SecondShopId INT;

-- ---------- demo users (PBKDF2 hashes made by PasswordHelper) ----------
IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Email = N'admin@sportshub.demo')
    INSERT INTO dbo.Users (FullName, Email, PasswordHash, Phone, Role, IsActive)
    VALUES (N'Demo Admin', N'admin@sportshub.demo',
            N'PBKDF2$100000$roInNGUm7FTDFS1TcRlE0A==$sS76hOXrJC+aG6f4M/LmEQMsL+BNYqz4sWM0rDNRC30=',
            N'01700000000', N'Admin', 1);

IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Email = N'owner@sportshub.demo')
    INSERT INTO dbo.Users (FullName, Email, PasswordHash, Phone, Role, IsActive)
    VALUES (N'Demo Shop Owner', N'owner@sportshub.demo',
            N'PBKDF2$100000$SR9aoYd9haMmoMyvHHS7kg==$67rlidnLh1WD48sx5h4LK9e7NtbvShPCAMmY8vpsMvo=',
            N'01700000001', N'ShopOwner', 1);

IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Email = N'customer@sportshub.demo')
    INSERT INTO dbo.Users (FullName, Email, PasswordHash, Phone, Role, IsActive)
    VALUES (N'Demo Customer', N'customer@sportshub.demo',
            N'PBKDF2$100000$Z+2b9uS/px6MLr57pFZ5+A==$4CselF7uKSJuPc5DHQrrkAs4kBwEj/ibq9zU42Q2T28=',
            N'01700000002', N'Customer', 1);

SELECT @OwnerId    = UserId FROM dbo.Users WHERE Email = N'owner@sportshub.demo';
SELECT @CustomerId = UserId FROM dbo.Users WHERE Email = N'customer@sportshub.demo';

-- ---------- demo shop (approved so customers can buy from it) ----------
IF NOT EXISTS (SELECT 1 FROM dbo.Shops WHERE OwnerId = @OwnerId AND ShopName = N'Dhaka Sports Arena')
    INSERT INTO dbo.Shops (OwnerId, ShopName, Description, Address, Phone, Email, IsApproved, IsActive)
    VALUES (@OwnerId, N'Dhaka Sports Arena', N'Everything a sports lover needs',
            N'House 12, Road 5, Dhanmondi, Dhaka', N'01700000001',
            N'owner@sportshub.demo', 1, 1);

SELECT @DemoShopId = ShopId FROM dbo.Shops
WHERE OwnerId = @OwnerId AND ShopName = N'Dhaka Sports Arena';

-- The user's own approved shop, if present (products below go there too).
SELECT TOP 1 @ExistingShopId = S.ShopId
FROM dbo.Shops S
INNER JOIN dbo.Users U ON S.OwnerId = U.UserId
WHERE U.Email = N'antor@gmail.com' AND S.IsApproved = 1 AND S.IsActive = 1;

-- ---------- products for the demo shop ----------
INSERT INTO dbo.Products (ShopId, CategoryId, ProductName, Description, Price, StockQuantity, IsActive)
SELECT @DemoShopId, v.CategoryId, v.ProductName, v.Description, v.Price, v.StockQuantity, 1
FROM (VALUES
    (1, N'Cricket Bat English Willow', N'Hand-knocked English willow bat, size Harrow', 4500.00, 20),
    (1, N'Cricket Ball Leather',       N'4-piece leather cricket ball, red',              650.00, 120),
    (2, N'Football Size 5 Pro',        N'FIFA-quality machine-stitched football',        2200.00, 35),
    (3, N'Badminton Racket Carbon',    N'Carbon shaft racket, strung',                   1800.00, 40),
    (3, N'Shuttle Cock Pack 12 pcs',   N'Goose feather shuttlecocks, pack of 12',         550.00, 200),
    (4, N'Dumbbell Set 10kg Pair',     N'Adjustable cast-iron dumbbell pair',            3200.00, 15),
    (4, N'Yoga Mat Pro 6mm',           N'Anti-slip TPE yoga mat with strap',              1200.00, 60),
    (5, N'Sports Jersey 2026',         N'Breathable match jersey, all sizes',             950.00, 80)
) AS v(CategoryId, ProductName, Description, Price, StockQuantity)
WHERE NOT EXISTS
    (SELECT 1 FROM dbo.Products P WHERE P.ShopId = @DemoShopId AND P.ProductName = v.ProductName);

-- ---------- second shop for the demo owner (shop-switcher demo) ----------
-- The demo owner therefore has TWO shops; the dashboard shop dropdown
-- lists both and switching reloads every tab for the selected shop.
IF NOT EXISTS (SELECT 1 FROM dbo.Shops WHERE OwnerId = @OwnerId AND ShopName = N'Sylhet Sports Corner')
    INSERT INTO dbo.Shops (OwnerId, ShopName, Description, Address, Phone, Email, IsApproved, IsActive)
    VALUES (@OwnerId, N'Sylhet Sports Corner', N'Second demo shop of the same owner',
            N'Zindabazar, Sylhet', N'01700000001',
            N'owner@sportshub.demo', 1, 1);

SELECT @SecondShopId = ShopId FROM dbo.Shops
WHERE OwnerId = @OwnerId AND ShopName = N'Sylhet Sports Corner';

INSERT INTO dbo.Products (ShopId, CategoryId, ProductName, Description, Price, StockQuantity, IsActive)
SELECT @SecondShopId, v.CategoryId, v.ProductName, v.Description, v.Price, v.StockQuantity, 1
FROM (VALUES
    (1, N'Cricket Gloves',      N'Premium batting gloves, pair',        1450.00, 45),
    (5, N'Running Shoes',       N'Lightweight running shoes',           3400.00, 22),
    (4, N'Resistance Band Set', N'3-piece resistance band set',          850.00, 70)
) AS v(CategoryId, ProductName, Description, Price, StockQuantity)
WHERE NOT EXISTS
    (SELECT 1 FROM dbo.Products P WHERE P.ShopId = @SecondShopId AND P.ProductName = v.ProductName);

-- ---------- a few products for the existing approved shop ----------
IF @ExistingShopId IS NOT NULL
BEGIN
    INSERT INTO dbo.Products (ShopId, CategoryId, ProductName, Description, Price, StockQuantity, IsActive)
    SELECT @ExistingShopId, v.CategoryId, v.ProductName, v.Description, v.Price, v.StockQuantity, 1
    FROM (VALUES
        (1, N'Cricket Helmet',   N'HDPE shell helmet with steel grille', 2800.00, 25),
        (2, N'Football Boots',   N'Firm-ground football boots',         3800.00, 18),
        (4, N'Gym Gloves',       N'Weightlifting gloves with wrist wrap', 750.00, 50)
    ) AS v(CategoryId, ProductName, Description, Price, StockQuantity)
    WHERE NOT EXISTS
        (SELECT 1 FROM dbo.Products P WHERE P.ShopId = @ExistingShopId AND P.ProductName = v.ProductName);
END

-- ---------- pending shop (for demonstrating Admin approval) ----------
-- Login: pending@sportshub.demo / Owner@123, shop IsApproved = 0, so it is
-- invisible to customers until an Admin approves it in AdminDashboardForm.
IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Email = N'pending@sportshub.demo')
    INSERT INTO dbo.Users (FullName, Email, PasswordHash, Phone, Role, IsActive)
    VALUES (N'Pending Demo Owner', N'pending@sportshub.demo',
            N'PBKDF2$100000$G1mJcW3KtqFBkAB6wPVqbA==$DrkjccWI5D9Ot9/BBFh6Ipsr/KCgA9gETMWuycmrenI=',
            N'01700000003', N'ShopOwner', 1);

SELECT @PendingOwnerId = UserId FROM dbo.Users WHERE Email = N'pending@sportshub.demo';

IF NOT EXISTS (SELECT 1 FROM dbo.Shops WHERE OwnerId = @PendingOwnerId AND ShopName = N'Riverside Sports')
    INSERT INTO dbo.Shops (OwnerId, ShopName, Description, Address, Phone, Email, IsApproved, IsActive)
    VALUES (@PendingOwnerId, N'Riverside Sports', N'New shop waiting for admin approval',
            N'Lake Road, Chattogram', N'01700000003',
            N'pending@sportshub.demo', 0, 1);

SELECT @PendingShopId = ShopId FROM dbo.Shops
WHERE OwnerId = @PendingOwnerId AND ShopName = N'Riverside Sports';

INSERT INTO dbo.Products (ShopId, CategoryId, ProductName, Description, Price, StockQuantity, IsActive)
SELECT @PendingShopId, v.CategoryId, v.ProductName, v.Description, v.Price, v.StockQuantity, 1
FROM (VALUES
    (2, N'Volleyball Pro',  N'Official size 5 volleyball',        1600.00, 30),
    (4, N'Treadmill X200',  N'Plug-in treadmill, max 12 km/h',  45000.00,  4)
) AS v(CategoryId, ProductName, Description, Price, StockQuantity)
WHERE NOT EXISTS
    (SELECT 1 FROM dbo.Products P WHERE P.ShopId = @PendingShopId AND P.ProductName = v.ProductName);

-- ---------- one active offer (10% on the cricket bat) ----------
INSERT INTO dbo.Offers (ProductId, OfferTitle, DiscountPercentage, StartDate, EndDate, IsActive)
SELECT P.ProductId, N'Eid Sale - 10% Off', 10, DATEADD(DAY, -1, SYSDATETIME()), DATEADD(DAY, 14, SYSDATETIME()), 1
FROM dbo.Products P
WHERE P.ShopId = @DemoShopId AND P.ProductName = N'Cricket Bat English Willow'
  AND NOT EXISTS (SELECT 1 FROM dbo.Offers O WHERE O.ProductId = P.ProductId AND O.IsActive = 1);

-- ---------- one completed demo order + review (history is not empty) ----------
IF NOT EXISTS (SELECT 1 FROM dbo.Orders WHERE CustomerId = @CustomerId)
BEGIN
    DECLARE @BatId INT, @ShuttleId INT, @OrderId INT, @ShopOrderId INT;
    SELECT @BatId = ProductId FROM dbo.Products WHERE ShopId = @DemoShopId AND ProductName = N'Cricket Bat English Willow';
    SELECT @ShuttleId = ProductId FROM dbo.Products WHERE ShopId = @DemoShopId AND ProductName = N'Shuttle Cock Pack 12 pcs';

    -- 1 bat (4500 - 10% offer = 4050) + 2 shuttle packs (2 x 550) = 5150
    INSERT INTO dbo.Orders (CustomerId, OrderDate, SubTotal, DeliveryCharge, DeliveryMethod, DeliveryAddress, OrderStatus)
    VALUES (@CustomerId, DATEADD(DAY, -3, SYSDATETIME()), 5150.00, 100.00, N'HomeDelivery', N'Dhaka', N'Completed');
    SET @OrderId = CAST(SCOPE_IDENTITY() AS INT);

    INSERT INTO dbo.ShopOrders (OrderId, ShopId, ShopTotal, CommissionRate, DeliveryStatus, CreatedAt, UpdatedAt)
    VALUES (@OrderId, @DemoShopId, 5150.00, 10, N'Delivered', DATEADD(DAY, -3, SYSDATETIME()), SYSDATETIME());
    SET @ShopOrderId = CAST(SCOPE_IDENTITY() AS INT);

    INSERT INTO dbo.OrderItems (ShopOrderId, ProductId, Quantity, UnitPrice, DiscountAmount)
    VALUES (@ShopOrderId, @BatId, 1, 4500.00, 450.00),
           (@ShopOrderId, @ShuttleId, 2, 550.00, 0.00);

    INSERT INTO dbo.Reviews (ProductId, UserId, Rating, Comment)
    VALUES (@BatId, @CustomerId, 5, N'Excellent bat, great pickup and delivery!');
END
GO

PRINT 'Demo seed data is ready.';
GO
