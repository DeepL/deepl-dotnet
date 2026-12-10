// Copyright 2026 DeepL SE (https://www.deepl.com)
// Use of this source code is governed by an MIT
// license that can be found in the LICENSE file.
using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using DeepL.Model;

namespace DeepL {
  /// <summary>Methods to import, list, retrieve and delete example documents.</summary>
  public interface IExampleDocumentManager {
    /// <summary>Retrieves one page of the example documents of the account, newest first.</summary>
    /// <param name="page">Optional page number for pagination, 0-indexed; the API defaults to 0.</param>
    /// <param name="pageSize">Optional number of items per page; the API defaults to 10 and caps it at 100.</param>
    /// <param name="cancellationToken">The cancellation token to cancel operation.</param>
    /// <returns>Array of <see cref="ExampleDocumentInfo" /> objects.</returns>
    /// <exception cref="DeepLException">
    ///   If any error occurs while communicating with the DeepL API, a
    ///   <see cref="DeepLException" /> or a derived class will be thrown.
    /// </exception>
    Task<ExampleDocumentInfo[]> ListExampleDocumentsAsync(
          int? page = null,
          int? pageSize = null,
          CancellationToken cancellationToken = default);

    /// <summary>Retrieves a single example document by its ID.</summary>
    /// <param name="exampleDocumentId">The ID of the example document to retrieve.</param>
    /// <param name="cancellationToken">The cancellation token to cancel operation.</param>
    /// <returns>An <see cref="ExampleDocumentInfo" /> object for the requested example document.</returns>
    /// <exception cref="ArgumentNullException">If <paramref name="exampleDocumentId" /> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException">If <paramref name="exampleDocumentId" /> is empty.</exception>
    /// <exception cref="NotFoundException">If the specified example document was not found.</exception>
    /// <exception cref="DeepLException">
    ///   If any error occurs while communicating with the DeepL API, a
    ///   <see cref="DeepLException" /> or a derived class will be thrown.
    /// </exception>
    Task<ExampleDocumentInfo> GetExampleDocumentAsync(
          string exampleDocumentId,
          CancellationToken cancellationToken = default);

    /// <summary>Retrieves the current information of the given example document.</summary>
    /// <param name="exampleDocument">The example document to retrieve.</param>
    /// <param name="cancellationToken">The cancellation token to cancel operation.</param>
    /// <returns>An <see cref="ExampleDocumentInfo" /> object for the requested example document.</returns>
    /// <exception cref="ArgumentNullException">If <paramref name="exampleDocument" /> is <c>null</c>.</exception>
    /// <exception cref="NotFoundException">If the specified example document was not found.</exception>
    /// <exception cref="DeepLException">
    ///   If any error occurs while communicating with the DeepL API, a
    ///   <see cref="DeepLException" /> or a derived class will be thrown.
    /// </exception>
    Task<ExampleDocumentInfo> GetExampleDocumentAsync(
          ExampleDocumentInfo exampleDocument,
          CancellationToken cancellationToken = default);

    /// <summary>Deletes an example document. Deleting an already deleted example document succeeds.</summary>
    /// <param name="exampleDocumentId">The ID of the example document to delete.</param>
    /// <param name="cancellationToken">The cancellation token to cancel operation.</param>
    /// <exception cref="ArgumentNullException">If <paramref name="exampleDocumentId" /> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException">If <paramref name="exampleDocumentId" /> is empty.</exception>
    /// <exception cref="DeepLException">
    ///   If any error occurs while communicating with the DeepL API, a
    ///   <see cref="DeepLException" /> or a derived class will be thrown.
    /// </exception>
    Task DeleteExampleDocumentAsync(
          string exampleDocumentId,
          CancellationToken cancellationToken = default);

    /// <summary>Deletes the given example document. Deleting an already deleted example document succeeds.</summary>
    /// <param name="exampleDocument">The example document to delete.</param>
    /// <param name="cancellationToken">The cancellation token to cancel operation.</param>
    /// <exception cref="ArgumentNullException">If <paramref name="exampleDocument" /> is <c>null</c>.</exception>
    /// <exception cref="DeepLException">
    ///   If any error occurs while communicating with the DeepL API, a
    ///   <see cref="DeepLException" /> or a derived class will be thrown.
    /// </exception>
    Task DeleteExampleDocumentAsync(
          ExampleDocumentInfo exampleDocument,
          CancellationToken cancellationToken = default);

