// Copyright 2026 DeepL SE (https://www.deepl.com)
// Use of this source code is governed by an MIT
// license that can be found in the LICENSE file.

using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace DeepL.Model {
  /// <summary>Status of an example document import job.</summary>
  [JsonConverter(typeof(ExampleDocumentJobStatusConverter))]
  public enum ExampleDocumentJobStatus {
    /// <summary>The import job is waiting for its file to be uploaded, and will not progress until it is.</summary>
    AwaitingInput,

    /// <summary>The job is being processed.</summary>
    Processing,

    /// <summary>The job finished successfully.</summary>
    Completed,

    /// <summary>An error occurred while processing the job.</summary>
    Failed,

    /// <summary>The upload URL expired before a file was uploaded.</summary>
    Expired,

    /// <summary>
    ///   A status this library does not know; <see cref="ExampleDocumentJobResult.StatusValue" /> holds the value
    ///   the API returned. The job is treated as still in progress.
    /// </summary>
    Unknown
  }

  /// <summary>
  ///   Converts between <see cref="ExampleDocumentJobStatus" /> values and the lower-snake-case strings used by the
  ///   DeepL API.
  /// </summary>
  internal sealed class ExampleDocumentJobStatusConverter : JsonConverter<ExampleDocumentJobStatus> {
    public override ExampleDocumentJobStatus Read(
          ref Utf8JsonReader reader,
          Type typeToConvert,
          JsonSerializerOptions options) =>
          FromApiValue(reader.GetString());

    /// <summary>Maps a status string of the DeepL API to its enum member, or Unknown if it is not known.</summary>
    internal static ExampleDocumentJobStatus FromApiValue(string? value) =>
          value switch {
            "awaiting_input" => ExampleDocumentJobStatus.AwaitingInput,
            "processing" => ExampleDocumentJobStatus.Processing,
            "completed" => ExampleDocumentJobStatus.Completed,
            "failed" => ExampleDocumentJobStatus.Failed,
            "expired" => ExampleDocumentJobStatus.Expired,
            _ => ExampleDocumentJobStatus.Unknown
          };

    /// <summary>Maps a known status to the string used by the DeepL API, or an empty string for Unknown.</summary>
    internal static string ToApiValue(ExampleDocumentJobStatus value) =>
          value switch {
            ExampleDocumentJobStatus.AwaitingInput => "awaiting_input",
            ExampleDocumentJobStatus.Processing => "processing",
            ExampleDocumentJobStatus.Completed => "completed",
            ExampleDocumentJobStatus.Failed => "failed",
            ExampleDocumentJobStatus.Expired => "expired",
            _ => ""
          };

    public override void Write(
          Utf8JsonWriter writer,
          ExampleDocumentJobStatus value,
          JsonSerializerOptions options) =>
          writer.WriteStringValue(
                value switch {
                  ExampleDocumentJobStatus.Unknown => "unknown",
                  ExampleDocumentJobStatus.AwaitingInput or ExampleDocumentJobStatus.Processing or
                        ExampleDocumentJobStatus.Completed or ExampleDocumentJobStatus.Failed or
                        ExampleDocumentJobStatus.Expired => ToApiValue(value),
                  _ => throw new JsonException($"Unrecognized example document job status: {value}")
                });
  }

  /// <summary>The outcome of an example document import job.</summary>
  public sealed class ExampleDocumentJobResult {
    /// <summary>Initializes a new instance of <see cref="ExampleDocumentJobResult" />.</summary>
    /// <remarks>
    ///   The constructor for this class (and all other Model classes) should not be used by library users. Ideally
    ///   it would be marked <see langword="internal" />, but needs to be <see langword="public" /> for JSON
    ///   deserialization. In future this function may have backwards-incompatible changes.
    /// </remarks>
    public ExampleDocumentJobResult(
          ExampleDocumentJobStatus status,
          string? requiredAction = null,
          string? errorMessage = null,
          string? exampleDocumentId = null,
          long? skippedChunkCount = null) {
      Status = status;
      RequiredAction = requiredAction;
      ErrorMessage = errorMessage;
      ExampleDocumentId = exampleDocumentId;
      SkippedChunkCount = skippedChunkCount;
      StatusValue = ExampleDocumentJobStatusConverter.ToApiValue(status);
    }

    /// <summary>Initializes a new <see cref="ExampleDocumentJobResult" /> from the status string returned by the API.</summary>
    internal ExampleDocumentJobResult(
          string statusValue,
          string? requiredAction,
          string? errorMessage,
          string? exampleDocumentId,
          long? skippedChunkCount) : this(
          ExampleDocumentJobStatusConverter.FromApiValue(statusValue),
          requiredAction,
          errorMessage,
          exampleDocumentId,
          skippedChunkCount) {
      StatusValue = statusValue;
    }

    /// <summary>Status of the job.</summary>
    public ExampleDocumentJobStatus Status { get; }

    /// <summary>
    ///   Status of the job as returned by the API, for example <c>"processing"</c>. Unlike <see cref="Status" />, it
    ///   also holds statuses this library does not know (<see cref="ExampleDocumentJobStatus.Unknown" />).
    /// </summary>
    public string StatusValue { get; }

    /// <summary>Description of the action the caller must take, set while the job waits on the caller.</summary>
    public string? RequiredAction { get; }

    /// <summary>Short description of the error, if the job failed.</summary>
    public string? ErrorMessage { get; }

    /// <summary>ID of the example document created by a completed import.</summary>
    public string? ExampleDocumentId { get; }

    /// <summary>
    ///   Number of passages of the document that were not stored, set once the import completes. A non-zero value does
    ///   not mean the import failed.
    /// </summary>
    public long? SkippedChunkCount { get; }

    /// <summary>
    ///   <c>true</c> if the job has completed successfully (<see cref="ExampleDocumentJobStatus.Completed" />),
    ///   otherwise <c>false</c>. A failed or expired job is not done; see <see cref="Ok" />.
    /// </summary>
    public bool Done => Status == ExampleDocumentJobStatus.Completed;

    /// <summary><c>true</c> if no error has occurred during the job, otherwise <c>false</c>.</summary>
    public bool Ok => Status != ExampleDocumentJobStatus.Failed && Status != ExampleDocumentJobStatus.Expired;

    /// <summary>Returns a string describing the job result.</summary>
    public override string ToString() => $"ExampleDocumentJobResult ({Status})";
  }

  /// <summary>Status of an example document import job.</summary>
  public sealed class ExampleDocumentJob {
    /// <summary>Initializes a new instance of <see cref="ExampleDocumentJob" />.</summary>
    /// <remarks>
    ///   The constructor for this class (and all other Model classes) should not be used by library users. Ideally
    ///   it would be marked <see langword="internal" />, but needs to be <see langword="public" /> for JSON
    ///   deserialization. In future this function may have backwards-incompatible changes.
    /// </remarks>
    public ExampleDocumentJob(
          string jobId,
          string operation,
          ExampleDocumentJobResult[] results,
          string product,
          DateTime creationTime,
          DateTime updatedTime,
          string? displayName = null,
          string? sourceContentType = null,
          long? sourceContentLength = null) {
      JobId = jobId;
      Operation = operation;
      Results = results;
      Product = product;
      CreationTime = creationTime;
      UpdatedTime = updatedTime;
      DisplayName = displayName;
      SourceContentType = sourceContentType;
      SourceContentLength = sourceContentLength;
    }

    /// <summary>Unique ID assigned to the job.</summary>
    public string JobId { get; }

    /// <summary>Operation the job performs, currently always "import".</summary>
    public string Operation { get; }

    /// <summary>Results of the job; the DeepL API returns exactly one.</summary>
    public ExampleDocumentJobResult[] Results { get; }

    /// <summary>Product the job belongs to, always "example_document".</summary>
    public string Product { get; }

    /// <summary>Time when the job was created.</summary>
    public DateTime CreationTime { get; }

    /// <summary>Time when the job last changed state.</summary>
    public DateTime UpdatedTime { get; }

    /// <summary>Name the import job gives the new example document.</summary>
    public string? DisplayName { get; }

    /// <summary>MIME type declared for the file of the import job; an empty string if none was declared.</summary>
    public string? SourceContentType { get; }

    /// <summary>Size in bytes declared for the file of the import job.</summary>
    public long? SourceContentLength { get; }

    /// <summary>The single result of the job, or <c>null</c> if the DeepL API returned none.</summary>
    public ExampleDocumentJobResult? Result => Results.Length > 0 ? Results[0] : null;

    /// <summary>Status of the job result, or <c>null</c> if the DeepL API returned no result.</summary>
    public ExampleDocumentJobStatus? Status => Result?.Status;

    /// <summary>
    ///   Status of the job result as returned by the API, or <c>null</c> if the DeepL API returned no result. Unlike
    ///   <see cref="Status" />, it also holds statuses this library does not know.
    /// </summary>
    public string? StatusValue => Result?.StatusValue;

    /// <summary>ID of the example document created by a completed import, from <see cref="Result" />.</summary>
    public string? ExampleDocumentId => Result?.ExampleDocumentId;

    /// <summary>
    ///   <c>true</c> if the job has completed successfully (<see cref="ExampleDocumentJobStatus.Completed" />),
    ///   otherwise <c>false</c>. A failed or expired job is not done; see <see cref="Ok" />.
    /// </summary>
    public bool Done => Result?.Done ?? false;

    /// <summary><c>true</c> if no error has occurred during the job, otherwise <c>false</c>.</summary>
    public bool Ok => Result?.Ok ?? true;

    /// <summary>Returns a string describing the job.</summary>
    public override string ToString() => $"ExampleDocumentJob {Operation} ({JobId}): {Status}";

    /// <summary>
    ///   Implicitly converts the <see cref="ExampleDocumentJob" /> to its ID, so it can be passed wherever the job ID
    ///   is accepted.
    /// </summary>
    /// <param name="job"><see cref="ExampleDocumentJob" /> object to convert.</param>
    /// <returns>The value of <see cref="JobId" />, or <c>null</c> if <paramref name="job" /> is <c>null</c>.</returns>
    [return: NotNullIfNotNull("job")]
    public static implicit operator string?(ExampleDocumentJob? job) => job?.JobId;
  }

  /// <summary>A newly created example document import job.</summary>
  /// <remarks>
  ///   The file must be uploaded to <see cref="UploadUrl" /> before <see cref="ExpiresAt" />; processing starts
  ///   automatically once the upload is detected.
  /// </remarks>
  public sealed class ExampleDocumentImport {
    /// <summary>Initializes a new instance of <see cref="ExampleDocumentImport" />.</summary>
    [JsonConstructor]
    public ExampleDocumentImport(string jobId, string uploadUrl, DateTime? expiresAt = null) {
      JobId = jobId;
      UploadUrl = uploadUrl;
      ExpiresAt = expiresAt;
    }

    /// <summary>Unique ID assigned to the import job.</summary>
    [JsonPropertyName("job_id")]
    public string JobId { get; }

    /// <summary>
    ///   Pre-signed storage URL to upload the file to; the DeepL authentication key is not sent to it.
    /// </summary>
    [JsonPropertyName("upload_url")]
    public string UploadUrl { get; }

    /// <summary>Time after which the upload URL is no longer valid.</summary>
    [JsonPropertyName("expires_at")]
    public DateTime? ExpiresAt { get; }

    /// <summary>Returns a string describing the import job.</summary>
    public override string ToString() => $"ExampleDocumentImport ({JobId})";
  }
}
