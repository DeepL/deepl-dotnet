// Copyright 2026 DeepL SE (https://www.deepl.com)
// Use of this source code is governed by an MIT
// license that can be found in the LICENSE file.

using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using DeepL;
using DeepL.Model;
using RichardSzalay.MockHttp;
using Xunit;

namespace DeepLTests.Offline {
  public sealed class ExampleDocumentsTest : OfflineTest {
    private const string Text = "Liebe Mitglieder, willkommen.";
    private const string UploadUrl = "https://storage.example.com/upload?sig=abc";

    // The examples of the API specification.
    private const string DocumentReply =
          "{\"example_document_id\":\"32f1815a-be0b-4ed8-9e73-d375f0131295\",\"name\":\"Member newsletter\"," +
          "\"source_language\":\"de\",\"creation_time\":\"2026-11-19T09:38:46.107Z\"}";

    private const string ListReply =
          "{\"example_documents\":[" + DocumentReply + ",{\"example_document_id\":\"2c4f8a16-7d3b-4e59-a1c0-6b9d5e8f3a72\"," +
          "\"name\":\"Annual report 2025\",\"source_language\":\"en\",\"creation_time\":\"2026-10-15T09:40:40.922Z\"}]," +
          "\"total_count\":2}";

    private const string ImportReply =
          "{\"job_id\":\"j1\",\"upload_url\":\"" + UploadUrl + "\",\"expires_at\":\"2026-11-19T09:52:09.410Z\"}";

    private const string CompletedResult =
          "{\"status\":\"completed\",\"example_document_id\":\"d1\",\"skipped_chunk_count\":3}";

    private const string FailedResult =
          "{\"status\":\"failed\",\"error\":{\"message\":\"The uploaded document could not be read.\"}}";

    private static string JobReply(string result) =>
          "{\"job_id\":\"j1\",\"product\":\"example_document\",\"operation\":\"import\"," +
          "\"creation_time\":\"2026-11-19T09:37:09.355Z\",\"updated_time\":\"2026-11-19T09:38:46.107Z\"," +
          "\"source_file\":{\"content_type\":\"text/plain\",\"content_length\":1070}," +
          "\"parameters\":{\"display_name\":\"Member newsletter\"},\"results\":[" + result + "]}";

    private static string TextFile() {
      var path = Path.Combine(Fixtures.TempDir(), "newsletter.txt");
      File.WriteAllText(path, Text);
      return path;
    }

    private static ExampleDocumentInfo Document() =>
          new ExampleDocumentInfo("d1", "Member newsletter", "de", new DateTime(2026, 11, 19, 0, 0, 0, DateTimeKind.Utc));

    private void ExpectImport(string json) =>
          ExpectJson(HttpMethod.Post, "v3/example_documents/import", json).RespondJson(ImportReply, HttpStatusCode.Accepted);

    [Fact]
    public async Task SendsOnlyRequiredFieldsWhenCreatingImport() {
      ExpectImport("{\"source_file\":{\"file_name\":\"a.txt\",\"content_length\":5}}");
      await CreateClient().CreateExampleDocumentImportAsync("a.txt", 5);
    }

    [Fact]
    public async Task SendsContentTypeAndDisplayNameWhenCreatingImportAndParsesReply() {
      ExpectImport(
            "{\"source_file\":{\"file_name\":\"a.txt\",\"content_length\":5,\"content_type\":\"text/plain\"}," +
            "\"parameters\":{\"display_name\":\"Member newsletter\"}}");
      var created = await CreateClient().CreateExampleDocumentImportAsync(
            "a.txt",
            5,
            new CreateExampleDocumentImportOptions { ContentType = "text/plain", DisplayName = "Member newsletter" });
      Assert.Equal("j1", created.JobId);
      Assert.Equal(UploadUrl, created.UploadUrl);
      Assert.Equal(new DateTime(2026, 11, 19, 9, 52, 9, 410, DateTimeKind.Utc), created.ExpiresAt!.Value.ToUniversalTime());
    }