    /// <summary>Creates an import job for a new example document.</summary>
    /// <remarks>
    ///   The job only declares the file; upload the file itself to the returned upload URL with
    ///   <see cref="UploadExampleDocumentFileAsync(ExampleDocumentImport, Stream, string, CancellationToken)" />,
    ///   then poll <see cref="GetExampleDocumentJobAsync(string, CancellationToken)" /> for the outcome. Use
    ///   <see cref="ImportExampleDocumentFromFilepathAsync(string, ImportExampleDocumentOptions, CancellationToken)" />
    ///   to do all three steps at once.
    ///   Because the request creates a resource, it is retried only when it was not sent: after HTTP 429, and after a
    ///   network failure before any request byte is written, such as a failure to resolve the server name, a refused,
    ///   reset or timed-out connection, an unreachable host or network, or a reset or timeout in the TLS handshake or
    ///   the proxy tunnel. Server errors, and timeouts and broken connections after the request was written, are not
    ///   retried. A response body cut off mid-read is not retried either, but the <see cref="ConnectionException" />
    ///   has <see cref="DeepLException.ShouldRetry" /> <c>true</c>.
    /// </remarks>
    /// <param name="fileName">
    ///   Name of the file to import including its extension, for example "newsletter.txt". The extension decides how
    ///   the file is read.
    /// </param>
    /// <param name="contentLength">Size of the file in bytes.</param>
    /// <param name="options">
    ///   Optional <see cref="CreateExampleDocumentImportOptions" />, whose <c>ExtraBodyParameters</c> are added last to
    ///   the JSON request body.
    /// </param>
    /// <param name="cancellationToken">The cancellation token to cancel operation.</param>
    /// <returns>An <see cref="ExampleDocumentImport" /> object with the job ID and upload URL.</returns>
    /// <exception cref="ArgumentNullException">If <paramref name="fileName" /> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException">
    ///   If <paramref name="fileName" /> is empty, or <paramref name="contentLength" /> is not positive.
    /// </exception>
    /// <exception cref="DeepLException">
    ///   If any error occurs while communicating with the DeepL API, a
    ///   <see cref="DeepLException" /> or a derived class will be thrown.
    /// </exception>
    Task<ExampleDocumentImport> CreateExampleDocumentImportAsync(
          string fileName,
          long contentLength,
          CreateExampleDocumentImportOptions? options = null,
          CancellationToken cancellationToken = default);

    /// <summary>Uploads a file to the upload URL of an import job, which starts processing.</summary>
    /// <param name="exampleDocumentImport">
    ///   The <see cref="ExampleDocumentImport" /> returned by
    ///   <see cref="CreateExampleDocumentImportAsync(string, long, CreateExampleDocumentImportOptions, CancellationToken)" />.
    /// </param>
    /// <param name="fileContent">Stream containing the file content.</param>
    /// <param name="contentType">
    ///   MIME type of the file, which must match the content type declared when the import job was created.
    ///   <c>null</c> uses the default.
    /// </param>
    /// <param name="cancellationToken">The cancellation token to cancel operation.</param>
    /// <exception cref="ArgumentNullException">
    ///   If <paramref name="exampleDocumentImport" /> or <paramref name="fileContent" /> is <c>null</c>.
    /// </exception>
    /// <exception cref="ArgumentException">
    ///   If any argument is invalid, for example the upload URL is empty or not an absolute http or https URL.
    /// </exception>
    /// <exception cref="DeepLException">If any error occurs while uploading the file.</exception>
    Task UploadExampleDocumentFileAsync(
          ExampleDocumentImport exampleDocumentImport,
          Stream fileContent,
          string? contentType = "application/octet-stream",
          CancellationToken cancellationToken = default);

    /// <summary>Uploads a file to the upload URL of an import job, which starts processing.</summary>
    /// <param name="uploadUrl">
    ///   The <see cref="ExampleDocumentImport.UploadUrl" /> of the import job. This is a pre-signed storage URL
    ///   outside the DeepL API, so the DeepL authentication key is not sent to it.
    /// </param>
    /// <param name="fileContent">Stream containing the file content.</param>
    /// <param name="contentType">
    ///   MIME type of the file, which must match the content type declared when the import job was created.
    ///   <c>null</c> uses the default.
    /// </param>
    /// <param name="cancellationToken">The cancellation token to cancel operation.</param>
    /// <exception cref="ArgumentNullException">
    ///   If <paramref name="uploadUrl" /> or <paramref name="fileContent" /> is <c>null</c>.
    /// </exception>
    /// <exception cref="ArgumentException">
    ///   If any argument is invalid, for example the upload URL is empty or not an absolute http or https URL.
    /// </exception>
    /// <exception cref="DeepLException">If any error occurs while uploading the file.</exception>
    Task UploadExampleDocumentFileAsync(
          string uploadUrl,
          Stream fileContent,
          string? contentType = "application/octet-stream",
          CancellationToken cancellationToken = default);

