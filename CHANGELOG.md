# Changelog
All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

## [2.2.0] - 2026-12-23
### Added
- Added `DocumentTranslateOptions.TranslationMemoryIds` (up to 5 translation memories, sent comma-joined as
  `translation_memory_ids`) and `DocumentTranslateOptions.CustomInstructions` (sent as a JSON array in
  `custom_instructions`). Empty lists are not sent; a `null` entry throws an `ArgumentNullException`.
  `TranslationMemoryThreshold` now also works with a non-empty `TranslationMemoryIds` instead of `TranslationMemory`.

## [2.1.0] - 2026-12-11
### Added
- Added `TextTranslateOptions.Customizations`, a `TranslationCustomizations` object sent as the `customizations`
  object of text translation, with `GlossaryIds`, `StyleRule`, `CustomInstructions`, `TranslationMemories` (a list of
  `TranslationMemoryCustomization` with `TranslationMemory` and `Threshold`), `ExampleDocumentIds` and `OnNoMatch`
  (`OnNoMatch.Fail`, `OnNoMatch.Skip` or any string). Only set properties are sent. Combining it with `Glossary`,
  `GlossaryIds`, `StyleRule`, `StyleProfile`, `TranslationMemory`, `TranslationMemoryThreshold` or
  `CustomInstructions` throws the new `CustomizationsConflictException`, an `ArgumentException`, without sending a
  request.
- Added example documents: `ListExampleDocumentsAsync()`, `GetExampleDocumentAsync()`, `DeleteExampleDocumentAsync()`,
  `CreateExampleDocumentImportAsync()`, `UploadExampleDocumentFileAsync()`, `GetExampleDocumentJobAsync()`,
  `WaitUntilExampleDocumentJobDoneAsync()` and the `ImportExampleDocumentFromFilepathAsync()` helper, declared on the
  new `IExampleDocumentManager` interface, with the models `ExampleDocumentInfo`, `ExampleDocumentImport`,
  `ExampleDocumentJob`, `ExampleDocumentJobResult` and `ExampleDocumentJobStatus`, the options
  `CreateExampleDocumentImportOptions` and `ImportExampleDocumentOptions`, and `ExampleDocumentJobException`.
  `ExampleDocumentInfo` converts implicitly to its ID, so it can be used in `TranslationCustomizations.ExampleDocumentIds`.
- Added `DeepLAdminClient.GetLanguagePairUsageAnalyticsAsync()` for language pair usage analytics
  (`GET /v2/admin/analytics/language-pairs`), with `DateTime` and string dates, the new `LanguagePairUsageGroupBy` enum
  or a string for `groupBy`, `CustomTagUsageAggregateBy` or a string for `aggregateBy`, and `page`. It returns the new
  `LanguagePairUsageReport` with `LanguagePairUsage` entries, whose `Usage` is an `AdminUsageBreakdown`.
- Added `TextResult.Customizations`, a `TextResultCustomizations` with `GlossaryIds`, `SkippedTranslationMemories`
  (`SkippedTranslationMemory` with `TranslationMemoryId` and `Reason`) and `TranslationMemorySearchCapped`; `null` if
  the response does not contain them.
- Added `TextTranslateOptions.ShowTranslationMemoryMatches`, sent as `show_translation_memory_matches` when set, and
  `TextResultCustomizations.TranslationMemoryMatches`, an array of the new `TranslationMemoryMatch` with
  `TranslationMemoryId`, `SegmentId`, `MatchScore` and `TextRanges` (the new `TextRange` with `Start` and `End`, in
  Unicode code points); `null` if the response does not contain it.

### Deprecated
- Deprecated `TextTranslateOptions.Glossary`, `GlossaryIds`, `StyleRule`, `TranslationMemory`,
  `TranslationMemoryThreshold` and `CustomInstructions` with `[Obsolete]`; use `Customizations.GlossaryIds`,
  `Customizations.StyleRule`, `Customizations.TranslationMemories` and `Customizations.CustomInstructions` instead.
  They keep working until the next major version. `DocumentTranslateOptions` is unchanged.

### Fixed
- Update `System.Text.Json` to 10.0.16 for netstandard2.0 (CVE-2026-128145).