    [Fact]
    public async Task SendsExtraBodyParametersLastWhenCreatingImport() {
      ExpectImport("{\"source_file\":{\"file_name\":\"a.txt\",\"content_length\":5},\"beta\":\"on\"}");
      await CreateClient().CreateExampleDocumentImportAsync(
            "a.txt",
            5,
            new CreateExampleDocumentImportOptions {
              ExtraBodyParameters = new Dictionary<string, object?> { ["beta"] = "on" }
            });
    }

    [Fact]
    public async Task ThrowsArgumentExceptionBeforeAnyRequest() {
      // No request is declared: any request would fail the test with a ConnectionException.
      var client = CreateClient();
      await Assert.ThrowsAsync<ArgumentException>(() => client.CreateExampleDocumentImportAsync("", 5));
      await Assert.ThrowsAsync<ArgumentException>(() => client.CreateExampleDocumentImportAsync("a.txt", 0));
      await Assert.ThrowsAsync<ArgumentException>(() => client.GetExampleDocumentAsync(""));
      await Assert.ThrowsAsync<ArgumentException>(() => client.DeleteExampleDocumentAsync(""));
      await Assert.ThrowsAsync<ArgumentException>(() => client.GetExampleDocumentJobAsync(""));
      await Assert.ThrowsAsync<ArgumentException>(() => client.WaitUntilExampleDocumentJobDoneAsync(""));
      await Assert.ThrowsAsync<ArgumentException>(
            () => client.UploadExampleDocumentFileAsync("", new MemoryStream(new byte[] { 1 })));
      await Assert.ThrowsAsync<ArgumentNullException>(() => client.GetExampleDocumentAsync((ExampleDocumentInfo)null!));
      await Assert.ThrowsAsync<ArgumentNullException>(
            () => client.DeleteExampleDocumentAsync((ExampleDocumentInfo)null!));
      await Assert.ThrowsAsync<ArgumentNullException>(() => client.GetExampleDocumentJobAsync((ExampleDocumentJob)null!));
    }

    [Fact]
    public async Task SendsNoQueryWhenListingWithoutArguments() {
      ExpectNoBody(HttpMethod.Get, "v3/example_documents").WithExactQueryString("").RespondJson(ListReply);
      await CreateClient().ListExampleDocumentsAsync();
    }

    [Fact]
    public async Task SendsPagingInQueryWhenSet() {
      ExpectNoBody(HttpMethod.Get, "v3/example_documents")
            .WithExactQueryString("page=2&page_size=50")
            .RespondJson(ListReply);
      await CreateClient().ListExampleDocumentsAsync(2, 50);
    }

    [Fact]
    public async Task ParsesListOfSpecExample() {
      ExpectNoBody(HttpMethod.Get, "v3/example_documents").RespondJson(ListReply);
      var documents = await CreateClient().ListExampleDocumentsAsync();
      Assert.Equal(2, documents.Length);
      Assert.Equal("32f1815a-be0b-4ed8-9e73-d375f0131295", documents[0].ExampleDocumentId);
      Assert.Equal("Member newsletter", documents[0].Name);
      Assert.Equal("de", documents[0].SourceLanguage);
      Assert.Equal(
            new DateTime(2026, 11, 19, 9, 38, 46, 107, DateTimeKind.Utc),
            documents[0].CreationTime.ToUniversalTime());
      Assert.Equal("Annual report 2025", documents[1].Name);
    }

    [Fact]
    public async Task GetsByIdOrInfo() {
      ExpectNoBody(HttpMethod.Get, "v3/example_documents/d1").RespondJson(DocumentReply);
      ExpectNoBody(HttpMethod.Get, "v3/example_documents/d1").RespondJson(DocumentReply);
      var client = CreateClient();
      Assert.Equal("Member newsletter", (await client.GetExampleDocumentAsync("d1")).Name);
      await client.GetExampleDocumentAsync(Document());
    }

