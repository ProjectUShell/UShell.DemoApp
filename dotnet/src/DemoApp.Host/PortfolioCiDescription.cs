using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace UShell.DemoApp.Host {

  /// <summary>
  /// WORKAROUND: UniversalBFF reads the '*.portfolio.json' files, but does not pass 'ciDescriptionUrl' on
  /// (its ProductDefinition has no field for it). This adds the value of the file to the answer and
  /// delivers the CI descriptions ('*.ci.json' next to the portfolio files).
  /// </summary>
  internal static class PortfolioCiDescription {

    private const string PortfolioEnding = ".portfolio.json";
    private const string CiEnding = ".ci.json";

    /// <summary>
    /// has to be called before the pipeline of UniversalBFF is added
    /// </summary>
    public static void UsePortfolioCiDescription(this WebApplication app, string directory) {
      app.Use(async (HttpContext context, RequestDelegate next) => {

        // only a file name directly below the root, no folders
        string fileName = context.Request.Path.Value?.TrimStart('/') ?? string.Empty;
        bool isGet = HttpMethods.IsGet(context.Request.Method) && fileName == Path.GetFileName(fileName);
        string filePath = isGet ? FindFile(directory, fileName) : null;

        if (filePath != null && fileName.EndsWith(CiEnding, StringComparison.OrdinalIgnoreCase)) {
          context.Response.ContentType = "application/json; charset=utf-8";
          context.Response.Headers.CacheControl = "no-cache";
          await context.Response.SendFileAsync(filePath);
          return;
        }

        string ciDescriptionUrl = null;
        if (filePath != null && fileName.EndsWith(PortfolioEnding, StringComparison.OrdinalIgnoreCase)) {
          ciDescriptionUrl = ReadCiDescriptionUrl(filePath);
        }
        if (string.IsNullOrWhiteSpace(ciDescriptionUrl)) {
          await next(context);
          return;
        }

        // the answer is needed as text: neither compressed nor 'not modified'
        context.Request.Headers.Remove("Accept-Encoding");
        context.Request.Headers.Remove("If-None-Match");
        context.Request.Headers.Remove("If-Modified-Since");
        Stream originalBody = context.Response.Body;
        using MemoryStream buffer = new MemoryStream();
        context.Response.Body = buffer;
        try {
          await next(context);
        }
        finally {
          context.Response.Body = originalBody;
        }
        byte[] answer = AddCiDescriptionUrl(buffer.ToArray(), context.Response.StatusCode, ciDescriptionUrl);
        if (context.Response.ContentLength.HasValue) {
          context.Response.ContentLength = answer.Length;
        }
        await originalBody.WriteAsync(answer);
      });
    }

    private static string FindFile(string directory, string fileName) {
      if (!fileName.EndsWith(CiEnding, StringComparison.OrdinalIgnoreCase) &&
          !fileName.EndsWith(PortfolioEnding, StringComparison.OrdinalIgnoreCase)) {
        return null;
      }
      // compared with the existing files, so the request never becomes a path
      return Directory.EnumerateFiles(directory, "*.json").FirstOrDefault(
        (f) => string.Equals(Path.GetFileName(f), fileName, StringComparison.OrdinalIgnoreCase)
      );
    }

    private static string ReadCiDescriptionUrl(string portfolioFile) {
      JsonObject portfolio = JsonNode.Parse(File.ReadAllText(portfolioFile)) as JsonObject;
      return portfolio?["ciDescriptionUrl"]?.GetValue<string>();
    }

    private static byte[] AddCiDescriptionUrl(byte[] answer, int statusCode, string ciDescriptionUrl) {
      if (statusCode != StatusCodes.Status200OK) {
        return answer;
      }
      try {
        if (JsonNode.Parse(answer) is JsonObject portfolio && portfolio["ciDescriptionUrl"] == null) {
          portfolio["ciDescriptionUrl"] = ciDescriptionUrl;
          return Encoding.UTF8.GetBytes(portfolio.ToJsonString());
        }
      }
      catch (JsonException) {
        // no portfolio
      }
      return answer;
    }

  }

}
