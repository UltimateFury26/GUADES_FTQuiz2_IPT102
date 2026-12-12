# Mogu Mogu — Dynamic Business Website (IPT102 FT Quiz 2)

**Student:** Guades  
**Stack:** ASP.NET MVC 5 (.NET Framework 4.8) · Entity Framework 6 (Code First) · Microsoft SQL Server

A Mogu Mogu brand website with a public side (Home, Our Story, Products, About Us), user sign up / login,
a My Account page, and an Admin area (Users, Content, Site Text, Products, Posts, Reports).

---

## 1. What you need on your computer

| Requirement | Notes |
|---|---|
| Windows 10 / 11 | The project is .NET Framework, so it runs on Windows only. |
| **Visual Studio 2022** | Install the **"ASP.NET and web development"** workload. |
| **.NET Framework 4.8** | Included with the workload above (or install the 4.8 Developer Pack). |
| **SQL Server Express** (or any SQL Server) | Free: <https://www.microsoft.com/sql-server/sql-server-downloads> |
| **SQL Server Management Studio (SSMS)** | Used to run the database scripts. Free download from Microsoft. |
| Internet connection (first run only) | Visual Studio restores the NuGet packages automatically. |

---

## 2. Set up the database (about 2 minutes)

The website reads everything from a database named **`MoguMogu_DB`**. One script creates it and fills it for you.

1. Open **SSMS** and connect to your SQL Server (for SQL Server Express this is usually `localhost\SQLEXPRESS`, using **Windows Authentication**).
2. In the main project folder (the one that contains this README and the `.slnx` file), open **`GUADES_QuizScript_IPT102.sql`** (File → Open → File).
3. Press **F5** / **Execute** and wait until it finishes with no red errors. That is the whole database setup.

The script is safe to run again; it will not duplicate data.

<details>
<summary>Prefer the command line instead of SSMS?</summary>

Open **PowerShell** in the main project folder (next to this README) and run:

```powershell
sqlcmd -S "localhost\SQLEXPRESS" -E -f 65001 -b -i GUADES_QuizScript_IPT102.sql
```
</details>

---

## 3. Point the website at your SQL Server (only if needed)

The project is set to use `localhost\SQLEXPRESS` with Windows Authentication. If your SQL Server has a
different name, open `GUADES_FTQuiz2_IPT102/Web.config`, find `<connectionStrings>` and change only the
`Data Source=` part, for example:

| Your SQL Server | Use this |
|---|---|
| SQL Server Express (default) | `localhost\SQLEXPRESS` *(already set)* |
| Default SQL Server instance | `localhost` or `.` |
| Visual Studio LocalDB | `(localdb)\MSSQLLocalDB` |

Keep `Initial Catalog=MoguMogu_DB` as it is.

---

## 4. Run the website

1. Double-click **`GUADES_FTQuiz2_IPT102.slnx`** to open it in Visual Studio 2022.  
   *(If your Visual Studio is older and cannot open `.slnx`, open `GUADES_FTQuiz2_IPT102/GUADES_FTQuiz2_IPT102.csproj` instead.)*
2. Wait for the NuGet packages to restore (status bar at the bottom). If it does not start by itself:
   **Tools → NuGet Package Manager → Restore NuGet Packages**.
3. Press **F5** (or the green ▶ **IIS Express** button). The site opens in your browser at
   `https://localhost:44351/`, which shows the **Welcome page**. Click **Log in** there to reach the login page.
4. If the browser warns about the development certificate, choose **Yes / Trust** when Visual Studio asks to trust the IIS Express certificate.

---

## 5. Sign in

On the Welcome page click **Log in** (or **Sign up** to create an account), then sign in with:

| Role | Username | Password |
|---|---|---|
| **Administrator** | `admin` | `Admin_123` |

- You can also create a normal user account with **Sign Up** on the login page (phone number: 11 digits starting with `09`; the password needs at least 8 characters, a letter and a number).
- Normal users see the public pages and **My Account**. The **Admin** menu appears in the header only for the administrator.

### What to look at
- **Home / Our Story / Products / About Us** — the public pages, all read from the database.
- **Products** — open any flavour to see its detail page.
- **My Account** — update email and phone, and change the password.
- **Admin → Users** — activate / deactivate / delete users.
- **Admin → Content** — edit the business profile, contact details, owners and brand images.
- **Admin → Site Text** — edit the wording of the public pages (menu links, footer, Home, Our Story, Products, Product details, About Us, Welcome page, Login / Sign up, moving ticker). Pick a page tab, change the text, and press **Save**; visitors see it right away. Clear a box and save to restore its original wording.
- **Admin → Products** — add, edit, publish / unpublish, reorder and delete products.
- **Admin → Posts** — write and publish announcements.
- **Admin → Reports** — user, product, content and visit summaries with monthly charts.

