# SportsHub â€” Viva Preparation Sheet

> Notice à¦…à¦¨à§à¦¯à¦¾à¦¯à¦¼à§€ viva-à¦¤à§‡ à¦œà¦¿à¦œà§à¦žà§‡à¦¸ à¦•à¦°à¦¾ à¦¹à¦¬à§‡: **à¦•à§‹à¦¨ feature à¦•à§‹à¦¨ file/class/method-à¦,
> à¦•à§‹à¦¨ table access à¦•à¦°à§‡, à¦•à§‹à¦¨ SQL à¦šà¦²à§‡, component à¦—à§à¦²à§‹ à¦•à§€à¦­à¦¾à¦¬à§‡ interact à¦•à¦°à§‡** â€”
> à¦†à¦° **Ctrl + Click** à¦¦à¦¿à¦¯à¦¼à§‡ Designer à¦¥à§‡à¦•à§‡ à¦¸à¦°à¦¾à¦¸à¦°à¦¿ handler code-à¦ à¦¯à§‡à¦¤à§‡ à¦¬à¦²à¦¾ à¦¹à¦¬à§‡à¥¤
> à¦à¦‡ sheet à¦Ÿà¦¾ à¦¸à§‡à¦‡ mapà¥¤

## 0. Ctrl + Click navigation (Designer â†’ code)

1. Visual Studio-à¦¤à§‡ à¦¯à§‡à¦•à§‹à¦¨à§‹ form à¦–à§à¦²à§à¦¨ â†’ **Designer view** (à¦¬à¦¾à¦® à¦¨à¦¿à¦šà§‡ "Designer" tab)à¥¤
2. **Ctrl à¦§à¦°à§‡** à¦•à§‹à¦¨à§‹ button/control-à¦ click à¦•à¦°à§à¦¨ â†’ VS à¦¸à¦°à¦¾à¦¸à¦°à¦¿ code-behind-à¦
   à¦“à¦‡ control-à¦à¦° event handler-à¦ à¦¨à¦¿à¦¯à¦¼à§‡ à¦¯à¦¾à¦¬à§‡ (à¦¯à§‡à¦®à¦¨ `btnAdd_Click`)à¥¤
3. à¦•à§‡à¦¨ à¦•à¦¾à¦œ à¦•à¦°à§‡: à¦ªà§à¦°à¦¤à¦¿à¦Ÿà¦¾ event Designer-à¦à¦° `InitializeComponent()`-à¦ wired à¦¥à¦¾à¦•à§‡
   (à¦¯à§‡à¦®à¦¨ `this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);`) â€”
   code-behind constructor-à¦ à¦²à§à¦•à¦¾à¦¨à§‹ à¦•à§‹à¦¨à§‹ subscription à¦¨à§‡à¦‡ (à¦à¦•à¦Ÿà¦¾ à¦¬à§à¦¯à¦¤à¦¿à¦•à§à¦°à¦®:
   LoginForm-à¦à¦° runtime `dashboard.FormClosed`, à¦¯à§‡à¦Ÿà¦¾ Designer control à¦¨à¦¯à¦¼)à¥¤

**Demo tip:** sir-à¦•à§‡ à¦¦à§‡à¦–à¦¾à¦¨à§‹à¦° à¦¸à§‡à¦°à¦¾ sequence â€”
Login (Ctrl+Click LOGIN) â†’ Shop Owner dashboard (Ctrl+Click Add) â†’
Customer checkout (Ctrl+Click Checkout)à¥¤

## 1. Startup flow

| Step | File | Class / Method | Tables |
|---|---|---|---|
| App entry, first-run check, global error handlers | `Program.cs` | `Program.Main()` â†’ `Application_ThreadException` | â€” |
| Admin exists à¦•à¦¿à¦¨à¦¾ | `Services\AdminService.cs` | `HasConfiguredAdmin()` | Users (COUNT where Role='Admin' and hash â‰  placeholder) |
| First-run setup | `Forms\SuperAdmin\AdminSetupForm.cs` | `btnCreate_Click` â†’ `AdminService.CreateInitialAdmin()` | Users (transaction; INSERT à¦…à¦¥à¦¬à¦¾ placeholder UPDATE) |
| Normal start | `Forms\Auth\LoginForm.cs` | `btnLogin_Click` | Users |

## 2. Feature â†’ code map (viva-à¦° main à¦…à¦‚à¦¶)

