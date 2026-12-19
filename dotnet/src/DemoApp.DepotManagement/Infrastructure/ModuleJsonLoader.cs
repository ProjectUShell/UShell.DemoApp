using Newtonsoft.Json.Linq;
using System.Reflection;

namespace UShell.DemoApp.DepotManagement {

  /// <summary>
  /// Loads the embedded 'module.json' and prepares it for being served by UniversalBFF.
  /// </summary>
  /// <remarks>
  /// WORKAROUND (same as in UniversalBFF.OobModules.UserManagement): every module currently has to
  /// do these two steps itself. They belong into UniversalBFF / UShell.PortfolioDescription:
  ///  1. 'ModuleDescription.FromEmbeddedResFile' deserializes with Newtonsoft, so untyped values become
  ///     'JToken's, which the System.Text.Json based hosting cannot serialize -> convert to plain objects.
  ///  2. Module-relative datastore URLs ('api/v1/...') do not resolve against the module in the shell
  ///     (UShell design debt DD-07) -> prefix them with the module scoping key here.
  /// </remarks>
  internal static class ModuleJsonLoader {

    public static ModuleDescription LoadEmbedded(Assembly assembly, string resourceName, string moduleScopingKey) {

      if (assembly.GetManifestResourceInfo(resourceName) == null) {
        throw new InvalidOperationException(
          $"Embedded resource '{resourceName}' not found. Available: {string.Join(", ", assembly.GetManifestResourceNames())}"
        );
      }

      ModuleDescription moduleDesc = ModuleDescription.FromEmbeddedResFile(resourceName, assembly);
      moduleDesc.ModuleScopingKey = moduleScopingKey;

      ConvertJTokensToPlainObjects(moduleDesc);
      ResolveRelativeDatastoreUrls(moduleDesc, moduleScopingKey);

      return moduleDesc;
    }

    private static void ResolveRelativeDatastoreUrls(ModuleDescription moduleDesc, string moduleScopingKey) {
      foreach (DatastoreDescription datastore in moduleDesc.Datastores ?? Enumerable.Empty<DatastoreDescription>()) {
        if (datastore.ProviderArguments is not IDictionary<string, object> providerArguments) {
          continue;
        }
        foreach (string urlArgumentName in new[] { "url", "entitySchemaUrl" }) {
          if (providerArguments.TryGetValue(urlArgumentName, out object rawUrl) && rawUrl is string url && IsModuleRelativeUrl(url)) {
            providerArguments[urlArgumentName] = $"{moduleScopingKey}/{url}";
          }
        }
      }
    }

    private static bool IsModuleRelativeUrl(string url) {
      return !string.IsNullOrWhiteSpace(url) && !url.StartsWith("/") && !url.Contains("://");
    }

    #region " JToken normalization "

    private static void ConvertJTokensToPlainObjects(ModuleDescription moduleDesc) {
      foreach (UsecaseDescription usecase in moduleDesc.Usecases ?? Enumerable.Empty<UsecaseDescription>()) {
        NormalizeDynamicParamObject(usecase.UnitOfWorkDefaults);
      }
      foreach (StaticUsecaseAssignment assignment in moduleDesc.StaticUsecaseAssignments ?? Enumerable.Empty<StaticUsecaseAssignment>()) {
        NormalizeDynamicParamObject(assignment.InitUnitOfWork);
      }
      foreach (CommandDescription command in moduleDesc.Commands ?? Enumerable.Empty<CommandDescription>()) {
        NormalizeDynamicParamObject(command.InitUnitOfWork);
      }
      foreach (DatastoreDescription datastore in moduleDesc.Datastores ?? Enumerable.Empty<DatastoreDescription>()) {
        datastore.ProviderArguments = ToPlainObject(datastore.ProviderArguments);
      }
      foreach (DatasourceDescription datasource in moduleDesc.Datasources ?? Enumerable.Empty<DatasourceDescription>()) {
        foreach (IDynamicParamObject providerArguments in datasource.ProviderArguments ?? Enumerable.Empty<IDynamicParamObject>()) {
          NormalizeDynamicParamObject(providerArguments);
        }
      }
    }

    private static void NormalizeDynamicParamObject(IDynamicParamObject dynamicParamObject) {
      if (dynamicParamObject == null) {
        return;
      }
      foreach (string key in dynamicParamObject.Keys.ToArray()) {
        dynamicParamObject[key] = ToPlainObject(dynamicParamObject[key]);
      }
    }

    private static object ToPlainObject(object value) {
      switch (value) {
        case JObject jObject:
          return jObject.Properties().ToDictionary(p => p.Name, p => ToPlainObject(p.Value));
        case JArray jArray:
          return jArray.Select(ToPlainObject).ToList();
        case JValue jValue:
          return jValue.Value;
        case JToken token:
          return token.ToString();
        default:
          return value;
      }
    }

    #endregion

  }

}
