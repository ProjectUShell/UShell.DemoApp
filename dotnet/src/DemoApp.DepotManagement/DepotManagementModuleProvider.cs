using System.Data.Fuse;
using System.Data.Fuse.Ef;
using System.Data.Fuse.Ef.InstanceManagement;
using System.Data.ModelDescription;
using System.IO.Abstraction;
using System.Reflection;
using UniversalBFF;
using UShell.DemoApp.DepotManagement.Model;
using UShell.DemoApp.DepotManagement.Persistence;

[assembly: AssemblyMetadata("SourceContext", "DemoApp.DepotManagement")]

namespace UShell.DemoApp.DepotManagement {

  /// <summary>
  /// A complete UniversalBFF module WITHOUT any own frontend code:
  ///  * backend: one FUSE repository per entity (+ one schema provider) as UJMW endpoints
  ///      depot/api/v1/store/GetSchemaRoot
  ///      depot/api/v1/store/{EntityName}/{IRepository-Method}
  ///  * files: the contents of the documents as IAfsRepository (AbstractFileSystem)
  ///      depot/api/v1/files/{IAfsRepository-Method}
  ///  * frontend: an embedded 'module.json' that declares a 'fuse' datastore and uses the built-in
  ///    generic widget 'guifad' of the U-Shell (lists, editors, master-detail navigation).
  /// UniversalBFF discovers this class automatically (ComponentDiscovery), no registration in the host.
  /// </summary>
  public class DepotManagementModuleProvider : IFrontendModuleProvider, IBackendServiceProvider {

    internal const string ModuleScopingKey = "depot";
    internal const string StoreEndpointAlias = "store";

    /// <summary>
    /// Folder for the contents of the documents.
    /// Overridden by the host via configuration key 'DepotManagement:DocumentsDirectory'.
    /// </summary>
    public static string DocumentsDirectory { get; set; } = Path.Combine(
      Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "UShellDemo", "Documents"
    );

    public string ModuleKey => ModuleScopingKey;

    public string ModuleVersion => Assembly.GetExecutingAssembly().GetName().Version.ToString(3);

    #region " Backend "

    public void RegisterServices(IBackendServiceRegistrar registrar, BackendInitializationContext context) {

      DemoDataSeeder.MigrateAndSeed();

      RegisterRepository<Nation, int>(registrar);
      RegisterRepository<Person, int>(registrar);
      RegisterRepository<Address, int>(registrar);
      RegisterRepository<Account, int>(registrar);
      RegisterRepository<CashTransaction, int>(registrar);
      RegisterRepository<Fund, int>(registrar);
      RegisterRepository<Depot, int>(registrar);
      RegisterRepository<FundsTransaction, int>(registrar);
      RegisterRepository<InsuranceContract, Guid>(registrar);
      RegisterRepository<InsurancePolicy, int>(registrar);
      RegisterRepository<PersonDocument, int>(registrar);

      registrar.RegisterUjmwServiceEndpoint<IDepotSchemaProvider>(
        ModuleScopingKey, StoreEndpointAlias, () => new DepotSchemaProvider()
      );

      // one instance for all requests: it keeps the running uploads and downloads.
      // Like the repositories above it only checks the logon, not the access to a single file.
      Directory.CreateDirectory(DocumentsDirectory);
      IAfsRepository files = new DocumentFiles(DocumentsDirectory);
      registrar.RegisterUjmwServiceEndpoint<IAfsRepository>(ModuleScopingKey, "files", () => files);
    }

    private static void RegisterRepository<TEntity, TKey>(IBackendServiceRegistrar registrar) where TEntity : class {
      registrar.RegisterUjmwServiceEndpoint<IRepository<TEntity, TKey>>(
        ModuleScopingKey, $"{StoreEndpointAlias}/{typeof(TEntity).Name}",
        () => new EfRepository<TEntity, TKey>(CreateContextInstanceProvider())
      );
    }

    private static IDbContextInstanceProvider CreateContextInstanceProvider() {
      return new ShortLivingDbContextInstanceProvider<DepotManagementDbContext>(
        () => new DepotManagementDbContext()
      );
    }

    private class DepotSchemaProvider : IDepotSchemaProvider {
      public SchemaRoot GetSchemaRoot() {
        return SchemaCache.GetSchemaRootForContext(typeof(DepotManagementDbContext));
      }
    }

    #endregion

    #region " Frontend "

    public void RegisterModule(IFrontendModuleRegistrar registrar, FrontendInitializationContext context) {
      ModuleDescription moduleDesc = ModuleJsonLoader.LoadEmbedded(
        Assembly.GetExecutingAssembly(), "UShell.DemoApp.DepotManagement.module.json", ModuleScopingKey
      );
      PrimaryUiTokenSourceBinder.BindDatastores(moduleDesc);
      PrimaryUiTokenSourceBinder.BindServices(moduleDesc);
      registrar.RegisterModule(moduleDesc);
    }

    #endregion

  }

}