### Authentication & roles (Assignment 3)
- **Login:** `LoginForm.btnLogin_Click` â†’ `UserRepository.Login(email, password, out msg)`
  â†’ `PasswordHelper.VerifyPassword()` â†’ `Session.CurrentUser = user` â†’
  `user.CreateDashboard()` (polymorphism: `AdminUser`/`ShopOwnerUser`/`CustomerUser`
  à¦¨à¦¿à¦œ à¦¨à¦¿à¦œ dashboard à¦¬à¦¾à¦¨à¦¾à¦¯à¦¼)à¥¤ Table: **Users** â€” `SELECT ... WHERE Email = @Email`à¥¤
- **Sign Up:** `SignUpForm.btnCreate_Click` â†’ `RegisterAccount()` â€” transaction-à¦
  User insert + (ShopOwner à¦¹à¦²à§‡) pending Shop insertà¥¤ Tables: **Users, Shops**à¥¤
- **Password security:** `Helpers\PasswordHelper.cs` â€” PBKDF2, random salt,
  100,000 iterations; à¦¨à¦¤à§à¦¨ hash `PBKDF2v2$...` (SHA256), à¦ªà§à¦°à¦¨à§‹ `PBKDF2$...` fallback-à¦ verify à¦¹à¦¯à¦¼à¥¤
- **Session/current user:** `Helpers\Session.cs` â€” à¦¸à¦¬ dashboard à¦à¦–à¦¾à¦¨ à¦¥à§‡à¦•à§‡ UserId à¦¨à§‡à¦¯à¦¼ (data isolation)à¥¤

### Super Admin (`Forms\SuperAdmin\AdminDashboardForm.cs`)
| Feature | Method | Table / SQL à¦§à¦¾à¦°à¦£à¦¾ |
|---|---|---|
| Shop approve/reject | `ChangeApproval()` â†’ `ShopRepository.SetApproval()` | UPDATE Shops: IsApproved + IsActive à¦¦à§à¦Ÿà§‹à¦‡ |
| Shop suspend/activate | `ChangeActive()` | UPDATE Shops à¦¶à§à¦§à§ IsActive (approval à¦¥à¦¾à¦•à§‡) |
| Platform commission | `LoadCommissionReport()` | ShopOrders GROUP BY shop, SUM(CommissionAmount) |
| Top products | `LoadTopProducts()` + `btnRefreshTopProducts_Click` | OrderItems JOIN Products/Shops, SUM(LineTotal) |
| Low-rated shops | `LoadLowRatedShops()` | Reviews AVG < 2.5, HAVING |
| Category add/update/delete | `btnAddCategory_Click` / `btnUpdateCategory_Click` / `btnDeleteCategory_Click` | INSERT / UPDATE / soft-delete (IsActive=0) |
| Review delete | `btnDeleteReview_Click` | DELETE FROM Reviews |
| Logout | `btnLogout_Click` (header-à¦à¦° à¦¸à¦¬à§à¦œ LOGOUT à¦¬à¦¾à¦Ÿà¦¨) | â€” |

### Shop Owner (`Forms\ShopOwner\ShopOwnerDashboardForm.cs`)
| Feature | Method | Table |
|---|---|---|
| Shop switch / new shop | `LoadOwnerShops()`, `cmbShop_SelectedIndexChanged`, `btnNewShop_Click` (+ Shop à¦¬à¦¾à¦Ÿà¦¨) | Shops WHERE OwnerId = current user |
| Product create/update/delete | `btnAdd_Click` / `btnUpdate_Click` / `btnDelete_Click` (soft delete) | Products |
| Product form validate | `TryValidateProduct()` | â€” |
| Grid row â†’ form fill | `dgvProducts_CellClick` | â€” |
| Orders + status update | `LoadOrders()`, `btnUpdateStatus_Click` | ShopOrders + Orders sync (transaction) |
| Stock alert | `LoadStockReport()` (threshold-à¦à¦° à¦¨à¦¿à¦šà§‡ LOW STOCK) | Products |
| Earnings + commission | `LoadEarnings()` (à¦¶à§à¦§à§ Confirmed/Delivered/PickedUp) | ShopOrders computed columns |
| Monthly chart | `LoadEarningsChart()` + `chartPanel_Paint` (GDI+ bars) | ShopOrders GROUP BY month |
| Discount offers | `btnCreateOffer_Click` (à¦ªà§à¦°à¦¨à§‹ active à¦¬à¦¨à§à¦§ + à§§à§ª à¦¦à¦¿à¦¨à§‡à¦° à¦¨à¦¤à§à¦¨, transaction) | Offers |
| Customer reviews | `LoadShopReviews()` (average rating summary) | Reviews JOIN Products |

