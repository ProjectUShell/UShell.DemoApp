using Microsoft.EntityFrameworkCore;
using UShell.DemoApp.DepotManagement.Model;

namespace UShell.DemoApp.DepotManagement.Persistence {

  /// <summary>
  /// Migrates the database and fills it with deterministic demo data (only if it is empty).
  /// </summary>
  internal static class DemoDataSeeder {

    public static void MigrateAndSeed() {
      using (DepotManagementDbContext db = new DepotManagementDbContext()) {
        db.Database.Migrate();
        if (db.Nations.Any()) {
          return;
        }
        Seed(db);
      }
    }

    private static void Seed(DepotManagementDbContext db) {

      Random rnd = new Random(4711); //deterministic

      Nation[] nations = new[] {
        new Nation { Name = "Germany", IsoCode = "DE" },
        new Nation { Name = "Austria", IsoCode = "AT" },
        new Nation { Name = "Switzerland", IsoCode = "CH" },
        new Nation { Name = "France", IsoCode = "FR" },
        new Nation { Name = "Netherlands", IsoCode = "NL" }
      };
      db.Nations.AddRange(nations);

      Fund[] funds = new[] {
        new Fund { Name = "World Equity Index", Isin = "IE00B4L5Y983" },
        new Fund { Name = "Euro Government Bonds", Isin = "LU0290355717" },
        new Fund { Name = "Emerging Markets", Isin = "IE00BKM4GZ66" },
        new Fund { Name = "Global Real Estate", Isin = "DE000A0Q4R85" },
        new Fund { Name = "Sustainable Leaders", Isin = "LU1861134382" }
      };
      db.Funds.AddRange(funds);

      string[] firstNames = { "Anna", "Ben", "Clara", "David", "Emma", "Felix", "Greta", "Hannes", "Ida", "Jonas",
                              "Klara", "Lukas", "Mia", "Noah", "Olivia", "Paul", "Rosa", "Simon", "Theresa", "Vincent" };
      string[] lastNames = { "Müller", "Schmidt", "Schneider", "Fischer", "Weber", "Meyer", "Wagner", "Becker", "Hoffmann", "Koch" };
      string[] streets = { "Hauptstraße", "Bahnhofstraße", "Gartenweg", "Lindenallee", "Schillerstraße", "Goethestraße" };
      (string Zip, string City)[] cities = { ("10115", "Berlin"), ("80331", "München"), ("50667", "Köln"),
                                             ("20095", "Hamburg"), ("60311", "Frankfurt am Main"), ("70173", "Stuttgart") };
      string[] coverages = { "Liability", "Household", "Disability", "Term Life", "Legal Protection" };

      for (int i = 0; i < 40; i++) {

        Person person = new Person {
          FirstName = firstNames[i % firstNames.Length],
          LastName = lastNames[(i * 7) % lastNames.Length],
          DateOfBirth = new DateTime(1950, 1, 1).AddDays(rnd.Next(0, 365 * 50)),
          Nationality = nations[i % 7 == 0 ? 1 + (i % (nations.Length - 1)) : 0]
        };
        person.Email = $"{person.FirstName}.{person.LastName}{i}@example.com".ToLowerInvariant()
          .Replace("ü", "ue").Replace("ö", "oe").Replace("ä", "ae");
        person.PhoneNumber = $"+49 {150 + rnd.Next(0, 30)} {rnd.Next(1000000, 9999999)}";

        var city = cities[rnd.Next(cities.Length)];
        person.Addresses.Add(new Address {
          Street = $"{streets[rnd.Next(streets.Length)]} {rnd.Next(1, 120)}",
          ZipCode = city.Zip, City = city.City, IsMainAddress = true
        });

        Account account = new Account {
          Iban = $"DE{rnd.Next(10, 99)} 1001 0010 {rnd.Next(1000, 9999)} {rnd.Next(1000, 9999)} {rnd.Next(10, 99)}",
          OpenedOn = DateTime.Today.AddDays(-rnd.Next(200, 4000))
        };
        for (int t = 0; t < 12; t++) {
          bool deposit = rnd.NextDouble() > 0.4;
          account.CashTransactions.Add(new CashTransaction {
            BookingDate = DateTime.Today.AddDays(-rnd.Next(1, 365)),
            Kind = deposit ? TransactionKind.Deposit : TransactionKind.Withdrawal,
            Amount = Math.Round((decimal)(rnd.NextDouble() * (deposit ? 3000 : 800)) + 10, 2),
            Purpose = deposit ? "Salary" : "Card payment",
            CounterpartyName = deposit ? "Example Employer GmbH" : "Example Store",
            CounterpartyIban = $"DE{rnd.Next(10, 99)} 5005 0000 {rnd.Next(1000, 9999)} {rnd.Next(1000, 9999)} {rnd.Next(10, 99)}"
          });
        }
        person.Accounts.Add(account);

        if (i % 3 != 2) {
          Depot depot = new Depot {
            DepotNumber = $"DP-{100000 + i * 37}",
            OpenedOn = account.OpenedOn.AddDays(rnd.Next(10, 200))
          };
          for (int t = 0; t < 6; t++) {
            depot.FundsTransactions.Add(new FundsTransaction {
              Fund = funds[rnd.Next(funds.Length)],
              BookingDate = DateTime.Today.AddDays(-rnd.Next(1, 700)),
              Kind = t == 5 ? FundsTransactionKind.Sale : FundsTransactionKind.Purchase,
              Shares = Math.Round((decimal)(rnd.NextDouble() * 50) + 1, 4),
              PricePerShare = Math.Round((decimal)(rnd.NextDouble() * 150) + 20, 4)
            });
          }
          person.Depots.Add(depot);
        }

        if (i % 2 == 0) {
          InsuranceContract contract = new InsuranceContract {
            ContractNumber = $"IC-{2024}-{1000 + i}",
            Product = "Private Protection Plan",
            StartDate = DateTime.Today.AddDays(-rnd.Next(30, 2000))
          };
          for (int p = 0; p < 1 + (i % 3); p++) {
            contract.Policies.Add(new InsurancePolicy {
              Coverage = coverages[(i + p) % coverages.Length],
              SumInsured = 10000m * rnd.Next(1, 100),
              MonthlyPremium = Math.Round((decimal)(rnd.NextDouble() * 80) + 5, 2)
            });
          }
          person.InsuranceContracts.Add(contract);
        }

        db.People.Add(person);
      }

      db.SaveChanges();
    }

  }

}
