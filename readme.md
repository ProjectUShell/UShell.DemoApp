# U-Shell Demo App

A runnable reference application for the U-Shell framework, built **only** from the regular
building blocks: [UniversalBFF](https://github.com/KornSW/UniversalBFF) as host (NuGet
`UniversalBFF.AspHost`), UniversalBFF modules, FUSE-fx repositories and the U-Shell React frontend. The demo itself contains no
portfolio code, no controllers and no hand-written frontend for CRUD.

It serves two purposes:

1. **Reference for module developers** - how a module is built, packaged and hosted.
2. **Test bed for the U-Shell repositories** (ReactFrontend, CommonComponents, ModuleBase, PortfolioDescription).

## Structure

```text
dotnet/
  UShell.DemoApp.slnx
  Directory.Build.props            target framework, UniversalBFF package version
  dotnet-tools.json                local tools (dotnet-ef)
  src/
    DemoApp.Host/                  ASP.NET Core host = UniversalBFF, nothing else
      Descriptions/                portfolios, module and CI descriptions the designer edits (delivered as they are)
        default.portfolio.json     product definition (title, landing workspace, enabled modules)
        default.ci.json            look and page template of the product
    DemoApp.DepotManagement/       module "depot": FUSE backend + declarative module.json
    DemoApp.Todo/                  module "todo": FUSE backend + own UJMW service, embeds the web bundle below
    DemoApp.ComponentsShowcase/    module "showcase": embeds the web bundle below
    Shared/                        code shared by the demo modules (ModuleJsonLoader, PrimaryUiTokenSourceBinder)
js/
  DemoApp.Todo/                    React module bundle of "todo" (custom widget)
  DemoApp.ComponentsShowcase/      React module bundle (module federation): dist/module.json + dist/ui/**
```

| Module | Key | Content |
|---|---|---|
| Depot Management (this repo) | `depot` | People, addresses, accounts, cash transactions, depots, funds, fund transactions, insurance contracts and policies. EF Core on LocalDB, exposed as FUSE repositories, UI purely declarative with the built-in `guifad` widget. Documents of people: records in LocalDB, contents as files behind `IAfsRepository` (`depot/api/v1/files`) in `%LocalAppData%\UShellDemo\Documents` (setting `DepotManagement:DocumentsDirectory`). |
| To-Do (this repo) | `todo` | A module with its **own React widget** ("My Tasks"): reads/writes through the FUSE datasource of the shell, calls its own UJMW service (`ITodoService`: summary, complete all, delete completed), keeps its filter in the use case state and fires a command ("Open as table" -> `guifad` use case on the same entity). EF Core on LocalDB. |
| Components Showcase (this repo) | `showcase` | All ushell-common-components on four pages (inputs, navigation/layout, overlays/feedback, data/tables incl. guifad on local data). Imports only from the package root and uses the CommonComponents instance of the shell. |
| User Management (NuGet `UniversalBFF.OobModules.UserManagement`) | `oob-usrmgmt` | Local logon, OAuth facade, users, roles, tenants, sign-in providers. |

## Prerequisites

- .NET SDK that can build `net10.0`
- SQL Server LocalDB (`(localdb)\MSSQLLocalDB`), part of Visual Studio
- Node.js (for the web bundle of the components showcase)

All UniversalBFF parts come from NuGet (`UniversalBFF.AspHost`, `UniversalBFF.ModuleContract`,
`UniversalBFF.OobModules.UserManagement`); the version is set once in `Directory.Build.props`.

## Run

```powershell
cd UShell.DemoApp/dotnet
dotnet build
dotnet run --project src/DemoApp.Host --launch-profile http
```

Open <http://localhost:5300>. On the first start the databases `UserManagementDbContext` and
`UShellDemo.DepotManagement` and `UShellDemo.Todo` are created in LocalDB (visible in SQL Server Management Studio)
and filled with demo data.

**Logon:** `admin@localhost`. The initial password is generated per installation: the first 4
digits of the `SubjectId` followed by the 4-character salt shown in brackets in the `DisplayName`
of table `sec.LocalCredentials` (database `UserManagementDbContext`). Example: SubjectId
`2100649549919072334`, DisplayName `Admin (augq)` -> password `2100augq`.

## Design portfolios and modules (designer)

The demo host serves the U-Shell designer at <http://localhost:5300/designer/> (only for this machine). It edits
the descriptions in `dotnet/src/DemoApp.Host/Descriptions`; what it saves, the shell of the demo uses with the next
request (no restart, see `DescriptionsFolder`).

```powershell
.\build-designer.ps1        # builds ../UShell.ReactFrontend/ushell-designer into DemoApp.Host/designer-dist (not in git)
```

The live preview of the designer is the local shell (`npm start` in `UShell.ReactFrontend/ushell-ts`, port 3000):
the shell bundle of the NuGet package has no preview mode yet.