### Customer (`Forms\Customer\CustomerHomeForm.cs`)
| Feature | Method | Table / SQL à¦§à¦¾à¦°à¦£à¦¾ |
|---|---|---|
| Browse/search/filter/sort | `LoadProducts()` â€” keyword LIKE, category, price range, Discount-only, `CASE @Sort` ordering, OUTER APPLY offers + reviews | Products, Shops, Categories, Offers, Reviews |
| Search autocomplete | `LoadProducts()`-à¦à¦° à¦¶à§‡à¦·à§‡ `AutoCompleteStringCollection` | â€” |
| Product image + details popup | `AttachProductImages()`, `dgvProducts_CellClick` / `dgvRecommended_CellClick` â†’ `ShowProductDetails()` | Assets\*.png (category tile) + grid row data |
| Add to cart | `btnAddToCart_Click` (upsert) | CartItems |
| Quantity +/- , Remove | `btnQtyPlus_Click` / `btnQtyMinus_Click` / `btnRemoveFromCart_Click` | CartItems UPDATE/DELETE |
| Checkout | `btnCheckout_Click` (transaction: UPDLOCK read â†’ stock à¦¯à¦¾à¦šà¦¾à¦‡ â†’ Orders â†’ per-shop ShopOrders â†’ OrderItems â†’ guarded stock UPDATE â†’ cart clear) | Orders, ShopOrders, OrderItems, Products, CartItems |
| Discount à¦¹à¦¿à¦¸à¦¾à¦¬ | `OfferService.GetLineDiscount()` (cart + checkout à¦¦à§à¦‡ à¦œà¦¾à¦¯à¦¼à¦—à¦¾à¦¯à¦¼ à¦à¦•à¦‡) | Offers |
| My Orders | `LoadMyOrders()` | Orders JOIN ShopOrders JOIN Shops |
| Reviews (purchased only) | `LoadReviewProducts()` (OrderItems à¦¥à§‡à¦•à§‡ à¦•à§‡à¦¨à¦¾ product), `btnSubmitReview_Click` (upsert) | Reviews, OrderItems |
| Recommended | `LoadRecommended()` (à¦•à§‡à¦¨à¦¾ category â†’ discount â†’ rating ranking, à¦•à§‡à¦¨à¦¾ product à¦¬à¦¾à¦¦à§‡) | Products, Offers, Reviews, OrderItems |
| Logout | `btnLogout_Click` | â€” |

## 3. Assignments à¦…à¦¨à§à¦¯à¦¾à¦¯à¦¼à§€ à¦ªà§à¦°à¦¸à§à¦¤à§à¦¤à¦¿

- **Assignment 1 â€” Environment Setup:** Visual Studio + .NET Framework 4.8 project;
  SQL Server Express instance (`SQLEXPRESS`), `SportsHubDB`;
  `App.config`-à¦ `SportsHubConnection`; NuGet package Guna.UI2 (Admin form buttons);
  DB à¦¤à§ˆà¦°à¦¿: `Data\01_SportsHubDB_Setup.sql`, demo data: `Data\02_DemoSeedData.sql`à¥¤
- **Assignment 2 â€” CRUD:** Products (owner), Categories (admin), CartItems,
  Reviews, Shops (create-by-signup, update-by-admin), Offers â€” CREATE/READ/UPDATE/DELETE
  à¦•à§‹à¦¥à¦¾à¦¯à¦¼ à¦†à¦›à§‡ à¦‰à¦ªà¦°à§‡à¦° map-à¦ à¦¦à§‡à¦“à¦¯à¦¼à¦¾à¥¤
- **Assignment 3 â€” Role Management, Sign Up/Sign In, Security:** 3 role DB-à¦¤à§‡
  (`Users.Role` CHECK), polymorphic dashboard routing, PBKDF2 hashing,
  parameterized SQL (injection à¦ªà§à¦°à¦¤à¦¿à¦°à§‹à¦§), Session, approval gating
  (pending shop customer à¦¦à§‡à¦–à§‡ à¦¨à¦¾ â€” `LoadProducts`-à¦ `IsApproved = 1`),
  data isolation (`WHERE OwnerId/UserId = current user`)à¥¤
- **Lab 09 (Part 03) topics:** WinForms event handling â€” Designer-à¦ event wiring
  (`InitializeComponent`-à¦ `+=`), DataGridView databinding (DataSource/DataTable),
  ComboBox SelectedIndexChanged, CellClick à¦¦à¦¿à¦¯à¦¼à§‡ form fill â€” à¦ªà§à¦°à¦¤à¦¿à¦Ÿà¦¾à¦° live example à¦‰à¦ªà¦°à§‡à¥¤

