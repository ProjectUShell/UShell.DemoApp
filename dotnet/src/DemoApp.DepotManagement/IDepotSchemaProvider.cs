using System.Data.ModelDescription;

namespace UShell.DemoApp.DepotManagement {

  /// <summary>
  /// Same contract as FUSE 'ISchemaProvider', but a type of its own.
  /// </summary>
  /// <remarks>
  /// WORKAROUND: UniversalBFF registers every UJMW service as singleton BY CONTRACT TYPE, so all
  /// '{module}/api/v1/store/GetSchemaRoot' endpoints of the same interface answer with the schema of the
  /// module registered last. A module-specific interface avoids the collision (UniversalBFF proposal B-09).
  /// </remarks>
  public interface IDepotSchemaProvider {

    SchemaRoot GetSchemaRoot();

  }

}