## [2.0.1] - 2026-12-02
### Fixed
- `TranslateTextAsync()` and other methods no longer throw `DeepLException: Failed to deserialize JSON in received
  response` when the response is larger than about 16 KB and contains fields such as `tag_handling_version`
  (regression in 1.23.0).
  - Thanks to [rlv-dan](https://github.com/rlv-dan) for the report in [#82](https://github.com/DeepL/deepl-dotnet/issues/82)

## [2.0.0] - 2026-11-24
TL;DR: this release has breaking changes. See [Upgrading to 2.0.0](upgrading_to_v2.md) for how to adapt.

### Added
- Added the interfaces `ITextTranslator` (`TranslateTextAsync()`), `IDocumentTranslator` (`TranslateDocumentAsync()`,
  `TranslateDocumentUploadAsync()`, `TranslateDocumentGetStatusAsync()`, `TranslateDocumentWaitUntilDoneAsync()`,
  `TranslateDocumentDownloadAsync()`, all overloads), `ILanguageProvider` (`GetSourceLanguagesAsync()`,
  `GetTargetLanguagesAsync()`, `GetGlossaryLanguagesAsync()`) and `IUsageProvider` (`GetUsageAsync()`), implemented
  by `DeepLClient`. They take the place of the removed `ITranslator`, for example for mocking.
- **Breaking:** `IGlossaryManager` now also declares the v2 glossary methods `CreateGlossaryAsync()`, `CreateGlossaryFromCsvAsync()`,
  `GetGlossaryAsync()`, `WaitUntilGlossaryReadyAsync()`, `ListGlossariesAsync()`, `GetGlossaryEntriesAsync()` and
  `DeleteGlossaryAsync()`. Classes implementing `IGlossaryManager` themselves must add them.
- **Breaking:** `IGlossaryManager` now also declares the `DeepLClient` overloads that take `CreateMultilingualGlossaryOptions`,
  `ReplaceMultilingualGlossaryDictionaryOptions` or `BaseRequestOptions`, the `MultilingualGlossaryInfo` overloads
  of `GetMultilingualGlossaryAsync()` and `UpdateMultilingualGlossaryNameAsync()`, and both
  `UpdateMultilingualGlossaryAsync()` overloads. Classes implementing `IGlossaryManager` themselves must add them.
- **Breaking:** `ITranslationMemoryManager` now also declares the `DeepLClient` overloads that take
  `TranslationMemorySegmentsOptions`, `CreateTranslationMemoryImportOptions`, `ImportTranslationMemoryOptions`, a
  timeout or a `TranslationMemoryJob`. Classes implementing `ITranslationMemoryManager` themselves must add them.
- **Breaking:** `IWriter` now also declares both `CorrectTextAsync()` overloads. Classes implementing `IWriter` themselves must
  add them.
- **Breaking:** `IStyleRuleManager` now also declares the `DeepLClient` overloads that take a `StyleRuleInfo` or
  `CustomInstruction`, and those that take `CreateStyleRuleOptions`, `UpdateStyleRuleNameOptions`,
  `UpdateStyleRuleConfiguredRulesOptions`, `CreateStyleRuleCustomInstructionOptions` or
  `UpdateStyleRuleCustomInstructionOptions`. Classes implementing `IStyleRuleManager` themselves must add them.

### Changed
- **Breaking:** The package now targets `net8.0` and `netstandard2.0`; the `net5.0` target is removed. .NET 5, 6 and 7
  applications now use the `netstandard2.0` build, which has no separate connect timeout (see
  `PerRetryConnectionTimeout` in the README) and does not honour cancellation while it copies a translation
  memory export to a stream. The library is supported on .NET 8 and later, and on .NET Framework 4.6.2 and later.
  Move applications on .NET 5, 6 or 7 to .NET 8 or later.
- **Breaking:** The `System.Text.Json` dependency is now `10.0.14` and applies to the `netstandard2.0` build only; `net8.0` uses
  the framework's own `System.Text.Json`. Applications on `netstandard2.0` platforms that pin an older
  `System.Text.Json` must raise it to at least `10.0.14`.
- **Breaking:** The `Microsoft.Extensions.Http.Polly` dependency is now `8.0.33` (still Polly 7). Retry and timeout behaviour
  are unchanged. Applications that pin `Microsoft.Extensions.Http` or `Microsoft.Extensions.Http.Polly` below 8.0
  must raise them.
- **Breaking:** The library is now tested on .NET 8 and .NET 10, instead of .NET 5 and .NET Core 3.1; the `netstandard2.0` build
  is tested on the .NET 8 runtime. .NET Core 3.1 and .NET 5 to 7 are not supported: the `System.Text.Json` 10 and
  `Microsoft.Extensions.Http` 8 dependencies do not support them, and applications targeting them get a build
  warning that the package "doesn't support" their target framework (an error with `TreatWarningsAsErrors`). Set
  the `SuppressTfmSupportBuildWarnings` MSBuild property to `true` to silence it, at your own risk.
- **Breaking:** Glossary endpoints (v2 and v3 multilingual) now throw `NotFoundException` on HTTP 404, like every other endpoint;
  they threw its subclass `GlossaryNotFoundException` before. Code catching `NotFoundException` is unaffected.
  Catch `NotFoundException` instead of `GlossaryNotFoundException`.
- **Breaking:** `DeepL.Internal.LargeFormUrlEncodedContent`, `MultilingualGlossaryDictionaryEntriesResult` and the
  `MultilingualGlossaryDictionaryEntries` constructor taking a `MultilingualGlossaryDictionaryEntriesResult` are now
  internal. Construct `MultilingualGlossaryDictionaryEntries` from the language codes and a `GlossaryEntries`
  object instead.
- **Breaking:** `StyleRuleInfo.ConfiguredRules` is now a `Dictionary<string, Dictionary<string, string>>`, the API's
  `configured_rules` object as sent (category to rule to value, keyed by the API names), the same shape
  `CreateStyleRuleAsync()` and `UpdateStyleRuleConfiguredRulesAsync()` take. Categories the removed
  `ConfiguredRules` class lacked are no longer dropped. Replace `rule.ConfiguredRules?.DatesAndTimes` with
  `rule.ConfiguredRules?["dates_and_times"]` (or `TryGetValue("dates_and_times", ...)`), and likewise for the other
  categories. The `IStyleRuleManager` methods `CreateStyleRuleAsync()` and `UpdateStyleRuleConfiguredRulesAsync()`
  now take this map too, and so does the `StyleRuleInfo` constructor.
- **Breaking:** Text translation, rephrasing and correction, v2 glossary creation, and v3 glossary creation, renaming and
  dictionary updates (`CreateMultilingualGlossaryAsync()`, `CreateMultilingualGlossaryFromCsvAsync()`,
  `UpdateMultilingualGlossaryNameAsync()`, `UpdateMultilingualGlossaryDictionaryAsync()` and
  `UpdateMultilingualGlossaryDictionaryFromCsvAsync()`) now send JSON request bodies instead of form-encoded ones.
  `text`, the tag lists, `custom_instructions` and `glossary_ids` are sent as JSON arrays, the v3 `dictionaries` as
  an array of objects, and booleans and numbers with their JSON types. Code that intercepts or asserts on request
  bodies (proxies, test doubles) sees JSON with `Content-Type: application/json`. Document upload stays multipart,
  with `glossary_ids` comma-separated as before. Such code must parse the JSON body instead of form fields.
- **Breaking:** `BaseRequestOptions.ExtraBodyParameters` (on every options class, including those of `DeepLAdminClient`) is now a
  `Dictionary<string, object?>`, so extra parameters can be booleans, numbers, arrays or objects. In JSON bodies each
  value is sent with its JSON type, and a `null` value is sent as JSON `null`. In the multipart document
  upload, strings are sent as given, collections comma-joined, booleans as `true`/`false`, numbers in the invariant
  culture and other values as their JSON text. The API does not convert types, so a string for a field it types as
  boolean, number or array (for example `["outline_detection"] = "0"`) is now rejected: pass the typed value
  (`["outline_detection"] = false`) or use the matching option. Collection initializers with string values compile
  unchanged; variables or helpers declared as `Dictionary<string, string>` must be declared as
  `Dictionary<string, object?>`.
- **Breaking:** `TranslateDocumentAsync()` (all overloads) now returns `Task<DocumentStatus>`, the final status of the
  translation (for example with `BilledCharacters`). Code that awaits it without using a result compiles unchanged;
  classes implementing `IDocumentTranslator` must change the return type.
- **Breaking:** `TranslateDocumentWaitUntilDoneAsync()` (both overloads) now returns `Task<DocumentStatus>`, the final status with
  status done, instead of discarding it. Classes implementing `IDocumentTranslator` must change the return type.
- **Breaking:** `TranslateDocumentAsync()` no longer wraps a cancellation requested through its `CancellationToken` in a
  `DocumentTranslationException`: the `OperationCanceledException` (usually a `TaskCanceledException`) propagates
  as is, as in the step methods. Code catching `DocumentTranslationException` to detect cancellation must catch
  `OperationCanceledException` instead. Timeouts and other failures are still wrapped.
- **Breaking:** `TranslateDocumentAsync(FileInfo, ...)` and `TranslateDocumentUploadAsync(FileInfo, ...)` now throw an
  `ArgumentException` before any request when the input file does not exist or is a directory, instead of a
  `FileNotFoundException`, `DirectoryNotFoundException` or `UnauthorizedAccessException`. Other local file failures of
  `TranslateDocumentAsync(FileInfo, ...)` (the input cannot be read, the output file already exists or cannot be
  created) now throw a `DocumentTranslationException` with the `IOException` or `UnauthorizedAccessException` as
  `InnerException`, still before any request; an existing output file is still left unchanged. Catch
  `ArgumentException` and `DocumentTranslationException` instead of the I/O exceptions.
- **Breaking:** `TranslationMemoryJob.Done` and `TranslationMemoryJobResult.Done` are now `true` only for
  `TranslationMemoryJobStatus.Completed`; a failed or expired job is no longer done (check `Ok` for those). Code that
  used `Done` to mean "finished, successfully or not" must check `Done || !Ok`.
  `WaitUntilTranslationMemoryJobDoneAsync()` still returns a completed job and throws a `DeepLException` for a failed or expired one.
- **Breaking:** `ImportTranslationMemoryFromFilepathAsync()` and `ExportTranslationMemoryToFilepathAsync()` now wrap local file
  failures in a `TranslationMemoryJobException` (see below), with the original `IOException` or
  `UnauthorizedAccessException` as `InnerException`: an input file that cannot be read, an output file that already
  exists or cannot be created, and errors writing the output. The checks still run before any job is created, and a
  missing input file still throws an `ArgumentException`. Catch `DeepLException` or
  `TranslationMemoryJobException` instead of the I/O exceptions.
- **Breaking:** `TextResult.BilledCharacters` is now a `long` and `DocumentStatus.BilledCharacters` a `long?`, so counts above
  `int.MaxValue` are kept; `DocumentStatus` read such a count as `null` before. The `TextResult` and
  `DocumentStatus` constructors take `long` and `long?`. Code assigning the value to an `int` must cast or use
  `long`.
- **Breaking:** `TranslationMemoryJobResult.SkippedSegmentCount` is now a `long?` instead of an `int?`. The
  `TranslationMemoryJobResult` constructor takes a `long?`. Code assigning it to an `int?` must cast or use `long?`.
- **Breaking:** `TranslationMemoryJob.Product` is now a non-nullable `string`, and `CreationTime` and `UpdatedTime` are non-nullable
  `DateTime`s; a job response without one of them throws a `DeepLException`. The `TranslationMemoryJob`
  constructor takes them as required parameters after `results`. Remove null checks and `.Value` on these
  properties.
- **Breaking:** `Usage.AnyLimitReached` is replaced by `Usage.AnyCharacterLimitReached`: `true` if the account's character limit
  (`Character`) or this API key's character limit (`ApiKeyCharacter`) is reached. The speech minutes have their own
  details (`SpeechToTextMinutes`, `SpeechToSpeechMinutes`). Code that needs only the account-wide limit must check
  `Character` directly.
- **Breaking:** operations that create a resource are now retried only when the request was not sent: after HTTP 429
  and after a transient network failure before any request byte is written, such as a name resolution failure, a
  refused, reset or timed-out connection, an unreachable host or network, or a reset or timeout in the TLS handshake
  or the proxy tunnel. A TLS or certificate error and an error answer of a proxy are never retried. They are
  `TranslateDocumentAsync()` and `TranslateDocumentUploadAsync()`, `CreateGlossaryAsync()`,
  `CreateGlossaryFromCsvAsync()`, `CreateMultilingualGlossaryAsync()`, `CreateMultilingualGlossaryFromCsvAsync()`,
  `CreateStyleRuleAsync()`, `CreateStyleRuleCustomInstructionAsync()`, `CreateStyleProfileAsync()`,
  `CreateSpokenTermsAsync()`, `CreateTranslationMemoryImportAsync()` and `CreateTranslationMemoryExportAsync()`, like
  `DeepLAdminClient.CreateDeveloperKeyAsync()` before. After a 5xx, a timeout or a broken connection they no longer
  retry, and `DeepLException.ShouldRetry` is `false`, because the resource may already exist; check whether it exists
  before creating it again. `ImportTranslationMemoryFromFilepathAsync()` and
  `ExportTranslationMemoryToFilepathAsync()` create their jobs the same way.
- **Breaking:** a response body cut off mid-read (the connection breaks after the status line) is now retried like a
  connection reset, by every method except the resource creates above. It was not retried before.
- **Breaking:** a response body cut off mid-read now throws a `ConnectionException` with `ShouldRetry` `true` for the
  resource creates above and `DeepLAdminClient.CreateDeveloperKeyAsync()` too, which do not retry it themselves; it
  was `false` for them before. This also applies to an `HttpClient` from `ClientFactory`: the client now reads the
  response body after the headers, so a cut-off body is told apart from a failure to send.
- **Breaking:** `UpdateMultilingualGlossaryNameAsync()` now throws an `ArgumentException` for an empty or whitespace
  glossary ID (also from a `MultilingualGlossaryInfo`), like `UpdateMultilingualGlossaryAsync()`. An empty ID sent
  the request to the glossary collection path before, and a whitespace ID was sent as the ID.
- **Breaking:** creating a `DeepLClient` or `DeepLAdminClient` now throws an `ArgumentException` if the `Proxy` option
  is not an absolute `http` or `https` URL. A relative URL threw an `InvalidOperationException` before, and another
  scheme, for example `ftp://`, was accepted and failed only at the first request.
- **Breaking:** Error messages now include the API's message from a nested `error.message` field of the response body, as the API
  sends for some statuses (for example 414, 500 and 503), when there is no top-level `message`. It was dropped before.
  Code that compares the whole message must match its start or check `HttpStatusCode` instead.
- **Breaking:** `UploadTranslationMemoryFileAsync()` now throws an `ArgumentException` if the upload URL is not an
  absolute `http` or `https` URL, before reading the stream. It threw a `UriFormatException` for an unparsable URL
  before, and a `ConnectionException` at the request for a relative path such as `/upload` or another scheme such as
  `ftp://`.
- **Breaking:** `DownloadTranslationMemoryExportAsync()` now throws a `DeepLException` instead of an
  `ArgumentException` if the job has no download URL: the job state comes from the API. Catch `DeepLException`.
- **Breaking:** `ImportTranslationMemoryFromFilepathAsync()` and `ExportTranslationMemoryToFilepathAsync()` now wrap
  every failure in the new `TranslationMemoryJobException` (a `DeepLException`), with the cause as `InnerException`:
  local file errors, argument errors, API errors, a failed or expired job and an expired timeout. Once the job was
  created, `JobId` is set and `Job` holds its last retrieved state; `HttpStatusCode` and `ShouldRetry` are copied
  from a `DeepLException` cause. A missing input file still throws an `ArgumentException` before any request, an
  empty input file now throws before any request too, and cancellation through the `CancellationToken` is not
  wrapped. Code catching `DeepLException` still catches it; code catching a subclass such as `NotFoundException`
  must catch `TranslationMemoryJobException` and check `InnerException`.
- Headers from the `Headers` option that .NET classes as content headers (for example `Content-Language` or
  `Content-Encoding`) are now sent on the content of requests with a body, replacing the client's value, and are not
  sent on requests without a body. Every request failed with a `ConnectionException` ("Unexpected request failure")
  before.
- **Breaking:** creating a `DeepLClient` or `DeepLAdminClient` now throws an `ArgumentException` if the `ServerUrl`
  option is not an absolute `http` or `https` URL. An unparsable URL threw a `UriFormatException` before, and another
  scheme, for example `ftp://`, was accepted and failed only at the first request. Catch `ArgumentException` instead
  of `UriFormatException`.
- **Breaking:** a `null` value in `ExtraBodyParameters` is now sent as JSON `null` in the bodies that became JSON (text
  translation, rephrasing and correction, and v3 glossary creation, renaming and dictionary updates), where 1.x sent
  an empty form value; leave the key out to not send it. In a document upload a `null` value now removes the key,
  where 1.x threw an `ArgumentNullException`.
- **Breaking:** `UpdateMultilingualGlossaryDictionaryFromCsvAsync()` and `ReplaceMultilingualGlossaryDictionaryFromCsvAsync()` now
  throw an `ArgumentException` for empty or whitespace-only CSV content, without sending a request. The request was
  sent to the API before. Catch `ArgumentException` for empty CSV content.
- **Breaking:** the overloads taking a `MultilingualGlossaryInfo`, `TranslationMemoryInfo`, `TranslationMemoryJob`,
  `StyleProfile` or `SpokenTerms` now throw an `ArgumentNullException` (an `ArgumentException`) for a `null` object,
  without sending a request. They threw a `NullReferenceException` before. `ExportTranslationMemoryToFilepathAsync()`
  throws a `TranslationMemoryJobException` with the `ArgumentNullException` as its cause instead. Catch
  `ArgumentException` instead of `NullReferenceException`.
- **Breaking:** `DeepLAdminClient.CreateDeveloperKeyAsync()` is now retried after every transient network failure
  raised before the request is written: besides name resolution failures, refused connections and connect timeouts
  also an unreachable host or network, a reset or timeout while connecting to the server or proxy, in the proxy tunnel
  or in the TLS handshake. The same failures after the request was written are not retried. It threw a
  `ConnectionException` with `ShouldRetry` `false` after one attempt before; `ShouldRetry` is `true` now. On .NET 8
  and later the connect timeout (half of `PerRetryConnectionTimeout`) also covers the proxy tunnel and the TLS
  handshake. Migration: none needed; code that retries `CreateDeveloperKeyAsync()` itself after such an error now sees
  the library's retries first.
- **Breaking:** on .NET Framework a failure to resolve the proxy's name
  (`WebExceptionStatus.ProxyNameResolutionFailure`) is retried like a failure to resolve the server's name and has
  `ShouldRetry` `true`; it was not retried before.
- **Breaking:** language codes are checked before any request, by one rule: a required code that is `null` or empty or
  whitespace-only throws, and an optional one that is empty or whitespace-only throws (`null` leaves it unset). A
  `null` target language of `TranslateTextAsync()`, `TranslateDocumentUploadAsync()` and `TranslateDocumentAsync()`
  throws an `ArgumentNullException` (an `ArgumentException`; for `TranslateDocumentAsync()` it is the `InnerException`
  of the `DocumentTranslationException`) instead of a `NullReferenceException`. A whitespace-only source or target
  language of those methods, of `RephraseTextAsync()` and of `CorrectTextAsync()` throws an `ArgumentException` too;
  it was sent to the API before. An empty, whitespace-only or `null` language of a dictionary in
  `CreateMultilingualGlossaryAsync()` and `UpdateMultilingualGlossaryAsync()`, of a term list of the spoken terms
  creates, updates and `ReplaceSpokenTermsListAsync()`, and the `lang` of `GetSpokenTermsEntriesAsync()` and
  `DeleteSpokenTermsListAsync()` throws an `ArgumentException` instead of being sent to the API. An empty or
  whitespace-only `sourceLanguage` of a custom instruction in `CreateStyleRuleAsync()`,
  `CreateStyleRuleCustomInstructionAsync()` and `UpdateStyleRuleCustomInstructionAsync()` throws an
  `ArgumentException`; `null` still leaves it unset.
- **Breaking:** an empty or whitespace-only `Glossary`, `StyleRule`, `StyleProfile` or `TranslationMemory`, and an
  empty or whitespace-only entry of `GlossaryIds`, in `TextTranslateOptions` or `DocumentTranslateOptions` now throw an
  `ArgumentException` without sending a request (for `TranslateDocumentAsync()` it is the `InnerException` of the
  `DocumentTranslationException`). They were sent to the API before. Leave the option unset (`null`) instead.
- **Breaking:** the `CustomInstruction` parameter of the `GetStyleRuleCustomInstructionAsync()`,
  `UpdateStyleRuleCustomInstructionAsync()` and `DeleteStyleRuleCustomInstructionAsync()` overloads is renamed from
  `instruction` to `instructionId`, the name it has in the overloads taking an ID. Calls that pass it by name must use
  `instructionId:`.
- **Breaking:** a `null` text, texts list or text entry in `TranslateTextAsync()`, `RephraseTextAsync()` and
  `CorrectTextAsync()`, a `null` entry of `GlossaryIds`, `IgnoreTags`, `NonSplittingTags`, `SplittingTags` or
  `CustomInstructions`, and a `null` argument of the `TextTranslateOptions` constructors now throw an
  `ArgumentNullException` (an `ArgumentException`) naming it before any request. They threw a `NullReferenceException`,
  an `ArgumentNullException` naming `source` (a `null` list), or sent the request before. Catch `ArgumentException`
  (or `ArgumentNullException`) instead of `NullReferenceException`.
- **Breaking:** a `null` input or output file or stream, or a `null` `inputFileName`, in the
  `TranslateDocumentAsync()`, `TranslateDocumentUploadAsync()` and `TranslateDocumentDownloadAsync()` overloads, and a
  `null` argument of the `DocumentTranslateOptions` constructors now throw an `ArgumentNullException` (an
  `ArgumentException`; for `TranslateDocumentAsync()` it is the `InnerException` of the
  `DocumentTranslationException`, except for a `null` input `FileInfo`) before any request. They threw a
  `NullReferenceException` or a plain `ArgumentException`, or failed only after the upload, before. Catch
  `ArgumentException` (or `ArgumentNullException`) instead of `NullReferenceException`.
- **Breaking:** `null` IDs, names, language codes, entries, CSV streams and dictionaries of the glossary methods, and
  `null` arguments or terms of `GlossaryEntries` and `MultilingualGlossaryDictionaryEntries`, now throw an
  `ArgumentNullException` (an `ArgumentException`) naming the parameter before any request. They threw a
  `NullReferenceException`, a plain `ArgumentException` or an `ArgumentNullException` naming `source` (a `null`
  list), or sent a request to `v2/glossaries/`, before. Catch `ArgumentException` (or `ArgumentNullException`)
  instead of `NullReferenceException`.
- **Breaking:** `null` IDs, names, languages, labels, prompts, `StyleRuleInfo` and `CustomInstruction` objects and
  `customInstructions` entries of the style rule methods now throw an `ArgumentNullException` (an `ArgumentException`)
  naming the parameter before any request. They threw a plain `ArgumentException` or sent JSON `null` before. `catch
  (ArgumentException)` still catches them; code comparing the exact exception type must expect
  `ArgumentNullException`.
- **Breaking:** a `null` name or style profile ID and a `null` entry of `GlossaryIds`, `StyleRuleIds` or
  `TranslationMemoryIds` of the style profile methods now throw an `ArgumentNullException` (an `ArgumentException`)
  before any request. They threw a plain `ArgumentException` or sent the request before. `catch (ArgumentException)`
  still catches them; code comparing the exact exception type must expect `ArgumentNullException`.
- **Breaking:** a `null` name, spoken terms ID, term list, term list entry or term now throws an
  `ArgumentNullException` (an `ArgumentException`) naming the parameter before any request. It threw a
  `NullReferenceException` or a plain `ArgumentException`, or was sent as JSON `null`, before. Catch
  `ArgumentException` (or `ArgumentNullException`) instead of `NullReferenceException`.
- **Breaking:** `null` IDs, file names, file paths, upload URLs, `TranslationMemoryImport` and `TranslationMemoryJob`
  objects and streams of the translation memory methods now throw an `ArgumentNullException` (an `ArgumentException`)
  naming the parameter before any request (for `ExportTranslationMemoryToFilepathAsync()` it is the `InnerException`
  of the `TranslationMemoryJobException`). They threw a `NullReferenceException` or a plain `ArgumentException`
  before. A `null` `contentType` of `UploadTranslationMemoryFileAsync()` now uses `application/xml`; it threw an
  `ArgumentException` before. A `null` file path named the framework's `fileName` parameter before. Catch
  `ArgumentException` (or `ArgumentNullException`) instead of `NullReferenceException`.
- **Breaking:** `IsFreeAccountAuthKey(null)`, a `null` resource or `include` entry of
  `GetLanguagesForResourceAsync()`, and a `null` key ID or label of the developer key methods now throw an
  `ArgumentNullException` (an `ArgumentException`) naming the parameter before any request. They threw a
  `NullReferenceException`, a plain `ArgumentException` or an `ArgumentNullException` naming `stringToEscape`, or sent
  JSON `null`, before. Catch `ArgumentException` (or `ArgumentNullException`) instead of `NullReferenceException`.

### Removed
- **Breaking:** Removed `Usage.Document` and `Usage.TeamDocument`; the API no longer returns document usage. `Usage.ToString()` no
  longer has the "Documents" and "Team documents" lines. Responses that still contain the `document_*` or
  `team_document_*` fields are parsed as before; the fields are ignored. Remove code that reads these properties.
- **Breaking:** Removed the `ConfiguredRules` class and the `DeepLClient.CreateStyleRuleAsync()` and
  `UpdateStyleRuleConfiguredRulesAsync()` overloads taking it. Pass the configured rules as a
  `Dictionary<string, Dictionary<string, string>>` keyed by the API names instead, for example
  `new() { ["dates_and_times"] = new() { ["calendar_era"] = "use_bc_and_ad" } }` for
  `new ConfiguredRules(datesAndTimes: ...)`.
- **Breaking:** Removed the `Translator` class, its `ITranslator` interface and `TranslatorOptions`. `DeepLClient` no longer
  derives from `Translator` and now holds all of its methods. Replace `new Translator(authKey, new TranslatorOptions
  { ... })` with `new DeepLClient(authKey, new DeepLClientOptions { ... })`, and variables or parameters typed
  `Translator` or `ITranslator` with `DeepLClient` or the interfaces listed under Added. `DeepLClientOptions` now
  derives from `BaseClientOptions`.
- **Breaking:** Removed `Translator.AuthKeyIsFreeAccount()`; use `DeepLClient.IsFreeAccountAuthKey()` instead.
- **Breaking:** Removed `TranslateDocumentStatusAsync()`; use `TranslateDocumentGetStatusAsync()` instead.
- **Breaking:** Removed `GlossaryNotFoundException`; catch `NotFoundException` instead.
- **Breaking:** Removed `TranslationMemoryJobStatus.Downloaded`; the DeepL API does not define that status. A `"downloaded"` status
  is now `TranslationMemoryJobStatus.Unknown`, with `"downloaded"` in `StatusValue`, and
  `WaitUntilTranslationMemoryJobDoneAsync()` keeps polling on it instead of returning. Compare `StatusValue` with
  `"downloaded"` where you compared `Status` with `TranslationMemoryJobStatus.Downloaded`.
  Removing it also renumbers `TranslationMemoryJobStatus`: `Failed` is now 3 (was 4), `Expired` 4 (was 5) and
  `Unknown` 5 (was 6). Code that stores or compares the numeric values must change.
- **Breaking:** Removed document minification: `DocumentTranslateOptions.EnableDocumentMinification`, `DocumentMinifier`,
  `IDocumentMinifier`, `DocumentMinificationException` and `DocumentDeminificationException`. Translate the document
  as is; the DeepL API accepts larger documents than when minification was added. A missing or unreadable input
  file of `TranslateDocumentAsync()` no longer throws a `DocumentMinificationException`; see Changed for the
  exceptions it throws now.
- **Breaking:** Removed the language code constants of the `LanguageCode` class (for example `LanguageCode.German`). Pass the
  language code as a string, for example `"de"`, and use `GetSourceLanguagesAsync()` and `GetTargetLanguagesAsync()`
  to retrieve the supported languages. `LanguageCode.RemoveRegionalVariant()` remains.
- **Breaking:** Removed `Usage.JsonFieldsStruct` and the `Usage(in Usage.JsonFieldsStruct)` constructor; `GetUsageAsync()` does not
  use them, and `Usage` no longer has a public constructor. Obtain `Usage` from `GetUsageAsync()`.
- **Breaking:** Removed the obsolete `GlossaryId`, `StyleId` and `TranslationMemoryId` properties of `TextTranslateOptions` and
  `DocumentTranslateOptions`. Use `Glossary`, `StyleRule` and `TranslationMemory` instead; they take the same ID.

### Fixed
- The NuGet package now contains the XML documentation file (`DeepL.net.xml`) for each target framework, so IDEs
  show the API documentation of the library.

## [1.23.0] - 2026-11-02
TL;DR: new APIs in this release: the Admin API, spoken terms, style profiles and text correction.
Translation memories, style rules and multilingual glossaries gained many options and fixes.
Read Changed and Deprecated before upgrading; no public API is removed in this release.

### Added
- `DocumentTranslationException` now copies `HttpStatusCode` and `ShouldRetry` from the `DeepLException` that
  caused it; they were always `null` before.
- Added `DeepLClient` overloads of `ListTranslationMemorySegmentsAsync()` (translation memory ID or
  `TranslationMemoryInfo`) taking a `TranslationMemorySegmentsOptions` (`PageSize`, `PageCursor`, `FilterText`,
  `FilterCaseSensitive`); options left `null` are not sent.
- Added a `DeepLClient` overload of `CreateTranslationMemoryImportAsync()` taking a
  `CreateTranslationMemoryImportOptions` (`ContentType`, `DisplayName`); its `ExtraBodyParameters` are added last to
  the JSON request body.
- Added a `DeepLClient` overload of `ImportTranslationMemoryFromFilepathAsync()` taking an
  `ImportTranslationMemoryOptions` (`DisplayName`, `ContentType`, `Timeout`). `ContentType` is declared on the import
  job and sent with the upload (default `application/xml`); `ExtraBodyParameters` are added last to the import job
  request body.
- Added `DeepLClient` overloads of `WaitUntilTranslationMemoryJobDoneAsync()` and
  `ExportTranslationMemoryToFilepathAsync()` taking a `TimeSpan? timeout`; a `DeepLException` is thrown when it
  expires before the job finishes.
- Added `DeepLClient` overloads of `GetTranslationMemoryJobAsync()` and `WaitUntilTranslationMemoryJobDoneAsync()`
  taking a `TranslationMemoryJob` instead of the job ID.
- `TranslationMemoryJob` converts implicitly to its job ID, so a job object can also be passed to the
  `ITranslationMemoryManager` methods taking a job ID.
- Added `TranslationMemoryJobStatus.Unknown` and `StatusValue` on `TranslationMemoryJobResult` and
  `TranslationMemoryJob`, holding the job status as returned by the API.
- The new translation memory overloads are members of `DeepLClient`; the `ITranslationMemoryManager` interface is
  unchanged.
- Added `DeepLClient` overloads of all eight style rule methods that take a style rule ID (`GetStyleRuleAsync()`,
  `UpdateStyleRuleNameAsync()`, `UpdateStyleRuleConfiguredRulesAsync()`, `DeleteStyleRuleAsync()`,
  `CreateStyleRuleCustomInstructionAsync()`, `GetStyleRuleCustomInstructionAsync()`,
  `UpdateStyleRuleCustomInstructionAsync()`, `DeleteStyleRuleCustomInstructionAsync()`) taking a `StyleRuleInfo`
  instead, and overloads of the get, update and delete custom instruction methods taking a `CustomInstruction`
  instead of the instruction ID. `CustomInstruction` converts implicitly to its ID. These and the following style rule
  overloads are members of `DeepLClient`; the `IStyleRuleManager` interface is unchanged.
- Added `DeepLClient` overloads of `CreateStyleRuleAsync()` and `UpdateStyleRuleConfiguredRulesAsync()` taking the
  configured rules as a `Dictionary<string, Dictionary<string, string>>` (category to rule to value, keyed by the API
  names), sent as given, so categories the `ConfiguredRules` class lacks can be sent. `ConfiguredRules` converts
  implicitly to this map.
- Added `DeepLClient` overloads of `CreateStyleRuleAsync()`, `UpdateStyleRuleNameAsync()`,
  `UpdateStyleRuleConfiguredRulesAsync()`, `CreateStyleRuleCustomInstructionAsync()` and
  `UpdateStyleRuleCustomInstructionAsync()` taking a `CreateStyleRuleOptions`, `UpdateStyleRuleNameOptions`,
  `UpdateStyleRuleConfiguredRulesOptions`, `CreateStyleRuleCustomInstructionOptions` or
  `UpdateStyleRuleCustomInstructionOptions`. The options classes derive from `BaseRequestOptions`: their
  `ExtraBodyParameters` are added last to the JSON request body (for the configured rules, to the rules map as further
  keys).
- Added `DeepLClient.UpdateMultilingualGlossaryAsync()`, taking a glossary ID or `MultilingualGlossaryInfo` and an
  `UpdateMultilingualGlossaryOptions` object (`Name`, `Dictionaries`), to rename a glossary and merge entries into
  its dictionaries in one request. Only the set properties are sent; `ExtraBodyParameters` are added last to the
  JSON request body.
- Added `DeepLClient` overloads of `CreateMultilingualGlossaryAsync()` and `CreateMultilingualGlossaryFromCsvAsync()`
  taking a `CreateMultilingualGlossaryOptions`, and of `ReplaceMultilingualGlossaryDictionaryAsync()` and
  `ReplaceMultilingualGlossaryDictionaryFromCsvAsync()` taking a `ReplaceMultilingualGlossaryDictionaryOptions`. Both
  options classes derive from `BaseRequestOptions`: their `ExtraBodyParameters` are added last to the request body.
- Added `DeepLClient` overloads of `GetMultilingualGlossaryAsync()` and `UpdateMultilingualGlossaryNameAsync()` taking
  a `MultilingualGlossaryInfo` instead of the glossary ID.
- The new multilingual glossary methods and overloads are members of `DeepLClient`; the `IGlossaryManager` interface
  is unchanged.
- Added `StyleProfile` to `TextTranslateOptions` and `DocumentTranslateOptions` (the ID or a `StyleProfile` object),
  and constructors taking a `StyleProfile`, to translate text and documents with a style profile (sent as
  `style_profile_id`).
- Added `Glossary`, `StyleRule` and `TranslationMemory` to `DocumentTranslateOptions`, replacing `GlossaryId`,
  `StyleId` and `TranslationMemoryId`, as in `TextTranslateOptions`: each takes the ID or the resource object.
  Glossary objects can also be added to `DocumentTranslateOptions.GlossaryIds`.
- Added `DocumentTranslateOptions.FormalityValue`: the `formality` value as a string, sent unchanged instead of
  `Formality` if set.
- Added `DocumentTranslateOptions.Filename` and `Stream` overloads of `TranslateDocumentAsync()` and
  `TranslateDocumentUploadAsync()` without the `inputFileName` parameter, which send `Filename` as the file name.
  The `FileInfo` overloads send `Filename` instead of the file's name if it is set.
- Added `TranslateDocumentGetStatusAsync()`, replacing `TranslateDocumentStatusAsync()`.
- Added a `TranslateDocumentWaitUntilDoneAsync()` overload with a `TimeSpan? timeout`, and
  `DocumentTranslateOptions.Timeout` for the wait inside `TranslateDocumentAsync()`. When the timeout expires, a
  `DeepLException` is thrown (wrapped in a `DocumentTranslationException` by `TranslateDocumentAsync()`).
- Added `DocumentStatus.StatusValue`, the status string as returned by the API, and
  `DocumentStatus.StatusCode.Unknown` for statuses this library does not know.
- The new document methods and overloads are members of `Translator` and `DeepLClient`; the obsolete `ITranslator`
  interface is unchanged.
- Added `Glossary`, `StyleRule` and `TranslationMemory` to `TextTranslateOptions`, replacing `GlossaryId`, `StyleId`
  and `TranslationMemoryId`. Each takes the ID or the resource object (`GlossaryInfo` or `MultilingualGlossaryInfo`,
  `StyleRuleInfo`, `TranslationMemoryInfo`), so several resource objects can be combined in one options object.
- `GlossaryInfo`, `MultilingualGlossaryInfo`, `StyleRuleInfo`, `StyleProfile` and `TranslationMemoryInfo` convert
  implicitly to their ID, so they can also be added to `TextTranslateOptions.GlossaryIds`, mixed with IDs. A `null`
  object converts to `null`, so assigning one leaves the option unset.
- Added `FormalityValue`, `SplitSentences` and `ModelTypeValue` to `TextTranslateOptions`: the `formality`,
  `split_sentences` and `model_type` values as strings, sent unchanged instead of the `Formality`,
  `SentenceSplittingMode` and `ModelType` enum properties if set, for values the enums do not have.
- Added the `TagHandlingMode` (`Html`, `Xml`) and `TagHandlingVersion` (`V1`, `V2`) constants for
  `TextTranslateOptions.TagHandling` and `TagHandlingVersion`, which still accept any string.
- Added `TextResult.TagHandlingVersion`, the `tag_handling_version` of the response (`null` if absent or not a
  string).
- Added `IStyleProfileManager`, implemented by `DeepLClient`, to manage style profiles (`/v3/style_profiles`):
  `ListStyleProfilesAsync()`, `CreateStyleProfileAsync()`, `GetStyleProfileAsync()`, `UpdateStyleProfileAsync()` and
  `DeleteStyleProfileAsync()`, with the model `StyleProfile` and the options classes `CreateStyleProfileOptions` and
  `UpdateStyleProfileOptions` (which adds `Name`). Options left `null` are not sent; an empty string clears the
  description or industry and an empty list unlinks all components of that kind. Both options classes derive from
  `BaseRequestOptions`: `ExtraBodyParameters` are added to the body last. The glossary, style rule list and
  translation memory lists take IDs or resource objects (`SetGlossaries()`, `SetStyleRules()`,
  `SetTranslationMemories()`). `StyleProfile.CreationTime` and `UpdatedTime` are non-nullable.
- Added `ISpokenTermsManager`, implemented by `DeepLClient`, to manage Spoken Terms collections (`/v3/spoken-terms`):
  `CreateSpokenTermsAsync()`, `ListSpokenTermsAsync()`, `GetSpokenTermsAsync()`, `UpdateSpokenTermsAsync()`,
  `GetSpokenTermsEntriesAsync()`, `ReplaceSpokenTermsListAsync()`, `DeleteSpokenTermsAsync()` and
  `DeleteSpokenTermsListAsync()`, with the models `SpokenTerms`, `SpokenTermsList` and `SpokenTermsEntries`.
  Terms are checked like glossary terms before sending; an invalid term throws `ArgumentException`.
  `UpdateSpokenTermsAsync()` takes the new name and the terms to merge as an `UpdateSpokenTermsOptions` object
  (`Name`, `TermLists`). `CreateSpokenTermsAsync()`, `UpdateSpokenTermsAsync()` and `ReplaceSpokenTermsListAsync()`
  take an optional `CreateSpokenTermsOptions`, `UpdateSpokenTermsOptions` or `ReplaceSpokenTermsListOptions`, whose
  `ExtraBodyParameters` are added last to the JSON request body.
- Added the API Pro fields of `GET /v2/usage` to `Usage`: `ApiKeyCharacter` (the character usage of the API key,
  as opposed to the account-wide `Character`), `SpeechToTextMinutes`, `SpeechToSpeechMinutes`, `StartTime`,
  `EndTime` and `Products` (per-product usage as `Usage.Product`). They are `null` when the response does not
  contain them, for example for non-Pro accounts. `Usage.JsonFieldsStruct` keeps its six character and document
  fields; the API Pro fields are parsed internally. `Usage.Product` properties are `null` when the response omits
  them.
- Added the `DeepLAdminClient` class for the Admin API. It must be created with an admin API key and supports managing
  developer keys (`CreateDeveloperKeyAsync()`, `ListDeveloperKeysAsync()`, `DeactivateDeveloperKeyAsync()`,
  `RenameDeveloperKeyAsync()`, `SetDeveloperKeyUsageLimitsAsync()`) and retrieving usage analytics
  (`GetUsageAnalyticsAsync()`, `GetCustomTagUsageAnalyticsAsync()`). `SetDeveloperKeyUsageLimitsAsync()` takes a
  `DeveloperKeyUsageLimitsUpdate` and changes only the limits assigned in it.
  The four key-changing methods take optional `CreateDeveloperKeyOptions` (with the `Label` of the new key),
  `DeactivateDeveloperKeyOptions`, `RenameDeveloperKeyOptions` and `SetDeveloperKeyUsageLimitsOptions`, derived from
  `BaseRequestOptions`: their `ExtraBodyParameters` are added last to the JSON request body.
  `DeepLAdminClient` implements the new `IAdminManager` interface.
  Results use the new types `DeveloperKey`, `DeveloperKeyUsageLimits`, `AdminUsageReport`, `AdminUsageBreakdown`
  (including `SpeechToSpeechMinutes`), `KeyUsage`, `CustomTagUsageReport`, `CustomTagUsage` and
  `CustomTagUsageBreakdown`, and requests the enums `AdminUsageGroupBy` and `CustomTagUsageAggregateBy`; overloads
  of the analytics methods take `groupBy` and `aggregateBy` as strings, sent as given.
  `DeveloperKey.Label`, `DeveloperKey.UsageLimits`, `KeyUsage.ApiKeyLabel`,
  `AdminUsageBreakdown.SpeechToSpeechMinutes` and `CustomTagUsageBreakdown.SpeechToSpeechMinutes` are `null` when the
  API does not return them. Unexpected values in Admin API responses are skipped or replaced by defaults instead of
  failing the call; a response that is not a JSON object or array as expected, or a developer key response without
  `key_id`, throws a `DeepLException`. The SDK passes labels and limit values to the API unchanged.
  The analytics methods accept `DateTime` values, sent as their UTC date (`Local` values are converted to UTC,
  `Unspecified` values are treated as UTC), or `"yyyy-MM-dd"` strings.
  `DeepLAdminClientOptions` and `TranslatorOptions` now share the connection settings of the new `BaseClientOptions`
  base class.
- Added `LanguageCode` constants for target language variants `GermanSwiss` (`de-CH`), `GermanGermany` (`de-DE`),
  `SpanishEuropean` (`es-ES`), `FrenchCanadian` (`fr-CA`) and `FrenchEuropean` (`fr-FR`). Like the other `LanguageCode` constants, they are
  deprecated with `[Obsolete]`.
- Added `DeepLClient.GetLanguagesForResourceAsync()` to retrieve the languages supported by a DeepL API resource
  (`GET /v3/languages`), with source/target usability, status and per-language features. Pass `include` values
  `LanguageSupport.IncludeBeta` and `LanguageSupport.IncludeExternal` to also return beta and third-party languages
  and features.
  A `GetLanguagesForResourceAsync()` overload takes a `GetLanguagesForResourceOptions` object whose `Include` list
  holds these values.
- Added `DeepLClient.GetLanguageResourcesAsync()` to retrieve the DeepL API resources and their features, including
  whether each feature requires source and/or target language support (`GET /v3/languages/resources`).
- Added `DocumentTranslateOptions.EnableWatermark` to request a "Translated by DeepL" watermark on translated
  documents (`docx` and `pdf` output only).
- Added `CorrectTextAsync()` method to the `DeepLClient` class for correcting
  grammar and spelling errors via the `v2/write/correct` endpoint. It takes an optional `CorrectTextOptions`, whose
  `ExtraBodyParameters` are added to the request body last. It is a member of `DeepLClient`; the `IWriter` interface
  is unchanged.
- `TextRephraseOptions` now derives from `BaseRequestOptions`: its `ExtraBodyParameters` are added to the
  `RephraseTextAsync()` request body last, replacing built-in parameters with the same key.
- Added `TextRephraseOptions` constructors taking a `WritingStyle` or `WritingTone` enum value, and the
  `ToApiValue()` extension methods for both enums (e.g. `WritingStyle.PreferSimple` is sent as `prefer_simple`).
- The `targetLanguageCode` parameter of `RephraseTextAsync()` and `CorrectTextAsync()` now defaults to `null`, so it
  can be omitted.
- Added `DeepLException.HttpStatusCode`, the HTTP status of the failed response (`null` if there was none), and
  `DeepLException.ShouldRetry`: `true` for HTTP 429, 5xx and transient network failures (timeouts, failed connections),
  `false` for other HTTP statuses. For `CreateDeveloperKeyAsync()`, which is not safe to repeat, it is `true` only for
  HTTP 429, name resolution failures and refused connections. Both are also set for errors of pre-signed storage URLs.
- Added the `Proxy` option to `DeepLClientOptions` and `DeepLAdminClientOptions`: the URL of an HTTP(S) proxy for all
  requests, with optional credentials in the URL. Unlike a custom `ClientFactory`, it keeps the built-in retries and
  timeouts.
- Added the static method `DeepLClient.IsFreeAccountAuthKey()`, replacing `Translator.AuthKeyIsFreeAccount()`.
- Added `DeepLClient` overloads of `UpdateMultilingualGlossaryNameAsync()`,
  `UpdateMultilingualGlossaryDictionaryAsync()` and `UpdateMultilingualGlossaryDictionaryFromCsvAsync()` taking a
  `BaseRequestOptions`; its `ExtraBodyParameters` are added last to the request body. The `IGlossaryManager` interface
  is unchanged.

### Changed
- The README documents source language detection with glossaries in text translation: with a `null` source language,
  DeepL detects it and applies the glossary's dictionary for the detected language pair.
- Because `GlossaryInfo`, `MultilingualGlossaryInfo`, `StyleRuleInfo`, `StyleProfile` and `TranslationMemoryInfo` now
  convert implicitly to `string`, code recompiled against this version that passes one of them to an API with a
  `string` overload, such as `Console.WriteLine(glossary)`, `"..." + glossary`, `StringBuilder.Append(glossary)` or
  `string.Join(", ", a, b)`, now gets the bare ID instead of `ToString()` (`Glossary "name" (id)`). Interpolation
  (`$"{glossary}"`) still uses `ToString()`. `ToString()` is for diagnostics only; `Language` already behaves this way.
  `CustomInstruction` now also converts implicitly to `string`. It has no `ToString()` override, so these calls print
  its ID, or an empty string if it has none, instead of the type name `DeepL.Model.CustomInstruction`.
- Target languages `EN` and `PT` are no longer rejected client-side in text translation, document translation and
  rephrasing. The API translates them as `en-US` and `pt-PT` respectively.
- `GetSourceLanguagesAsync()`, `GetTargetLanguagesAsync()`, and `GetGlossaryLanguagesAsync()` now
  call the `GET /v3/languages` endpoint instead of the deprecated `GET /v2/languages` and
  `GET /v2/glossary-language-pairs` endpoints. No public API changes, but the returned language lists may include
  additional languages.
- Retries now cover only HTTP 429, 5xx responses and transient network failures (timeouts, failed connections). Before,
  any exception thrown while sending a request was retried.
- Each attempt of a request may now run until the time the client would wait before retrying it (the backoff delay)
  when that is longer than `PerRetryConnectionTimeout`; `Timeout.InfiniteTimeSpan` still disables it.
  `OverallConnectionTimeout` (default 100 seconds) still limits a request including all retries.
- `Content-Type`, `Content-Length`, `Transfer-Encoding` and `Host` entries in `Headers` are now ignored; previously the
  first two made every request fail with a `ConnectionException` and the others were sent.
- An `Accept` entry in `Headers` is now ignored where the library sets its own; previously both were sent.
- Calls that pass `null` or `default` as the first optional argument of the translation memory methods with new
  options overloads are now ambiguous and no longer compile when recompiled against this version (CS0121):
  `ListTranslationMemorySegmentsAsync(id, null)`, `ListTranslationMemorySegmentsAsync(id, default)`,
  `ListTranslationMemorySegmentsAsync(translationMemory, null)`,
  `ListTranslationMemorySegmentsAsync(translationMemory, default)`, `CreateTranslationMemoryImportAsync(fileName,
  contentLength, null)` and `ImportTranslationMemoryFromFilepathAsync(path, null)`; previously they compiled. Drop the
  argument, cast it to the parameter type (for example `(TranslationMemorySegmentsOptions?)null`), or pass it as a
  named argument (for example `displayName: null`).
  Already-compiled callers are unaffected.
- A 3xx response the HTTP client does not follow (for example 304, or a redirect without a `Location` header) now
  throws a `DeepLException` with `HttpStatusCode` set; previously it was treated as a success.
- `GlossaryEntries.FromTsv()` now stores and sends the trimmed, validated entries joined with `\n`, without blank
  lines; previously it sent the original string, with untrimmed terms and `\r\n` line endings. With
  `skipChecks: true` the string is still sent unchanged.
- HTTP 401 now throws an `AuthorizationException`, like HTTP 403; previously it threw a `DeepLException` with an
  "Unexpected status code" message. `AuthorizationException` derives from `DeepLException`.
- Members marked `[Obsolete]` in this release now raise warning CS0618 in code recompiled against it (an error with
  `TreatWarningsAsErrors`); already-compiled callers are unaffected.

### Deprecated
- `GlossaryNotFoundException` is deprecated; catch `NotFoundException`, its base class. Glossary endpoints
  still throw it on HTTP 404 until the next major version, which throws `NotFoundException`.
- Deprecated the `DeepLClient.CreateStyleRuleAsync()` and `UpdateStyleRuleConfiguredRulesAsync()` overloads taking a
  `ConfiguredRules` object with `[Obsolete]`; use the overloads taking a `Dictionary<string, Dictionary<string, string>>`
  instead. They keep working until the next major version. A `CreateStyleRuleAsync()` call without configured rules
  now uses the new overload and sends the same request; passing `null` for the configured rules still calls the
  deprecated overload.
- Deprecated `TextTranslateOptions.GlossaryId`, `StyleId` and `TranslationMemoryId` with `[Obsolete]`; use `Glossary`,
  `StyleRule` and `TranslationMemory` instead. They keep working until the next major version. Error messages of text
  translation name the new properties, e.g. "Glossary and GlossaryIds cannot be used together".
- Deprecated `DocumentTranslateOptions.GlossaryId`, `StyleId` and `TranslationMemoryId` with `[Obsolete]`; use
  `Glossary`, `StyleRule` and `TranslationMemory` instead. They keep working until the next major version. Error
  messages of document translation name the new properties, as for text translation.
- Deprecated `Translator.TranslateDocumentStatusAsync()` with `[Obsolete]`; use `TranslateDocumentGetStatusAsync()`
  instead. It keeps working until the next major version.
- Deprecated the language code constants of the `LanguageCode` class (for example `LanguageCode.German`) with
  `[Obsolete]`; they will be removed in the next major version. Pass the language code as a string, for example
  `"de"`, and use `GetSourceLanguagesAsync()` and `GetTargetLanguagesAsync()` to retrieve the supported languages.
  `LanguageCode.RemoveRegionalVariant()` is not deprecated.
- Deprecated document minification with `[Obsolete]`: `DocumentTranslateOptions.EnableDocumentMinification`,
  `DocumentMinifier`, `IDocumentMinifier`, `DocumentMinificationException` and `DocumentDeminificationException`.
  They keep working and will be removed in the next major version. The DeepL API accepts larger documents than when
  minification was added; see the [usage limits](https://developers.deepl.com/docs/resources/usage-limits).
- Deprecated public types that are implementation details with `[Obsolete]`: `DeepL.Internal.LargeFormUrlEncodedContent`,
  `MultilingualGlossaryDictionaryEntriesResult`, and the `MultilingualGlossaryDictionaryEntries` constructor that takes a
  `MultilingualGlossaryDictionaryEntriesResult`. They keep working and will be made internal in the next major version.
- Deprecated `Translator`, `ITranslator` and `TranslatorOptions` with `[Obsolete]`; use `DeepLClient` and
  `DeepLClientOptions` instead. They keep working and will be removed in the next major version.
- Deprecated `Translator.AuthKeyIsFreeAccount()` with `[Obsolete]`; use `DeepLClient.IsFreeAccountAuthKey()` instead.

### Fixed
- The first retry now waits exactly 1 second, and the first attempt's backoff deadline is exactly 1 second; the ±23 %
  jitter applies only from the second backoff on.
- TLS and certificate failures and proxy tunnel rejections are no longer retried, and their `ConnectionException`
  has `ShouldRetry` set to `false`. Connect, name resolution, timeout and connection reset failures are still
  retried.
- Document uploads from a non-seekable `Stream` (e.g. a network stream) are now buffered before sending, so a retry
  after HTTP 429, 5xx or a network failure resends the full document instead of failing.
- `CreateDeveloperKeyAsync` retries refused connections and connect timeouts, as its documentation says.
- On .NET 5 and later, connecting is limited to half of `PerRetryConnectionTimeout`, so that a hanging connect fails
  as a connect timeout instead of a per-attempt timeout, and `CreateDeveloperKeyAsync` retries it. Before, a hanging
  connect was cut by the per-attempt timeout, which `CreateDeveloperKeyAsync` does not retry.
- `ImportTranslationMemoryFromFilepathAsync` now reads the input file, and `ExportTranslationMemoryToFilepathAsync`
  creates the output file, before creating the job: an unreadable input, existing output or unwritable path throws its
  `IOException`, `UnauthorizedAccessException` or `DirectoryNotFoundException` before any job exists; previously after
  the job was created. A completed export job without a download URL throws a `DeepLException` instead of an
  `ArgumentException`. The output file is deleted if the export fails.
- Fixed `GetTranslationMemoryJobAsync()` failing on a job status this library does not know: it is now parsed as
  `TranslationMemoryJobStatus.Unknown`, and `WaitUntilTranslationMemoryJobDoneAsync()` keeps polling on it.
- Fixed `GetTranslationMemoryJobAsync()` and `CreateTranslationMemoryExportAsync()` failing when the job's
  `parameters`, `error` or `status_metadata` object contains a non-string field; unknown fields are now ignored.
- Multilingual glossary IDs are now URL-encoded in request paths.
- `CreateMultilingualGlossaryAsync()` and `CreateMultilingualGlossaryFromCsvAsync()` now throw
  `GlossaryNotFoundException` on HTTP 404, like the other multilingual glossary methods.
- `GetMultilingualGlossaryDictionaryEntriesAsync()` no longer throws `ArgumentException` for entries returned by the
  API that the client-side entry checks would reject.
- `ReplaceMultilingualGlossaryDictionaryAsync()` and `ReplaceMultilingualGlossaryDictionaryFromCsvAsync()` now send
  the request body as JSON, the only content type the API accepts for this endpoint.
- `RephraseTextAsync()` and `CorrectTextAsync()` throw a `DeepLException` if the response holds no `improvements` or
  fewer than texts were sent, instead of returning `null`, a short array, or throwing a `NullReferenceException` or
  `IndexOutOfRangeException`.
- A Write API response without `detected_source_language` throws a `DeepLException` instead of a
  `NullReferenceException`.
- An unknown document status in the response no longer fails `TranslateDocumentStatusAsync()`,
  `TranslateDocumentWaitUntilDoneAsync()` and `TranslateDocumentAsync()`. Before, it threw a `DeepLException`
  ("Failed to deserialize JSON in received response"); now `DocumentStatus.Status` is `StatusCode.Unknown` and the
  waiting methods keep polling.
- The document ID is now URL-encoded in the paths of the document status and download requests. Before, an ID
  containing characters such as `/` or `?` was inserted as is and addressed a different URL.
- `ExtraBodyParameters` with a `text` key now replace the texts of `TranslateTextAsync()`, like any other parameter.
  Before, the extra `text` was sent in addition to the texts.
- `TranslateTextAsync()` now throws a `DeepLException` when the response holds no `translations`, an empty list, or
  fewer translations than texts sent, or a translation without `detected_source_language`. Before, it returned `null`
  or threw a `NullReferenceException` or `IndexOutOfRangeException`.
- A request that exceeds `PerRetryConnectionTimeout` now throws a `ConnectionException` with a "Request timed out"
  message, like the other timeouts, instead of "Unexpected request failure".
- Cancelling a request through the `CancellationToken` argument now always rethrows the cancellation exception. Before,
  a plain `OperationCanceledException` raised by the HTTP handler was wrapped in a `ConnectionException`.
  Document translation still wraps it in a `DocumentTranslationException`, with the cancellation exception as
  `InnerException`.
- Fixed the doc comments of `LanguageCode.English` and `LanguageCode.Portuguese`, which claimed they may only be used as
  source languages.
- A malformed or mistyped JSON response now throws a `DeepLException` with the `JsonException` as `InnerException`.
  Before, the raw `JsonException` was thrown.

## [1.22.1] - 2026-08-18
### Changed
- In preparation for source language detection with glossaries, text
  translation no longer rejects a glossary with no `sourceLanguageCode` before
  sending the request. Whether the request succeeds is determined by the API.
  Document translation still requires a source language with a glossary.
- `TextTranslateOptions.GlossaryIds` and `DocumentTranslateOptions.GlossaryIds`
  are now settable, so they can be assigned in an object initializer instead of
  only appended to.

## [1.22.0] - 2026-08-11
### Added
- Added support for using multiple glossaries in text and document translation
  via the `GlossaryIds` property (up to 5 glossary IDs) in `TextTranslateOptions`
  and `DocumentTranslateOptions`.
- Added support for style rules in document translation via the `StyleId`
  property in `DocumentTranslateOptions`.
- Added support for translation memories in document translation via the
  `TranslationMemoryId` and `TranslationMemoryThreshold` properties in
  `DocumentTranslateOptions`.
- Added support for the translation memory management endpoints in the
  `DeepLClient` class: `GetTranslationMemoryAsync()`,
  `ListTranslationMemorySegmentsAsync()`, `DeleteTranslationMemoryAsync()`,
  `CreateTranslationMemoryImportAsync()`, `UploadTranslationMemoryFileAsync()`,
  `CreateTranslationMemoryExportAsync()`, `GetTranslationMemoryJobAsync()`,
  `WaitUntilTranslationMemoryJobDoneAsync()`,
  `DownloadTranslationMemoryExportAsync()`,
  `ImportTranslationMemoryFromFilepathAsync()` and
  `ExportTranslationMemoryToFilepathAsync()`, along with the
  `TranslationMemorySegments`, `TranslationMemorySegment`,
  `TranslationMemoryTargetSegment`, `TranslationMemoryImport`,
  `TranslationMemoryExport`, `TranslationMemoryJob` and
  `TranslationMemoryJobResult` model classes.
  Please refer to the README for usage instructions.
- Added the `CreationTime` and `UpdatedTime` properties to
  `TranslationMemoryInfo`.

### Changed
- Requests to the pre-signed storage URLs used for translation memory import and export now
  carry a separate, minimal header set rather than the DeepL API headers with `Authorization`
  filtered out. Headers supplied via `DeepLClientOptions.Headers` are no longer sent to those
  URLs either — only the `User-Agent` and the per-request `Content-Type`. Proxy settings are
  unaffected.

### Fixed
- Fixed incorrect example texts in test suite for several languages (Danish, Indonesian,
  Japanese, Portuguese, and Russian).

## [1.21.0] - 2026-04-09
### Added
- Added support for translation memories in text translation via
  `TranslationMemoryId` and `TranslationMemoryThreshold` properties in
  `TextTranslateOptions`.
- Added `ListTranslationMemoriesAsync()` method to the `DeepLClient` class
  for listing available translation memories.

### Fixed
- Fixed `gitlab release` CI job by explicitly setting the `release-cli` image to avoid
  issues with a missing `$HOME` environment variable from the global image.

## [1.20.0] - 2026-03-26
### Added
- Added new language constants from January 2026 API release of 81 new languages.
- Added `ApiPostJsonAsync()`, `ApiPutJsonAsync()`, and `ApiPatchJsonAsync()` methods to
  `DeepLHttpClient`, enabling JSON-encoded API calls.
- Added support for style rules CRUD endpoints in the `DeepLClient` class:
  `CreateStyleRuleAsync()`, `GetStyleRuleAsync()`, `UpdateStyleRuleNameAsync()`,
  `UpdateStyleRuleConfiguredRulesAsync()`, and `DeleteStyleRuleAsync()`.
- Added support for style rule custom instruction CRUD endpoints in the
  `DeepLClient` class: `CreateStyleRuleCustomInstructionAsync()`,
  `GetStyleRuleCustomInstructionAsync()`, `UpdateStyleRuleCustomInstructionAsync()`,
  and `DeleteStyleRuleCustomInstructionAsync()`.
  Please refer to the README for usage instructions.

### Changed
- Updated formality tests to accept either formal or informal output when using default formality,
  since the default formality is automatic.
- Updated `TestTranslateWithModelType()` to expect the `model_type_used` to be non-null if the `model_type` is specified in the request
- Updated `TestMixedDirectionText()` to add a missing `</p>` tag
- Improved `NotFoundException` error message by removing the misleading "check ServerUrl" suggestion.

### Fixed
- Fixed relative URI resolution so that a `ServerUrl` with a path prefix (e.g. a
  reverse-proxy base path like `https://proxy.example.com/deepl/`) is correctly
  preserved when constructing API request URLs. Previously, API paths starting with
  `/` were treated as absolute paths by RFC 3986 URI resolution, causing the base
  path to be silently discarded.
  - Thanks to [vernou](https://github.com/vernou) for the report in [#73](https://github.com/DeepL/deepl-dotnet/issues/73)

## [1.19.0] - 2025-12-10
### Added
- Added `TagHandlingVersion` parameter to `TextTranslateOptions` to specify which version of the tag handling algorithm to use. Options are `v1` and `v2`.

## [1.18.0] - 2025-12-03
### Added
- Added `CustomInstructions` property to `TextTranslateOptions` to customize translation
  behavior with up to 10 instructions (max 300 characters each). Only supported for
  target languages: `de`, `en`, `es`, `fr`, `it`, `ja`, `ko`, `zh` and their variants.
  Note: using the `CustomInstructions` parameter will use `quality_optimized` model type
  as the default. Requests combining `CustomInstructions` and the `LatencyOptimized`
  model type will be rejected.

## [1.17.0] - 2025-11-12
### Added
- Added support for style rules in text translation via the `StyleId` property in `TextTranslateOptions`.
- Added `GetAllStyleRulesAsync()` method to `DeepLClient` to retrieve all available style rules with optional pagination and detailed configuration.
- Added new model classes: `StyleRuleInfo`, `ConfiguredRules`, and `CustomInstruction` to support style rules functionality.

## [1.16.0] - 2025-11-04
### Added
- Added `ExtraBodyParameters` option to text and document translation methods to pass arbitrary parameters in the request body. This can be used to access beta features or override built-in parameters (such as `target_lang`, `source_lang`, etc.).

## [1.15.0] - 2025-04-25
### Added
- Added support for the /v3 Multilingual Glossary APIs in the client library
  while providing backwards compatability for the previous /v2 Glossary
  endpoints. Please refer to the README or
  [upgrading_to_multilingual_glossaries.md](upgrading_to_multilingual_glossaries.md)
  for usage instructions.

## [1.14.0] - 2025-02-25
### Added
- Added support for the `output_format` parameter when translating documents.
  * [#50](https://github.com/DeepL/deepl-dotnet/pull/50) thanks for [JuergenRB](https://github.com/JuergenRB)

## [1.13.0] - 2025-01-28
### Added
- Added support for the Write API in the client library, the implementation
  can be found in the `DeepLClient` class. Please refer to the README for usage
  instructions.

### Changed
- The main functionality of the library is now also exposed via the `DeepLClient`
  class. Please change your code to use this over the `Translator` class whenever
  convenient.

### Fixed
- Fixed code example for getting glossary entries in the README
  * [#58](https://github.com/DeepL/deepl-dotnet/issues/58) thanks to [KurtBildeSDU](https://github.com/KurtBildeSDU)

## [1.12.0] - 2025-01-09
### Added
- Added document minification as a feature before document translation, to
  allow translation of large docx or pptx files. For more info check the README.

## [1.11.0] - 2024-11-15
### Added
- Added `ModelType` option for text translation to use models with higher
  translation quality (available for some language pairs), or better latency.
  Options are:
  - `ModelType.QualityOptimized ('quality_optimized')`,
  - `ModelType.QualityOptimized ('latency_optimized')`, and
  - `ModelType.QualityOptimized ('prefer_quality_optimized')`
- Added the `ModelTypeUsed` field to text translation response, that
  indicates the translation model used when the `ModelType` option is
  specified.

## [1.10.0] - 2024-09-17
### Added
- Added `BilledCharacters` to the translate text response.

## [1.9.0] - 2024-03-15
### Added
- New language available: Arabic (MSA) (`'ar'`). Add language code constants and tests.

  Note: older library versions also support the new language, this update only
  adds new code constants.
  * [#44](https://github.com/DeepL/deepl-dotnet/pull/44) thanks to [Ilmalte](https://github.com/ilmalte)

### Fixed
- Change document upload to use the path `/v2/document` instead of `/v2/document/` (no trailing `/`).
  Both paths will continue to work in the v2 version of the API, but `/v2/document` is the intended one.
- Made `DeepLException` and subclasses, `Usage` and `JsonFieldsStruct` constructors public, to allow for easier mocking of the `ITranslator` interface.
  * [#40](https://github.com/DeepL/deepl-dotnet/issues/40) thanks to [PascalVorwerkSaixon](https://github.com/PascalVorwerkSaxion)

## [1.8.0] - 2023-11-03
### Added
- Add optional `Context` parameter for text translation, that specifies
  additional context to influence translations, that is not translated itself.

### Changed
- Improvements to readme examples.

## [1.7.1] - 2023-04-17
### Fixed
- Changed document translation to poll the server every 5 seconds. This should greatly reduce observed document translation processing time.

## [1.7.0] - 2023-03-22
### Added
- Script to check our source code for license headers and a step for them in the CI.
- Added platform and node version information to the user-agent string that is sent with API calls, along with an opt-out.
- Added method for applications that use this library to identify themselves in API requests they make.

## [1.6.0] - 2023-01-26
### Added
- New languages available: Korean (`'ko'`) and Norwegian (bokmål) (`'nb'`). Add
  language code constants and tests.

  Note: older library versions also support the new languages, this update only
  adds new code constants.

## [1.5.1] - 2023-01-25
### Fixed
- Fix CI build for netcoreapp3.1.
- Fix `Formality` options `PreferLess` and `PreferMore` for document
  translation.

## [1.5.0] - 2022-09-30
### Added
- Add new `Formality` options: `PreferLess` and `PreferMore`.

### Changed
- Requests resulting in `503 Service Unavailable` errors are now retried.
  Attempting to download a document before translation is completed will now
  wait and retry (up to 5 times by default), rather than throwing an exception.

## [1.4.0] - 2022-09-09
### Added
- New language available: Ukrainian (`'uk'`). Add language code constant and
  tests.

  Note: older library versions also support new languages, this update only
  adds new code constant.

## [1.3.0] - 2022-08-02
### Added
- Add `Translator.createGlossaryFromCsvAsync()` allowing glossaries downloaded
  from website to be easily uploaded to API.

### Changed
- Strong name DeepL.net assembly.

## [1.2.1] - 2022-06-29
### Changed
- Update contributing guidelines, we can now accept Pull Requests.

### Fixed
- Fix bug in OutlineDetection option for text translation.

## [1.2.0] - 2022-05-18
### Added
- New languages available: Indonesian (`'id'`) and Turkish (`'tr'`). Add
  language code constants and tests.

  Note: older library versions also support the new languages, this update only
  adds new code constants.
- Added `ITranslator` interface implemented by `Translator` class, to achieve a
  better mock-ability in conjunction with common mocking frameworks.

### Changed
- Improve package icon, tags and project URLs.

### Fixed
- Test fix: tests should still succeed after new languages are added.

## [1.1.0] - 2022-04-13
### Added
- Add `ErrorMessage` property to `DocumentStatus` that contains a short
  description of document translation error, if available.

## [1.0.5] - 2022-04-12
### Added
- Add support for `TextTranslateOptions.TagHandling = "html"`. No code changes
  were needed, only comments and tests were changed.
- Add test for proxy support.

### Fixed
- Fix some tests that intermittently failed.

## [1.0.4] - 2022-01-27
### Fixed
- Fix issue in .NET versions earlier than 5.0, when creating large glossaries or
   translating texts larger than 64 KiB.

## [1.0.3] - 2022-01-19
### Added
- Add contribution guidelines -- currently we are unable to accept Pull Requests.

### Changed
- Improve README tests section.

## [1.0.2] - 2022-01-03
### Changed
- Include additional information with error status codes.

## [1.0.1] - 2021-12-07
### Fixed
- Use default HTTP version in requests rather than always using HTTP/2.

## [1.0.0] - 2021-11-18
### Changed
- Add missing properties in package, e.g. icon.
- Introduce GlossaryEntries class to encapsulate glossary entries.
- SplitSentences enum renamed to SentenceSplittingMode.
- Exceptions thrown by some functions were changed to use standard exceptions.
- Improvements to tests, README and documentation.

## [0.1.0] - 2021-11-05
Initial release.

[Unreleased]: https://github.com/DeepL/deepl-dotnet/compare/v2.2.0...HEAD
[2.2.0]: https://github.com/DeepL/deepl-dotnet/compare/v2.1.0...v2.2.0
[2.1.0]: https://github.com/DeepL/deepl-dotnet/compare/v2.0.1...v2.1.0
[2.0.1]: https://github.com/DeepL/deepl-dotnet/compare/v2.0.0...v2.0.1
[2.0.0]: https://github.com/DeepL/deepl-dotnet/compare/v1.23.0...v2.0.0
[1.23.0]: https://github.com/DeepL/deepl-dotnet/compare/v1.22.1...v1.23.0
[1.22.1]: https://github.com/DeepL/deepl-dotnet/compare/v1.22.0...v1.22.1
[1.22.0]: https://github.com/DeepL/deepl-dotnet/compare/v1.21.0...v1.22.0
[1.21.0]: https://github.com/DeepL/deepl-dotnet/compare/v1.20.0...v1.21.0
[1.20.0]: https://github.com/DeepL/deepl-dotnet/compare/v1.19.0...v1.20.0
[1.19.0]: https://github.com/DeepL/deepl-dotnet/compare/v1.18.0...v1.19.0
[1.18.0]: https://github.com/DeepL/deepl-dotnet/compare/v1.17.0...v1.18.0
[1.17.0]: https://github.com/DeepL/deepl-dotnet/compare/v1.16.0...v1.17.0
[1.16.0]: https://github.com/DeepL/deepl-dotnet/compare/v1.15.0...v1.16.0
[1.15.0]: https://github.com/DeepL/deepl-dotnet/compare/v1.14.0...v1.15.0
[1.14.0]: https://github.com/DeepL/deepl-dotnet/compare/v1.13.0...v1.14.0
[1.13.0]: https://github.com/DeepL/deepl-dotnet/compare/v1.12.0...v1.13.0
[1.12.0]: https://github.com/DeepL/deepl-dotnet/compare/v1.11.0...v1.12.0
[1.11.0]: https://github.com/DeepL/deepl-dotnet/compare/v1.10.0...v1.11.0
[1.10.0]: https://github.com/DeepL/deepl-dotnet/compare/v1.9.0...v1.10.0
[1.9.0]: https://github.com/DeepL/deepl-dotnet/compare/v1.8.0...v1.9.0
[1.8.0]: https://github.com/DeepL/deepl-dotnet/compare/v1.7.1...v1.8.0
[1.7.1]: https://github.com/DeepL/deepl-dotnet/compare/v1.7.0...v1.7.1
[1.7.0]: https://github.com/DeepL/deepl-dotnet/compare/v1.6.0...v1.7.0
[1.6.0]: https://github.com/DeepL/deepl-dotnet/compare/v1.5.1...v1.6.0
[1.5.1]: https://github.com/DeepL/deepl-dotnet/compare/v1.5.0...v1.5.1
[1.5.0]: https://github.com/DeepL/deepl-dotnet/compare/v1.4.0...v1.5.0
[1.4.0]: https://github.com/DeepL/deepl-dotnet/compare/v1.3.0...v1.4.0
[1.3.0]: https://github.com/DeepL/deepl-dotnet/compare/v1.2.1...v1.3.0
[1.2.1]: https://github.com/DeepL/deepl-dotnet/compare/v1.2.0...v1.2.1
[1.2.0]: https://github.com/DeepL/deepl-dotnet/compare/v1.1.0...v1.2.0
[1.1.0]: https://github.com/DeepL/deepl-dotnet/compare/v1.0.5...v1.1.0
[1.0.5]: https://github.com/DeepL/deepl-dotnet/compare/v1.0.4...v1.0.5
[1.0.4]: https://github.com/DeepL/deepl-dotnet/compare/v1.0.3...v1.0.4
[1.0.3]: https://github.com/DeepL/deepl-dotnet/compare/v1.0.2...v1.0.3
[1.0.2]: https://github.com/DeepL/deepl-dotnet/compare/v1.0.1...v1.0.2
[1.0.1]: https://github.com/DeepL/deepl-dotnet/compare/v1.0.0...v1.0.1
[1.0.0]: https://github.com/DeepL/deepl-dotnet/compare/v0.1.0...v1.0.0
[0.1.0]: https://github.com/DeepL/deepl-dotnet/releases/tag/v0.1.0