    /// <summary>Retrieves the status of an example document import job.</summary>
    /// <param name="jobId">
    ///   The ID of the job to query; an <see cref="ExampleDocumentJob" /> converts implicitly to its ID.
    /// </param>
    /// <param name="cancellationToken">The cancellation token to cancel operation.</param>
    /// <returns>An <see cref="ExampleDocumentJob" /> object with the current status.</returns>
    /// <exception cref="ArgumentNullException">If <paramref name="jobId" /> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException">If <paramref name="jobId" /> is empty.</exception>
    /// <exception cref="NotFoundException">If the specified job was not found.</exception>
    /// <exception cref="DeepLException">
    ///   If any error occurs while communicating with the DeepL API, a
    ///   <see cref="DeepLException" /> or a derived class will be thrown.
    /// </exception>
    Task<ExampleDocumentJob> GetExampleDocumentJobAsync(
          string jobId,
          CancellationToken cancellationToken = default);

    /// <summary>Retrieves the current status of the given example document import job.</summary>
    /// <param name="job">The job to query.</param>
    /// <param name="cancellationToken">The cancellation token to cancel operation.</param>
    /// <returns>An <see cref="ExampleDocumentJob" /> object with the current status.</returns>
    /// <exception cref="ArgumentNullException">If <paramref name="job" /> is <c>null</c>.</exception>
    /// <exception cref="NotFoundException">If the specified job was not found.</exception>
    /// <exception cref="DeepLException">
    ///   If any error occurs while communicating with the DeepL API, a
    ///   <see cref="DeepLException" /> or a derived class will be thrown.
    /// </exception>
    Task<ExampleDocumentJob> GetExampleDocumentJobAsync(
          ExampleDocumentJob job,
          CancellationToken cancellationToken = default);

    /// <summary>Polls an example document import job until it finishes, and returns its final status.</summary>
    /// <remarks>
    ///   An import job keeps reporting <see cref="ExampleDocumentJobStatus.AwaitingInput" /> for a while after its
    ///   file has been uploaded, and a status this library does not know is treated as in progress; both are polled
    ///   through. A job whose file is never uploaded does not finish on its own, so pass a
    ///   <paramref name="cancellationToken" /> carrying a timeout when that is a possibility.
    /// </remarks>
    /// <param name="jobId">
    ///   The ID of the job to wait for; an <see cref="ExampleDocumentJob" /> converts implicitly to its ID.
    /// </param>
    /// <param name="cancellationToken">
    ///   The cancellation token to cancel operation. Note that cancellation is not accurate to the second, but only
    ///   observed every 5 seconds between polls.
    /// </param>
    /// <returns>An <see cref="ExampleDocumentJob" /> object holding the status once the job has finished.</returns>
    /// <exception cref="ArgumentNullException">If <paramref name="jobId" /> is <c>null</c>.</exception>
    /// <exception cref="DeepLException">
    ///   If the job failed or expired, or if any error occurs while communicating with the DeepL API.
    /// </exception>
    Task<ExampleDocumentJob> WaitUntilExampleDocumentJobDoneAsync(
          string jobId,
          CancellationToken cancellationToken = default);

    /// <summary>Polls an example document import job until it finishes, for at most the given time.</summary>
    /// <param name="jobId">The ID of the job to wait for.</param>
    /// <param name="timeout">Maximum time to wait, or <c>null</c> to wait without a limit.</param>
    /// <param name="cancellationToken">The cancellation token to cancel operation.</param>
    /// <returns>An <see cref="ExampleDocumentJob" /> object holding the status once the job has finished.</returns>
    /// <exception cref="ArgumentNullException">If <paramref name="jobId" /> is <c>null</c>.</exception>
    /// <exception cref="DeepLException">
    ///   If the job failed or expired, the <paramref name="timeout" /> expires before it finishes, or any error occurs
    ///   while communicating with the DeepL API.
    /// </exception>
    Task<ExampleDocumentJob> WaitUntilExampleDocumentJobDoneAsync(
          string jobId,
          TimeSpan? timeout,
          CancellationToken cancellationToken = default);

    /// <summary>Polls the given example document import job until it finishes, and returns its final status.</summary>
    /// <param name="job">The job to wait for.</param>
    /// <param name="cancellationToken">The cancellation token to cancel operation.</param>
    /// <returns>An <see cref="ExampleDocumentJob" /> object holding the status once the job has finished.</returns>
    /// <exception cref="ArgumentNullException">If <paramref name="job" /> is <c>null</c>.</exception>
    /// <exception cref="DeepLException">
    ///   If the job failed or expired, or if any error occurs while communicating with the DeepL API.
    /// </exception>
    Task<ExampleDocumentJob> WaitUntilExampleDocumentJobDoneAsync(
          ExampleDocumentJob job,
          CancellationToken cancellationToken = default);

