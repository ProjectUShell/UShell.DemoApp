using System.ComponentModel.DataAnnotations;

namespace AccountManagement.Model {

  [PrimaryIdentity("Uid")]
  [UniquePropertyGroup("Uid", "Uid")]
  public class Nation {

    [Setable(Setability.OnCreation), Required]
    public Guid Uid { get; set; }

    [Required, IdentityLabel]
    public string Name { get; set; } = string.Empty;

    public override string ToString() {
      return this.Name;
    }
  }
}