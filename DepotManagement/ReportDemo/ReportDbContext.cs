using Microsoft.EntityFrameworkCore;
using ReportDemo;
using ReportDemo.Model;

namespace ReportDemo.Persistence {

  public class ReportDbContext : DbContext {
    public DbSet<Report> Reports { get; set; }

    public ReportDbContext(DbContextOptions<ReportDbContext> options) : base(options) {

    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) {
      base.OnConfiguring(optionsBuilder);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder) {
      base.OnModelCreating(modelBuilder);

      modelBuilder.Entity<Report>().ToTable("Reports");
      
    }
  }

}