    [Fact]
    public async Task DeletesByIdOrInfo() {
      ExpectNoBody(HttpMethod.Delete, "v3/example_documents/d1").Respond(HttpStatusCode.NoContent);
      ExpectNoBody(HttpMethod.Delete, "v3/example_documents/d1").Respond(HttpStatusCode.NoContent);
      var client = CreateClient();
      await client.DeleteExampleDocumentAsync("d1");
      await client.DeleteExampleDocumentAsync(Document());
    }

    [Fact]
    public async Task ThrowsNotFoundExceptionNamingExampleDocument() {
      ExpectNoBody(HttpMethod.Get, "v3/example_documents/d1").RespondJson("{}", HttpStatusCode.NotFound);
      var exception = await Assert.ThrowsAsync<NotFoundException>(() => CreateClient().GetExampleDocumentAsync("d1"));
      Assert.Equal("Example document not found", exception.Message);
    }

    [Fact]
    public async Task ParsesCompletedJob() {
      ExpectNoBody(HttpMethod.Get, "v3/example_documents/jobs/j1").RespondJson(JobReply(CompletedResult));
      var job = await CreateClient().GetExampleDocumentJobAsync("j1");
      Assert.Equal("j1", job.JobId);
      Assert.Equal("import", job.Operation);
      Assert.Equal("example_document", job.Product);
      Assert.Equal("Member newsletter", job.DisplayName);
      Assert.Equal("text/plain", job.SourceContentType);
      Assert.Equal(1070, job.SourceContentLength);
      Assert.Equal(ExampleDocumentJobStatus.Completed, job.Status);
      Assert.Equal("d1", job.ExampleDocumentId);
      Assert.Equal(3, job.Result!.SkippedChunkCount);
      Assert.True(job.Done);
      Assert.True(job.Ok);
    }

    [Fact]
    public async Task ParsesFailedJob() {
      ExpectNoBody(HttpMethod.Get, "v3/example_documents/jobs/j1").RespondJson(JobReply(FailedResult));
      var job = await CreateClient().GetExampleDocumentJobAsync("j1");
      Assert.Equal(ExampleDocumentJobStatus.Failed, job.Status);
      Assert.Equal("The uploaded document could not be read.", job.Result!.ErrorMessage);
      Assert.False(job.Ok);
      Assert.False(job.Done);
    }

    [Fact]
    public async Task KeepsUnknownJobStatusAsString() {
      ExpectNoBody(HttpMethod.Get, "v3/example_documents/jobs/j1")
            .RespondJson(JobReply("{\"status\":\"validating\"}"));
      var job = await CreateClient().GetExampleDocumentJobAsync("j1");
      Assert.Equal(ExampleDocumentJobStatus.Unknown, job.Status);
      Assert.Equal("validating", job.StatusValue);
      Assert.False(job.Done);
      Assert.True(job.Ok);
    }

    [Fact]
    public async Task GetsAndWaitsForJobGivenAsObject() {
      ExpectNoBody(HttpMethod.Get, "v3/example_documents/jobs/j1").RespondJson(JobReply(CompletedResult));
      ExpectNoBody(HttpMethod.Get, "v3/example_documents/jobs/j1").RespondJson(JobReply(CompletedResult));
      var client = CreateClient();
      var job = await client.GetExampleDocumentJobAsync("j1");
      Assert.True((await client.WaitUntilExampleDocumentJobDoneAsync(job, TimeSpan.FromMinutes(1))).Done);
    }

    [Fact]
    public async Task ThrowsDeepLExceptionWhenWaitTimeoutExpires() {
      ExpectNoBody(HttpMethod.Get, "v3/example_documents/jobs/j1")
            .RespondJson(JobReply("{\"status\":\"processing\"}"));
      var exception = await Assert.ThrowsAsync<DeepLException>(
            () => CreateClient().WaitUntilExampleDocumentJobDoneAsync("j1", TimeSpan.Zero));
      Assert.Equal("Example document job did not finish within the timeout of 00:00:00", exception.Message);
    }

