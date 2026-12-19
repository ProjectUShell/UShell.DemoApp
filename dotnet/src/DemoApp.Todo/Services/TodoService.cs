using Microsoft.EntityFrameworkCore;
using UShell.DemoApp.Todo.Persistence;

namespace UShell.DemoApp.Todo.Services {

  internal class TodoService : ITodoService {

    public TodoSummary GetSummary() {
      using (TodoDbContext db = new TodoDbContext()) {
        DateTime today = DateTime.Today;
        return new TodoSummary {
          Total = db.TodoItems.Count(),
          Open = db.TodoItems.Count(t => !t.Done),
          Done = db.TodoItems.Count(t => t.Done),
          Overdue = db.TodoItems.Count(t => !t.Done && t.DueDate != null && t.DueDate < today)
        };
      }
    }

    public int CompleteAll() {
      using (TodoDbContext db = new TodoDbContext()) {
        return db.TodoItems.Where(t => !t.Done).ExecuteUpdate(s => s.SetProperty(t => t.Done, true));
      }
    }

    public int DeleteCompleted() {
      using (TodoDbContext db = new TodoDbContext()) {
        return db.TodoItems.Where(t => t.Done).ExecuteDelete();
      }
    }

  }

}
