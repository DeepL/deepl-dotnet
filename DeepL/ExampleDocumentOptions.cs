// Copyright 2026 DeepL SE (https://www.deepl.com)
// Use of this source code is governed by an MIT
// license that can be found in the LICENSE file.

using System;

namespace DeepL {
  /// <summary>
  ///   Options for <see cref="DeepLClient.CreateExampleDocumentImportAsync(string, long, CreateExampleDocumentImportOptions?, System.Threading.CancellationToken)" />.
  ///   A property left <c>null</c> is not sent; <see cref="BaseRequestOptions.ExtraBodyParameters" /> are added last
  ///   to the top level of the JSON request body.
  /// </summary>
  public sealed class CreateExampleDocumentImportOptions : BaseRequestOptions {
    /// <summary>Initializes a new <see cref="CreateExampleDocumentImportOptions" /> object.</summary>
    public CreateExampleDocumentImportOptions() { }

    /// <summary>
    ///   MIME type of the file; when not set, it is not declared. The extension of the file name decides how the file is
    ///   read.
    /// </summary>
    public string? ContentType { get; set; }

    /// <summary>Name for the resulting example document; when not set, the API uses the file name.</summary>
    public string? DisplayName { get; set; }
  }

  /// <summary>
  ///   Options for <see cref="DeepLClient.ImportExampleDocumentFromFilepathAsync(string, ImportExampleDocumentOptions?, System.Threading.CancellationToken)" />.
  ///   <see cref="BaseRequestOptions.ExtraBodyParameters" /> are added last to the JSON body of the import job
  ///   creation request.
  /// </summary>
  public sealed class ImportExampleDocumentOptions : BaseRequestOptions {
    /// <summary>Initializes a new <see cref="ImportExampleDocumentOptions" /> object.</summary>
    public ImportExampleDocumentOptions() { }

    /// <summary>Name for the resulting example document; when not set, the API uses the file name.</summary>
    public string? DisplayName { get; set; }

    /// <summary>
    ///   MIME type of the file, declared when creating the import job and sent with the upload. When not set, it is not
    ///   declared and the file is uploaded as <c>application/octet-stream</c>.
    /// </summary>
    public string? ContentType { get; set; }

    /// <summary>
    ///   Maximum time to wait for the import job to finish once the file is uploaded, or <c>null</c> to wait without a
    ///   limit. When it expires, a <see cref="DeepLException" /> is thrown.
    /// </summary>
    public TimeSpan? Timeout { get; set; }
  }
}
