namespace ReportDemo.Model {
  
  public class Report {
    public int Id { get; set; }
    public string User { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;
    public string Application { get; set; } = string.Empty;
    public string Server { get; set; } = string.Empty;
    public DateTime ExecutionDate { get; set; }
    public float Duration { get; set; }

  }
}
