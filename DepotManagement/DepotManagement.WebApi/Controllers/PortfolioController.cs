using DepotManagement.PortfolioHandling;
using Microsoft.AspNetCore.Mvc;
using UShell;

namespace DepotManagement.WebApi.Controllers {

  [ApiController]
  public class PortfolioController : ControllerBase {

    private readonly ILogger<PortfolioController> _Logger;

    public PortfolioController(ILogger<PortfolioController> logger) {
      _Logger = logger;
    }

    [HttpGet()]
    [Route("Portfolio/{portfolioName}.json")]
    public ActionResult<PortfolioDescription> GetPortfolio([FromRoute] string portfolioName) {
      try {
       PortfolioDescription defaultPortfolio = PortfolioService.GetPortfolioDescription(portfolioName);
        return Ok(defaultPortfolio);
      } catch (Exception ex) {
        _Logger.LogCritical(ex, ex.Message);
        return null;
      }
    }

    [HttpGet()]
    [Route("Module/{moduleName}.json")]
    public ActionResult<ModuleDescription> GetModule([FromRoute] string moduleName) {
      try {
        return PortfolioService.GetModuleDescription(moduleName);
      } catch (Exception ex) {
        _Logger.LogCritical(ex, ex.Message);
        return null;
      }
    }

    [HttpGet()]
    [Route("Portfolio/PortfolioIndex.json")]
    public ActionResult<List<PortfolioEntry>> PortfolioIndex() {
      try {
        List<PortfolioEntry> list = new List<PortfolioEntry>();
        PortfolioEntry depotManager = new PortfolioEntry() {
          Label = "Depot Manager",
          PortfolioUrl = "DepotManager",
        };
        depotManager.Tags.Add("Category", "FUSE-FX");
        depotManager.Tags.Add("Product", "Depot Manager");
        list.Add(depotManager);
        PortfolioService.AppendPortfolioEntry(list, "default.portfolio", "Very awesome FUSE-FX Category2", "Depot Manager P2");
        PortfolioService.AppendPortfolioEntry(list, "default.portfolio", "Very awesome FUSE-FX Category1", "Depot Manager P1");
        PortfolioService.AppendPortfolioEntry(list, "default.portfolio", "Very awesome FUSE-FX Category3", "Depot Manager P3");
        PortfolioService.AppendPortfolioEntry(list, "default.portfolio", "Very awesome FUSE-FX Category4", "Depot Manager P4");
        PortfolioService.AppendPortfolioEntry(list, "default.portfolio", "Very awesome FUSE-FX Category5", "Depot Manager P5");
        PortfolioService.AppendPortfolioEntry(list, "default.portfolio", "Very awesome FUSE-FX Category6", "Depot Manager P6");
        PortfolioService.AppendPortfolioEntry(list, "default.portfolio", "Very awesome FUSE-FX Category7", "Depot Manager P7");
        PortfolioService.AppendPortfolioEntry(list, "default.portfolio", "Very awesome FUSE-FX Category8", "Depot Manager P8");
        PortfolioService.AppendPortfolioEntry(list, "default.portfolio", "Very awesome FUSE-FX Category9", "Depot Manager P9");
        PortfolioService.AppendPortfolioEntry(list, "default.portfolio", "Very awesome FUSE-FX Category10", "Depot Manager P10");
        PortfolioService.AppendPortfolioEntry(list, "default.portfolio", "Very awesome FUSE-FX Category11", "Depot Manager P11");
        PortfolioService.AppendPortfolioEntry(list, "default.portfolio", "Very awesome FUSE-FX Category12", "Depot Manager P12");
        PortfolioService.AppendPortfolioEntry(list, "default.portfolio", "Very awesome FUSE-FX Category13", "Depot Manager P13");
        PortfolioService.AppendPortfolioEntry(list, "default.portfolio", "Very awesome FUSE-FX Category14", "Depot Manager P14");
        PortfolioService.AppendPortfolioEntry(list, "default.portfolio", "Very awesome FUSE-FX Category15", "Depot Manager P15");
        return Ok(list);
      } catch (Exception ex) {
        _Logger.LogCritical(ex, ex.Message);
        return null;
      }
    }

  }
}