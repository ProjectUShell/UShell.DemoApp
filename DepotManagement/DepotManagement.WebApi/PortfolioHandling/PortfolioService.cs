using CtExpert.Move2LayoutDescription;
using Security.AccessTokenHandling;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UShell;

namespace DepotManagement.PortfolioHandling {
  public class PortfolioService {

    private const string PrimaryTokenSourceUid = "902FB942-2F53-4CA3-96A7-88EEDCFA4E53";

    public static void AppendPortfolioEntry(List<PortfolioEntry> result, string url, string category, string product) {
      PortfolioEntry depotManager = new PortfolioEntry() {
        Label = url,
        PortfolioUrl = url,
      };
      depotManager.Tags.Add("Category", category);
      depotManager.Tags.Add("Product", product);
      result.Add(depotManager);
    }

    public static PortfolioDescription GetPortfolioDescription(string portfolioUrl) {
      if (portfolioUrl == "default.portfolio") {
        return GetPortfolioChoserPortfolio();
      }
      if (portfolioUrl == "DepotManager") {
        return GetDepotManagerPortfolio();
      }
      return null;
    }

    private static PortfolioDescription GetDepotManagerPortfolio() {
      PortfolioDescription result = new PortfolioDescription();
      result.ApplicationTitle = "DepotManager";
      result.ModuleDescriptionUrls = new string[] { "https://localhost:7288/Module/DepotManager.json" };
      //result.LandingWorkspaceName = "People";
      result.AnonymousAccess = new AnonymousAccessDescription() {
        AuthIndependentCommands = new string[] { "showPeople1", "showFonds1" }
      };
      result.PrimaryUiTokenSourceUid = PrimaryTokenSourceUid;
      result.AuthenticatedAccess = new AuthenticatedAccessDescription() {
        PrimaryUiTokenSources = new string[] { PrimaryTokenSourceUid }
      };
      result.AuthTokenConfigs = new Dictionary<string, AuthTokenConfig>{
        { PrimaryTokenSourceUid, new AuthTokenConfig() {
          AuthEndpointUrl = "https://accounts.google.com/o/oauth2/auth",
          ClientId = "776141787389-1iv3vc50uoamnfe8bkffjq3auii344i4.apps.googleusercontent.com",
          LocalLogonNameInputLabel = "Google",
          AuthEndpointRejectsIframe = true,
          Claims = new Dictionary<string, string> {
            { "_", "https://www.googleapis.com/auth/drive.metadata.readonly" },
          }
        }}
      };
      //result.ApplicationScope = new Dictionary<string, ApplicationScopeEntry>() {
      //  { "tenantId", new ApplicationScopeEntry() { Value="321" } },
      //  { "ProfileId", new ApplicationScopeEntry() {Value="321", IsVisible = true, Label="Current Profile", SwitchScopeCommand = "showDebug" }  }
      //};
      result.ApplicationScope = new ApplicationScopeEntry[] {
        new ApplicationScopeEntry() { Name = "tenantId", Label="tenantId", InitialValue = "321"},
        new ApplicationScopeEntry() { Name = "ProfileId", Label="ProfileId", InitialValue = "321", SwitchScopeCommand = "showDebug"},
      };

      return result;
    }

    private static PortfolioDescription GetPortfolioChoserPortfolio() {
      PortfolioDescription result = new PortfolioDescription();
      result.ApplicationTitle = "Portfolio Choser";
      result.ModuleDescriptionUrls = new string[] { "https://localhost:7288/Module/PortfolioChoser.json" };
      result.LandingWorkspaceName = "PortfolioChoser";
      return result;
    }

    public static ModuleDescription GetModuleDescription(string moduleUrl) {
      if (moduleUrl == "PortfolioChoser") {
        return GetPortfolioChoserModule();
      }
      if (moduleUrl == "DepotManager") {
        return GetDepotManagerModule();
      }
      return null;
    }