## Develop the U-Shell frontend against the demo

The demo host serves the released shell bundle (NuGet `UShell.FrontendBundle`). To work on the
shell and its libraries, run the local shell with the dev server against the running demo:

```powershell
# 1. demo host (see above) on http://localhost:5300
# 2. local shell, using the sources of the sibling repositories
cd UShell.ReactFrontend/ushell-ts
npm start                 # http://localhost:3000 (npm run start:packages: npm packages instead of sources)
```

Expected folder layout: `UShell.ReactFrontend`, `UShell.CommonComponents.JS` and
`UShell.ModuleBase.JS` next to each other (each with `npm ci` done). The dev server proxies
portfolio, module descriptions, module UIs/APIs and the OAuth endpoints to the demo, so the
logon works as in production. Changes in CommonComponents/ModuleBase sources are hot reloaded.

### Developing a module bundle (todo, showcase)

The host serves the bundle embedded in the module assembly (built automatically by the first
`dotnet build` if `js/<bundle>/dist` is missing; after changes run `npm run build` there and
rebuild). For hot reload use the bundle's dev server instead (todo: port 3003, showcase: 3002;
several modules separated by comma):

```powershell
cd js/DemoApp.Todo
npm start                                   # http://localhost:3003
cd UShell.ReactFrontend/ushell-ts
npx webpack serve --mode development --env localLibs --env moduleDev=todo@http://localhost:3003
```

The module bundles reference `ushell-common-components` like any external module: as npm
devDependency (types, `dist/theme.css`); at runtime the shell provides it (module federation,
`import: false`). They need no sibling repository.

> **Until ushell-common-components 2.0.0 is published** (`dist/theme.css`, the new exports of the
> modernization) `npm ci` in `js/*` fails. Workaround: in `UShell.CommonComponents.JS` run
> `npm run build`, pack it as 2.0.0 and `npm install --no-save <tgz>` in the module folder.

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

## How the To-Do module works (module with own frontend)

- `TodoModuleProvider` registers the FUSE repository `todo/api/v1/store/TodoItem`, the schema and
  the module service `ITodoService` at `todo/api/v1/todo/{Method}` (UJMW: POST, answer `{ return, fault }`).
- `module.json` declares the datastore, two workspaces and two use cases on the same entity:
  `todo.TodoList` with the federated widget (`widgetClass` = `{"scope":"demoTodo","module":"./TodoWidget","url":"ui/remoteEntry.js"}`)
  and `todo.TodoTable` with `guifad`.
- `TodoWidget.tsx` is the only place that talks to the `IWidgetHost`:
  `tryGetDataSource` (CRUD), `tryGetModuleBaseUrl` + `createServiceProxy` (module service),
  `populateChangedState` (filter survives reloads), `fireEvent` (command). `TodoPage.tsx` gets plain props.

## Known workarounds (to be solved in the framework)

See the remarks in `Infrastructure/`:

- `ModuleJsonLoader`: JToken normalization and module-relative datastore URLs (same code as in the User Management module).
- `PrimaryUiTokenSourceBinder`: a module has no official way to bind its datastores (and its own services) to the primary UI logon token (UShell backlog UB-25).
- `IDepotSchemaProvider` / `ITodoSchemaProvider`: UniversalBFF registers UJMW services as singleton per contract type, so two modules with `ISchemaProvider` would both answer with the schema registered last; each module uses its own contract.
- `DemoApp.Host`, `DescriptionsFolder`: UniversalBFF reads the portfolio files once at the start, keeps only title, logos,
  modules and landing workspace, delivers `default` for every name and lists one portfolio. The middleware delivers the
  files of `Descriptions/` (setting `Descriptions:Folder`) on every request: `/{name}.portfolio.json` (with the sign-in
  the server adds; module names become `{name}/module.json`), `/portfolioindex.json` (all portfolios of the folder,
  tags from `portfolioTags`), module and CI descriptions and pictures. The build still copies the portfolios to the
  output directory, UniversalBFF needs `default.portfolio.json` there at the start.
- `DemoApp.Host`, `DesignerHosting`: the designer below `/designer/` with the file interface of its dev server
  (`/designer/api/files`, `/designer/api/pictures`) on the descriptions folder; only from the loopback address,
  changes need the header `X-UShell-Designer`; deleted files move to `Descriptions/.trash`. Later part of the BFF.
- `DemoApp.Host`, `PortfolioCiDescription`: the same for `*.portfolio.json` / `*.ci.json` directly in the output directory
  (portfolios outside of `Descriptions/`).
- `DemoApp.Host`: `BffStartupArgs.CreateDefault` is internal, the swagger setup needs the XML docs of all packages in the output directory, and `SmartStandards.Logging.Centralized` must be referenced directly (version pin in the `UniversalBFF.AspHost` 1.1.1 nuspec).