    [Fact]
    public async Task UploadsToStorageWithoutDeepLHeadersAsOctetStreamByDefault() {
      Http.Expect(HttpMethod.Put, UploadUrl)
            .With(request => !request.Headers.Contains("Authorization") && !request.Headers.Contains("X-Custom"))
            .WithHeaders("Content-Type", "application/octet-stream")
            .WithContent(Text)
            .Respond(HttpStatusCode.OK);
      var client = CreateClient(options => options.Headers = new Dictionary<string, string?> { { "X-Custom", "1" } });
      await client.UploadExampleDocumentFileAsync(
            new ExampleDocumentImport("j1", UploadUrl),
            new MemoryStream(Encoding.UTF8.GetBytes(Text)));
    }

    [Fact]
    public async Task ThrowsDeepLExceptionWhenUploadIsRejected() {
      Http.Expect(HttpMethod.Put, UploadUrl).Respond(HttpStatusCode.Forbidden, "text/plain", "denied");
      var exception = await Assert.ThrowsAsync<DeepLException>(
            () => CreateClient().UploadExampleDocumentFileAsync(UploadUrl, new MemoryStream(new byte[] { 1 })));
      Assert.Equal("Error uploading example document file, HTTP status: 403, detail: denied", exception.Message);
      Assert.Equal(403, exception.HttpStatusCode);
    }

    [Fact]
    public async Task ImportsFromFilepathByCreatingUploadingAndWaiting() {
      var path = TextFile();
      ExpectImport(
            "{\"source_file\":{\"file_name\":\"newsletter.txt\",\"content_length\":" + Text.Length + "}," +
            "\"parameters\":{\"display_name\":\"Member newsletter\"}}");
      Http.Expect(HttpMethod.Put, UploadUrl)
            .WithHeaders("Content-Type", "application/octet-stream")
            .WithContent(Text)
            .Respond(HttpStatusCode.OK);
      ExpectNoBody(HttpMethod.Get, "v3/example_documents/jobs/j1").RespondJson(JobReply(CompletedResult));
      var job = await CreateClient().ImportExampleDocumentFromFilepathAsync(path, "Member newsletter");
      Assert.Equal("d1", job.ExampleDocumentId);
    }

    [Fact]
    public async Task ImportsFromFilepathWithOptions() {
      var path = TextFile();
      ExpectImport(
            "{\"source_file\":{\"file_name\":\"newsletter.txt\",\"content_length\":" + Text.Length +
            ",\"content_type\":\"text/plain\"},\"parameters\":{\"display_name\":\"Member newsletter\"},\"beta\":\"on\"}");
      Http.Expect(HttpMethod.Put, UploadUrl)
            .WithHeaders("Content-Type", "text/plain")
            .WithContent(Text)
            .Respond(HttpStatusCode.OK);
      ExpectNoBody(HttpMethod.Get, "v3/example_documents/jobs/j1").RespondJson(JobReply(CompletedResult));
      var job = await CreateClient().ImportExampleDocumentFromFilepathAsync(
            path,
            new ImportExampleDocumentOptions {
              DisplayName = "Member newsletter",
              ContentType = "text/plain",
              Timeout = TimeSpan.FromMinutes(1),
              ExtraBodyParameters = new Dictionary<string, object?> { ["beta"] = "on" }
            });
      Assert.Equal("d1", job.ExampleDocumentId);
    }

    [Fact]
    public async Task ThrowsArgumentExceptionWhenImportFileDoesNotExist() =>
          await Assert.ThrowsAsync<ArgumentException>(
                () => CreateClient().ImportExampleDocumentFromFilepathAsync(
                      Path.Combine(Fixtures.TempDir(), "missing.txt")));

    [Fact]
    public async Task ImportFromFilepathThrowsJobExceptionForEmptyFileBeforeCreatingJob() {
      var path = Path.Combine(Fixtures.TempDir(), "empty.txt");
      File.WriteAllText(path, "");
      // No request is declared: creating the import job would fail the test with a ConnectionException.
      var exception = await Assert.ThrowsAsync<ExampleDocumentJobException>(
            () => CreateClient().ImportExampleDocumentFromFilepathAsync(path));
      Assert.Null(exception.JobId);
      Assert.Null(exception.Job);
    }

