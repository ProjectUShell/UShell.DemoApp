# U-Shell Demo App

A runnable reference application for the U-Shell framework, built **only** from the regular
building blocks: [UniversalBFF](https://github.com/KornSW/UniversalBFF) as host, UniversalBFF
modules, FUSE-fx repositories and the U-Shell React frontend. The demo itself contains no
portfolio code, no controllers and no hand-written frontend for CRUD.

It serves two purposes:

1. **Reference for module developers** - how a module is built, packaged and hosted.
2. **Test bed for the U-Shell repositories** (ReactFrontend, CommonComponents, ModuleBase, PortfolioDescription).

## Structure

```text
dotnet/
  UShell.DemoApp.slnx
  Directory.Build.props            location of the UniversalBFF source (UniversalBffRoot)
  dotnet-tools.json                local tools (dotnet-ef)
  src/
    DemoApp.Host/                  ASP.NET Core host = UniversalBFF, nothing else
      default.portfolio.json       product definition (title, landing workspace, enabled modules)
    DemoApp.DepotManagement/       module "depot": FUSE backend + declarative module.json
```

| Module | Key | Content |
|---|---|---|
| Depot Management (this repo) | `depot` | People, addresses, accounts, cash transactions, depots, funds, fund transactions, insurance contracts and policies. EF Core on LocalDB, exposed as FUSE repositories, UI purely declarative with the built-in `guifad` widget. |
| User Management (UniversalBFF out-of-box) | `oob-usrmgmt` | Local logon, OAuth facade, users, roles, tenants, sign-in providers. |

## Prerequisites

- .NET SDK that can build `net10.0`, Node.js (for the User Management frontend)
- SQL Server LocalDB (`(localdb)\MSSQLLocalDB`), part of Visual Studio
- A clone of UniversalBFF next to this repository:

```text
<workspace>/UShell.DemoApp
<workspace>/UniversalBFF        git clone https://github.com/KornSW/UniversalBFF.git
```

(Other location: `dotnet build -p:UniversalBffRoot=D:\path\to\UniversalBFF\`.)

## Run

```powershell
# once (and after changes to the User Management frontend): build its web bundle
cd <workspace>/UniversalBFF/js/UniversalBFF.OobModules.UserManagement
npm ci; npm run build

# build and start the demo
cd <workspace>/UShell.DemoApp/dotnet
dotnet build
dotnet run --project src/DemoApp.Host --launch-profile http
```

Open <http://localhost:5300>. On the first start the databases `UserManagementDbContext` and
`UShellDemo.DepotManagement` are created in LocalDB (visible in SQL Server Management Studio)
and filled with demo data.

**Logon:** `admin@localhost`. The initial password is generated per installation: the first 4
digits of the `SubjectId` followed by the 4-character salt shown in brackets in the `DisplayName`
of table `sec.LocalCredentials` (database `UserManagementDbContext`). Example: SubjectId
`2100649549919072334`, DisplayName `Admin (augq)` -> password `2100augq`.

## How the Depot Management module works

- `DepotManagementModuleProvider` implements `IBackendServiceProvider` and `IFrontendModuleProvider`; UniversalBFF finds it automatically.
- Backend: one `EfRepository<TEntity, TKey>` per entity is registered as UJMW endpoint
  `depot/api/v1/store/{Entity}/...`, plus an `ISchemaProvider` at `depot/api/v1/store/GetSchemaRoot`.
  The schema is derived from the FUSE annotations on the entity classes (`Model/`).
- Frontend: the embedded `module.json` declares one `fuse` datastore (route pattern `route`) and
  use cases with `widgetClass: "guifad"`. The shell builds lists, editors and master-detail
  navigation from the schema - no frontend code.

Add an entity: create the class with FUSE annotations, add a `DbSet`, run
`dotnet ef migrations add <Name> -o Persistence/Migrations` in `src/DemoApp.DepotManagement`,
register the repository in the provider and optionally add a use case to `module.json`.

## Known workarounds (to be solved in the framework)

See the remarks in `Infrastructure/`:

- `ModuleJsonLoader`: JToken normalization and module-relative datastore URLs (same code as in the User Management module).
- `PrimaryUiTokenSourceBinder`: a module has no official way to bind its datastores to the primary UI logon token (UShell backlog UB-25).
- `DemoApp.Host`: `BffStartupArgs.CreateDefault` is internal, and the swagger setup needs the XML docs of all packages in the output directory.
