using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using UShell.DemoApp.Todo.Model;

namespace UShell.DemoApp.Todo.Persistence {

  public class TodoDbContext : DbContext {

    /// <summary>
    /// LocalDB by default (visible in SQL Server Management Studio as '(localdb)\MSSQLLocalDB').
    /// Overridden by the host via configuration key 'ConnectionStrings:Todo'.
    /// </summary>
    public static string ConnectionString { get; set; } =
      @"Server=(localdb)\MSSQLLocalDB;Database=UShellDemo.Todo;Integrated Security=True;MultipleActiveResultSets=True;TrustServerCertificate=True";

    public TodoDbContext() {
    }

    public TodoDbContext(DbContextOptions<TodoDbContext> options) : base(options) {
    }

    public DbSet<TodoItem> TodoItems { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) {
      if (!optionsBuilder.IsConfigured) {
        optionsBuilder.UseSqlServer(ConnectionString);
      }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder) {
      modelBuilder.Entity<TodoItem>().Property(t => t.CreatedAt).HasDefaultValueSql("SYSUTCDATETIME()");
    }

  }

  /// <summary> used by 'dotnet ef migrations add ...' </summary>
  internal class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<TodoDbContext> {
    public TodoDbContext CreateDbContext(string[] args) {
      return new TodoDbContext();
    }
  }

}
