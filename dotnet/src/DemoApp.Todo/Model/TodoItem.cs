using System.ComponentModel.DataAnnotations;

namespace UShell.DemoApp.Todo.Model {

  public enum TodoPriority {
    Low = 1,
    Normal = 2,
    High = 3
  }

  [PrimaryIdentity(nameof(Id))]
  [UniquePropertyGroup(nameof(Id), nameof(Id))]
  [PluralName("TodoItems")]
  public class TodoItem {

    public int Id { get; set; }

    [IdentityLabel]
    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(2000)]
    public string Notes { get; set; } = string.Empty;

    public TodoPriority Priority { get; set; } = TodoPriority.Normal;

    public DateTime? DueDate { get; set; }

    public bool Done { get; set; }

    public DateTime CreatedAt { get; set; }

  }

}
