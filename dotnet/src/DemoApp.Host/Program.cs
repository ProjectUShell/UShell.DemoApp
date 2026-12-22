using UniversalBFF;
using UShell.DemoApp.DepotManagement;
using UShell.DemoApp.DepotManagement.Persistence;
using UShell.DemoApp.Host;
using UShell.DemoApp.Todo.Persistence;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
IConfiguration config = builder.Configuration;

string depotConnectionString = config.GetConnectionString("DepotManagement");
if (!string.IsNullOrWhiteSpace(depotConnectionString)) {
  DepotManagementDbContext.ConnectionString = depotConnectionString;
}
string documentsDirectory = config.GetValue<string>("DepotManagement:DocumentsDirectory");
if (!string.IsNullOrWhiteSpace(documentsDirectory)) {
  DepotManagementModuleProvider.DocumentsDirectory = documentsDirectory;
}
string todoConnectionString = config.GetConnectionString("Todo");
if (!string.IsNullOrWhiteSpace(todoConnectionString)) {
  TodoDbContext.ConnectionString = todoConnectionString;
}

// same as the (internal) 'BffStartupArgs.CreateDefault': every resolver = null means auto-discovery
// (the parameterless constructor initializes them with dummies, which would disable discovery!)
BffStartupArgs bffArgs = new BffStartupArgs {
  BaseUrl = config.GetValue<string>("BaseUrl") ?? "/",
  PluginDir = config.GetValue<string>("PluginDir"),
  HtmlPageTitle = config.GetValue<string>("HtmlPageTitle") ?? "U-Shell Demo",
  PortfolioSecurityProviderResolver = null,
  TenancyProviderResolver = null,
  ProductDefinitionProviderResolver = null,
  FrontendRemoteModuleUrlsResolver = null,
  FrontendModuleProvidersResolver = null,
  BackendServiceProvidersResolver = null
};

UniversalBFF.Program.ConfigureServices(builder.Services, config, bffArgs);

WebApplication app = builder.Build();

app.UseDefaultFiles();

// the descriptions the designer edits, delivered as they are on the disk (see DescriptionsFolder)
string descriptionsFolder = Path.Combine(
  builder.Environment.ContentRootPath, config.GetValue<string>("Descriptions:Folder") ?? "Descriptions"
);
app.UseDescriptionsFolder(descriptionsFolder);

// the designer below /designer/, editing that folder (build: build-designer.ps1, see DesignerHosting)
string designerDist = Path.Combine(
  builder.Environment.ContentRootPath, config.GetValue<string>("Designer:DistFolder") ?? "designer-dist"
);
app.UseDesigner(descriptionsFolder, designerDist);

// look and page template of portfolios that are not in the folder (see PortfolioCiDescription)
app.UsePortfolioCiDescription(AppContext.BaseDirectory);

UniversalBFF.Program.RunApplication(app, config, app.Services, app.Environment, app.Lifetime);

app.Run();
