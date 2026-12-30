# SportsHub — Viva Preparation Sheet

> Notice অনুযায়ী viva-তে জিজ্ঞেস করা হবে: **কোন feature কোন file/class/method-এ,
> কোন table access করে, কোন SQL চলে, component গুলো কীভাবে interact করে** —
> আর **Ctrl + Click** দিয়ে Designer থেকে সরাসরি handler code-এ যেতে বলা হবে।
> এই sheet টা সেই map।

## 0. Ctrl + Click navigation (Designer → code)

1. Visual Studio-তে যেকোনো form খুলুন → **Designer view** (বাম নিচে "Designer" tab)।
2. **Ctrl ধরে** কোনো button/control-এ click করুন → VS সরাসরি code-behind-এ
   ওই control-এর event handler-এ নিয়ে যাবে (যেমন `BtnAdd_Click`)।
3. কেন কাজ করে: প্রতিটা event Designer-এর `InitializeComponent()`-এ wired থাকে
   (যেমন `this.btnAdd.Click += new System.EventHandler(this.BtnAdd_Click);`) —
   code-behind constructor-এ লুকানো কোনো subscription নেই (একটা ব্যতিক্রম:
   LoginForm-এর runtime `dashboard.FormClosed`, যেটা Designer control নয়)।

**Demo tip:** sir-কে দেখানোর সেরা sequence —
Login (Ctrl+Click LOGIN) → Shop Owner dashboard (Ctrl+Click Add) →
Customer checkout (Ctrl+Click Checkout)।

## 1. Startup flow

| Step | File | Class / Method | Tables |
|---|---|---|---|
| App entry, first-run check, global error handlers | `Program.cs` | `Program.Main()` → `Application_ThreadException` | — |
| Admin exists কিনা | `Services\AdminService.cs` | `HasConfiguredAdmin()` | Users (COUNT where Role='Admin' and hash ≠ placeholder) |
| First-run setup | `Forms\SuperAdmin\AdminSetupForm.cs` | `BtnCreate_Click` → `AdminService.CreateInitialAdmin()` | Users (transaction; INSERT অথবা placeholder UPDATE) |
| Normal start | `Forms\Auth\LoginForm.cs` | `BtnLogin_Click` | Users |

## 2. Feature → code map (viva-র main অংশ)

### Authentication & roles (Assignment 3)
- **Login:** `LoginForm.BtnLogin_Click` → `UserRepository.Login(email, password, out msg)`
  → `PasswordHelper.VerifyPassword()` → `Session.CurrentUser = user` →
  `user.CreateDashboard()` (polymorphism: `AdminUser`/`ShopOwnerUser`/`CustomerUser`
  নিজ নিজ dashboard বানায়)। Table: **Users** — `SELECT ... WHERE Email = @Email`।
- **Sign Up:** `SignUpForm.BtnCreate_Click` → `RegisterAccount()` — transaction-এ
  User insert + (ShopOwner হলে) pending Shop insert। Tables: **Users, Shops**।
- **Password security:** `Helpers\PasswordHelper.cs` — PBKDF2, random salt,
  100,000 iterations; নতুন hash `PBKDF2v2$...` (SHA256), পুরনো `PBKDF2$...` fallback-এ verify হয়।
- **Session/current user:** `Helpers\Session.cs` — সব dashboard এখান থেকে UserId নেয় (data isolation)।

### Super Admin (`Forms\SuperAdmin\AdminDashboardForm.cs`)
| Feature | Method | Table / SQL ধারণা |
|---|---|---|
| Shop approve/reject | `ChangeApproval()` → `ShopRepository.SetApproval()` | UPDATE Shops: IsApproved + IsActive দুটোই |
| Shop suspend/activate | `ChangeActive()` | UPDATE Shops শুধু IsActive (approval থাকে) |
| Platform commission | `LoadCommissionReport()` | ShopOrders GROUP BY shop, SUM(CommissionAmount) |
| Top products | `LoadTopProducts()` + `BtnRefreshTopProducts_Click` | OrderItems JOIN Products/Shops, SUM(LineTotal) |
| Low-rated shops | `LoadLowRatedShops()` | Reviews AVG < 2.5, HAVING |
| Category add/update/delete | `BtnAddCategory_Click` / `BtnUpdateCategory_Click` / `BtnDeleteCategory_Click` | INSERT / UPDATE / soft-delete (IsActive=0) |
| Review delete | `BtnDeleteReview_Click` | DELETE FROM Reviews |
| Logout | `BtnLogout_Click` (header-এর সবুজ LOGOUT বাটন) | — |

