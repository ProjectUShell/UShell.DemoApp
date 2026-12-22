using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

namespace UShell.DemoApp.Host {

  /// <summary>
  /// Delivers the descriptions of a folder (the one the designer edits) as they are on the disk, on
  /// every request - a file saved in the designer is used by the next request of the shell.
  /// <list type="bullet">
  ///   <item>'/{name}.portfolio.json': the portfolio of the folder with the sign-in the server adds (token
  ///   sources of the user management); module names of the file
  ///   ('depot') become the module routes of the server ('depot/module.json')</item>
  ///   <item>'/portfolioindex.json': all portfolios of the folder</item>
  ///   <item>other files of the folder: module descriptions ('*.module.json', '.../module.json'), CI
  ///   descriptions ('*.ci.json') and pictures, read-only</item>
  /// </list>
  /// </summary>
  /// <remarks>
  /// WORKAROUND: UniversalBFF reads the portfolio files once at the start from the output directory,
  /// takes over only title, logos, landing workspace and modules, delivers 'default' for every name
  /// and lists only one portfolio (UShell backlog B-12 to B-14). It needs a 'default.portfolio.json'
  /// in the output directory at the start: the build copies the portfolios of the folder there.
  /// </remarks>
  internal static class DescriptionsFolder {

    private const string PortfolioEnding = ".portfolio.json";

    private static readonly Regex _SafeSegment = new Regex(@"^[\w\-][\w.\- ]*$", RegexOptions.Compiled);

    private static readonly Dictionary<string, string> _ContentTypes = new(StringComparer.OrdinalIgnoreCase) {
      [".json"] = "application/json; charset=utf-8",
      [".png"] = "image/png",
      [".jpg"] = "image/jpeg",
      [".jpeg"] = "image/jpeg",
      [".gif"] = "image/gif",
      [".webp"] = "image/webp",
      [".svg"] = "image/svg+xml",
      [".ico"] = "image/x-icon"
    };

    /// <summary>
    /// has to be called before the pipeline of UniversalBFF is added
    /// </summary>
    public static void UseDescriptionsFolder(this WebApplication app, string folder) {
      string root = Path.GetFullPath(folder);
      Directory.CreateDirectory(root);
      DevLog($"Descriptions are delivered from '{root}'.");

      app.Use(async (HttpContext context, RequestDelegate next) => {
        if (!HttpMethods.IsGet(context.Request.Method) && !HttpMethods.IsHead(context.Request.Method)) {
          await next(context);
          return;
        }
        string requestPath = context.Request.Path.Value ?? string.Empty;

        if (string.Equals(requestPath, "/portfolioindex.json", StringComparison.OrdinalIgnoreCase)) {
          await WriteJson(context, PortfolioIndex(root));
          return;
        }

        string file = TryResolve(root, requestPath);
        if (file == null) {
          await next(context);
          return;
        }

        if (file.EndsWith(PortfolioEnding, StringComparison.OrdinalIgnoreCase)) {
          JsonObject portfolio = ReadObject(file);
          if (portfolio == null) {
            await WriteError(context, StatusCodes.Status500InternalServerError, $"'{Path.GetFileName(file)}' is no JSON object.");
            return;
          }
          JsonObject served = await AnswerOfServer(context, next);
          await WriteJson(context, Merge(served, portfolio));
          return;
        }

        context.Response.ContentType = _ContentTypes[Path.GetExtension(file)];
        context.Response.Headers.CacheControl = "no-cache";
        if (file.EndsWith(".svg", StringComparison.OrdinalIgnoreCase)) {
          context.Response.Headers.ContentSecurityPolicy = "default-src 'none'; style-src 'unsafe-inline'";
        }
        await context.Response.SendFileAsync(file);
      });
    }

    /// <summary>
    /// the file of the folder for a request path - null if there is none (or the path leaves the folder)
    /// </summary>
    internal static string TryResolve(string root, string requestPath) {
      string[] segments = requestPath.Trim('/').Split('/');
      if (segments.Length == 0 || segments.Length > 6 || segments.Any((s) => s == ".." || !_SafeSegment.IsMatch(s))) {
        return null;
      }
      if (!_ContentTypes.ContainsKey(Path.GetExtension(segments[^1]))) {
        return null;
      }
      string full = Path.GetFullPath(Path.Combine(root, Path.Combine(segments)));
      string rootWithSeparator = root.EndsWith(Path.DirectorySeparatorChar) ? root : root + Path.DirectorySeparatorChar;
      if (!full.StartsWith(rootWithSeparator, StringComparison.OrdinalIgnoreCase) || !File.Exists(full)) {
        return null;
      }
      return full;
    }

