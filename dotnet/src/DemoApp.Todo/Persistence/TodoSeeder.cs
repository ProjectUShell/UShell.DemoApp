using Microsoft.EntityFrameworkCore;
using UShell.DemoApp.Todo.Model;

namespace UShell.DemoApp.Todo.Persistence {

  /// <summary>
  /// Migrates the database and adds a few demo items (only if it is empty).
  /// </summary>
  internal static class TodoSeeder {

    public static void MigrateAndSeed() {
      using (TodoDbContext db = new TodoDbContext()) {
        db.Database.Migrate();
        if (db.TodoItems.Any()) {
          return;
        }
        DateTime today = DateTime.Today;
        db.TodoItems.AddRange(
          new TodoItem { Title = "Review the payroll run", Priority = TodoPriority.High, DueDate = today.AddDays(1) },
          new TodoItem { Title = "Prepare the quarterly tax report", Priority = TodoPriority.High, DueDate = today.AddDays(-2), Notes = "VAT and wage tax" },
          new TodoItem { Title = "Update the depot master data", Priority = TodoPriority.Normal, DueDate = today.AddDays(7) },
          new TodoItem { Title = "Clean up old insurance offers", Priority = TodoPriority.Low },
          new TodoItem { Title = "Set up the demo environment", Priority = TodoPriority.Normal, Done = true }
        );
        db.SaveChanges();
      }
    }

  }

}
