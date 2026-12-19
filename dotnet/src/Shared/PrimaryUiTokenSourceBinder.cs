using Composition.InstanceDiscovery;
using Logging.SmartStandards;
using UniversalBFF;

namespace UShell.DemoApp {

  /// <summary>
  /// Assigns the token source of the primary UI logon to all datastores of a module description that
  /// do not declare one, so that the shell sends the logon token with every FUSE call.
  /// </summary>
  /// <remarks>
  /// WORKAROUND: a third-party module currently has no official way to reference "the token of the
  /// primary UI logon". The token source id is generated at runtime by the security provider
  /// (UniversalBFF User Management seeds a random id), but UniversalBFF fails closed without a token.
  /// The intended solution is the datastore alias "primary UI token" (UShell backlog UB-25 /
  /// UniversalBFF decision D-17). Until then we ask the discovered 'IPortfolioSecurityProvider'
  /// (public contract) which of its token sources is available for the primary UI logon.
  /// </remarks>
  internal static class PrimaryUiTokenSourceBinder {

    public static void BindDatastores(ModuleDescription moduleDesc) {

      string tokenSourceId = TryResolvePrimaryUiTokenSourceId();
      if (tokenSourceId == null) {
        DevLogger.LogWarning(
          $"No primary UI token source available - the datastores of module '{moduleDesc.ModuleScopingKey}' will be called without token (and probably be rejected)."
        );
        return;
      }

      foreach (DatastoreDescription datastore in moduleDesc.Datastores ?? Enumerable.Empty<DatastoreDescription>()) {
        if (datastore.ProviderArguments is not IDictionary<string, object> providerArguments) {
          continue;
        }
        if (providerArguments.TryGetValue("tokenSourceUid", out object current) && !string.IsNullOrWhiteSpace(current as string)) {
          continue;
        }
        providerArguments["tokenSourceUid"] = tokenSourceId;
      }
    }

    /// <summary>
    /// Puts the token source id into the UnitOfWork defaults of the given use cases (key 'tokenSourceUid'),
    /// for widgets that call module services (UJMW) themselves via 'widgetHost.createServiceProxy'.
    /// </summary>
    /// <remarks>
    /// WORKAROUND: 'IWidgetHost.getServiceByName' is not implemented by the shell yet, so a widget has
    /// no other way to learn which token its service calls need.
    /// </remarks>
    public static void BindUsecases(ModuleDescription moduleDesc, params string[] usecaseKeys) {
      string tokenSourceId = TryResolvePrimaryUiTokenSourceId();
      if (tokenSourceId == null) {
        return;
      }
      foreach (UsecaseDescription usecase in moduleDesc.Usecases ?? Enumerable.Empty<UsecaseDescription>()) {
        if (usecaseKeys.Contains(usecase.UsecaseKey) && usecase.UnitOfWorkDefaults != null) {
          usecase.UnitOfWorkDefaults["tokenSourceUid"] = tokenSourceId;
        }
      }
    }

    private static string TryResolvePrimaryUiTokenSourceId() {
      try {
        IPortfolioSecurityProvider securityProvider = InstanceDiscoveryContext.Current?.GetInstance<IPortfolioSecurityProvider>(false);
        if (securityProvider == null) {
          return null;
        }
        string result = null;
        securityProvider.RegisterAuthTokenSources(
          string.Empty, Enumerable.Empty<KeyValuePair<string, string>>(),
          (authTokenSourceUid, cfg, availableForPrimaryUiLogon) => {
            if (availableForPrimaryUiLogon && result == null) {
              result = authTokenSourceUid;
            }
          }
        );
        return result;
      }
      catch (Exception ex) {
        DevLogger.LogError(ex);
        return null;
      }
    }

  }

}
