// Copyright 2026 DeepL SE (https://www.deepl.com)
// Use of this source code is governed by an MIT
// license that can be found in the LICENSE file.

using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using DeepL;
using DeepL.Model;
using Xunit;

namespace DeepLTests.RealApi {
  public sealed class ExampleDocumentsTest {
    private const string ExampleText =
          "Dear members,\n\nwe are pleased to invite you to our annual meeting. We look forward to seeing you there.\n";

    [Fact]
    public async Task ImportsGetsListsAndDeletesAnExampleDocument() {
      var client = RealApiClient.CreateClient();
      var name = RealApiHelpers.GetUniqueName("example-document");
      var path = Path.Combine(Fixtures.TempDir(), "example-document.txt");
      File.WriteAllText(path, ExampleText);
      string? exampleDocumentId = null;
      try {
        var job = await RealApiHelpers.RetryWhileQuotaExceeded(
              () => client.ImportExampleDocumentFromFilepathAsync(
                    path,
                    new ImportExampleDocumentOptions { DisplayName = name, Timeout = RealApiHelpers.JobTimeout }),
              () => RealApiHelpers.DeleteStaleExampleDocuments(client));
        exampleDocumentId = job.ExampleDocumentId;
        Assert.Equal(ExampleDocumentJobStatus.Completed, job.Status);
        Assert.NotEmpty(exampleDocumentId!);

        var fetched = await RealApiHelpers.RetryWhileNotFound(() => client.GetExampleDocumentAsync(exampleDocumentId!));
        Assert.Equal(exampleDocumentId, fetched.ExampleDocumentId);
        Assert.Equal(name, fetched.Name);

        var listed = false;
        for (var page = 0; !listed && page < 20; page++) {
          var documents = await client.ListExampleDocumentsAsync(page, 100);
          if (documents.Length == 0) {
            break;
          }

          listed = documents.Any(document => document.ExampleDocumentId == exampleDocumentId);
        }

        Assert.True(listed);
      } finally {
        if (exampleDocumentId != null) {
          await client.DeleteExampleDocumentAsync(exampleDocumentId);
        }
      }
    }
  }
}
