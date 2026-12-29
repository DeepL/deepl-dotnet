// Copyright 2025 DeepL SE (https://www.deepl.com)
// Use of this source code is governed by an MIT
// license that can be found in the LICENSE file.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DeepL;

namespace DeepLTests.RealApi {
  internal static class RealApiHelpers {
    private static readonly string RunId =
          DateTime.UtcNow.ToString("yyyyMMddHHmm") + "-" + Guid.NewGuid().ToString("N").Substring(0, 6);

    /// <summary>Name for a resource created by this test run, e.g. sdktest-dotnet-202610151530-k3f9qz-glossary.</summary>
    internal static string GetUniqueName(string label) => $"{NamePrefix}{RunId}-{label}";

    /// <summary>Prefix of the names of all resources created by this suite.</summary>
    private const string NamePrefix = "sdktest-dotnet-";

    /// <summary>Age after which a resource of this suite is no longer in use by any test run.</summary>
    internal static readonly TimeSpan StaleAge = TimeSpan.FromHours(1);

    /// <summary>Time limit for waiting on a job that takes a minute or more.</summary>
    internal static readonly TimeSpan JobTimeout = TimeSpan.FromMinutes(3);

    /// <summary>A new resource can be briefly invisible, so retry while the API reports it as not found.</summary>
    internal static async Task<T> RetryWhileNotFound<T>(Func<Task<T>> action) {
      for (var attempt = 0;; attempt++) {
        try {
          return await action();
        } catch (NotFoundException) when (attempt < 9) {
          await Task.Delay(TimeSpan.FromSeconds(1));
        }
      }
    }

    /// <summary>Longest time to keep retrying a creation while the API reports the quota as exceeded.</summary>
    internal static readonly TimeSpan QuotaRetryLimit = TimeSpan.FromMinutes(3);

    private static readonly Random Jitter = new Random();

    /// <summary>
    ///   Creates a resource, retrying after a random delay of 10 to 30 seconds while the API answers HTTP 456 (quota
    ///   exceeded), for at most <paramref name="limit" /> of waiting. The client library pipelines share one test
    ///   account and often run at the same time, so a limit on stored items can be reached briefly. A quota error that
    ///   lasts longer still fails the test.
    /// </summary>
    /// <param name="create">Creates the resource; must not have created anything when it fails with HTTP 456.</param>
    /// <param name="cleanUp">
    ///   Runs once before the first retry, to delete resources that earlier runs left behind and that count towards
    ///   the limit. Its errors are ignored.
    /// </param>
    /// <param name="limit">Total waiting time, <see cref="QuotaRetryLimit" /> by default.</param>
    /// <param name="delay">Waits the given time, <see cref="Task.Delay(TimeSpan)" /> by default.</param>
    internal static async Task<T> RetryWhileQuotaExceeded<T>(
          Func<Task<T>> create,
          Func<Task>? cleanUp = null,
          TimeSpan? limit = null,
          Func<TimeSpan, Task>? delay = null) {
      var maxWait = limit ?? QuotaRetryLimit;
      var waited = TimeSpan.Zero;
      for (var attempt = 1;; attempt++) {
        try {
          return await create();
        } catch (Exception exception) when (IsQuotaExceeded(exception)) {
          TimeSpan next;
          lock (Jitter) {
            next = TimeSpan.FromSeconds(10 + 20 * Jitter.NextDouble());
          }

          if (waited + next > maxWait) {
            throw new TimeoutException(
                  $"The API still reported the quota as exceeded after {attempt} attempts over " +
                  $"{waited.TotalSeconds:F0} s: {exception.Message}",
                  exception);
          }

          if (attempt == 1 && cleanUp != null) {
            try {
              await cleanUp();
            } catch (Exception) {
              // Best effort: a failed cleanup must not fail the test or hide the quota error.
            }
          }

          await (delay ?? Task.Delay)(next);
          waited += next;
        }
      }
    }

    /// <summary>
    ///   Whether the exception is HTTP 456, directly or as the cause of an example document import that created no job.
    /// </summary>
    private static bool IsQuotaExceeded(Exception exception) =>
          exception is QuotaExceededException ||
          (exception is ExampleDocumentJobException jobException && jobException.JobId == null &&
           jobException.InnerException is QuotaExceededException);

    /// <summary>
    ///   Whether a resource was left behind by this suite: its name has the suite's prefix and it is older than
    ///   <see cref="StaleAge" />, so no running test can still use it.
    /// </summary>
    internal static bool IsStale(string name, DateTime? creationTime, DateTime utcNow) =>
          name.StartsWith(NamePrefix, StringComparison.Ordinal) && creationTime != null &&
          utcNow - creationTime.Value.ToUniversalTime() > StaleAge;

    /// <summary>Deletes the example documents that <see cref="IsStale" /> selects.</summary>
    internal static Task DeleteStaleExampleDocuments(DeepLClient client) =>
          DeleteStale(
                async page => (await client.ListExampleDocumentsAsync(page, 100))
                      .Select(document => (document.ExampleDocumentId, document.Name, (DateTime?)document.CreationTime))
                      .ToArray(),
                id => client.DeleteExampleDocumentAsync(id));

    /// <summary>Deletes the translation memories that <see cref="IsStale" /> selects.</summary>
    internal static Task DeleteStaleTranslationMemories(DeepLClient client) =>
          DeleteStale(
                async page => (await client.ListTranslationMemoriesAsync(page, 100))
                      .Select(memory => (memory.TranslationMemoryId, memory.Name, memory.CreationTime))
                      .ToArray(),
                id => client.DeleteTranslationMemoryAsync(id));

    /// <summary>
    ///   Lists all pages of resources and deletes those that <see cref="IsStale" /> selects. A failed delete, for
    ///   example of a resource that another run deleted first, does not stop the others.
    /// </summary>
    /// <param name="listPage">Lists one page of resources as (ID, name, creation time).</param>
    /// <param name="delete">Deletes the resource with the given ID.</param>
    internal static async Task DeleteStale(
          Func<int, Task<(string Id, string Name, DateTime? CreationTime)[]>> listPage,
          Func<string, Task> delete) {
      var stale = new List<string>();
      for (var page = 0; page < 20; page++) {
        var items = await listPage(page);
        if (items.Length == 0) {
          break;
        }

        stale.AddRange(items.Where(item => IsStale(item.Name, item.CreationTime, DateTime.UtcNow))
              .Select(item => item.Id));
      }

      foreach (var id in stale) {
        try {
          await delete(id);
        } catch (DeepLException) {
          // Best effort: another run may have deleted it first.
        }
      }
    }
  }
}