## 4. Sir-à¦à¦° à¦¸à¦®à§à¦­à¦¾à¦¬à§à¦¯ à¦ªà§à¦°à¦¶à§à¦¨ â€” à¦›à§‹à¦Ÿ à¦‰à¦¤à§à¦¤à¦°

- **"Transaction à¦•à§‡à¦¨ à¦¬à§à¦¯à¦¬à¦¹à¦¾à¦° à¦•à¦°à§‡à¦›à§‹?"** â€” Order à¦¤à§ˆà¦°à¦¿ à¦•à¦¯à¦¼à§‡à¦• à¦§à¦¾à¦ªà§‡ à¦¹à¦¯à¦¼; à¦®à¦¾à¦à¦–à¦¾à¦¨à§‡ fail à¦¹à¦²à§‡
  à¦…à¦°à§à¦§à§‡à¦• order/stock à¦•à¦®à¦¾ à¦ à§‡à¦•à¦¾à¦¤à§‡ atomicity à¦¦à¦°à¦•à¦¾à¦°à¥¤ Checkout + sign-up + offer activation â€” à¦¤à¦¿à¦¨ à¦œà¦¾à¦¯à¦¼à¦—à¦¾à¦¯à¦¼à¥¤
- **"Soft delete à¦•à§‡à¦¨, hard DELETE à¦•à§‡à¦¨ à¦¨à¦¾?"** â€” FK/history (à¦ªà§à¦°à¦¨à§‹ order) à¦­à¦¾à¦™à§‡ à¦¨à¦¾; `IsActive = 0` à¦•à¦°à¦²à§‡à¦‡ list à¦¥à§‡à¦•à§‡ à¦¸à¦°à§‡ à¦¯à¦¾à¦¯à¦¼à¥¤
- **"ShopOrders à¦†à¦²à¦¾à¦¦à¦¾ table à¦•à§‡à¦¨?"** â€” à¦à¦• order-à¦ à¦…à¦¨à§‡à¦• shop; à¦ªà§à¦°à¦¤à¦¿à¦Ÿà¦¾à¦° à¦†à¦²à¦¾à¦¦à¦¾ delivery status à¦“ commission à¦¦à¦°à¦•à¦¾à¦°à¥¤
- **"Computed column à¦•à§‡à¦¨?"** â€” `CommissionAmount`, `ShopEarning`, `LineTotal` SQL à¦¨à¦¿à¦œà§‡ à¦¹à¦¿à¦¸à¦¾à¦¬ à¦•à¦°à§‡; app bug-à¦à¦“ total à¦¬à¦¦à¦²à¦¾à¦¬à§‡ à¦¨à¦¾à¥¤
- **"Password MD5 à¦¦à¦¿à¦¯à¦¼à§‡ à¦•à§‡à¦¨ hash à¦•à¦°à§‹à¦¨à¦¿?"** â€” MD5 à¦¦à§à¦°à§à¦¤ à¦­à¦¾à¦™à¦¾ à¦¯à¦¾à¦¯à¦¼; PBKDF2 salt + 100k iteration brute-force à¦§à§€à¦° à¦•à¦°à§‡à¥¤
- **"SQL injection à¦•à§€à¦­à¦¾à¦¬à§‡ à¦ à§‡à¦•à¦¿à¦¯à¦¼à§‡à¦›à§‹?"** â€” à¦¸à¦¬ query parameterized (`@Email`, `@ShopId`...); user input à¦•à¦–à¦¨à§‹ SQL string-à¦ à¦®à§‡à¦¶à§‡ à¦¨à¦¾à¥¤
- **"à¦à¦‡ button-à¦à¦° code à¦•à§‹à¦¥à¦¾à¦¯à¦¼?"** â€” Ctrl+Click à¦•à¦°à§‡ à¦¦à§‡à¦–à¦¾à¦¨ (Designer wiring)à¥¤
- **"DB-à¦¤à§‡ SINGLE_USER à¦¹à¦¯à¦¼à§‡à¦›à¦¿à¦² à¦¶à§à¦¨à¦²à¦¾à¦®, à¦•à§€ à¦¹à¦¯à¦¼à§‡à¦›à¦¿à¦²?"** â€” Setup script à¦®à¦¾à¦à¦–à¦¾à¦¨à§‡ à¦¥à¦¾à¦®à¦²à§‡ DB single-user à¦¥à§‡à¦•à§‡ à¦¯à¦¾à¦¯à¦¼ (error 4060);
  recovery: `ALTER DATABASE ... SET MULTI_USER` (script-à¦ à¦à¦–à¦¨ safety comment à¦†à¦›à§‡)à¥¤
