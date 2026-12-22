using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace UShell.DemoApp.Host {

  /// <summary>
  /// Hosts the U-Shell designer below '/designer/' with the file interface it uses (the same as the one
  /// of its dev server, ushell-designer/server/api.js), on the descriptions folder: what the designer
  /// saves, the shell of the demo uses at once (see DescriptionsFolder).
  /// <code>
  ///   GET    /designer/api/files                 list
  ///   GET    /designer/api/files/&lt;path&gt;          { path, content, version }
  ///   PUT    /designer/api/files/&lt;path&gt;          { content, version? } -> { path, version }   (no version: create)
  ///   POST   /designer/api/files/&lt;path&gt;?rename   { to } -> { path }
  ///   DELETE /designer/api/files/&lt;path&gt;          moves the file to '.trash'
  ///   GET    /designer/api/pictures/&lt;path&gt;       a picture of the folder, read only
  /// </code>
  /// The build of the designer comes from 'build-designer.ps1' (folder 'designer-dist', not in git).
  /// </summary>
  /// <remarks>
  /// Only for this machine, as the dev server of the designer: requests must come from the loopback
  /// address and name localhost as host; changes need the header 'X-UShell-Designer' (a foreign page
  /// cannot send it without a CORS preflight). A first try for the BFF (plan step Z4).
  /// </remarks>
  internal static class DesignerHosting {

    private const string BasePath = "/designer";
    private const int MaxBody = 5 * 1024 * 1024;
    private const int MaxDepth = 5;

    private static readonly HashSet<string> _SkippedFolders = new(StringComparer.OrdinalIgnoreCase) {
      "node_modules", "bin", "obj", ".git", ".vs", ".trash", "dist"
    };

    private static readonly Dictionary<string, string> _PictureTypes = new(StringComparer.OrdinalIgnoreCase) {
      [".png"] = "image/png",
      [".jpg"] = "image/jpeg",
      [".jpeg"] = "image/jpeg",
      [".gif"] = "image/gif",
      [".webp"] = "image/webp",
      [".svg"] = "image/svg+xml",
      [".ico"] = "image/x-icon"
    };

    private static readonly Dictionary<string, string> _StaticTypes = new(StringComparer.OrdinalIgnoreCase) {
      [".html"] = "text/html; charset=utf-8",
      [".js"] = "text/javascript; charset=utf-8",
      [".css"] = "text/css; charset=utf-8",
      [".json"] = "application/json; charset=utf-8",
      [".map"] = "application/json; charset=utf-8",
      [".txt"] = "text/plain; charset=utf-8",
      [".woff"] = "font/woff",
      [".woff2"] = "font/woff2",
      [".ttf"] = "font/ttf",
      [".png"] = "image/png",
      [".svg"] = "image/svg+xml",
      [".ico"] = "image/x-icon"
    };

    internal sealed class StoreException : Exception {
      public int Status { get; }
      public StoreException(int status, string message) : base(message) {
        this.Status = status;
      }
    }

    /// <summary>
    /// has to be called before the pipeline of UniversalBFF is added (its SPA fallback answers every path)
    /// </summary>
    public static void UseDesigner(this WebApplication app, string descriptionsFolder, string distFolder) {
      string root = Path.GetFullPath(descriptionsFolder);
      string dist = Path.GetFullPath(distFolder);
      Console.WriteLine($"[DemoApp.Host] Designer at {BasePath}/ (build: '{dist}', files: '{root}').");

      app.Use(async (HttpContext context, RequestDelegate next) => {
        string path = context.Request.Path.Value ?? string.Empty;
        if (!path.Equals(BasePath, StringComparison.OrdinalIgnoreCase) &&
            !path.StartsWith(BasePath + "/", StringComparison.OrdinalIgnoreCase)) {
          await next(context);
          return;
        }
        if (!IsLocal(context)) {
          await SendJson(context, StatusCodes.Status403Forbidden, new JsonObject { ["error"] = "Only for this machine." });
          return;
        }
        if (path.Equals(BasePath, StringComparison.OrdinalIgnoreCase)) {
          context.Response.Redirect(BasePath + "/" + context.Request.QueryString);
          return;
        }
        string rest = path.Substring(BasePath.Length + 1);
        if (rest.Equals("api/files", StringComparison.OrdinalIgnoreCase) ||
            rest.StartsWith("api/files/", StringComparison.OrdinalIgnoreCase) ||
            rest.StartsWith("api/pictures/", StringComparison.OrdinalIgnoreCase)) {
          await HandleApi(context, root, rest);
          return;
        }
        if (rest.StartsWith("api/", StringComparison.OrdinalIgnoreCase)) {
          await SendJson(context, StatusCodes.Status404NotFound, new JsonObject { ["error"] = "Unknown interface." });
          return;
        }
        await ServeBuild(context, dist, rest);
      });
    }

    private static bool IsLocal(HttpContext context) {
      IPAddress remote = context.Connection.RemoteIpAddress;
      string host = context.Request.Host.Host ?? string.Empty;
      bool localHost = host.Equals("localhost", StringComparison.OrdinalIgnoreCase) || host == "127.0.0.1" || host == "[::1]" || host == "::1";
      return localHost && (remote == null || IPAddress.IsLoopback(remote));
    }

    private static async Task ServeBuild(HttpContext context, string dist, string rest) {
      if (!Directory.Exists(dist) || !File.Exists(Path.Combine(dist, "index.html"))) {
        context.Response.StatusCode = StatusCodes.Status404NotFound;
        context.Response.ContentType = "text/plain; charset=utf-8";
        await context.Response.WriteAsync(
          "The designer is not built for the DemoApp yet: run build-designer.ps1 in the UShell.DemoApp folder."
        );
        return;
      }
      string file = null;
      if (rest.Length > 0 && !rest.Split('/').Any((s) => s == ".." || s.Length == 0)) {
        string candidate = Path.GetFullPath(Path.Combine(dist, rest.Replace('/', Path.DirectorySeparatorChar)));
        if (candidate.StartsWith(dist + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase) && File.Exists(candidate)) {
          file = candidate;
        }
      }
      // the page itself for every other path (the designer has no own routes, but a reload keeps working)
      file ??= Path.Combine(dist, "index.html");
      string type = _StaticTypes.TryGetValue(Path.GetExtension(file), out string t) ? t : "application/octet-stream";
      context.Response.ContentType = type;
      context.Response.Headers.CacheControl = file.EndsWith("index.html", StringComparison.OrdinalIgnoreCase) ? "no-cache" : "public, max-age=300";
      context.Response.Headers.XContentTypeOptions = "nosniff";
      await context.Response.SendFileAsync(file);
    }

    private static async Task HandleApi(HttpContext context, string root, string rest) {
      try {
        string method = context.Request.Method;
        if (rest.StartsWith("api/pictures/", StringComparison.OrdinalIgnoreCase)) {
          if (!HttpMethods.IsGet(method)) {
            throw new StoreException(405, "Not allowed.");
          }
          string picture = Resolve(root, Uri.UnescapeDataString(rest.Substring("api/pictures/".Length)), _PictureTypes.Keys.ToArray());
          if (!File.Exists(picture)) {
            throw new StoreException(404, "The picture does not exist.");
          }
          context.Response.ContentType = _PictureTypes[Path.GetExtension(picture)];
          context.Response.Headers.CacheControl = "no-store";
          context.Response.Headers.XContentTypeOptions = "nosniff";
          // an SVG opened on its own must not run scripts
          context.Response.Headers.ContentSecurityPolicy = "default-src 'none'; style-src 'unsafe-inline'";
          await context.Response.SendFileAsync(picture);
          return;
        }
        if (!HttpMethods.IsGet(method) && !context.Request.Headers.ContainsKey("X-UShell-Designer")) {
          throw new StoreException(403, "Changes need the header X-UShell-Designer.");
        }
        if (rest.Equals("api/files", StringComparison.OrdinalIgnoreCase)) {
          if (!HttpMethods.IsGet(method)) {
            throw new StoreException(405, "Not allowed.");
          }
          await SendJson(context, 200, new JsonObject { ["root"] = root, ["files"] = List(root) });
          return;
        }
        string relative = Uri.UnescapeDataString(rest.Substring("api/files/".Length));
        if (HttpMethods.IsGet(method)) {
          await SendJson(context, 200, Read(root, relative));
          return;
        }
        if (HttpMethods.IsPut(method)) {
          JsonObject body = await ReadBody(context);
          string content = body["content"]?.GetValueKind() == JsonValueKind.String ? body["content"].GetValue<string>() : null;
          string version = body["version"]?.GetValueKind() == JsonValueKind.String ? body["version"].GetValue<string>() : null;
          await SendJson(context, 200, Write(root, relative, content, version));
          return;
        }
        if (HttpMethods.IsPost(method) && context.Request.Query.ContainsKey("rename")) {
          JsonObject body = await ReadBody(context);
          string to = body["to"]?.GetValueKind() == JsonValueKind.String ? body["to"].GetValue<string>() : null;
          await SendJson(context, 200, Rename(root, relative, to));
          return;
        }
        if (HttpMethods.IsDelete(method)) {
          await SendJson(context, 200, Remove(root, relative));
          return;
        }
        throw new StoreException(405, "Not allowed.");
      }
      catch (StoreException ex) {
        await SendJson(context, ex.Status, new JsonObject { ["error"] = ex.Message });
      }
      catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException) {
        await SendJson(context, 500, new JsonObject { ["error"] = "The file could not be processed: " + ex.Message });
      }
    }

    // FILE STORE (same rules as ushell-designer/server/fileStore.js) ////////////////////////////////

    internal static string KindOf(string relative) {
      string name = relative.Split('/').Last();
      if (name.EndsWith(".portfolio.json", StringComparison.Ordinal)) return "portfolio";
      if (name.EndsWith(".ci.json", StringComparison.Ordinal)) return "ci";
      if (name == "module.json" || name.EndsWith(".module.json", StringComparison.Ordinal)) return "module";
      return "json";
    }

    /// <summary>
    /// version of a content: changes whenever the file changes (first 16 hex digits of the SHA-1)
    /// </summary>
    internal static string VersionOf(byte[] content) {
      return Convert.ToHexString(SHA1.HashData(content)).Substring(0, 16).ToLowerInvariant();
    }

    /// <summary>
    /// absolute path of a relative one; refuses everything outside the folder and other files than the given kinds
    /// </summary>
    internal static string Resolve(string root, string relative, string[] extensions = null) {
      extensions ??= new[] { ".json" };
      if (string.IsNullOrWhiteSpace(relative)) {
        throw new StoreException(400, "No path.");
      }
      string normalized = relative.Replace('\\', '/');
      string[] parts = normalized.Split('/');
      if (parts.Any((p) => p == ".." || p == "" || p == ".")) {
        throw new StoreException(400, "Invalid path.");
      }
      if (!extensions.Any((x) => normalized.EndsWith(x, StringComparison.OrdinalIgnoreCase))) {
        throw new StoreException(400, extensions.Length == 1 ? "Only .json files can be edited." : "Only pictures can be shown.");
      }
      if (parts.Any((p) => _SkippedFolders.Contains(p))) {
        throw new StoreException(400, "This folder cannot be edited.");
      }
      string full = Path.GetFullPath(Path.Combine(root, normalized.Replace('/', Path.DirectorySeparatorChar)));
      if (!full.StartsWith(root.TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase)) {
        throw new StoreException(400, "Invalid path.");
      }
      return full;
    }

    internal static JsonArray List(string root) {
      List<JsonObject> files = new List<JsonObject>();
      void Walk(string dir, string prefix, int depth) {
        if (depth > MaxDepth) {
          return;
        }
        foreach (FileSystemInfo entry in new DirectoryInfo(dir).EnumerateFileSystemInfos()) {
          if (entry.LinkTarget != null) {
            continue;
          }
          string relative = prefix + entry.Name;
          if (entry is DirectoryInfo) {
            if (!_SkippedFolders.Contains(entry.Name) && !entry.Name.StartsWith('.')) {
              Walk(entry.FullName, relative + "/", depth + 1);
            }
          }
          else if (entry is FileInfo file && file.Name.EndsWith(".json", StringComparison.OrdinalIgnoreCase)) {
            files.Add(new JsonObject {
              ["path"] = relative,
              ["kind"] = KindOf(relative),
              ["size"] = file.Length,
              ["modified"] = file.LastWriteTimeUtc.ToString("yyyy-MM-ddTHH:mm:ss.fffZ")
            });
          }
        }
      }
      if (Directory.Exists(root)) {
        Walk(root, "", 0);
      }
      return new JsonArray(files.OrderBy((f) => f["path"].GetValue<string>(), StringComparer.Ordinal).ToArray<JsonNode>());
    }

    internal static JsonObject Read(string root, string relative) {
      string full = Resolve(root, relative);
      if (!File.Exists(full)) {
        throw new StoreException(404, $"'{relative}' does not exist.");
      }
      byte[] content = File.ReadAllBytes(full);
      return new JsonObject {
        ["path"] = relative,
        ["content"] = new UTF8Encoding(false).GetString(content),
        ["version"] = VersionOf(content)
      };
    }

    /// <summary>
    /// Writes a file. version: the version that was read - when the file changed meanwhile, nothing is
    /// written (409). Without version the file must not exist yet (create).
    /// </summary>
    internal static JsonObject Write(string root, string relative, string content, string version) {
      string full = Resolve(root, relative);
      if (content == null) {
        throw new StoreException(400, "No content.");
      }
      bool exists = File.Exists(full);
      if (version == null) {
        if (exists) {
          throw new StoreException(409, $"'{relative}' exists already.");
        }
      }
      else {
        if (!exists) {
          throw new StoreException(409, $"'{relative}' was deleted meanwhile.");
        }
        if (VersionOf(File.ReadAllBytes(full)) != version) {
          throw new StoreException(409, $"'{relative}' was changed meanwhile.");
        }
      }
      Directory.CreateDirectory(Path.GetDirectoryName(full));
      byte[] bytes = new UTF8Encoding(false).GetBytes(content);
      // write next to it and replace: a crash never leaves half a file
      string temporary = full + "." + Environment.ProcessId + ".tmp";
      File.WriteAllBytes(temporary, bytes);
      try {
        File.Move(temporary, full, overwrite: true);
      }
      catch (IOException) {
        // another program (virus scanner, editor) holds the file open for a moment: write it directly
        File.WriteAllBytes(full, bytes);
        File.Delete(temporary);
      }
      return new JsonObject { ["path"] = relative, ["version"] = VersionOf(bytes) };
    }

    internal static JsonObject Rename(string root, string from, string to) {
      string source = Resolve(root, from);
      string target = Resolve(root, to);
      if (!File.Exists(source)) {
        throw new StoreException(404, $"'{from}' does not exist.");
      }
      if (File.Exists(target)) {
        throw new StoreException(409, $"'{to}' exists already.");
      }
      Directory.CreateDirectory(Path.GetDirectoryName(target));
      File.Move(source, target);
      return new JsonObject { ["path"] = to };
    }

    /// <summary>
    /// moves the file into '.trash' (nothing is deleted for good)
    /// </summary>
    internal static JsonObject Remove(string root, string relative) {
      string full = Resolve(root, relative);
      if (!File.Exists(full)) {
        throw new StoreException(404, $"'{relative}' does not exist.");
      }
      string trash = Path.Combine(root, ".trash");
      Directory.CreateDirectory(trash);
      string stamp = DateTime.UtcNow.ToString("yyyy-MM-ddTHH-mm-ss-fffZ");
      string target = Path.Combine(trash, stamp + "_" + relative.Replace('/', '_'));
      File.Move(full, target);
      return new JsonObject {
        ["path"] = relative,
        ["trash"] = Path.GetRelativePath(root, target).Replace('\\', '/')
      };
    }

    private static async Task<JsonObject> ReadBody(HttpContext context) {
      if (context.Request.ContentLength > MaxBody) {
        throw new StoreException(413, "The file is too large.");
      }
      using MemoryStream buffer = new MemoryStream();
      byte[] chunk = new byte[81920];
      int read;
      while ((read = await context.Request.Body.ReadAsync(chunk)) > 0) {
        if (buffer.Length + read > MaxBody) {
          throw new StoreException(413, "The file is too large.");
        }
        buffer.Write(chunk, 0, read);
      }
      if (buffer.Length == 0) {
        return new JsonObject();
      }
      try {
        return JsonNode.Parse(buffer.ToArray()) as JsonObject ?? throw new StoreException(400, "The request is not JSON.");
      }
      catch (JsonException) {
        throw new StoreException(400, "The request is not JSON.");
      }
    }

    private static async Task SendJson(HttpContext context, int status, JsonNode body) {
      byte[] bytes = Encoding.UTF8.GetBytes(body.ToJsonString());
      context.Response.StatusCode = status;
      context.Response.ContentType = "application/json; charset=utf-8";
      context.Response.Headers.CacheControl = "no-store";
      context.Response.ContentLength = bytes.Length;
      await context.Response.Body.WriteAsync(bytes);
    }

  }

}
