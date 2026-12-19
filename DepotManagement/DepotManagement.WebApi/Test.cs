namespace DepotManagement.WebApi {
  public interface ITestService {
    public void DoStuff(string person);
  }
  public interface ITestService1 {
    public void DoStuff();
  }

  public class MichaelTestService : ITestService1 {
    public void DoStuff() {
      Console.WriteLine("Michael does stuff");
    }
  }

  public class LauraTestService : ITestService1 {
    public void DoStuff() {
      Console.WriteLine("Laura does stuff");
    }
  }
}