### Shop Owner (`Forms\ShopOwner\ShopOwnerDashboardForm.cs`)
| Feature | Method | Table |
|---|---|---|
| Shop switch / new shop | `LoadOwnerShops()`, `CmbShop_SelectedIndexChanged`, `BtnNewShop_Click` (+ Shop বাটন) | Shops WHERE OwnerId = current user |
| Product create/update/delete | `BtnAdd_Click` / `BtnUpdate_Click` / `BtnDelete_Click` (soft delete) | Products |
| Product form validate | `TryValidateProduct()` | — |
| Grid row → form fill | `DgvProducts_CellClick` | — |
| Orders + status update | `LoadOrders()`, `BtnUpdateOrderStatus_Click` | ShopOrders + Orders sync (transaction) |
| Stock alert | `LoadStockReport()` (threshold-এর নিচে LOW STOCK) | Products |
| Earnings + commission | `LoadEarnings()` (শুধু Confirmed/Delivered/PickedUp) | ShopOrders computed columns |
| Monthly chart | `LoadEarningsChart()` + `ChartPanel_Paint` (GDI+ bars) | ShopOrders GROUP BY month |
| Discount offers | `BtnCreateOffer_Click` (পুরনো active বন্ধ + ১৪ দিনের নতুন, transaction) | Offers |
| Customer reviews | `LoadShopReviews()` (average rating summary) | Reviews JOIN Products |

### Customer (`Forms\Customer\CustomerHomeForm.cs`)
| Feature | Method | Table / SQL ধারণা |
|---|---|---|
| Browse/search/filter/sort | `LoadProducts()` — keyword LIKE, category, price range, Discount-only, `CASE @Sort` ordering, OUTER APPLY offers + reviews | Products, Shops, Categories, Offers, Reviews |
| Search autocomplete | `LoadProducts()`-এর শেষে `AutoCompleteStringCollection` | — |
| Product image + details popup | `AttachProductImages()`, `DgvProducts_CellClick` / `DgvRecommended_CellClick` → `ShowProductDetails()` | Assets\*.png (category tile) + grid row data |
| Add to cart | `BtnAddToCart_Click` (upsert) | CartItems |
| Quantity +/- , Remove | `BtnQtyPlus_Click` / `BtnQtyMinus_Click` / `BtnRemoveFromCart_Click` | CartItems UPDATE/DELETE |
| Checkout | `BtnCheckout_Click` (transaction: UPDLOCK read → stock যাচাই → Orders → per-shop ShopOrders → OrderItems → guarded stock UPDATE → cart clear) | Orders, ShopOrders, OrderItems, Products, CartItems |
| Discount হিসাব | `OfferService.GetLineDiscount()` (cart + checkout দুই জায়গায় একই) | Offers |
| My Orders | `LoadMyOrders()` | Orders JOIN ShopOrders JOIN Shops |
| Reviews (purchased only) | `LoadReviewProducts()` (OrderItems থেকে কেনা product), `BtnSubmitReview_Click` (upsert) | Reviews, OrderItems |
| Recommended | `LoadRecommended()` (কেনা category → discount → rating ranking, কেনা product বাদে) | Products, Offers, Reviews, OrderItems |
| Logout | `BtnLogout_Click` | — |

## 3. Assignments অনুযায়ী প্রস্তুতি

- **Assignment 1 — Environment Setup:** Visual Studio + .NET Framework 4.8 project;
  SQL Server Express instance (`SQLEXPRESS`), `SportsHubDB`;
  `App.config`-এ `SportsHubConnection`; NuGet package Guna.UI2 (Admin form buttons);
  DB তৈরি: `Data\01_SportsHubDB_Setup.sql`, demo data: `Data\02_DemoSeedData.sql`।
- **Assignment 2 — CRUD:** Products (owner), Categories (admin), CartItems,
  Reviews, Shops (create-by-signup, update-by-admin), Offers — CREATE/READ/UPDATE/DELETE
  কোথায় আছে উপরের map-এ দেওয়া।
- **Assignment 3 — Role Management, Sign Up/Sign In, Security:** 3 role DB-তে
  (`Users.Role` CHECK), polymorphic dashboard routing, PBKDF2 hashing,
  parameterized SQL (injection প্রতিরোধ), Session, approval gating
  (pending shop customer দেখে না — `LoadProducts`-এ `IsApproved = 1`),
  data isolation (`WHERE OwnerId/UserId = current user`)।
