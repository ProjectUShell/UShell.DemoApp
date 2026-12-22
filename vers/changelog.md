# Change log
This files contains a version history including all changes relevant for semantic Versioning...

*(it is automatically maintained using the ['KornSW-VersioningUtil'](https://github.com/KornSW/VersioningUtil))*




## Upcoming Changes

 - New Feature: the demo host serves the U-Shell designer at `/designer/` (build: `build-designer.ps1`) with its file interface on the descriptions folder; saved descriptions are used by the shell at once
 - New Feature: the descriptions of the demo live in `DemoApp.Host/Descriptions` and are delivered as they are on the disk on every request (`DescriptionsFolder`): saved changes count at once, `/portfolioindex.json` lists all portfolios of the folder
 - New Feature: users of the demo may choose the page template in the settings (`allowTemplateChange`)
 - New Feature: icons for the areas in `default.ci.json`
 - New Feature: CI description `default.ci.json` with the page template `areas`; `PortfolioCiDescription` delivers it, UniversalBFF does not pass `ciDescriptionUrl` on
 - New Feature: depot module: "Start" (tiles with the number of records, first page of the portfolio), "Help" (text with links to the pages) and "API of the server", all with standard modules only
 - New Feature: depot module: "New customer" (assistant), "Import customers", "Files" (file explorer) and the documents of a customer in "Customer File", all with standard modules only
 - New Feature: depot module: the files endpoint is declared in `services` of the `module.json` (`depot.files`); `PrimaryUiTokenSourceBinder.BindServices` adds the token of the logon
 - New Feature: depot module: "Dashboard" (key figures, charts, latest transactions; a click shows the transactions) and "Reports" over the transactions, both with standard modules only
 - New Feature: standard modules in the menu: "Customer File" (list with detail) and "Contract Timeline" in the depot module, "Board" and "Calendar" in the to-do module
 - New Feature: "Customer Desk" in the depot module: standard modules table, form and guifad, connected by commands (double click opens a tab, accounts of the selected customer, nation in a modal)
 - New Feature: showcase page "Calendar & Timeline": todos by due date (move, edit, create), absences in a timeline
 - New Feature: showcase page "Import": persons of the depot module and own data from CSV and Excel files
 - New Feature: depot module: documents of persons (`PersonDocument`, new migration), contents in a folder behind `IAfsRepository` (KornSW.AbstractFileSystem) with a check of type and size on the server; folder: configuration `DepotManagement:DocumentsDirectory`
 - Showcase page "Files & Documents": documents of a person, files of a folder, files in a form
 - New Feature: showcase: file explorer (`AfsExplorer`) for the folder "Shared"
 - New Feature: showcase: the file explorer handles several files and folders at once
 - The files endpoint of the depot module does not list, move or rename files of records (folder "Person") any more
 - Showcase page "Wizard": hiring example with its progress in the unit of work, new person of the depot module, stepper
 - Showcase page "Inputs & Selection": business inputs (amount, percent, IBAN, tax ID, period, month, time, duration)

 - Showcase page "Theme": the icon set and an icon registered by the module
 - New Feature: showcase page "Boards" (`DataSourceKanban` with the todos by priority, `Dashboard` with charts and a table of the depot repositories)
 - New Feature: showcase page "Reports" (`DataSourceChart` with drill-down, `ReportManager` over `DataSourceReportService`) against the depot repositories
 - New Feature: showcase page "Charts" (StatTile, LineChart, AreaChart, BarChart, PieChart)
 - Showcase "Data binding (FUSE-fx)": "Edit selected" (mass edit) on the accounts; the depot EF repository currently fails in `MassupdateByKeys` (FUSE-fx issue F-28), the dialog shows the server error
 - Showcase "Data binding (FUSE-fx)": `DataSourceForm` for the selected person (and "New person") against the depot repositories; a save reloads the table

 - Showcase: "Data binding (FUSE-fx)" - persons with advanced filter (FilterBuilder) and saved filters against the depot repositories
 - Showcase: page "Data binding (FUSE-fx)" - `DataSourceTable` against the repositories of the depot module (persons with lookup and search, the accounts of the selected person as fixed filter, cash transactions with known values, amounts and dates)
 - Showcase: design system layout controls (PageHeader, Toolbar, SplitPane, Card, Divider, EmptyState, Skeleton) on "Navigation & Layout"
 - Showcase: design system navigation controls on "Navigation & Layout"
 - New Feature: showcase page "Overlays & Feedback" shows Dialog, Drawer, confirmDialog, showToast, Alert and ProgressBar
 - New Feature: showcase page "Inputs & Selection" shows the design system controls of CommonComponents 2.0
 - New Feature: showcase page "Theme" (all looks side by side with primary color, density and dark preview; token list)
 - Breaking Change: rebuilt on UniversalBFF (NuGet packages): host `DemoApp.Host` with the modules `depot` (FUSE, declarative guifad), `todo` (own React widget and UJMW service) and `showcase` (CommonComponents); old modules UShellModule/UShellModule2 and the old DepotManagement server removed
 - Module bundles on Tailwind 4 with the U-Shell theme from the npm package, no references to sibling repositories
 - Module bundles depend on ushell-common-components ^2.0.0
 - Module bundles copy module.json after the build (no asset outside output.path, webpack 6 would fail)
 - Packages updated (EF Core 10.0.16, patched transitive packages)



## v 0.1.2
released **2024-04-19**, including:
 - new revision without significant changes



## v 0.1.1
released **2024-03-11**, including:
 - reorganized solution structure and added Versioning / change log



## v 0.1.0
 - last version before change log was added