- **"Integrated Security-à¦° à¦¬à¦¦à¦²à§‡ SQL login à¦•à§‡à¦¨?"** â€” VS administrator mode-à¦ AzureAD token SQL match à¦•à¦°à¦¤à§‡ à¦ªà¦¾à¦°à§‡ à¦¨à¦¾;
  dedicated `sportshub` login (Mixed Mode) à¦¸à¦¬ à¦•à§à¦·à§‡à¦¤à§à¦°à§‡ à¦•à¦¾à¦œ à¦•à¦°à§‡à¥¤ Password à¦šà¦¾à¦‡à¦²à§‡ env var `SPORTSHUB_DB_PASSWORD` overrideà¥¤
- **"Designer.cs-à¦ object initializer à¦¬à§à¦¯à¦¬à¦¹à¦¾à¦° à¦•à¦°à§‹à¦¨à¦¿ à¦•à§‡à¦¨?"** â€” VS CodeDom parser à¦¤à¦¾ parse à¦•à¦°à¦¤à§‡ à¦ªà¦¾à¦°à§‡ à¦¨à¦¾, Designer à¦­à§‡à¦™à§‡ à¦¯à¦¾à¦¯à¦¼;
  à¦¤à¦¾à¦‡ property-à¦—à§à¦²à§‹ statement-by-statementà¥¤
- **"BaseDashboardForm inheritance à¦•à§‡à¦¨ à¦¬à¦¾à¦¦ à¦¦à¦¿à¦²à§‡?"** â€” Visual inheritance Designer-à¦•à§‡ fragile à¦•à¦°à§‡ à¦¤à§à¦²à§‡à¦›à¦¿à¦²;
  à¦ªà§à¦°à¦¤à¦¿à¦Ÿà¦¾ dashboard standalone form, à¦à¦•à¦‡ look à¦¨à¦¿à¦œ à¦¨à¦¿à¦œ Designer-à¦à¥¤

## 5. Demo credentials (seed à¦¥à§‡à¦•à§‡)

| Role | Email | Password |
|---|---|---|
| Admin | admin@sportshub.demo | Admin@123 |
| Shop Owner | owner@sportshub.demo | Owner@123 (2 shops: Dhaka Sports Arena, Sylhet Sports Corner) |
| Shop Owner (pending) | pending@sportshub.demo | Owner@123 (Riverside Sports â€” Admin approve à¦•à¦°à¦²à§‡ à¦¤à¦¬à§‡à¦‡ customer à¦¦à§‡à¦–à¦¬à§‡) |
| Customer | customer@sportshub.demo | Customer@123 |

**Suggested live demo:** Admin approve *Riverside Sports* â†’ Owner product/offer â†’
Customer order (image click â†’ details â†’ cart â†’ checkout, address à¦¸à¦¹) â†’
Owner order Delivered â†’ Admin commission + Top Productsà¥¤

## 6. Submission checklist (notice à¦…à¦¨à§à¦¯à¦¾à¦¯à¦¼à§€)

- [ ] Individual submission form à¦ªà§‚à¦°à¦£ à¦•à¦°à¦¾ (notice-à¦à¦° link à¦¥à§‡à¦•à§‡) â€” **à¦à¦Ÿà¦¾ à¦¨à¦¾ à¦¦à¦¿à¦²à§‡ viva-à¦¤à§‡ à¦¬à¦¸à¦¾ à¦¯à¦¾à¦¬à§‡ à¦¨à¦¾**
- [ ] GitHub repo-à¦¤à§‡ à¦ªà§à¦°à§‹ source push à¦•à¦°à¦¾ (README + ERD.drawio à¦¸à¦¹) â€” structure à¦¯à§‡à¦¨ à¦‰à¦ªà¦°à§‡à¦° à¦®à¦¤à§‹ à¦¹à¦¯à¦¼
- [ ] Laptop-à¦ project run à¦¹à¦¯à¦¼ à¦à¦®à¦¨ à¦…à¦¬à¦¸à§à¦¥à¦¾à¦¯à¦¼ à¦†à¦¨à¦¾ (DB `SportsHubDB` + demo data seed à¦•à¦°à¦¾)
- [ ] à¦à¦‡ sheet + `README.md` + `SportsHub_ERD.drawio` print/à¦¸à¦¾à¦¥à§‡ à¦°à¦¾à¦–à¦¾
- [ ] Ctrl+Click navigation à¦¨à¦¿à¦œà§‡ à¦à¦•à¦¬à¦¾à¦° practice à¦•à¦°à¦¾ (à¦ªà§à¦°à¦¤à¦¿ dashboard-à¦à¦° à§¨-à§©à¦Ÿà¦¾ à¦¬à¦¾à¦Ÿà¦¨)