    [Fact]
    public async Task ImportFromFilepathWrapsIOExceptionForUnreadableFileBeforeCreatingJob() {
      var path = TextFile();
      using (new FileStream(path, FileMode.Open, FileAccess.ReadWrite, FileShare.None)) {
        var exception = await Assert.ThrowsAsync<ExampleDocumentJobException>(
              () => CreateClient().ImportExampleDocumentFromFilepathAsync(path));
        Assert.IsAssignableFrom<IOException>(exception.InnerException);
        Assert.Null(exception.JobId);
      }
    }

    [Fact]
    public async Task ImportFromFilepathCopiesStatusOfApiErrorIntoJobException() {
      var path = TextFile();
      Expect(HttpMethod.Post, "v3/example_documents/import")
            .RespondJson("{\"message\":\"unsupported\"}", HttpStatusCode.BadRequest);
      var exception = await Assert.ThrowsAsync<ExampleDocumentJobException>(
            () => CreateClient().ImportExampleDocumentFromFilepathAsync(path));
      Assert.Equal(400, exception.HttpStatusCode);
      Assert.False(exception.ShouldRetry);
      Assert.Null(exception.JobId);
    }

    [Fact]
    public async Task ImportFromFilepathThrowsJobExceptionWithJobIdWhenUploadFails() {
      var path = TextFile();
      ExpectImport("{\"source_file\":{\"file_name\":\"newsletter.txt\",\"content_length\":" + Text.Length + "}}");
      Http.Expect(HttpMethod.Put, UploadUrl).Respond(HttpStatusCode.ServiceUnavailable, "text/plain", "busy");
      var exception = await Assert.ThrowsAsync<ExampleDocumentJobException>(
            () => CreateClient().ImportExampleDocumentFromFilepathAsync(path));
      Assert.Equal("j1", exception.JobId);
      Assert.Null(exception.Job);
      Assert.Equal(503, exception.HttpStatusCode);
      Assert.Equal(((DeepLException)exception.InnerException!).ShouldRetry, exception.ShouldRetry);
    }

    [Fact]
    public async Task ImportFromFilepathThrowsJobExceptionWithJobWhenJobFails() {
      var path = TextFile();
      ExpectImport("{\"source_file\":{\"file_name\":\"newsletter.txt\",\"content_length\":" + Text.Length + "}}");
      Http.Expect(HttpMethod.Put, UploadUrl).Respond(HttpStatusCode.OK);
      ExpectNoBody(HttpMethod.Get, "v3/example_documents/jobs/j1").RespondJson(JobReply(FailedResult));
      var exception = await Assert.ThrowsAsync<ExampleDocumentJobException>(
            () => CreateClient().ImportExampleDocumentFromFilepathAsync(path));
      Assert.Equal("The uploaded document could not be read.", exception.InnerException!.Message);
      Assert.Equal("j1", exception.JobId);
      Assert.Equal(ExampleDocumentJobStatus.Failed, exception.Job!.Status);
    }

    [Fact]
    public async Task ImportFromFilepathThrowsJobExceptionWithJobWhenTimeoutExpires() {
      var path = TextFile();
      ExpectImport("{\"source_file\":{\"file_name\":\"newsletter.txt\",\"content_length\":" + Text.Length + "}}");
      Http.Expect(HttpMethod.Put, UploadUrl).Respond(HttpStatusCode.OK);
      ExpectNoBody(HttpMethod.Get, "v3/example_documents/jobs/j1")
            .RespondJson(JobReply("{\"status\":\"processing\"}"));
      var exception = await Assert.ThrowsAsync<ExampleDocumentJobException>(
            () => CreateClient().ImportExampleDocumentFromFilepathAsync(
                  path,
                  new ImportExampleDocumentOptions { Timeout = TimeSpan.Zero }));
      Assert.Equal("j1", exception.JobId);
      Assert.Equal(ExampleDocumentJobStatus.Processing, exception.Job!.Status);
    }

    [Fact]
    public void DeclaresAllClientOverloadsOnIExampleDocumentManager() =>
          AssertClientOverloadsDeclaredOn<IExampleDocumentManager>();
  }
}
