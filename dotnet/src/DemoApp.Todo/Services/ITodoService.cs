namespace UShell.DemoApp.Todo.Services {

  /// <summary>
  /// A module-specific (non CRUD) service, published as UJMW endpoint 'todo/api/v1/todo/{Method}'.
  /// UJMW calls are POSTs with the arguments as JSON properties; the answer is { "return": ..., "fault": ... }.
  /// </summary>
  public interface ITodoService {

    /// <summary> counters for the header of the todo list </summary>
    TodoSummary GetSummary();

    /// <summary> marks all open items as done and returns how many were changed </summary>
    int CompleteAll();

    /// <summary> deletes all done items and returns how many were deleted </summary>
    int DeleteCompleted();

  }

  public class TodoSummary {
    public int Total { get; set; }
    public int Open { get; set; }
    public int Done { get; set; }
    public int Overdue { get; set; }
  }

}