    /// <summary>Polls the given example document import job until it finishes, for at most the given time.</summary>
    /// <param name="job">The job to wait for.</param>
    /// <param name="timeout">Maximum time to wait, or <c>null</c> to wait without a limit.</param>
    /// <param name="cancellationToken">The cancellation token to cancel operation.</param>
    /// <returns>An <see cref="ExampleDocumentJob" /> object holding the status once the job has finished.</returns>
    /// <exception cref="ArgumentNullException">If <paramref name="job" /> is <c>null</c>.</exception>
    /// <exception cref="DeepLException">
    ///   If the job failed or expired, the <paramref name="timeout" /> expires before it finishes, or any error occurs
    ///   while communicating with the DeepL API.
    /// </exception>
    Task<ExampleDocumentJob> WaitUntilExampleDocumentJobDoneAsync(
          ExampleDocumentJob job,
          TimeSpan? timeout,
          CancellationToken cancellationToken = default);

    /// <summary>
    ///   Imports a file as a new example document: reads the file, creates the import job, uploads the file, and waits
    ///   for processing to finish.
    /// </summary>
    /// <param name="inputFilePath">Path of the file to import; its name is sent as the file name.</param>
    /// <param name="displayName">
    ///   Optional name for the resulting example document, defaults to the file name.
    /// </param>
    /// <param name="cancellationToken">The cancellation token to cancel operation.</param>
    /// <returns>
    ///   An <see cref="ExampleDocumentJob" /> object for the completed import; its
    ///   <see cref="ExampleDocumentJob.ExampleDocumentId" /> is the ID of the new example document.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    ///   If <paramref name="inputFilePath" /> is <c>null</c>; raised before any request.
    /// </exception>
    /// <exception cref="ArgumentException">If the input file does not exist; raised before any request.</exception>
    /// <exception cref="ExampleDocumentJobException">
    ///   If any other step fails; the cause is the <see cref="System.Exception.InnerException" />: the input file is
    ///   empty or cannot be read (checked before any job is created; an <see cref="IOException" /> or
    ///   <see cref="System.UnauthorizedAccessException" /> cause), an argument is invalid, the import job failed, or
    ///   any error occurs while communicating with the DeepL API. Once the job was created,
    ///   <see cref="ExampleDocumentJobException.JobId" /> is set, and <see cref="ExampleDocumentJobException.Job" />
    ///   holds its last retrieved state. Cancellation through <paramref name="cancellationToken" /> is not wrapped.
    /// </exception>
    Task<ExampleDocumentJob> ImportExampleDocumentFromFilepathAsync(
          string inputFilePath,
          string? displayName = null,
          CancellationToken cancellationToken = default);

    /// <summary>
    ///   Imports a file as a new example document: reads the file, creates the import job, uploads the file, and waits
    ///   for processing to finish.
    /// </summary>
    /// <param name="inputFilePath">Path of the file to import; its name is sent as the file name.</param>
    /// <param name="options">
    ///   Optional <see cref="ImportExampleDocumentOptions" />: display name, content type (declared on the import job
    ///   and sent with the upload), wait timeout, and <c>ExtraBodyParameters</c> added last to the import job request.
    /// </param>
    /// <param name="cancellationToken">The cancellation token to cancel operation.</param>
    /// <returns>
    ///   An <see cref="ExampleDocumentJob" /> object for the completed import; its
    ///   <see cref="ExampleDocumentJob.ExampleDocumentId" /> is the ID of the new example document.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    ///   If <paramref name="inputFilePath" /> is <c>null</c>; raised before any request.
    /// </exception>
    /// <exception cref="ArgumentException">If the input file does not exist; raised before any request.</exception>
    /// <exception cref="ExampleDocumentJobException">
    ///   If any other step fails; the cause is the <see cref="System.Exception.InnerException" />: the input file is
    ///   empty or cannot be read (checked before any job is created; an <see cref="IOException" /> or
    ///   <see cref="System.UnauthorizedAccessException" /> cause), an argument is invalid, the import job failed or the
    ///   timeout expired, or any error occurs while communicating with the DeepL API. Once the job was created,
    ///   <see cref="ExampleDocumentJobException.JobId" /> is set, and <see cref="ExampleDocumentJobException.Job" />
    ///   holds its last retrieved state. Cancellation through <paramref name="cancellationToken" /> is not wrapped.
    /// </exception>
    Task<ExampleDocumentJob> ImportExampleDocumentFromFilepathAsync(
          string inputFilePath,
          ImportExampleDocumentOptions? options,
          CancellationToken cancellationToken = default);
  }
}