---

## 6. How Entity Framework is used

**Entity Framework (EF)** is Microsoft's object-relational mapper. It lets the code work with C# objects
(a `Product`, a `Post`) instead of writing SQL by hand: EF turns LINQ queries into SQL, runs them, and turns the
rows back into objects. Saving is done with `SaveChanges()`.

### The building blocks

| Piece | Where | What it does |
|---|---|---|
| Entities | `FTQuiz2_Models/` | One plain C# class per table (`FTQuiz2_Product`, `FTQuiz2_Post`, `FTQuiz2_OwnerInfo`, `FTQuiz2_SiteText`, ...). |
| Mappings (Fluent API) | `FTQuiz2_Data/FTQuiz2_Configurations/` | Tell EF which table and columns each class maps to (`ToTable`, `HasKey`, `HasMaxLength`, relationships). |
| DbContext | `FTQuiz2_Data/FTQuiz2_PortfolioDbContext.cs` | The connection to `MoguMogu_DB`. It exposes one `DbSet` per table: `Users`, `Users`, `Products`, `Posts`, `BusinessProfiles`, `ContactInfos`, `Owners`, `PageVisits`, `SiteTexts`. |
| Repositories | `FTQuiz2_Data/*Repository.cs` | The only classes that talk to the database. Controllers call them and never touch SQL. |
| Connection string | `Web.config` (`FTQuiz2_PortfolioDb`) | Points EF at `MoguMogu_DB`. |

The database itself is created by the SQL script (section 2). EF is set not to create, drop or migrate it.

### How a page gets its data

```
ProductsController -> FTQuiz2_ProductRepository.GetPublishedProducts()
   -> context.Products.Where(p => p.IsPublished).OrderBy(p => p.SortOrder).ToList()
      -> EF generates the SELECT, runs it on SQL Server, returns FTQuiz2_Product objects
```

Saving works the same way: the repository changes an object, then `SaveChanges()` writes it.

```csharp
var row = context.Products.FirstOrDefault(p => p.ProductId == id);   // read
row.IsPublished = true;                                               // change
context.SaveChanges();                                                // EF writes the UPDATE
```

### What uses EF and what does not

| Feature | How |
|---|---|
| Products, Posts (announcements), Business profile, Contact info, Owners | EF: LINQ over the DbSets, `Add`, `Remove` and `SaveChanges()` (create, read, update, delete). |
| Site Text (Admin → Site Text) | EF: `FTQuiz2_SiteTextRepository` reads every saved wording with LINQ and saves all changed texts (insert or update) in one `SaveChanges()`. Public pages read the wording through `FTQuiz2_Text.Get(key)`. |
| Page visit recording | EF: checks the user's role, then adds a `PageVisit`. |
| User list and account lookup | EF: LINQ query that never selects the password hash or salt. |
| Admin activate / deactivate / delete user | EF: the admin rules are checked with LINQ, then only the `Status` column is updated, or the row is removed. |
| Admin reports | EF: `Count`, `Where`, `GroupBy` and `Distinct` over the DbSets. |
| Sign up, login, change password, update account | Stored procedures, called through EF. Passwords are hashed, and email / phone are validated, inside SQL Server. |

Notes:
- Announcements join to `Users` through the `Post.Author` relationship, so the author name comes from EF's generated JOIN.
- Month-by-month report totals are grouped by EF; empty months are filled in with C#.
- Site Text keeps one row per wording in `dbo.SiteText` (key and value). The list of editable wordings and their original text is in `FTQuiz2_Helpers/FTQuiz2_SiteTextCatalog.cs`; if a row is missing, the page shows the original wording.
- Singleton tables (`BusinessProfile`, `ContactInfo`) always use row id 1.
- All values are sent as parameters, so there is no SQL injection risk.

---

## 7. Troubleshooting

| Problem | Fix |
|---|---|
| *"Cannot open database MoguMogu_DB"* or *"A network-related error…"* | Run the SQL script in section 2, and check the `Data Source` in section 3 matches your SQL Server name. |
| *"We couldn't save" on Admin → Site Text* | The `SiteText` table is missing. Run the SQL script in section 2 again (it is safe to repeat). |
| *Login fails for `admin`* | Make sure the SQL script in section 2 finished with no errors, then try again. |
| Page shows no styles or the build fails on missing packages | Restore NuGet packages (section 4, step 2) and rebuild. |
| Port 44351 is already in use | Close other IIS Express sites, or change the port in the project's **Properties → Web** tab. |
| *Visual Studio cannot open the .slnx file* | Open the `.csproj` file instead (section 4, step 1). |
