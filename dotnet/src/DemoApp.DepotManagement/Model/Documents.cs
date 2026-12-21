using System.ComponentModel.DataAnnotations;

namespace UShell.DemoApp.DepotManagement.Model {

  public enum DocumentCategory {
    Other = 0,
    Contract = 1,
    IdentityCard = 2,
    Correspondence = 3
  }

  /// <summary>
  /// Describes a document of a person. The content is a file of the IAfsRepository of this module
  /// (endpoint 'depot/api/v1/files'), addressed by <see cref="FileKey"/>.
  /// </summary>
  [PrimaryIdentity(nameof(Id))]
  [UniquePropertyGroup(nameof(Id), nameof(Id))]
  [PluralName("PersonDocuments")]
  public class PersonDocument {

    public int Id { get; set; }

    public int PersonId { get; set; }

    [Principal]
    public virtual Person Person { get; set; }

    [IdentityLabel, Required, MaxLength(250)]
    public string FileName { get; set; } = string.Empty;

    public DocumentCategory Category { get; set; }

    [Setable(Setability.OnCreation), MaxLength(150)]
    public string ContentType { get; set; } = string.Empty;

    [Setable(Setability.OnCreation)]
    public long FileSize { get; set; }

    /// <summary> set by the server (UTC) </summary>
    [Setable(Setability.OnCreation)]
    public DateTime UploadedAt { get; set; }

    /// <summary> key of the content within the IAfsRepository </summary>
    [Setable(Setability.OnCreation), SystemInternal, Required, MaxLength(400)]
    public string FileKey { get; set; } = string.Empty;

  }

}
