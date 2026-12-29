// Copyright 2026 DeepL SE (https://www.deepl.com)
// Use of this source code is governed by an MIT
// license that can be found in the LICENSE file.

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DeepL;
using DeepLTests.RealApi;
using Xunit;

namespace DeepLTests.Offline {
  /// <summary>Checks the real-API suite's retry on HTTP 456 without sending requests or waiting.</summary>
  public sealed class QuotaRetryTest {
    private readonly List<TimeSpan> _delays = new List<TimeSpan>();

    private Task RecordDelay(TimeSpan delay) {
      _delays.Add(delay);
      return Task.CompletedTask;
    }

    [Fact]
    public async Task RetriesUntilTheQuotaIsAvailable() {
      var calls = 0;
      var result = await RealApiHelpers.RetryWhileQuotaExceeded(
            () => ++calls < 3
                  ? throw new QuotaExceededException("Quota exceeded")
                  : Task.FromResult("created"),
            delay: RecordDelay);
      Assert.Equal("created", result);
      Assert.Equal(3, calls);
      Assert.Equal(2, _delays.Count);
      Assert.All(_delays, delay => Assert.InRange(delay.TotalSeconds, 10, 30));
    }

    [Fact]
    public async Task CleansUpOnceBeforeTheFirstRetry() {
      var calls = 0;
      var cleanUps = 0;
      await RealApiHelpers.RetryWhileQuotaExceeded(
            () => {
              Assert.Equal(calls == 0 ? 0 : 1, cleanUps);
              return ++calls < 4 ? throw new QuotaExceededException("Quota exceeded") : Task.FromResult(0);
            },
            () => {
              cleanUps++;
              return Task.CompletedTask;
            },
            delay: RecordDelay);
      Assert.Equal(4, calls);
      Assert.Equal(1, cleanUps);
    }

    [Fact]
    public async Task IgnoresCleanupFailures() {
      // Overlapping cleanups: another run already deleted the first stale item.
      var old = DateTime.UtcNow.AddHours(-2);
      var deleted = new List<string>();
      await RealApiHelpers.DeleteStale(
            page => Task.FromResult(
                  page == 0
                        ? new[] {
                          ("gone", "sdktest-dotnet-a", (DateTime?)old), ("left", "sdktest-dotnet-b", (DateTime?)old)
                        }
                        : new (string, string, DateTime?)[0]),
            id => {
              if (id == "gone") {
                throw new NotFoundException("Not found");
              }

              deleted.Add(id);
              return Task.CompletedTask;
            });
      Assert.Equal(new[] { "left" }, deleted);

      // A cleanup that fails entirely neither fails the creation nor replaces the quota error.
      var calls = 0;
      var result = await RealApiHelpers.RetryWhileQuotaExceeded(
            () => ++calls < 2 ? throw new QuotaExceededException("Quota exceeded") : Task.FromResult("created"),
            () => throw new InvalidOperationException("Listing failed"),
            delay: RecordDelay);
      Assert.Equal("created", result);
      var exception = await Assert.ThrowsAsync<TimeoutException>(
            () => RealApiHelpers.RetryWhileQuotaExceeded<int>(
                  () => throw new QuotaExceededException("Quota exceeded"),
                  () => throw new InvalidOperationException("Listing failed"),
                  delay: RecordDelay));
      Assert.IsType<QuotaExceededException>(exception.InnerException);
    }

    [Theory]
    [InlineData("sdktest-dotnet-202612281054-abc123-example-document", 61, true)]
    [InlineData("sdktest-dotnet-202612281054-abc123-example-document", 59, false)]
    [InlineData("sdktest-java-202612281054-abc123-example-document", 600, false)]
    [InlineData("customer document", 600, false)]
    public void DeletesOnlyOldResourcesOfThisSuite(string name, int ageMinutes, bool stale) {
      var now = new DateTime(2026, 12, 29, 12, 0, 0, DateTimeKind.Utc);
      Assert.Equal(stale, RealApiHelpers.IsStale(name, now.AddMinutes(-ageMinutes), now));
      Assert.False(RealApiHelpers.IsStale(name, null, now));
    }

    [Fact]
    public async Task RetriesAnExampleDocumentImportThatCreatedNoJob() {
      var calls = 0;
      await RealApiHelpers.RetryWhileQuotaExceeded(
            () => ++calls < 2
                  ? throw new ExampleDocumentJobException(
                        "import failed", new QuotaExceededException("Quota exceeded"), null, null)
                  : Task.FromResult(0),
            delay: RecordDelay);
      Assert.Equal(2, calls);
    }

    [Fact]
    public async Task FailsWhenTheQuotaStaysExceeded() {
      var calls = 0;
      var exception = await Assert.ThrowsAsync<TimeoutException>(
            () => RealApiHelpers.RetryWhileQuotaExceeded<int>(
                  () => {
                    calls++;
                    throw new QuotaExceededException("Quota exceeded");
                  },
                  limit: TimeSpan.FromMinutes(3),
                  delay: RecordDelay));
      Assert.IsType<QuotaExceededException>(exception.InnerException);
      Assert.Contains("quota as exceeded", exception.Message);
      Assert.Equal(calls - 1, _delays.Count);
      var waited = TimeSpan.Zero;
      _delays.ForEach(delay => waited += delay);
      Assert.InRange(waited.TotalMinutes, 2.5, 3);
    }

    [Fact]
    public async Task DoesNotRetryOtherErrors() {
      var calls = 0;
      await Assert.ThrowsAsync<AuthorizationException>(
            () => RealApiHelpers.RetryWhileQuotaExceeded<int>(
                  () => {
                    calls++;
                    throw new AuthorizationException("Forbidden");
                  },
                  delay: RecordDelay));
      Assert.Equal(1, calls);
      Assert.Empty(_delays);
    }

    [Fact]
    public async Task DoesNotRetryAnImportWhoseJobWasCreated() {
      await Assert.ThrowsAsync<ExampleDocumentJobException>(
            () => RealApiHelpers.RetryWhileQuotaExceeded<int>(
                  () => throw new ExampleDocumentJobException(
                        "import failed", new QuotaExceededException("Quota exceeded"), "job-id", null),
                  delay: RecordDelay));
      Assert.Empty(_delays);
    }
  }
}