    /// <summary>
    /// the portfolios of the folder (only directly in it: the shell loads '/{name}.portfolio.json')
    /// </summary>
    internal static JsonArray PortfolioIndex(string root) {
      JsonArray index = new JsonArray();
      foreach (string file in Directory.EnumerateFiles(root, "*" + PortfolioEnding).OrderBy((f) => f, StringComparer.OrdinalIgnoreCase)) {
        string fileName = Path.GetFileName(file);
        JsonObject portfolio = ReadObject(file);
        string title = portfolio?["applicationTitle"]?.GetValueKind() == JsonValueKind.String
          ? portfolio["applicationTitle"].GetValue<string>()
          : null;
        JsonObject tags = new JsonObject();
        if (portfolio?["portfolioTags"] is JsonObject ownTags) {
          foreach (KeyValuePair<string, JsonNode> tag in ownTags) {
            if (tag.Value?.GetValueKind() == JsonValueKind.String) {
              tags[tag.Key] = tag.Value.GetValue<string>();
            }
          }
        }
        index.Add(new JsonObject {
          ["label"] = string.IsNullOrWhiteSpace(title) ? fileName[..^PortfolioEnding.Length] : title,
          ["portfolioUrl"] = fileName,
          ["tags"] = tags
        });
      }
      return index;
    }

    /// <summary>
    /// what the server adds to every portfolio: the sign-in (token sources of the user management)
    /// </summary>
    internal static readonly string[] AdditionsOfTheServer = {
      "primaryUiTokenSourceUid", "authenticatedAccess", "anonymousAccess", "authTokenConfigs"
    };

    /// <summary>
    /// the portfolio of the file with the sign-in of the server (the server delivers 'default' for every
    /// name, so nothing else of its answer is used); a property of the file wins
    /// </summary>
    internal static JsonObject Merge(JsonObject served, JsonObject portfolio) {
      JsonObject result = new JsonObject();
      foreach (string key in AdditionsOfTheServer) {
        if (served?[key] != null) {
          result[key] = served[key].DeepClone();
        }
      }
      foreach (KeyValuePair<string, JsonNode> property in portfolio) {
        result[property.Key] = property.Value?.DeepClone();
      }
      if (portfolio["moduleDescriptionUrls"] is JsonArray urls) {
        result["moduleDescriptionUrls"] = new JsonArray(
          urls.Select((u) => (JsonNode)JsonValue.Create(ModuleUrl(u?.GetValueKind() == JsonValueKind.String ? u.GetValue<string>() : null)))
            .Where((u) => u != null)
            .ToArray()
        );
      }
      return result;
    }

    /// <summary>
    /// a plain module name ('depot') is the module of that name on the server ('depot/module.json');
    /// files ('m/module.json', 'x.module.json') stay
    /// </summary>
    internal static string ModuleUrl(string url) {
      if (string.IsNullOrWhiteSpace(url)) {
        return null;
      }
      url = url.Trim();
      return Regex.IsMatch(url, @"^[\w.\-]+$") && !url.EndsWith(".json", StringComparison.OrdinalIgnoreCase)
        ? url + "/module.json"
        : url;
    }

    /// <summary>
    /// what UniversalBFF answers for the request (null if it delivers no portfolio for it)
    /// </summary>
    private static async Task<JsonObject> AnswerOfServer(HttpContext context, RequestDelegate next) {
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
      if (context.Response.StatusCode != StatusCodes.Status200OK) {
        return null;
      }
      try {
        return JsonNode.Parse(buffer.ToArray()) as JsonObject;
      }
      catch (JsonException) {
        return null;
      }
    }

    private static JsonObject ReadObject(string file) {
      try {
        return JsonNode.Parse(File.ReadAllText(file), documentOptions: new JsonDocumentOptions {
          CommentHandling = JsonCommentHandling.Skip,
          AllowTrailingCommas = true
        }) as JsonObject;
      }
      catch (JsonException) {
        return null;
      }
      catch (IOException) {
        return null;
      }
    }

    private static async Task WriteJson(HttpContext context, JsonNode json) {
      byte[] bytes = Encoding.UTF8.GetBytes(json.ToJsonString());
      context.Response.StatusCode = StatusCodes.Status200OK;
      context.Response.ContentType = "application/json; charset=utf-8";
      context.Response.Headers.CacheControl = "no-cache";
      context.Response.ContentLength = bytes.Length;
      if (!HttpMethods.IsHead(context.Request.Method)) {
        await context.Response.Body.WriteAsync(bytes);
      }
    }

    private static async Task WriteError(HttpContext context, int status, string message) {
      context.Response.StatusCode = status;
      context.Response.ContentType = "application/json; charset=utf-8";
      await context.Response.WriteAsync(new JsonObject { ["error"] = message }.ToJsonString());
    }

    private static void DevLog(string message) {
      Console.WriteLine("[DemoApp.Host] " + message);
    }

  }

}
