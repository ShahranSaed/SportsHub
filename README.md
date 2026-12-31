# SportsHub

A Windows Forms (C# / .NET Framework 4.8) multi-vendor sports marketplace:
customers browse products from many shops, place orders and write reviews;
shop owners manage products, discounts and deliveries; a Super Admin
approves shops, manages categories and monitors commissions.

Database: SQL Server Express (`SportsHubDB`), see `Data\01_SportsHubDB_Setup.sql`.
Entity-relationship diagram: `SportsHub_ERD.drawio` (in the solution folder).

## Demo accounts (seeded by `Data\02_DemoSeedData.sql`)

| Role | Email | Password | Notes |
|---|---|---|---|
| Admin | `admin@sportshub.demo` | `Admin@123` | Super Admin console |
| Shop Owner | `owner@sportshub.demo` | `Owner@123` | Owns two approved shops: "Dhaka Sports Arena" and "Sylhet Sports Corner" (switch with the Shop dropdown, or add more with the **+ Shop** button) |
| Shop Owner (pending) | `pending@sportshub.demo` | `Owner@123` | Owns **pending** shop "Riverside Sports" â€” invisible to customers until Admin approves it (good for demonstrating the approval flow) |
| Customer | `customer@sportshub.demo` | `Customer@123` | Has a completed demo order + review |

The seed script is idempotent â€” running it again adds nothing twice.

## Suggested demo flow

1. Login as `pending@...` (Shop Owner) â†’ add/edit products (they are *not*
   visible in the storefront yet because the shop is pending approval).
2. Login as Admin â†’ **Shops Approval** tab â†’ select "Riverside Sports" â†’ **Approve**.
3. Login as Shop Owner (`owner@...`) â†’ add a product, activate a discount offer.
4. Login as Customer â†’ search/filter/sort (incl. *Discount only*, autocomplete,
   ratings; click a product **image** for its details popup) â†’ select product â†’
   **Add Selected to Cart**. The **Recommended** tab suggests products from
   categories the customer already bought, then top deals/top-rated.
   (adjust quantity with `+`/`-`, or **Remove**) â†’ choose **Delivery**
   (HomeDelivery + address, or free Pickup) â†’ **Checkout**.
5. Customer opens **My Orders** (delivery status per shop) and **My Reviews**
   (only purchased products can be reviewed).
6. Shop Owner opens **Orders** â†’ updates delivery status (Delivered/PickedUp
   mark the order Completed) â†’ check **Earnings Report** and **Customer Reviews**.
7. Admin opens **Platform Commission** (10% commission per shop order).

## Setup from scratch

1. Run `Data\01_SportsHubDB_Setup.sql` in SSMS / sqlcmd â€” creates `SportsHubDB`,
   all tables, computed columns and the 5 default categories.
   (It drops an existing `SportsHubDB` first â€” see Troubleshooting.)
2. Run `Data\02_DemoSeedData.sql` â€” demo users, shops, products, offer,
   one completed order and review.
3. Make sure SQL Server allows the app's login (see connection note below).
4. Open `SportsHub.slnx` in Visual Studio (or build with MSBuild) and Run.
   - First run with **no** admin account opens `AdminSetupForm` automatically;
     the seed script already creates a demo admin, so normally you land on Login.

### Database connection (`App.config`)

The app connects with the dedicated SQL login **`sportshub`** (db_owner on
`SportsHubDB`), *not* Windows/Integrated Security. Reason: when Visual Studio
is run as Administrator, the AzureAD Windows token cannot be matched to a
SQL login and every query fails with *"Login failed for user
'AzureAD\...'"*. SQL auth avoids that entirely.

- SQL Server must be in **Mixed Mode** (`LoginMode = 2`) for SQL logins to work.
- The login `sportshub` / `SportsHub@123` is created by whoever provisions the
  server (db_owner on `SportsHubDB`). This password is for local demo use only.
- Override without recompiling: set the env variable
  `SPORTSHUB_DB_PASSWORD` before launching the app
  (see `Data\DatabaseConnection.GetConnection`).

## Project structure

```
SportsHub/
  Program.cs               Entry point: first-run admin setup -> LoginForm,
                           global exception handlers (no silent crashes)
  App.config               Connection string "SportsHubConnection"
  Data/
    DatabaseConnection.cs  Single place that builds SqlConnections
    UserRepository.cs      Login (PBKDF2 verify) + role-object factory
    ShopRepository.cs      Admin shop list + approve/reject
    01_SportsHubDB_Setup.sql  Fresh-database schema + seed categories
    02_DemoSeedData.sql       Demo users/shops/products/order (idempotent)
  Services/
    AdminService.cs        First-run Super Admin detection/creation
  Models/                  User base class + Admin/ShopOwner/Customer
                           (polymorphism: Login -> CreateDashboard())
  Helpers/
    PasswordHelper.cs      PBKDF2 hashing (v2 = SHA256, legacy fallback)
    OfferService.cs        Active discount lookup for checkout/cart
    Session.cs             Current logged-in user (static)
    UiTheme.cs             Shared colours + friendly grid headers
    UiMessages.cs          Consistent Info/Warning/Error/Confirm dialogs
  Forms/
    Auth/                  LoginForm, SignUpForm (shop created atomically)
    Customer/              CustomerHomeForm (storefront, cart, checkout,
                           My Orders, My Reviews)
    ShopOwner/             ShopOwnerDashboardForm (Products CRUD, Orders,
                           Stock alerts, Earnings, Offers, Reviews)
    SuperAdmin/            AdminDashboardForm (approvals, commission,
                           categories, review moderation), AdminSetupForm
```

Product thumbnails live in `Assets\` (`cricket.png`, `football.png`,
`badminton.png`, `fitness.png`, `sportswear.png`) and are copied next to the
exe at build time; replacing a file with a real product photo of the same
name changes the grid + details-popup image with no code change.

Design notes worth knowing:

- Every dashboard is a standalone `Form` with its own `.Designer.cs`
  (visual inheritance was removed â€” it made the VS Designer fragile).
- All data access lives in the code-behind/repository classes; every query
  is parameterized (no string concatenation of user input) and shop-owned
  data is always filtered by `ShopId`.
- Checkout is one transaction: cart â†’ `Orders` â†’ per-shop `ShopOrders`
  (computed `CommissionAmount`/`ShopEarning`) â†’ `OrderItems`
  (computed `LineTotal`, discount stored) â†’ stock decrement (UPDLOCK +
  guarded update) â†’ cart cleared.
- Passwords are hashed with PBKDF2 (100,000 iterations, random salt,
  format `PBKDF2v2$iterations$salt$hash`; legacy `PBKDF2$...` hashes
  from earlier versions still verify).

## Troubleshooting

| Symptom | Cause / Fix |
|---|---|
| `Cannot open database 'SportsHubDB' requested by the login. The login failed.` (4060) for **every** login, incl. SSMS | Database is in **SINGLE_USER** mode (e.g. `01_...Setup.sql` was interrupted after its `SET SINGLE_USER` step), and one pooled app connection holds the only slot. Fix: `ALTER DATABASE [SportsHubDB] SET MULTI_USER WITH ROLLBACK IMMEDIATE;` â€” if that fails with 5064, first `KILL` the blocking session (`SELECT session_id FROM sys.dm_exec_sessions WHERE database_id = DB_ID('SportsHubDB')`), then set MULTI_USER. |
| `Login failed for user 'AzureAD\...'` only when running from Visual Studio | VS is running as Administrator; the elevated AzureAD token is not matched by SQL Server. Either run VS normally, or use the SQL login (already configured â€” Mixed Mode + `sportshub` login). |
| `Login failed for user 'sportshub'` | SQL Server is not in Mixed Mode (`LoginMode != 2`), the `sportshub` login does not exist, or the DB is SINGLE_USER (see above). Enable Mixed Mode, restart the `MSSQL$SQLEXPRESS` service, create the login as db_owner. |
| Build fails: `SportsHub.exe is locked by "SportsHub (PID)"` | The app is still running â€” close it, then rebuild. |
| Designer shows a form but a button is off-screen at runtime | Right-anchored controls whose parent panel `Size` was smaller during `InitializeComponent` get displaced. Keep parent `Size` = final size in the Designer and `Anchor = Top` (absolute positions) â€” see `ShopOwnerDashboardForm.Designer.cs`. Also reload the Designer tab from disk if VS had an old buffer open. |

## Known limitations (by design / demo scope)

- Local demo database credentials live in `App.config` (plaintext) â€”
  acceptable for a local class project, overridden by
  `SPORTSHUB_DB_PASSWORD` if desired. Never commit a real production password.
- Legacy password hashes use the .NET Framework default PBKDF2 PRF (SHA1);
  new passwords use SHA256 (`PBKDF2v2`). Verification supports both.
- Single-instance desktop app: `Session.CurrentUser` is process-wide static
  state (no concurrent multi-user sessions in one process by design).
- Cart quantity is adjusted with `+`/`-`/`Remove` buttons in the cart footer;
  there is no per-product quantity picker on the storefront grid.