    public static ModuleDescription GetDepotManagerModule() {
      ModuleDescription result = new ModuleDescription();
      result.ModuleTitle = "Depot Manager";
      result.ModuleUid = "902FB942-2F53-4CA3-96A7-88EEDCFA4E53";

      result.Workspaces = new List<WorkspaceDescription>();
      result.Usecases = new List<UsecaseDescription>();
      result.Commands = new List<CommandDescription>();
      result.StaticUsecaseAssignments = new List<StaticUsecaseAssignment>();

      result.Workspaces.Add(
        new WorkspaceDescription() {
          WorkspaceKey = "People"
        }
      );
      result.Workspaces.Add(
        new WorkspaceDescription() {
          WorkspaceKey = "Fonds"
        }
      );
      result.Workspaces.Add(
        new WorkspaceDescription() {
          WorkspaceKey = "Debug"
        }
      );

      result.Usecases.Add(
        new UsecaseDescription() {
          UsecaseKey = "Debug",
          WidgetClass = "debug",
          IconName = "modal",
          Title = "Debug",
          SingletonActionkey = "Debug",
          UnitOfWorkDefaults = new IDynamicParamObject {
            { "entityName", "Person" },
            {"mapDynamic", new IDynamicParamObject() {
              { "use", "commandArgs://record" },
              { "for", "record"}
            } },
            { "layoutDescription", new LayoutDescription() {
            EntityLayouts = new EntityLayout[] {
              new EntityLayout() {
                EntityName = "Person",
                DisplayLabel = "Person",
                DisplayLabelPlural = "People",
                IdentityLabelPattern = "Person {0}",
                IsBlEntrypoint = true,
                Partitions = new LayoutPartition[] { },
                FieldLayouts = new FieldLayout[] {
                  new FieldLayout() { DisplayLabel = "Insurance Contracts", FieldName = "PersonId"} 
                },
                //TableFields = new string[] { "ResearchStudyUid", "DisplayLabel" },
                DislpayRemainingFields = true
              }
            }
          } }
          }
        }
      );

      result.Usecases.Add(
        new UsecaseDescription() {
          UsecaseKey = "Person",
          WidgetClass = "guifad",
          Title = "Person {record.Id}",
          SingletonActionkey = "PersonGuifad",
          UnitOfWorkDefaults = new IDynamicParamObject {
            { "entityName", "Person" },
            {"mapDynamic", new IDynamicParamObject() {
              { "use", "commandArgs://record" },
              { "for", "record"}
            } }
          }
        }
      );

      result.Usecases.Add(
        new UsecaseDescription() {
          UsecaseKey = "PersonList",
          WidgetClass = "guifad",
          Title = "PersonList",
          SingletonActionkey = "PersonList",
          UnitOfWorkDefaults = new IDynamicParamObject {
            { "entityName", "Person" }
          }
        }
      );

      result.Usecases.Add(
        new UsecaseDescription() {
          UsecaseKey = "FondsGuifad",
          WidgetClass = "guifad",
          Title = "Fonds",
          SingletonActionkey = "FondsGuifad",
          UnitOfWorkDefaults = new IDynamicParamObject {
            { "entityName", "Fund" }
          }
        }
      );

      result.Commands.Add(
        new CommandDescription() {
          UniqueCommandKey = "showPeople123",
          Label = "People",
          CommandType = "activate-workspace",
          TargetWorkspacePath = "Admin\\People",
          MenuFolder = "Admin",
          TargetWorkspaceKey = "People",
          IconKey = "fa-solid fa-heart",
          TargetUsecaseKey = ""
        }
      );

      result.Commands.Add(
        new CommandDescription() {
          UniqueCommandKey = "switchProfile",
          Label = "Switch Profile",
          CommandType = "switch-scope",
          TargetWorkspacePath = "Admin\\People",
          MenuFolder = "",          
          IconKey = "fa-solid fa-heart",
          MenuOwnerUsecaseKey = "Debug",
          TargetScopeKey = "ProfileId",
          TargetScopeValue = "unitOfWork://selectedItem",
        }
      );

      result.Commands.Add(
        new CommandDescription() {
          UniqueCommandKey = "showPerson",
          Label = "People",
          CommandType = "start-usecase",
          TargetWorkspacePath = "Admin\\People",
          MenuFolder = "",
          TargetWorkspaceKey = "People",
          IconKey = "fa-solid fa-heart",
          TargetUsecaseKey = "Person",
          InitUnitOfWork = new IDynamicParamObject {
            {"mapDynamic", new IDynamicParamObject[] {
              new IDynamicParamObject() { { "use", "commandArgs://record" }, { "for", "record"} },
            } }
          }
        }
      );

      result.Commands.Add(
        new CommandDescription() {
          UniqueCommandKey = "showFonds",
          Label = "Fonds",
          CommandType = "activate-workspace",
          TargetWorkspacePath = "Admin\\Fonds",
          MenuFolder = "Admin",
          TargetWorkspaceKey = "Fonds",
          IconKey = "fa-solid fa-heart",
          TargetUsecaseKey = ""
        }
      );

      result.Commands.Add(
        new CommandDescription() {
          UniqueCommandKey = "showDebug",
          Label = "Debug",
          CommandType = "start-usecase",
          TargetWorkspacePath = "Admin\\Fonds",
          MenuFolder = "",
          TargetWorkspaceKey = "Debug",
          IconKey = "fa-solid fa-heart",
          TargetUsecaseKey = "Debug",
        }
      );

      result.Commands.Add(
        new CommandDescription() {
          UniqueCommandKey = "Logout",
          MenuFolder = "TopBar",
          IconKey = "Power",
          CommandType = "navigate",
          RouterLink = "/"
        }
      );

      result.StaticUsecaseAssignments.Add(
        new StaticUsecaseAssignment() {
          UsecaseKey = "PersonList",
          TargetWorkspaceKey = "People"
        }
      );

      result.StaticUsecaseAssignments.Add(
        new StaticUsecaseAssignment() {
          UsecaseKey = "FondsGuifad",
          TargetWorkspaceKey = "Fonds"
        }
      );

      result.Datastores = new List<DatastoreDescription>();
      result.Datastores.Add(
        new DatastoreDescription() {
          Key = "AccountManagementStore",
          ProviderArguments = new Dictionary<string, object>() {
            { "url", "https://localhost:7288/AccountManagement/" },
            { "routePattern", "body" },
            { "tokenSourceUid", PrimaryTokenSourceUid },
            { "getSchemaMethod", "GetSchemaRoot" },
            { "additionalBodyArgs", new Dictionary<string, object>() {
              { "mapDynamic", new List<object>() { new { use = "applicationScope://tenantId", @for = "tenantId" } } }
            } },
            {
              "additionalHeaderArgs", new Dictionary<string, object>() {
                { "CCLFlow",
                  new Dictionary<string, object>() {
                    { "mapDynamic", new List<object>() {
                      new { use = "applicationScope://tenantId", @for = "profileId" } }
                    }
                  }
                },
                { "mapDynamic", new List<object>() {
                  new { use = "applicationScope://tenantId", @for = "profileId" } }
                }
              }
            }
          },
          ProviderClass = "fuse",
        }
      );
      result.Datastores.Add(
        new DatastoreDescription() {
          Key = "FundsManagementStore",
          ProviderArguments = new Dictionary<string, string>() {
            { "url", "https://localhost:7288/FundsManagement/" },
            { "routePattern", "route" },
            { "tokenSourceUid", PrimaryTokenSourceUid }
          },
          ProviderClass = "fuse",
        }
      );
      return result;
    }

