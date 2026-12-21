using System.Reflection;
using UniversalBFF;

[assembly: AssemblyMetadata("SourceContext", "DemoApp.ComponentsShowcase")]

namespace UShell.DemoApp.ComponentsShowcase {

  /// <summary>
  /// A UniversalBFF module that only consists of a frontend bundle: the widgets of the web project
  /// 'js/DemoApp.ComponentsShowcase' (module federation) show all ushell-common-components.
  ///  * showcase/module.json   module description (commands, workspaces, use cases)
  ///  * showcase/ui/**         federated widgets (remoteEntry.js + chunks)
  /// UniversalBFF discovers this class automatically (ComponentDiscovery), no registration in the host.
  /// </summary>
  public class ComponentsShowcaseModuleProvider : IFrontendModuleProvider {

    internal const string ModuleScopingKey = "showcase";
    private const string EmbeddedNamespace = "UShell.DemoApp.ComponentsShowcase.webapp";

    public string ModuleKey => ModuleScopingKey;

    public string ModuleVersion => Assembly.GetExecutingAssembly().GetName().Version.ToString(3);

    public void RegisterModule(IFrontendModuleRegistrar registrar, FrontendInitializationContext context) {

      ModuleDescription moduleDesc = ModuleJsonLoader.LoadEmbedded(
        Assembly.GetExecutingAssembly(), $"{EmbeddedNamespace}.module.json", ModuleScopingKey
      );
      // this page calls a service of the depot module and needs to know which token to send
      PrimaryUiTokenSourceBinder.BindUsecases(moduleDesc, "showcase.DocumentsPage");
      registrar.RegisterModule(moduleDesc);

      // serves the embedded files below 'showcase/ui/' (and replaces '_PUBLIC_PATH_' in them)
      registrar.RegisterFrontendExtension(
        ModuleScopingKey, Assembly.GetExecutingAssembly(), $"{EmbeddedNamespace}.ui"
      );
    }

  }

}
