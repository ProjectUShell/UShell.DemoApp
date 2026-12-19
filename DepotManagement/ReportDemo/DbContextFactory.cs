using Microsoft.EntityFrameworkCore.Design;
using Microsoft.EntityFrameworkCore;
using ReportDemo.Persistence;

public class DbContextFactory : IDesignTimeDbContextFactory<ReportDbContext> {
  public ReportDbContext CreateDbContext(string[] args) {
    var optionsBuilder = new DbContextOptionsBuilder<ReportDbContext>();
    optionsBuilder.UseSqlServer("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=ReportDbContext;Integrated Security=True;Connect Timeout=30;Encrypt=False;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False");

    return new ReportDbContext(optionsBuilder.Options);
  }
}