    public static ModuleDescription GetPortfolioChoserModule() {
      ModuleDescription result = new ModuleDescription();
      result.ModuleTitle = "Portfolio Chooser";
      result.ModuleUid = "745C55BD-B3D6-4024-8445-9582F538A313";

      result.Workspaces = new List<WorkspaceDescription>();
      result.Usecases = new List<UsecaseDescription>();
      result.Commands = new List<CommandDescription>();
      result.StaticUsecaseAssignments = new List<StaticUsecaseAssignment>();

      result.Workspaces.Add(
        new WorkspaceDescription() {
          WorkspaceKey = "PortfolioChoser"
        }
      );

      result.Usecases.Add(
        new UsecaseDescription() {
          UsecaseKey = "PortfolioChoser",
          WidgetClass = "portfolioChooser",
          Title = "Portfolio Chooser",
          SingletonActionkey = "portfolioChooser",
        }
      );

      result.AddUsecaseToWorkspaceWithCommand("uc1", "ws1", "test", (uc, ws, c) => {
        uc.SetRemoteWidget("testScope", "testModule", "ui/remoteEntry.js");
      });

      result.StaticUsecaseAssignments.Add(
        new StaticUsecaseAssignment() {
          UsecaseKey = "PortfolioChoser",
          TargetWorkspaceKey = "PortfolioChoser"
        }
      );

      return result;
    }

  }
}
