using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using UShell.DemoApp.DepotManagement.Model;

namespace UShell.DemoApp.DepotManagement.Persistence {

  public class DepotManagementDbContext : DbContext {

    /// <summary>
    /// LocalDB by default (visible in SQL Server Management Studio as '(localdb)\MSSQLLocalDB').
    /// Overridden by the host via configuration key 'ConnectionStrings:DepotManagement'.
    /// </summary>
    public static string ConnectionString { get; set; } =
      @"Server=(localdb)\MSSQLLocalDB;Database=UShellDemo.DepotManagement;Integrated Security=True;MultipleActiveResultSets=True;TrustServerCertificate=True";

    public DepotManagementDbContext() {
    }

    public DepotManagementDbContext(DbContextOptions<DepotManagementDbContext> options) : base(options) {
    }

    public DbSet<Nation> Nations { get; set; }
    public DbSet<Person> People { get; set; }
    public DbSet<Address> Addresses { get; set; }
    public DbSet<Account> Accounts { get; set; }
    public DbSet<CashTransaction> CashTransactions { get; set; }
    public DbSet<Fund> Funds { get; set; }
    public DbSet<Depot> Depots { get; set; }
    public DbSet<FundsTransaction> FundsTransactions { get; set; }
    public DbSet<InsuranceContract> InsuranceContracts { get; set; }
    public DbSet<InsurancePolicy> InsurancePolicies { get; set; }
    public DbSet<PersonDocument> PersonDocuments { get; set; }

    public override int SaveChanges(bool acceptAllChangesOnSuccess) {
      foreach (var entry in this.ChangeTracker.Entries<PersonDocument>()) {
        if (entry.State == EntityState.Added) {
          entry.Entity.UploadedAt = DateTime.UtcNow;
        }
      }
      return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) {
      if (!optionsBuilder.IsConfigured) {
        optionsBuilder.UseSqlServer(ConnectionString);
      }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder) {

      modelBuilder.Entity<Person>()
        .HasOne(p => p.Nationality).WithMany()
        .HasForeignKey(p => p.NationalityId)
        .OnDelete(DeleteBehavior.Restrict);

      modelBuilder.Entity<FundsTransaction>()
        .HasOne(t => t.Fund).WithMany()
        .HasForeignKey(t => t.FundId)
        .OnDelete(DeleteBehavior.Restrict);

      modelBuilder.Entity<InsuranceContract>()
        .Property(c => c.Id).ValueGeneratedNever();

      modelBuilder.Entity<CashTransaction>().Property(t => t.Amount).HasPrecision(18, 2);
      modelBuilder.Entity<FundsTransaction>().Property(t => t.Shares).HasPrecision(18, 4);
      modelBuilder.Entity<FundsTransaction>().Property(t => t.PricePerShare).HasPrecision(18, 4);
      modelBuilder.Entity<InsurancePolicy>().Property(p => p.SumInsured).HasPrecision(18, 2);
      modelBuilder.Entity<InsurancePolicy>().Property(p => p.MonthlyPremium).HasPrecision(18, 2);

      // the database does not keep the kind: without it the browser would take UTC as local time
      modelBuilder.Entity<PersonDocument>().Property(d => d.UploadedAt)
        .HasConversion(v => v, v => DateTime.SpecifyKind(v, DateTimeKind.Utc));

    }

  }

  /// <summary> used by 'dotnet ef migrations add ...' </summary>
  internal class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<DepotManagementDbContext> {
    public DepotManagementDbContext CreateDbContext(string[] args) {
      return new DepotManagementDbContext();
    }
  }

}