- **Lab 09 (Part 03) topics:** WinForms event handling — Designer-এ event wiring
  (`InitializeComponent`-এ `+=`), DataGridView databinding (DataSource/DataTable),
  ComboBox SelectedIndexChanged, CellClick দিয়ে form fill — প্রতিটার live example উপরে।

## 4. Sir-এর সম্ভাব্য প্রশ্ন — ছোট উত্তর

- **"Transaction কেন ব্যবহার করেছো?"** — Order তৈরি কয়েক ধাপে হয়; মাঝখানে fail হলে
  অর্ধেক order/stock কমা ঠেকাতে atomicity দরকার। Checkout + sign-up + offer activation — তিন জায়গায়।
- **"Soft delete কেন, hard DELETE কেন না?"** — FK/history (পুরনো order) ভাঙে না; `IsActive = 0` করলেই list থেকে সরে যায়।
- **"ShopOrders আলাদা table কেন?"** — এক order-এ অনেক shop; প্রতিটার আলাদা delivery status ও commission দরকার।
- **"Computed column কেন?"** — `CommissionAmount`, `ShopEarning`, `LineTotal` SQL নিজে হিসাব করে; app bug-এও total বদলাবে না।
- **"Password MD5 দিয়ে কেন hash করোনি?"** — MD5 দ্রুত ভাঙা যায়; PBKDF2 salt + 100k iteration brute-force ধীর করে।
- **"SQL injection কীভাবে ঠেকিয়েছো?"** — সব query parameterized (`@Email`, `@ShopId`...); user input কখনো SQL string-এ মেশে না।
- **"এই button-এর code কোথায়?"** — Ctrl+Click করে দেখান (Designer wiring)।
- **"DB-তে SINGLE_USER হয়েছিল শুনলাম, কী হয়েছিল?"** — Setup script মাঝখানে থামলে DB single-user থেকে যায় (error 4060);
  recovery: `ALTER DATABASE ... SET MULTI_USER` (script-এ এখন safety comment আছে)।
- **"Integrated Security-র বদলে SQL login কেন?"** — VS administrator mode-এ AzureAD token SQL match করতে পারে না;
  dedicated `sportshub` login (Mixed Mode) সব ক্ষেত্রে কাজ করে। Password চাইলে env var `SPORTSHUB_DB_PASSWORD` override।
- **"Designer.cs-এ object initializer ব্যবহার করোনি কেন?"** — VS CodeDom parser তা parse করতে পারে না, Designer ভেঙে যায়;
  তাই property-গুলো statement-by-statement।
- **"BaseDashboardForm inheritance কেন বাদ দিলে?"** — Visual inheritance Designer-কে fragile করে তুলেছিল;
  প্রতিটা dashboard standalone form, একই look নিজ নিজ Designer-এ।

## 5. Demo credentials (seed থেকে)

| Role | Email | Password |
|---|---|---|
| Admin | admin@sportshub.demo | Admin@123 |
| Shop Owner | owner@sportshub.demo | Owner@123 (2 shops: Dhaka Sports Arena, Sylhet Sports Corner) |
| Shop Owner (pending) | pending@sportshub.demo | Owner@123 (Riverside Sports — Admin approve করলে তবেই customer দেখবে) |
| Customer | customer@sportshub.demo | Customer@123 |

**Suggested live demo:** Admin approve *Riverside Sports* → Owner product/offer →
Customer order (image click → details → cart → checkout, address সহ) →
Owner order Delivered → Admin commission + Top Products।

## 6. Submission checklist (notice অনুযায়ী)

- [ ] Individual submission form পূরণ করা (notice-এর link থেকে) — **এটা না দিলে viva-তে বসা যাবে না**
- [ ] GitHub repo-তে পুরো source push করা (README + ERD.drawio সহ) — structure যেন উপরের মতো হয়
- [ ] Laptop-এ project run হয় এমন অবস্থায় আনা (DB `SportsHubDB` + demo data seed করা)
- [ ] এই sheet + `README.md` + `SportsHub_ERD.drawio` print/সাথে রাখা
- [ ] Ctrl+Click navigation নিজে একবার practice করা (প্রতি dashboard-এর ২-৩টা বাটন)
