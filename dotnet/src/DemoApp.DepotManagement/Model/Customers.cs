using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;

namespace UShell.DemoApp.DepotManagement.Model {

  // The FUSE annotations ([PrimaryIdentity], [Principal], [Dependent], [Lookup], ...) describe the
  // entity graph. FUSE derives the SchemaRoot from them, and the U-Shell generic widgets (guifad)
  // use that schema to build lists, editors and master-detail navigation without any frontend code.

  [PrimaryIdentity(nameof(Id))]
  [UniquePropertyGroup(nameof(Id), nameof(Id))]
  [PluralName("Nations")]
  public class Nation {

    public int Id { get; set; }

    [IdentityLabel]
    public string Name { get; set; } = string.Empty;

    /// <summary> ISO 3166-1 alpha-2 </summary>
    public string IsoCode { get; set; } = string.Empty;

  }

  [PrimaryIdentity(nameof(Id))]
  [UniquePropertyGroup(nameof(Id), nameof(Id))]
  [PluralName("People")]
  public class Person {

    public int Id { get; set; }

    [IdentityLabel]
    public string LastName { get; set; } = string.Empty;

    [IdentityLabel]
    public string FirstName { get; set; } = string.Empty;

    public DateTime DateOfBirth { get; set; }

    public string Email { get; set; } = string.Empty;

    public string PhoneNumber { get; set; } = string.Empty;

    public int NationalityId { get; set; }

    [Lookup]
    public virtual Nation Nationality { get; set; }

    [Dependent]
    public virtual ObservableCollection<Address> Addresses { get; set; } = new ObservableCollection<Address>();

    [Dependent]
    public virtual ObservableCollection<Account> Accounts { get; set; } = new ObservableCollection<Account>();

    [Dependent]
    public virtual ObservableCollection<Depot> Depots { get; set; } = new ObservableCollection<Depot>();

    [Dependent]
    public virtual ObservableCollection<InsuranceContract> InsuranceContracts { get; set; } = new ObservableCollection<InsuranceContract>();

    [Dependent]
    public virtual ObservableCollection<PersonDocument> Documents { get; set; } = new ObservableCollection<PersonDocument>();

  }

  [PrimaryIdentity(nameof(Id))]
  [UniquePropertyGroup(nameof(Id), nameof(Id))]
  [PluralName("Addresses")]
  public class Address {

    public int Id { get; set; }

    public int PersonId { get; set; }

    [Principal]
    public virtual Person Person { get; set; }

    [IdentityLabel]
    public string Street { get; set; } = string.Empty;

    public string ZipCode { get; set; } = string.Empty;

    [IdentityLabel]
    public string City { get; set; } = string.Empty;

    public bool IsMainAddress { get; set; }

  }

}
