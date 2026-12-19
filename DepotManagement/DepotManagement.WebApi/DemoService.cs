namespace DepotManagement.WebApi {

  public interface IDemoService {
    double Calculate(int a, int b);
  }

  public class DemoService : IDemoService {
    public double Calculate(int a, int b) {
      return Math.Pow(a, b);
    }
  }
}
