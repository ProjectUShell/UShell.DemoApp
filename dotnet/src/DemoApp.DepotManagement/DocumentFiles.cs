using System.Collections.Concurrent;
using System.IO.Abstraction;

namespace UShell.DemoApp.DepotManagement {

  /// <summary>
  /// The folder with the contents of the documents, with the rules of this module: the checks of the
  /// frontend are comfort only, everybody with a token can call the endpoint directly.
  /// The interface is implemented again for the operations that need a check, everything else is
  /// inherited. Another storage (FTP, OneDrive, ...) only needs another base class.
  /// </summary>
  public class DocumentFiles : AfsLocalRepository, IAfsRepository {

    internal const long MaxFileSize = 25 * 1024 * 1024;

    private static readonly HashSet<string> _AllowedExtensions = new HashSet<string>(StringComparer.OrdinalIgnoreCase) {
      ".pdf", ".png", ".jpg", ".jpeg", ".gif", ".webp", ".txt", ".csv", ".docx", ".xlsx"
    };

    /// <summary> bytes received so far and the file, by the current one-time password </summary>
    private readonly ConcurrentDictionary<string, (string FileKey, long Bytes)> _Uploads = new();

    public DocumentFiles(string rootDir) : base(rootDir) {
    }

    private static bool IsAllowed(string fileName) {
      return !string.IsNullOrWhiteSpace(fileName) && _AllowedExtensions.Contains(Path.GetExtension(fileName));
    }

    public new bool TryBeginCreateNewFile(
      Dictionary<string, string> attributeValues, string contentType,
      out string contentPushOtp, out string intendedFileKeyOnSuccess
    ) {

      contentPushOtp = null;
      intendedFileKeyOnSuccess = null;

      if (attributeValues == null || !attributeValues.TryGetValue(AfsWellknownAttributeNames.FileName, out string fileName) || !IsAllowed(fileName)) {
        return false;
      }

      // this attribute would win over the checked name
      attributeValues.Remove(AfsWellknownAttributeNames.FileFullName);

      if (!base.TryBeginCreateNewFile(attributeValues, contentType, out contentPushOtp, out intendedFileKeyOnSuccess)) {
        return false;
      }

      _Uploads[contentPushOtp] = (intendedFileKeyOnSuccess, 0);
      return true;
    }

    public new bool TryPushFileContent(ref string contentPushOtp, byte[] content, bool willContinuePush) {

      if (contentPushOtp == null || !_Uploads.TryRemove(contentPushOtp, out var upload)) {
        return false;
      }

      long bytes = upload.Bytes + (content?.Length ?? 0);
      if (bytes > MaxFileSize) {
        base.ContentOperationComplete(contentPushOtp);
        base.TryDeleteFile(upload.FileKey);
        return false;
      }

      bool success = base.TryPushFileContent(ref contentPushOtp, content, willContinuePush);
      if (success && willContinuePush) {
        _Uploads[contentPushOtp] = (upload.FileKey, bytes);
      }

      return success;
    }

    public new void ContentOperationComplete(string contentPushOrPullOtp) {
      if (contentPushOrPullOtp != null) {
        _Uploads.TryRemove(contentPushOrPullOtp, out _);
      }
      base.ContentOperationComplete(contentPushOrPullOtp);
    }

    // contents of documents never change: a new version is a new document

    public new bool TryBeginOverwriteFile(string fileKey, string contentType, out string contentPushOtp) {
      contentPushOtp = null;
      return false;
    }

    public new bool TryBeginAppendFileContent(string fileKey, out string contentPushOtp) {
      contentPushOtp = null;
      return false;
    }

    public new bool CanOverwrite(string[] fileKeys) {
      return false;
    }

    public new bool UpdateKey(string oldFileKey, string newFileKey) {
      return IsAllowed(newFileKey) && base.UpdateKey(oldFileKey, newFileKey);
    }

    public new Dictionary<string, string> UpdateAttributes(Dictionary<string, string> attributes) {
      if (attributes != null && attributes.TryGetValue(AfsWellknownAttributeNames.FileName, out string fileName) && !IsAllowed(fileName)) {
        return null;
      }
      return base.UpdateAttributes(attributes);
    }

    public new AfsRepositoryCapabilities GetCapabilities() {
      AfsRepositoryCapabilities capabilities = base.GetCapabilities();
      capabilities.CanCreateOverwriteFile = false;
      // supported by the base class, but not reported (AbstractFileSystem 2.5.0)
      capabilities.CanUpdateAttributes = true;
      return capabilities;
    }

    /// <summary> the default would tell the callers the path on the server </summary>
    public new string GetOriginIdentity() {
      return "depot-documents";
    }

  }

}
