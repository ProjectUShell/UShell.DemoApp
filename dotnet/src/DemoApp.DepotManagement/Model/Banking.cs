using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;

namespace UShell.DemoApp.DepotManagement.Model {

  public enum TransactionKind {
    Deposit = 0,
    Withdrawal = 1
  }

  [PrimaryIdentity(nameof(Id))]
  [UniquePropertyGroup(nameof(Id), nameof(Id))]
  [PluralName("Accounts")]
  public class Account {

    public int Id { get; set; }

    public int PersonId { get; set; }

    [Principal]
    public virtual Person Person { get; set; }

    [IdentityLabel]
    public string Iban { get; set; } = string.Empty;

    public string Currency { get; set; } = "EUR";

    public DateTime OpenedOn { get; set; }

    [Dependent]
    public virtual ObservableCollection<CashTransaction> CashTransactions { get; set; } = new ObservableCollection<CashTransaction>();

  }

  [PrimaryIdentity(nameof(Id))]
  [UniquePropertyGroup(nameof(Id), nameof(Id))]
  [PluralName("CashTransactions")]
  public class CashTransaction {

    public int Id { get; set; }

    public int AccountId { get; set; }

    [Principal]
    public virtual Account Account { get; set; }

    [IdentityLabel]
    public DateTime BookingDate { get; set; }

    public TransactionKind Kind { get; set; }

    public decimal Amount { get; set; }

    public string Purpose { get; set; } = string.Empty;

    public string CounterpartyName { get; set; } = string.Empty;

    public string CounterpartyIban { get; set; } = string.Empty;

  }

}
