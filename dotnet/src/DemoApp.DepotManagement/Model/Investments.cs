using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;

namespace UShell.DemoApp.DepotManagement.Model {

  public enum FundsTransactionKind {
    Purchase = 0,
    Sale = 1,
    Distribution = 2
  }

  [PrimaryIdentity(nameof(Id))]
  [UniquePropertyGroup(nameof(Id), nameof(Id))]
  [PluralName("Funds")]
  public class Fund {

    public int Id { get; set; }

    [IdentityLabel]
    public string Name { get; set; } = string.Empty;

    public string Isin { get; set; } = string.Empty;

    public string Currency { get; set; } = "EUR";

  }

  [PrimaryIdentity(nameof(Id))]
  [UniquePropertyGroup(nameof(Id), nameof(Id))]
  [PluralName("Depots")]
  public class Depot {

    public int Id { get; set; }

    public int PersonId { get; set; }

    [Principal]
    public virtual Person Person { get; set; }

    [IdentityLabel]
    public string DepotNumber { get; set; } = string.Empty;

    public DateTime OpenedOn { get; set; }

    [Dependent]
    public virtual ObservableCollection<FundsTransaction> FundsTransactions { get; set; } = new ObservableCollection<FundsTransaction>();

  }

  [PrimaryIdentity(nameof(Id))]
  [UniquePropertyGroup(nameof(Id), nameof(Id))]
  [PluralName("FundsTransactions")]
  public class FundsTransaction {

    public int Id { get; set; }

    public int DepotId { get; set; }

    [Principal]
    public virtual Depot Depot { get; set; }

    public int FundId { get; set; }

    [Lookup]
    public virtual Fund Fund { get; set; }

    [IdentityLabel]
    public DateTime BookingDate { get; set; }

    public FundsTransactionKind Kind { get; set; }

    public decimal Shares { get; set; }

    public decimal PricePerShare { get; set; }

  }

  [PrimaryIdentity(nameof(Id))]
  [UniquePropertyGroup(nameof(Id), nameof(Id))]
  [PluralName("InsuranceContracts")]
  public class InsuranceContract {

    /// <summary> deliberately a Guid key (shows that FUSE/guifad are not limited to int keys) </summary>
    public Guid Id { get; set; } = Guid.NewGuid();

    public int PersonId { get; set; }

    [Principal]
    public virtual Person Person { get; set; }

    [IdentityLabel]
    public string ContractNumber { get; set; } = string.Empty;

    public string Product { get; set; } = string.Empty;

    public DateTime StartDate { get; set; }

    [Dependent]
    public virtual ObservableCollection<InsurancePolicy> Policies { get; set; } = new ObservableCollection<InsurancePolicy>();

  }

  [PrimaryIdentity(nameof(Id))]
  [UniquePropertyGroup(nameof(Id), nameof(Id))]
  [PluralName("InsurancePolicies")]
  public class InsurancePolicy {

    public int Id { get; set; }

    public Guid InsuranceContractId { get; set; }

    [Principal]
    public virtual InsuranceContract InsuranceContract { get; set; }

    [IdentityLabel]
    public string Coverage { get; set; } = string.Empty;

    public decimal SumInsured { get; set; }

    public decimal MonthlyPremium { get; set; }

  }

}
