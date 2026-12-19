using System.Data.Fuse;
using System.Data.Fuse.Ef;
using System.Data.Fuse.Ef.InstanceManagement;
using System.Data.ModelDescription;
using System.Reflection;
using UniversalBFF;
using UShell.DemoApp.Todo.Model;
using UShell.DemoApp.Todo.Persistence;
using UShell.DemoApp.Todo.Services;

[assembly: AssemblyMetadata("SourceContext", "DemoApp.Todo")]

namespace UShell.DemoApp.Todo {

  /// <summary>
  /// A UniversalBFF module with an own React widget (not purely declarative):
  ///  * backend:  todo/api/v1/store/...      FUSE repository 'TodoItem' + schema provider
  ///              todo/api/v1/todo/...       UJMW service 'ITodoService' (summary, bulk actions)
  ///  * frontend: todo/module.json           commands, workspaces, use cases (custom widget + guifad)
  ///              todo/ui/**                 federated widget 'TodoWidget' (js/DemoApp.Todo)
  /// UniversalBFF discovers this class automatically (ComponentDiscovery), no registration in the host.
  /// </summary>
  public class TodoModuleProvider : IFrontendModuleProvider, IBackendServiceProvider {

    internal const string ModuleScopingKey = "todo";
    private const string EmbeddedNamespace = "UShell.DemoApp.Todo.webapp";

    public string ModuleKey => ModuleScopingKey;

    public string ModuleVersion => Assembly.GetExecutingAssembly().GetName().Version.ToString(3);

    #region " Backend "

    public void RegisterServices(IBackendServiceRegistrar registrar, BackendInitializationContext context) {

      TodoSeeder.MigrateAndSeed();

      registrar.RegisterUjmwServiceEndpoint<IRepository<TodoItem, int>>(
        ModuleScopingKey, "store/TodoItem",
        () => new EfRepository<TodoItem, int>(
          new ShortLivingDbContextInstanceProvider<TodoDbContext>(() => new TodoDbContext())
        )
      );
      registrar.RegisterUjmwServiceEndpoint<ITodoSchemaProvider>(
        ModuleScopingKey, "store", () => new TodoSchemaProvider()
      );

      registrar.RegisterUjmwServiceEndpoint<ITodoService>(
        ModuleScopingKey, "todo", () => new TodoService()
      );
    }

    private class TodoSchemaProvider : ITodoSchemaProvider {
      public SchemaRoot GetSchemaRoot() {
        return SchemaCache.GetSchemaRootForContext(typeof(TodoDbContext));
      }
    }

    #endregion

    #region " Frontend "

    public void RegisterModule(IFrontendModuleRegistrar registrar, FrontendInitializationContext context) {

      ModuleDescription moduleDesc = ModuleJsonLoader.LoadEmbedded(
        Assembly.GetExecutingAssembly(), $"{EmbeddedNamespace}.module.json", ModuleScopingKey
      );
      PrimaryUiTokenSourceBinder.BindDatastores(moduleDesc);
      // the widget calls 'ITodoService' itself and needs to know which token to send
      PrimaryUiTokenSourceBinder.BindUsecases(moduleDesc, "todo.TodoList");
      registrar.RegisterModule(moduleDesc);

      // serves the embedded files below 'todo/ui/' (and replaces '_PUBLIC_PATH_' in them)
      registrar.RegisterFrontendExtension(
        ModuleScopingKey, Assembly.GetExecutingAssembly(), $"{EmbeddedNamespace}.ui"
      );
    }

    #endregion

  }

}
