using System.Collections.ObjectModel;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace AccountManagement.Model {

  [PrimaryIdentity("Id")]
  [UniquePropertyGroup("Id", "Id")]
  [PropertyGroup("Name", "FirstName", "LastName")]
  [PropertyGroup(nameof(NationalityId), nameof(NationalityId))]
  public class Person {

    [Setable(Setability.Never)]
    public int Id { get; set; }
    [Required, DefaultValue("First Name")]
    public string FirstName { get; set; } = string.Empty;
    [Required, DefaultValue("Last Name")]
    public string LastName { get; set; } = string.Empty;
    
    public DateTime DateOfBirth { get; set; } = DateTime.Now;

    [Required]
    public Guid NationalityId { get; set; }

    [Required]
    public long SomeUid { get; set; } = 0;

    [Required]
    public string PhoneNumber { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;

    [Dependent]
    public ObservableCollection<Address> Addresses { get; set; } = new ObservableCollection<Address>();

    [Lookup]
    public virtual Nation Nationality { get; set; } = null!;

    [Dependent]
    public ObservableCollection<Account> Accounts { get; set; } = new ObservableCollection<Account>();

    [Dependent]
    public ObservableCollection<InsuranceContract> InsuranceContracts { get; set; } = new ObservableCollection<InsuranceContract>();

    public override string ToString() {
      return $"{FirstName} {LastName}";
    }
  }
}
