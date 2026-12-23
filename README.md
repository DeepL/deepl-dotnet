# DeepL .NET Library

[![NuGet](https://img.shields.io/nuget/v/deepl.net.svg)](https://www.nuget.org/packages/DeepL.net/)
[![License: MIT](https://img.shields.io/badge/license-MIT-blueviolet.svg)](https://github.com/DeepL/deepl-dotnet/blob/main/LICENSE)
[![.NET](https://github.com/DeepL/deepl-dotnet/actions/workflows/build_default.yml/badge.svg)](https://github.com/DeepL/deepl-dotnet/actions/workflows/build_default.yml)

The [DeepL API](https://www.deepl.com/docs-api?utm_source=github&utm_medium=github-dotnet-readme) is a language
AI API that allows other computer programs to send texts and documents to DeepL's servers and receive
high-quality translations and improvements to the text. This opens a whole universe of opportunities
for developers: any translation product you can imagine can now be built on top of DeepL's best-in-class
translation technology.

The DeepL .NET library offers a convenient way for applications written in .NET to interact with the DeepL API. We
intend to support all API functions with the library, though support for new features may be added to the library after
they’re added to the API.

## Getting an authentication key

To use the DeepL .NET Library, you'll need an API authentication key. To get a key,
[please create an account here](https://www.deepl.com/pro?utm_source=github&utm_medium=github-dotnet-readme#developer).
With a DeepL API Free account you can consume up to 500,000 characters/month for free.

## Installation

The library is supported on .NET 8 and later, and on .NET Framework 4.6.2 and later through its netstandard2.0
build. It is tested on .NET 8 and .NET 10. Applications targeting .NET Core 3.1 or .NET 5 to 7 get a build warning
that the `System.Text.Json` or `Microsoft.Extensions.Http` dependency does not support their target framework; these
runtimes are not supported. The `SuppressTfmSupportBuildWarnings` MSBuild property silences the warning.

Upgrading from 1.x? See [Upgrading to 2.0.0](upgrading_to_v2.md) for the breaking changes and how to adapt to them.

Using the .NET command-line interface (CLI) tools:

```
dotnet add package DeepL.net
```

Using the NuGet Command Line Interface (CLI):

```
nuget install DeepL.net
```

## Usage

All entities in the DeepL .NET library are in the `DeepL` namespace:

```c#
using DeepL;
```

Create a `DeepLClient` object providing your DeepL API authentication key.

Be careful not to expose your key, for example when sharing source code.

```c#
var authKey = "f63c02c5-f056-..."; // Replace with your key
var client = new DeepLClient(authKey);
```

This example is for demonstration purposes only. In production code, the authentication key should not be hard-coded,
but instead fetched from a configuration file or environment variable.

`DeepLClient` accepts options as the second argument, see [Configuration](#configuration) for more information.

`DeepLClient.IsFreeAccountAuthKey(authKey)` returns `true` if the key belongs to a DeepL API Free account (it ends
with `:fx`). The client uses this to choose the server URL.

`DeepLClient` implements one interface per API area, so code can depend on the area it uses and tests can mock it:
`ITextTranslator` (`TranslateTextAsync()`), `IDocumentTranslator` (`TranslateDocumentAsync()` and the
`TranslateDocument*Async()` steps), `ILanguageProvider` (`GetSourceLanguagesAsync()`, `GetTargetLanguagesAsync()`,
`GetGlossaryLanguagesAsync()`), `IUsageProvider` (`GetUsageAsync()`), `IGlossaryManager` (glossaries), `IWriter`
(`RephraseTextAsync()`, `CorrectTextAsync()`), `IStyleRuleManager`, `IStyleProfileManager`, `ITranslationMemoryManager`,
`IExampleDocumentManager` and `ISpokenTermsManager`.

### Translating text

To translate text, call `TranslateTextAsync()`. The first argument is a string containing the text to translate, or
`IEnumerable` of strings to translate multiple texts. A `null` text throws an `ArgumentNullException` and an empty one an
`ArgumentException`, without sending a request.

The second and third arguments are case-insensitive language codes for the source and target language respectively,
for example `"DE"`, `"FR"`.
Language codes are plain strings; use the languages API (`GetSourceLanguagesAsync()` and
`GetTargetLanguagesAsync()`) to retrieve the currently supported languages.
A target language without a regional variant translates to its default variant, for example `"EN"` to `"EN-US"` and
`"PT"` to `"PT-PT"`; specify the variant, for example `"EN-GB"` or `"PT-BR"`, to choose explicitly.
To auto-detect the input text language, specify `null` as the source language.

Additional `TextTranslateOptions` can also be provided, see [Text translation options](#text-translation-options) below.

`TranslateTextAsync()` returns a `TextResult` or `TextResult` array corresponding to the input text(s).
The `TextResult` contains:

- the translated text,
- the detected source language code,
- the number of characters billed for the text,
- the translation model type used (only non-null if the ModelType option is specified),
- the tag handling version used, `TagHandlingVersion` (`null` if the response does not contain it), and
- the customizations applied to the text, `Customizations` (`null` if the response does not contain them), a
  `TextResultCustomizations` with:
  - `GlossaryIds`: the IDs of the glossaries applied to the text; empty if every glossary was skipped. Returned when
    the request sets `Customizations.OnNoMatch` together with glossaries.
  - `SkippedTranslationMemories`: the translation memories left out, each with `TranslationMemoryId` and `Reason`
    (a string such as `"not_found"` or `"language_pair_not_supported"`). Returned only for requests listing several
    translation memories.
  - `TranslationMemorySearchCapped`: `true` if the translation memories were too large to search in full. Returned
    only for requests listing several translation memories.
  - `TranslationMemoryMatches`: the translation memory segments that contributed to the translation, each a
    `TranslationMemoryMatch` with `TranslationMemoryId`, `SegmentId`, `MatchScore` (a `double`, up to 100) and
    `TextRanges`, the parts of the translated text that come from the segment (each a `TextRange` with `Start` and
    `End`, `null` with `TagHandling`). Empty if nothing from the translation memories reached the output. Returned
    when the request sets `ShowTranslationMemoryMatches` to `true`. `Start` and `End` are half-open Unicode code
    point offsets, not .NET `string` (UTF-16) indices; the library passes them through unchanged, so they differ
    from `string` indices for text with characters outside the Basic Multilingual Plane.

  Each of these is `null` if the response does not contain it.

A response without translations, with fewer translations than texts sent, or without the detected source language
raises a `DeepLException`.

```c#
// Translate text into a target language, in this case, French:
var translatedText = await client.TranslateTextAsync(
      "Hello, world!",
      "EN",
      "FR");
Console.WriteLine(translatedText); // "Bonjour, le monde !"
// Note: printing or converting the result to a string uses the output text.

// Translate multiple texts into British English:
var translations = await client.TranslateTextAsync(
      new[] { "お元気ですか？", "¿Cómo estás?" }, null, "EN-GB");
Console.WriteLine(translations[0].Text); // "How are you?"
Console.WriteLine(translations[0].DetectedSourceLanguageCode); // "ja"
Console.WriteLine(translations[0].BilledCharacters); // 7 - the number of characters in the source text "お元気ですか？"
Console.WriteLine(translations[1].Text); // "How are you?"
Console.WriteLine(translations[1].DetectedSourceLanguageCode); // "es"
Console.WriteLine(translations[1].BilledCharacters); // 12 - the number of characters in the source text "¿Cómo estás?"

// Translate into German with less and more Formality:
foreach (var formality in new[] { Formality.Less, Formality.More }) {
  Console.WriteLine(
        await client.TranslateTextAsync(
              "How are you?",
              null,
              "DE",
              new TextTranslateOptions { Formality = formality }));
}
// Will print: "Wie geht es dir?" "Wie geht es Ihnen?"
```

#### Text translation options

`TextTranslateOptions` has the following properties that impact text translation:

- `SentenceSplittingMode`: specifies how input text should be split into
  sentences, default: `'SentenceSplittingMode.All'`.
  - `SentenceSplittingMode.All`: input text will be split into sentences using
    both newlines and punctuation.
  - `SentenceSplittingMode.Off`: input text will not be split into sentences.
    Use this for applications where each input text contains only one
    sentence.
  - `SentenceSplittingMode.NoNewlines`: input text will be split into
    sentences using punctuation but not newlines.
- `SplitSentences`: the `split_sentences` value as a string, sent unchanged
  instead of `SentenceSplittingMode` if set. Use it for values the enum does
  not have.
- `PreserveFormatting`: controls automatic-formatting-correction. Set to
  `true` to prevent automatic-correction of formatting, default: `false`.
- `Formality`: controls whether translations should lean toward informal or
  formal language. This option is only available for some target languages, see
  [Listing available languages](#listing-available-languages).
  - `Formality.Less`: use informal language.
  - `Formality.More`: use formal, more polite language.
  - `Formality.Default`: standard level of formality.
  - `Formality.PreferLess`: less formality, if available for the specified target language, otherwise default.
  - `Formality.PreferMore`: more formality, if available for the specified target language, otherwise default.
- `FormalityValue`: the `formality` value as a string, sent unchanged instead
  of `Formality` if set. Use it for values the enum does not have.
- `Customizations`: a `TranslationCustomizations` object, sent as the
  `customizations` object. Only the properties you set are sent; an empty
  `TranslationCustomizations` is sent as `{}`. Limits and values are checked by
  the API, not by the library. Its properties:
  - `GlossaryIds`: glossaries to use (up to 5): their IDs, or `GlossaryInfo` and
    `MultilingualGlossaryInfo` objects, which convert to their IDs.
  - `StyleRule`: a style rule to use: its ID, or a `StyleRuleInfo`.
  - `CustomInstructions`: instructions to guide the translation (up to 10, each
    up to 300 characters).
  - `TranslationMemories`: translation memories to use (up to 5), each a
    `TranslationMemoryCustomization` with `TranslationMemory` (its ID, or a
    `TranslationMemoryInfo`) and an optional `Threshold` (50 to 100, API default
    75). The API applies the best match across all of them. One threshold
    applies to all: set it on the first entry or give every entry the same value.
  - `ExampleDocumentIds`: example documents to use: their IDs, or
    `ExampleDocumentInfo` objects, which convert to their IDs. See
    [Example documents](#example-documents).
  - `OnNoMatch`: what happens to a text when a glossary in `GlossaryIds` has no
    dictionary for its language pair: `OnNoMatch.Fail` (`"fail"`, the API
    default) rejects the request, `OnNoMatch.Skip` (`"skip"`) translates that
    text without that glossary. Any other string is sent unchanged. The
    glossaries applied are returned in `TextResult.Customizations.GlossaryIds`.

  Setting `Customizations` together with `Glossary`, `GlossaryIds`,
  `StyleRule`, `StyleProfile`, `TranslationMemory`,
  `TranslationMemoryThreshold` or `CustomInstructions` throws a
  `CustomizationsConflictException` (an `ArgumentException`) naming the
  option, without sending a request.

  ```c#
  var result = await client.TranslateTextAsync(
      "The artist was awarded a prize.",
      "EN",
      "DE",
      new TextTranslateOptions {
        Customizations = new TranslationCustomizations {
          GlossaryIds = new List<string> { "YOUR_GLOSSARY_ID" },
          TranslationMemories = new[] { new TranslationMemoryCustomization("YOUR_TM_ID", 80) },
          CustomInstructions = new List<string> { "Use a formal tone" },
          OnNoMatch = OnNoMatch.Skip
        }
      });
  ```
- `Glossary` (deprecated, use `Customizations.GlossaryIds`): specifies a glossary to use with translation: its ID, or a
  `GlossaryInfo` or `MultilingualGlossaryInfo` (they convert to their ID). An
  empty or whitespace-only ID throws an `ArgumentException` without sending a
  request; the same holds for `StyleRule`, `StyleProfile` and
  `TranslationMemory`.
- `GlossaryIds` (deprecated, use `Customizations.GlossaryIds`): specifies multiple glossaries to use with translation (up to 5),
  as a list of glossary IDs; `GlossaryInfo` and `MultilingualGlossaryInfo`
  objects can be added to it as well, for example
  `GlossaryIds = { "YOUR_GLOSSARY_ID", glossaryInfo }`. Glossaries are applied in
  order, with the first matching term taking precedence. It cannot be combined
  with `Glossary`. An empty or whitespace-only entry throws an
  `ArgumentException`. A `null` entry throws an `ArgumentNullException`; the
  same holds for the tag lists and `CustomInstructions`.
- `StyleRule` (deprecated, use `Customizations.StyleRule`): specifies a style rule to use with translation: its ID, or a
  `StyleRuleInfo`.
- `StyleProfile`: specifies a style profile to use with translation: its ID, or
  a `StyleProfile` object (or pass the `StyleProfile` to the constructor). The
  profile applies its glossaries, style rule lists and translation memories; a
  component that does not fit the language pair is left out. The source
  language is not required. It cannot be combined with `Glossary`,
  `GlossaryIds`, `StyleRule`, `TranslationMemory`, `TranslationMemoryThreshold`
  or `CustomInstructions`; the API rejects such a request. Combined with
  `Customizations` it throws a `CustomizationsConflictException`.
- `TranslationMemory` (deprecated, use `Customizations.TranslationMemories`): specifies a translation memory to use with translation:
  its ID, or a `TranslationMemoryInfo`.
- `TranslationMemoryThreshold` (deprecated, use `Customizations.TranslationMemories`): specifies the minimum matching percentage
  (0 to 100) for translation memory matches. We recommend a minimum
  threshold of 75%.
- `ShowTranslationMemoryMatches`: set to `true` to return the translation memory
  segments that contributed to each translation in
  `TextResult.Customizations.TranslationMemoryMatches`. Sent only if set; the
  API default is `false`. The request must use a translation memory, through
  `Customizations.TranslationMemories`, `TranslationMemory` or `StyleProfile`;
  otherwise the API rejects it. It can be combined with `Customizations` and
  `StyleProfile`. Text translation only.
- `Context`: specifies additional context to influence translations, that is not
  translated itself. Characters in the `context` parameter are not counted toward billing.
  See the [API documentation][api-docs-context-param] for more information and
  example usage.
- `CustomInstructions` (deprecated, use `Customizations.CustomInstructions`): an array of instructions to customize the translation behavior.
  Up to 10 custom instructions can be specified, each with a maximum of 300 characters.
  Important: The target language must be `de`, `en`, `es`, `fr`, `it`, `ja`, `ko`, `zh`
  or any variants of these languages.
  Note: Any request with the `CustomInstructions` parameter enabled will use
  `quality_optimized` models as the default. Requests combining 
  `CustomInstructions` and `ModelType: latency_optimized` will be rejected.
- `ModelType`: specifies the type of translation model to use, options are:
  - `'quality_optimized'` (`ModelType.QualityOptimized`): use a translation
    model that maximizes translation quality, at the cost of response time.
    This option may be unavailable for some language pairs.
  - `'prefer_quality_optimized'` (`ModelType.PreferQualityOptimized`): use
    the highest-quality translation model for the given language pair.
  - `'latency_optimized'` (`ModelType.LatencyOptimized`): use a translation
    model that minimizes response time, at the cost of translation quality.
- `ModelTypeValue`: the `model_type` value as a string, sent unchanged instead
  of `ModelType` if set. Use it for values the enum does not have.
- `TagHandling`: type of tags to parse before translation, options are
  `"html"` (`TagHandlingMode.Html`) and `"xml"` (`TagHandlingMode.Xml`). Any
  other string is sent unchanged.
- `TagHandlingVersion`: specifies which version of the tag handling algorithm
  to use. Options are `"v1"` (`TagHandlingVersion.V1`) and `"v2"`
  (`TagHandlingVersion.V2`); any other string is sent unchanged. This parameter
  is only used if `TagHandling` is set to `"html"` or `"xml"`. The version the
  API used is returned in `TextResult.TagHandlingVersion` (`null` if the
  response does not contain it).

The following options are only used if `TagHandling` is set to `'xml'`:

- `OutlineDetection`: set to `false` to disable automatic tag detection,
  default is `true`.
- `SplittingTags`: `List` of XML tags that should be used to split text into
  sentences. Tags may be specified individually (`['tag1', 'tag2']`),
  or a comma-separated list of strings (`'tag1,tag2'`). The default is an empty
  list.
- `NonSplittingTags`: `List` of XML tags that should not be used to split
  text into sentences. Format and default are the same as for splitting tags.
- `IgnoreTags`: `List` of XML tags that containing content that should not be
  translated. Format and default are the same as for splitting tags.
- `ExtraBodyParameters`: `Dictionary<string, object?>` of extra parameters to pass in the JSON body of the HTTP
  request. Keys in this dictionary will be added to the request body and replace built-in parameters with the same
  key, including `text`. Each value is sent with its JSON type, for example
  `new Dictionary<string, object?> { ["show_billed_characters"] = false }`; a `null` value is sent as JSON `null`.
  Mostly used by DeepL employees to test functionality, or for beta programs.

For a detailed explanation of the XML handling options, see the [API documentation][api-docs-xml-handling].

### Improving text (Write API)

You can use the Write API to improve or rephrase text. This is implemented in
the `RephraseTextAsync()` method. The first argument is a string containing the text
you want to translate, or a list of strings if you want to translate multiple texts.
A `null` text throws an `ArgumentNullException` and an empty one an
`ArgumentException`, without sending a request.

`targetLanguageCode` optionally specifies the target language, e.g. when you want to change
the variant of a text (for example, you can send an english text to the write API and
use `targetLanguageCode` to turn it into British or American English). Please note that the
Write API itself does NOT translate. If you wish to translate and improve a text, you
will need to make multiple calls in a chain.

Language codes are the same as for translating text.

Example call:

```c#
WriteResult result = await client.RephraseTextAsync("A rainbouw has seven colours.", "EN-US");
Console.WriteLine(result);
```

Additionally, you can optionally specify a style OR a tone (not both at once) that the
improvement should be in. The following styles are supported (`default` will be used if
nothing is selected):

- `academic`
- `business`
- `casual`
- `default`
- `simple`

The following tones are supported (`default` will be used if nothing is selected):

- `confident`
- `default`
- `diplomatic`
- `enthusiastic`
- `friendly`

You can also prefix any non-default style or tone with `prefer_` (`prefer_academic`, etc.),
in which case the style/tone will only be applied if the language supports it. If you do not
use `prefer_`, requests with `targetLanguageCode`s or detected languages that do not support
styles and tones will fail. The current list of supported languages can be found in our
[API documentation][api-docs]. We plan to also expose this information via an API endpoint
in the future.

You can pass a style or tone as a string, or as a `WritingStyle` or `WritingTone` enum value
(sent as its API value, e.g. `WritingStyle.PreferSimple` as `prefer_simple`; `ToApiValue()`
returns it):

```c#
var options = new TextRephraseOptions { WritingStyle = "business" };
var result = await client.RephraseTextAsync("A rainbouw has seven colours.", "EN-US", options);
Console.WriteLine(result);

var toneOptions = new TextRephraseOptions(WritingTone.PreferFriendly);
result = await client.RephraseTextAsync("A rainbouw has seven colours.", "EN-US", toneOptions);
```

`targetLanguageCode` may be omitted (it defaults to `null`). `TextRephraseOptions` also has
`ExtraBodyParameters`: key-value pairs added last to the JSON request body with their JSON types,
replacing built-in parameters with the same key (a `null` value is sent as JSON `null`).

To only fix grammar and spelling errors without otherwise rephrasing the text, use
`CorrectTextAsync()`. It takes the same text argument (a string or a list of strings), an
optional `targetLanguageCode` and optional `CorrectTextOptions`, which have no style or tone
options, only `ExtraBodyParameters`:

```c#
WriteResult result = await client.CorrectTextAsync("I has a apple.", "EN-US");
Console.WriteLine(result);
```

Both methods throw a `DeepLException` if the response does not hold one improvement per input text.

### Translating documents

To translate documents, call `TranslateDocumentAsync()` with the input and output files as `FileInfo`
objects, and provide the source and target language as above.

Additional `DocumentTranslateOptions` are also available,
see [Document translation options](#document-translation-options) below.
Note that file paths are not accepted as strings, to avoid mixing up the file and language arguments.
`TranslateDocumentAsync()` returns the final `DocumentStatus` of the translation, for example to read
`BilledCharacters`.

A missing input file (or a directory as input) throws an `ArgumentException`, and a `null` input an
`ArgumentNullException`, before any request is sent; a `null` output is the `InnerException` of a
`DocumentTranslationException`.
The input and output files are opened before any request is sent; if the input cannot be read or the
output file already exists or cannot be created, a `DocumentTranslationException` is thrown with the
`IOException` or `UnauthorizedAccessException` as `InnerException`. An existing output file is never
overwritten or deleted. Errors while translating also throw a `DocumentTranslationException`; its
`HttpStatusCode` and `ShouldRetry` are copied from the `DeepLException` that caused it, if any.
Cancellation through the `CancellationToken` is not wrapped: it throws the `OperationCanceledException`.

```c#
// Translate a formal document from English to German
try {
  var status = await client.TranslateDocumentAsync(
        new FileInfo("Instruction Manual.docx"),
        new FileInfo("Bedienungsanleitung.docx"),
        "EN",
        "DE",
        new DocumentTranslateOptions { Formality = Formality.More });
  Console.WriteLine($"Billed characters: {status.BilledCharacters}");
} catch (DocumentTranslationException exception) {
  // If the error occurs *after* upload, the DocumentHandle will contain the document ID and key
  if (exception.DocumentHandle != null) {
    var handle = exception.DocumentHandle.Value;
    Console.WriteLine($"Document ID: {handle.DocumentId}, Document key: {handle.DocumentKey}");
  } else {
    Console.WriteLine($"Error occurred during document upload: {exception.Message}");
  }
}
```

Alternatively the input and output files may be provided as `Stream` objects; in
that case the input file name (or extension) is required, so the DeepL API can
determine the file type. Pass it as the `inputFileName` argument, or set the
`Filename` option and use the overload without it:

```c#
...
  await client.TranslateDocumentAsync(
        new MemoryStream(buffer),
        "Input file.docx", // An extension like ".docx" is also sufficient
        File.OpenWrite(outputDocumentPath),
        "EN",
        "DE",
        new DocumentTranslateOptions { Formality = Formality.More });

  await client.TranslateDocumentAsync(
        new MemoryStream(buffer),
        File.OpenWrite(outputDocumentPath),
        "EN",
        "DE",
        new DocumentTranslateOptions { Filename = "Input file.docx" });
```

`TranslateDocumentAsync()` manages the upload, wait until translation is complete, and download steps. If your
application needs to execute these steps individually, you can instead use the following functions directly:

- `TranslateDocumentUploadAsync()` (given a `FileInfo` of a missing file, it throws an `ArgumentException`, and
  given `null` an `ArgumentNullException`, before any request is sent),
- `TranslateDocumentGetStatusAsync()` (or `TranslateDocumentWaitUntilDoneAsync()`), and
- `TranslateDocumentDownloadAsync()`

`TranslateDocumentWaitUntilDoneAsync()` polls the status every 5 seconds and returns the final `DocumentStatus`
once the translation is done. If the translation fails, it throws a `DeepLException` with the API's error message.
Pass a `TimeSpan` timeout to limit the wait; when it expires, a `DeepLException` is thrown.

`DocumentStatus.Status` is `DocumentStatus.StatusCode.Unknown` for a status this library does not know; the waiting
methods keep polling then. `DocumentStatus.StatusValue` holds the status string as returned by the API. Because an
unknown status keeps polling, pass a `TimeSpan` timeout to `TranslateDocumentWaitUntilDoneAsync()`, or set
`DocumentTranslateOptions.Timeout` for `TranslateDocumentAsync()`, to bound the wait.

#### Document translation options

`DocumentTranslateOptions` has the following properties that impact text translation:

- `Formality`:  same as in [Text translation options](#text-translation-options).
- `FormalityValue`:  same as in [Text translation options](#text-translation-options).
- `Glossary`:  same as in [Text translation options](#text-translation-options), except that the source language
  is required.
- `GlossaryIds`:  same as in [Text translation options](#text-translation-options), except that the source
  language is required.
- `StyleRule`:  same as in [Text translation options](#text-translation-options).
- `StyleProfile`:  same as in [Text translation options](#text-translation-options); the API also rejects it
  together with `TranslationMemoryIds`. An unknown style profile is not rejected at upload: the
  translation fails with a `DocumentTranslationException` whose message contains `Style profile not found.`.
- `TranslationMemory`:  same as in [Text translation options](#text-translation-options). The API rejects it
  together with `TranslationMemoryIds`.
- `TranslationMemoryIds`: a `List<string>` of up to 5 translation memories to use: their IDs, or
  `TranslationMemoryInfo` objects, which convert to their IDs. Each segment is compared against all of them and the
  best match is applied; the order does not set a priority. The API leaves out translation memories that it cannot
  use, without an error. An empty list is not sent; a `null` entry throws an `ArgumentNullException`.
- `TranslationMemoryThreshold`:  same as in [Text translation options](#text-translation-options). It requires
  `TranslationMemory` or a non-empty `TranslationMemoryIds` and applies to every listed translation memory.
- `CustomInstructions`: a `List<string>` of up to 10 instructions (each at most 300 characters) to customize the
  translation, for example `"Use a friendly, diplomatic tone"`. An empty list is not sent; a `null` entry throws an
  `ArgumentNullException`. The API rejects it together with `StyleProfile`.
- `Filename`: the name of the input file sent with the upload; its extension determines the file type. Required by
  the `Stream` overloads without an `inputFileName` argument; the `FileInfo` overloads send it instead of the file's
  name if set, and the overloads with an `inputFileName` argument ignore it.
- `Timeout`: a `TimeSpan?` limiting how long `TranslateDocumentAsync()` waits for the translation between upload and
  download. When it expires, a `DocumentTranslationException` is thrown whose `DocumentHandle` can be used to resume.
  If unset (the default), the wait is not limited. It is not sent to the API.
- `OutputFormat`: using the parameter during document upload, you can select alternative output formats. See
  the [API documentation][api-docs-outputformat-param] for more information and example usage.
- `EnableWatermark`: A `bool?` value. If set to `true`, the API adds a "Translated by DeepL" watermark to the
  translated document. Only supported for `docx` and `pdf` output; for other output formats the API ignores it. If
  unset (the default), the parameter is not sent.
- `ExtraBodyParameters`: `Dictionary<string, object?>` of extra parameters to pass in the multipart body of the HTTP
  request. Keys in this dictionary will be added to the request body and can override built-in parameters; a `null`
  value removes the key. Strings are sent as given, collections comma-joined, booleans as `true`/`false`, numbers in
  the invariant culture and other values as their JSON text. Mostly used by DeepL employees to test functionality,
  or for beta programs.

### Glossaries

Glossaries allow you to customize your translations using defined terms.
Multiple glossaries can be stored with your account, each with a user-specified name and a uniquely-assigned ID.

### v2 versus v3 glossary APIs

The newest version of the glossary APIs are the `/v3` endpoints, allowing both
editing functionality plus support for multilingual glossaries. New methods and
objects have been created to support interacting with these new glossaries.
Due to this new functionality, users are recommended to utilize these
multilingual glossary methods. However, to continue using the `v2` glossary API
endpoints, please continue to use the existing v2 glossary methods of `DeepLClient`
(e.g. `CreateGlossaryAsync()`, `GetGlossaryAsync()`, etc).

To migrate to use the new multilingual glossary methods from the current
monolingual glossary methods, please refer to
[this migration guide](upgrading_to_multilingual_glossaries.md).

The following sections describe how to interact with multilingual glossaries
using the new functionality:

#### Creating a glossary

You can create a glossary with your desired terms and name using
`CreateMultilingualGlossaryAsync()`. Each glossary applies to a single source-target language
pair. Note: Glossaries are only supported for some language pairs, see
[Listing available glossary languages](#listing-available-glossary-languages)
for more information. The entries should be specified as a `Dictionary`.

If successful, the glossary is created and stored with your DeepL account, and
a `MultilingualGlossaryInfo` object is returned including the ID, name, languages and entry
count.

```c#
// Create a glossary with an English to German dictionary containing two terms:
var entriesDictionary = new Dictionary<string, string>{{"artist", "Maler"}, {"prize", "Gewinn"}};
var glossaryDicts = new[] {new MultilingualGlossaryDictionaryEntries(
  "EN", "DE", new GlossaryEntries(entriesDictionary))};
var glossaryEnToDe = await client.CreateMultilingualGlossaryAsync("My glossary", glossaryDicts);

var glossaryDictEnToDe = glossaryEnToDe.Dictionaries[0];
Console.WriteLine($"Created '{glossaryEnToDe.Name}' ({glossaryEnToDe.GlossaryId}) " +
    $"with {glossaryEnToDe.Dictionaries.Length} dictionary where its language pair is " +
    $"{glossaryDictEnToDe.SourceLanguageCode}->{glossaryDictEnToDe.TargetLanguageCode} " +
    $"containing {glossaryDictEnToDe.EntryCount} entries"
);
// Example: Created 'My glossary' (559192ed-8e23-...) with 1 dictionary where
// its language pair is en->de containing 2 entries
```

You can also upload a glossary downloaded from the DeepL website using
`CreateMultilingualGlossaryFromCsvAsync()`. Instead of supplying the entries as a dictionary,
specify the CSV data as a `Stream` containing file content:

```c#
var csvStream =  File.OpenRead("myGlossary.csv");
var csvGlossary = await client.CreateMultilingualGlossaryFromCsvAsync("My CSV glossary", "EN", "DE", csvStream);
```

The [API documentation][api-docs-csv-format] explains the expected CSV format in detail.

Both create methods have an overload taking a `CreateMultilingualGlossaryOptions` object after the dictionaries
(or the CSV stream); its `ExtraBodyParameters` are added last to the JSON request body.

#### Getting, listing and deleting stored glossaries

Functions to get, list, and delete stored glossaries are also provided:

- `GetMultilingualGlossaryAsync()` takes a glossary ID or `MultilingualGlossaryInfo` object and returns a
  `MultilingualGlossaryInfo` object for a stored glossary, or raises an
  exception if no such glossary is found.
- `ListMultilingualGlossariesAsync()` returns a `List` of
  `MultilingualGlossaryInfo` objects corresponding to all of your stored
  glossaries.
- `DeleteMultilingualGlossaryAsync()` takes a glossary ID or
  `MultilingualGlossaryInfo` object and deletes the stored glossary from the
  server, or raises an exception if no such glossary is found.
- `DeleteMultilingualGlossaryDictionaryAsync()` takes a glossary ID or
  `MultilingualGlossaryInfo` object to identify the glossary. Additionally
  takes in a source and target language or a
  `MultilingualGlossaryDictionaryInfo` object and deletes the stored dictionary
  from the server, or raises an exception if no such glossary dictionary is
  found.

```c#
// Retrieve a stored glossary using the ID
var myGlossary = await client.GetMultilingualGlossaryAsync("559192ed-8e23-...");

// Delete a glossary dictionary from a stored glossary
await client.DeleteMultilingualGlossaryDictionaryAsync(myGlossary, myGlossary.Dictionaries[0]);

// Find and delete glossaries named 'Old glossary'
var glossaries = await client.ListMultilingualGlossariesAsync();
foreach (var glossaryInfo in glossaries) {
  if (glossaryInfo.Name == "Old glossary")
    await client.DeleteMultilingualGlossaryAsync(glossaryInfo);
}
```

#### Listing entries in a stored glossary

The `MultilingualGlossaryDictionaryInfo` object does not contain the glossary entries, but instead
only the number of entries in the `EntryCount` property.

To list the entries contained within a stored glossary, use
`GetMultilingualGlossaryDictionaryEntriesAsync()` providing either the `MultilingualGlossaryInfo` object or glossary ID
and either a `MultilingualGlossaryDictionaryInfo` or source and target language pair:

```c#
var glossaryDict = await client.GetMultilingualGlossaryDictionaryEntriesAsync(myGlossary, "en", "de");

foreach (KeyValuePair<string, string> entry in glossaryDict.Entries.ToDictionary()) {
  Console.WriteLine($"{entry.Key}: {entry.Value}");
}
// prints:
//   artist: Maler
//   prize: Gewinn
```

#### Editing a glossary

Functions to edit stored glossaries are also provided:

- `UpdateMultilingualGlossaryAsync()` takes a glossary ID or `MultilingualGlossaryInfo`
  object and an `UpdateMultilingualGlossaryOptions` object, to rename the glossary and update dictionaries in one
  request: `Name` is the new name, and the entries of each of `Dictionaries` are merged into the dictionary for its
  language pair (created if missing); the API currently accepts at most one dictionary per request. Only the
  properties that are set are sent; `ExtraBodyParameters` are added
  last to the JSON request body.
- `UpdateMultilingualGlossaryDictionaryAsync()` takes a glossary ID or `MultilingualGlossaryInfo`
  object, plus a source language, target language, and a dictionary of entries.
  It will then either update the list of entries for that dictionary (either
  inserting new entires or replacing the target phrase for any existing
  entries) or will insert a new glossary dictionary if that language pair is
  not currently in the stored glossary.
- Each overload of `UpdateMultilingualGlossaryDictionaryAsync()`,
  `UpdateMultilingualGlossaryDictionaryFromCsvAsync()` and `UpdateMultilingualGlossaryNameAsync()`
  has a `DeepLClient` variant taking a `BaseRequestOptions` object before the cancellation token; its
  `ExtraBodyParameters` are added last to the JSON request body.
- `ReplaceMultilingualGlossaryDictionaryAsync()` takes a glossary ID or `MultilingualGlossaryInfo`
  object, plus a source language, target language, and a dictionary of entries.
  It will then either set the entries to the parameter value, completely
  replacing any pre-existing entries for that language pair. Each overload of
  it and of `ReplaceMultilingualGlossaryDictionaryFromCsvAsync()` has a variant
  taking a `ReplaceMultilingualGlossaryDictionaryOptions` object before the
  cancellation token; its `ExtraBodyParameters` are added last to the JSON
  request body.
- `UpdateMultilingualGlossaryDictionaryFromCsvAsync()` and
  `ReplaceMultilingualGlossaryDictionaryFromCsvAsync()` take the entries as CSV
  content from a stream. Empty or whitespace-only content throws an
  `ArgumentException` without sending a request.
- `UpdateMultilingualGlossaryNameAsync()` takes a glossary ID or `MultilingualGlossaryInfo`
  object, plus the new name of the glossary. An empty glossary ID or name throws an
  `ArgumentException` without sending a request.

```c#
// Update glossary dictionary
var entries = new Dictionary<string, string>{{"artist", "Maler"}, {"hello", "guten tag"}};
var dictionaries = new[] {new MultilingualGlossaryDictionaryEntries("EN", "DE", new GlossaryEntries(entries))};
var myGlossary = await client.CreateMultilingualGlossaryAsync(
    "My glossary",
    dictionaries
);
var newEntries = new Dictionary<string, string>{{"hello", "hallo"}, {"prize", "Gewinn"}};
var glossaryDict = new MultilingualGlossaryDictionaryEntries("EN", "DE", new GlossaryEntries(newEntries));
var updatedGlossary = await client.UpdateMultilingualGlossaryDictionaryAsync(
    myGlossary,
    glossaryDict
);

var entriesResponse = await client.GetMultilingualGlossaryDictionaryEntriesAsync(myGlossary, "EN", "DE");

foreach (KeyValuePair<string, string> entry in entriesResponse.Entries.ToDictionary()) {
  Console.WriteLine($"{entry.Key}: {entry.Value}");
}
// prints:
//   artist: Maler
//   hello: hallo
//   prize: Gewinn

// Update a glossary dictionary from CSV
var updateCsvStream = File.OpenRead("myGlossary.csv");
var csvUpdatedGlossary = await client.UpdateMultilingualGlossaryDictionaryFromCsvAsync("4c81ffb4-2e...", "EN", "DE", updateCsvStream);

// Replace glossary dictionary
var replacementEntries = new Dictionary<string, string>{{"goodbye", "Auf Wiedersehen"}};
var replacementDict = new MultilingualGlossaryDictionaryEntries("EN", "DE", new GlossaryEntries(replacementEntries));
var replacedDictionary = await client.ReplaceMultilingualGlossaryDictionaryAsync(
  myGlossary,
  replacementDict);
var replacedEntriesResponse = await client.GetMultilingualGlossaryDictionaryEntriesAsync(myGlossary, "EN", "DE");
foreach (KeyValuePair<string, string> entry in replacedEntriesResponse.Entries.ToDictionary()) {
  Console.WriteLine($"{entry.Key}: {entry.Value}");
}
// prints:
//   goodbye: Auf Wiedersehen

// Replace a glossary dictionary from CSV
var replaceCsvStream = File.OpenRead("myGlossary.csv");
var csvReplacedGlossary = await client.ReplaceMultilingualGlossaryDictionaryFromCsvAsync("4c81ffb4-2e...", "EN", "DE", replaceCsvStream);

// Update the glossary name
var renamedGlossary = await client.UpdateMultilingualGlossaryNameAsync(
  myGlossary,
  "My new glossary name"
);
Console.WriteLine(renamedGlossary.Name); // 'My new glossary name'

// Rename the glossary and merge entries into a dictionary in one request
var mergedGlossary = await client.UpdateMultilingualGlossaryAsync(
  myGlossary,
  new UpdateMultilingualGlossaryOptions {
    Name = "My renamed glossary",
    Dictionaries = new[] {
      new MultilingualGlossaryDictionaryEntries(
        "EN", "DE", new GlossaryEntries(new Dictionary<string, string>{{"prize", "Preis"}}))
    }
  });
```

#### Using a stored glossary

You can use a stored glossary for text translation by adding the glossary ID or
the glossary object to `Customizations.GlossaryIds` of `TextTranslateOptions`,
and for document translation by setting the `Glossary` property of
`DocumentTranslateOptions`:

```c#
var resultWithGlossary = await client.TranslateTextAsync(
    "The artist was awarded a prize.",
    "EN",
    "DE",
    new TextTranslateOptions {
      Customizations = new TranslationCustomizations { GlossaryIds = new List<string> { glossaryEnToDe } }
    });
// resultWithGlossary.Text == "Der Maler wurde mit einem Gewinn ausgezeichnet."
// Without using a glossary: "Der Künstler wurde mit einem Preis ausgezeichnet."
```

For text translation, if the source language is `null`, DeepL detects it and
applies the glossary's dictionary for the detected language pair. Document
translation still requires a source language with a glossary.

### Spoken terms

Spoken Terms collections improve speech recognition in the Voice API: they make
sure that specific words and phrases, such as product names or technical terms,
are transcribed correctly. A collection holds one term list per language
(ISO 639-1 code, e.g. `en`); each term list is a list of strings. Every method
that takes a collection accepts either its ID or a `SpokenTerms` object. An
empty ID throws an `ArgumentException`, and a `null` ID or object an
`ArgumentNullException`, without sending a request.

Before sending, the library trims leading and trailing whitespace from each
term and then checks it like a glossary term
(`GlossaryEntries.ValidateGlossaryTerm()`): a term that is blank or contains a
control character or newline throws an `ArgumentException` and no request is
sent. Size limits and the remaining rules are checked by the API: see the
[Spoken Terms requirements](https://developers.deepl.com/docs/customize/spoken-terms-requirements).

#### Creating a Spoken Terms collection

```c#
var spokenTerms = await client.CreateSpokenTermsAsync(
    "Product names",
    new[] { new SpokenTermsEntries("en", new[] { "DeepL", "webhook" }) });
Console.WriteLine($"Created {spokenTerms.Name} ({spokenTerms.SpokenTermsId})");
foreach (var termList in spokenTerms.TermLists) {
  Console.WriteLine($"{termList.Lang}: {termList.EntryCount} terms");
}
```

#### Getting and listing Spoken Terms collections

`GetSpokenTermsAsync()` and `ListSpokenTermsAsync()` return the collections'
details, but not their terms.

```c#
var fetched = await client.GetSpokenTermsAsync("YOUR_SPOKEN_TERMS_ID");
foreach (var collection in await client.ListSpokenTermsAsync()) {
  Console.WriteLine($"{collection.Name} ({collection.SpokenTermsId}), created {collection.CreationTime}");
}
```

#### Reading the terms of a language

```c#
var entries = await client.GetSpokenTermsEntriesAsync(spokenTerms, "en");
Console.WriteLine(string.Join(", ", entries.Entries));
```

#### Updating a Spoken Terms collection

`UpdateSpokenTermsAsync()` takes an `UpdateSpokenTermsOptions` object that
renames the collection and/or **merges** the given terms into the existing term
list of each language:

- `Name`: the new name of the collection.
- `TermLists`: the terms to merge, as `SpokenTermsEntries` objects.

Properties left `null` are not sent and not changed.

```c#
var updated = await client.UpdateSpokenTermsAsync(
    spokenTerms,
    new UpdateSpokenTermsOptions {
      Name = "Product names v2",
      TermLists = new[] { new SpokenTermsEntries("en", new[] { "authentication" }) },
    });
```

#### Replacing or deleting the term list of a language

`ReplaceSpokenTermsListAsync()` **replaces** the term list of one language, or
adds it if the collection has no list for that language yet.
`DeleteSpokenTermsListAsync()` removes the term list of one language.

```c#
var termList = await client.ReplaceSpokenTermsListAsync(
    spokenTerms, new SpokenTermsEntries("de", new[] { "Schnittstelle" }));
await client.DeleteSpokenTermsListAsync(spokenTerms, "de");
```

#### Extra body parameters

`CreateSpokenTermsAsync()`, `UpdateSpokenTermsAsync()` and
`ReplaceSpokenTermsListAsync()` take an optional options object
(`CreateSpokenTermsOptions`, `UpdateSpokenTermsOptions` and
`ReplaceSpokenTermsListOptions`) with `ExtraBodyParameters`: a
`Dictionary<string, object?>` of extra parameters added last to the JSON request
body with their JSON types, replacing built-in parameters with the same key. Mostly used by DeepL
employees to test functionality, or for beta programs.

#### Deleting a Spoken Terms collection

```c#
await client.DeleteSpokenTermsAsync(spokenTerms);
```

### Style Rules

Style rules allow you to customize your translations using a managed, shared list
of rules for style, formatting, and more. Multiple style rules can be stored with
your account, each with a user-specified name and a uniquely-assigned ID.

Style rules can be applied to text translation by setting
`Customizations.StyleRule` of `TextTranslateOptions`, and to document
translation by setting the `StyleRule` property of `DocumentTranslateOptions`
(the ID or a `StyleRuleInfo`), or by passing a `StyleRuleInfo` to its
constructor.

Every `DeepLClient` method that takes a style rule ID also has an overload
taking a `StyleRuleInfo` object instead, and every method that takes a custom
instruction ID also has an overload taking a `CustomInstruction` object.
`CustomInstruction` converts implicitly to its ID.

The methods that send a request body (`CreateStyleRuleAsync()`,
`UpdateStyleRuleNameAsync()`, `UpdateStyleRuleConfiguredRulesAsync()`,
`CreateStyleRuleCustomInstructionAsync()` and
`UpdateStyleRuleCustomInstructionAsync()`) each have an overload taking an
options object (`CreateStyleRuleOptions`, `UpdateStyleRuleNameOptions`,
`UpdateStyleRuleConfiguredRulesOptions`,
`CreateStyleRuleCustomInstructionOptions`,
`UpdateStyleRuleCustomInstructionOptions`) before the cancellation token. Its
`ExtraBodyParameters` are added last to the JSON request body, replacing
built-in parameters with the same key; for `UpdateStyleRuleConfiguredRulesAsync()`
they are added to the configured rules map as further keys.

#### Creating a style rule

Use `CreateStyleRuleAsync()` to create a new style rule with a name and language
code. You can optionally provide `configuredRules` and `customInstructions`.
The configured rules are a `Dictionary<string, Dictionary<string, string>>`
mapping each category to its rules and their values, keyed by the API names
(for example `dates_and_times`), and are sent as given, so categories and rules
this library does not know can be used. `StyleRuleInfo.ConfiguredRules` returns
the configured rules in the same shape, as the API sends them.

```c#
var rule = await client.CreateStyleRuleAsync("My Style Rule", "en");
Console.WriteLine($"Created: {rule.Name} ({rule.StyleId})");

var ruleWithRules = await client.CreateStyleRuleAsync(
    "My Style Rule",
    "en",
    new Dictionary<string, Dictionary<string, string>> {
      ["dates_and_times"] = new Dictionary<string, string> { ["calendar_era"] = "use_bc_and_ad" }
    },
    new[] { new CustomInstruction("Formal tone", "Always use formal language") });
```

#### Retrieving and listing style rules

Use `GetStyleRuleAsync()` to retrieve a single style rule by ID or
`StyleRuleInfo` object, or `GetAllStyleRulesAsync()` to list all style rules.

`GetAllStyleRulesAsync()` returns an array of `StyleRuleInfo` objects
corresponding to all of your stored style rules. The method accepts optional
parameters: `page` (page number for pagination, 0-indexed), `pageSize` (number
of items per page), and `detailed`. When `true`, the response includes
`ConfiguredRules` (a `Dictionary<string, Dictionary<string, string>>` keyed by
the API category names) and `CustomInstructions` for each style rule. When `false`
(default), these fields are omitted for faster responses.

```c#
// Get a single style rule by ID
var rule = await client.GetStyleRuleAsync("YOUR_STYLE_ID");
Console.WriteLine($"{rule.Name} ({rule.Language})");

// List all style rules
var styleRules = await client.GetAllStyleRulesAsync();
foreach (var r in styleRules) {
  Console.WriteLine($"{r.Name} ({r.StyleId})");
}

// List with detailed configuration
var styleRulesDetailed = await client.GetAllStyleRulesAsync(detailed: true);
foreach (var r in styleRulesDetailed) {
  if (r.ConfiguredRules != null && r.ConfiguredRules.TryGetValue("numbers", out var numbers)) {
    Console.WriteLine($"  Number formatting: {string.Join(", ", numbers.Keys)}");
  }
}
```

#### Updating a style rule

Use `UpdateStyleRuleNameAsync()` to rename a style rule, and
`UpdateStyleRuleConfiguredRulesAsync()` to replace its configured rules with a
`Dictionary<string, Dictionary<string, string>>`, sent as given.

```c#
// Update the name
var updated = await client.UpdateStyleRuleNameAsync("YOUR_STYLE_ID", "New Name");

// Update configured rules
var configuredRules = new Dictionary<string, Dictionary<string, string>> {
  ["dates_and_times"] = new Dictionary<string, string> { ["calendar_era"] = "use_bc_and_ad" }
};
var updatedRules = await client.UpdateStyleRuleConfiguredRulesAsync(updated, configuredRules);
```

#### Managing custom instructions

Custom instructions allow you to add free-text prompts to a style rule. Use
`CreateStyleRuleCustomInstructionAsync()`, `GetStyleRuleCustomInstructionAsync()`,
`UpdateStyleRuleCustomInstructionAsync()`, and
`DeleteStyleRuleCustomInstructionAsync()` to manage them.

```c#
// Create a custom instruction
var instruction = await client.CreateStyleRuleCustomInstructionAsync(
    "YOUR_STYLE_ID", "Formal tone", "Always use formal language");
Console.WriteLine($"Created instruction: {instruction.Id}");

// Get a custom instruction
var retrieved = await client.GetStyleRuleCustomInstructionAsync(
    "YOUR_STYLE_ID", instruction);

// Update a custom instruction
var updated = await client.UpdateStyleRuleCustomInstructionAsync(
    "YOUR_STYLE_ID", instruction, "Updated label", "Use very formal language");

// Delete a custom instruction, passing the CustomInstruction object
await client.DeleteStyleRuleCustomInstructionAsync("YOUR_STYLE_ID", instruction);
```

#### Deleting a style rule

Use `DeleteStyleRuleAsync()` to delete a style rule by ID or `StyleRuleInfo` object.

```c#
await client.DeleteStyleRuleAsync("YOUR_STYLE_ID");
```

### Style profiles

A style profile is a named set of glossaries, style rule lists and translation
memories, with an optional description and industry. Every style profile
management method accepts either its ID or a `StyleProfile` object; an empty ID
throws an `ArgumentException`, and a `null` ID or `StyleProfile` an
`ArgumentNullException`, without sending a request.

The optional fields are set with `CreateStyleProfileOptions` when creating and
`UpdateStyleProfileOptions` (which adds `Name`) when updating. A property left
`null` is not sent. An empty string and an empty list are sent as given: on
update, `""` clears the description or industry, and an empty list unlinks all
components of that kind.

`GlossaryIds`, `StyleRuleIds` and `TranslationMemoryIds` take IDs. Resource
objects convert to their ID implicitly, so a list can mix both
(`new string[] { glossaryInfo, "YOUR_GLOSSARY_ID" }`); to pass a list of
objects, call `SetGlossaries()` (with `GlossaryInfo` or
`MultilingualGlossaryInfo` objects), `SetStyleRules()` (`StyleRuleInfo`) or
`SetTranslationMemories()` (`TranslationMemoryInfo`).

Both options classes also have `ExtraBodyParameters`: a
`Dictionary<string, object?>` of extra parameters added to the JSON body last
with their JSON types, replacing built-in fields with the same key.

#### Creating a style profile

Only the name is required. If any of the component IDs cannot be used, the API
rejects the request and no style profile is created.

```c#
var profile = await client.CreateStyleProfileAsync("Legal, German");

var linked = await client.CreateStyleProfileAsync(
    "Legal, German (linked)",
    new CreateStyleProfileOptions {
      Description = "Contract wording for the German market.",
      Industry = "Legal",
      GlossaryIds = new[] { "YOUR_GLOSSARY_ID", "YOUR_OTHER_GLOSSARY_ID" },
      StyleRuleIds = new[] { "YOUR_STYLE_ID" },
      TranslationMemoryIds = new[] { "YOUR_TRANSLATION_MEMORY_ID" },
      GlossaryPriorityOrderEnabled = true // the first glossary wins when two define the same term
    });
Console.WriteLine($"Created {linked.Name} ({linked.StyleProfileId})");

var options = new CreateStyleProfileOptions();
options.SetGlossaries(new[] { await client.GetMultilingualGlossaryAsync("YOUR_GLOSSARY_ID") });
options.SetStyleRules(new[] { await client.GetStyleRuleAsync("YOUR_STYLE_ID") });
var fromObjects = await client.CreateStyleProfileAsync("Legal, German (objects)", options);
```

#### Getting and listing style profiles

`ListStyleProfilesAsync()` accepts the optional parameters `page` (0-indexed)
and `pageSize` (the API reduces values above 100 to 100).

```c#
var fetched = await client.GetStyleProfileAsync("YOUR_STYLE_PROFILE_ID");
Console.WriteLine($"{fetched.Name}: {string.Join(", ", fetched.StyleRuleIds)}");

foreach (var p in await client.ListStyleProfilesAsync(page: 0, pageSize: 100)) {
  Console.WriteLine($"{p.Name} ({p.StyleProfileId}), updated {p.UpdatedTime}");
}
```

#### Updating a style profile

`UpdateStyleProfileAsync()` changes only the fields you set. A component list
replaces the linked list of that kind in full.

```c#
var updated = await client.UpdateStyleProfileAsync(
    profile,
    new UpdateStyleProfileOptions {
      Name = "Legal, German v2",
      Industry = "Legal",
      Description = "",              // clears the description
      StyleRuleIds = new string[0]   // unlinks all style rule lists
    });
```

#### Translating with a style profile

Set `StyleProfile` in `TextTranslateOptions` or `DocumentTranslateOptions` (the
ID or the `StyleProfile`), or pass the `StyleProfile` to
their constructor, to translate with all components of the profile through one
ID.

```c#
var result = await client.TranslateTextAsync(
    "The artist is here.", null, "DE", new TextTranslateOptions(profile));

await client.TranslateDocumentAsync(
    new FileInfo("input.txt"), new FileInfo("output.txt"), null, "DE",
    new DocumentTranslateOptions { StyleProfile = "YOUR_STYLE_PROFILE_ID" });
```

#### Deleting a style profile

```c#
await client.DeleteStyleProfileAsync(profile);
```

### Translation Memories

Translation memories store and reuse previously created translations, helping to
ensure consistency across your translations and reduce the number of characters
that need to be translated.

Translation memories can be created, inspected and deleted with the methods
below. Each method that takes a translation memory accepts either its ID as a
string, or a `TranslationMemoryInfo` object as returned by
`ListTranslationMemoriesAsync()`. A `null` object throws an
`ArgumentNullException` without sending a request;
`ExportTranslationMemoryToFilepathAsync()` wraps it in a
`TranslationMemoryJobException` like its other errors.

#### Listing translation memories

Use `ListTranslationMemoriesAsync()` to retrieve all translation memories
associated with your account:

```c#
var translationMemories = await client.ListTranslationMemoriesAsync();
foreach (var tm in translationMemories) {
  Console.WriteLine($"{tm.Name} ({tm.TranslationMemoryId})");
}
```

#### Retrieving a translation memory

Use `GetTranslationMemoryAsync()` to retrieve a single translation memory:

```c#
var tm = await client.GetTranslationMemoryAsync("YOUR_TM_ID");
Console.WriteLine($"{tm.Name}: {tm.SourceLanguage} -> {string.Join(", ", tm.TargetLanguages)}");
Console.WriteLine($"{tm.SegmentCount} segments, last updated {tm.UpdatedTime}");
```

#### Listing the segments of a translation memory

Use `ListTranslationMemorySegmentsAsync()` to read the segments stored in a
translation memory. Pagination is cursor-based: omit `pageCursor` on the first
call, then pass the `NextPageCursor` of the previous response to fetch the next
page. A `null` next page cursor means the last page has been returned.

You can also narrow the results with `filterText` (a substring of at least two
characters, matched against both source and target text) and
`filterCaseSensitive`. Note that `SegmentCount` is the total number of segments
in the translation memory, and is not reduced by the filter.

The same four values can be passed as a `TranslationMemorySegmentsOptions`
object (`PageSize`, `PageCursor`, `FilterText`, `FilterCaseSensitive`); options
left `null` are not sent:

```c#
var options = new TranslationMemorySegmentsOptions { PageSize = 50 };
do {
  var page = await client.ListTranslationMemorySegmentsAsync("YOUR_TM_ID", options);
  foreach (var segment in page.Segments) {
    Console.WriteLine(segment.SourceText);
    foreach (var target in segment.Targets) {
      Console.WriteLine($"  {target.TargetLanguage}: {target.TargetText}");
    }
  }

  options.PageCursor = page.NextPageCursor;
} while (options.PageCursor != null);
```

#### Importing a translation memory

Use `ImportTranslationMemoryFromFilepathAsync()` to create a new translation
memory from a TMX file. It reads the file, creates the import job, uploads the
file, and waits for processing to finish. The returned job carries the ID of the
new translation memory. A missing file throws an `ArgumentException` before any
request is sent. Every other failure throws a `TranslationMemoryJobException`
with the cause as `InnerException`: a file that is empty or cannot be read (the
`IOException` or `UnauthorizedAccessException` of reading it; checked before the
import job is created), a failed import job, an expired timeout, or an error
communicating with the DeepL API. Once the import job was created, its
`JobId` is set, and `Job` holds the last retrieved job state, so you can inspect
the job or wait for it again. `HttpStatusCode` and `ShouldRetry` are copied from
a `DeepLException` cause. Cancellation through the `CancellationToken` is not
wrapped:

```c#
var job = await client.ImportTranslationMemoryFromFilepathAsync(
    "legal.tmx",
    displayName: "Legal");
Console.WriteLine($"Imported translation memory: {job.Result!.TranslationMemoryId}");
Console.WriteLine($"Skipped segments: {job.Result!.SkippedSegmentCount}");
```

To set more than the display name, pass an `ImportTranslationMemoryOptions`
object:

- `DisplayName`: name for the new translation memory, defaults to the file name.
- `ContentType`: MIME type of the file, declared on the import job and sent
  with the upload. When not set, the file is uploaded as `application/xml`.
- `Timeout`: maximum time to wait for the import job to finish; a
  `TranslationMemoryJobException` is thrown when it expires. When not set, waits without limit.
- `ExtraBodyParameters`: added last to the JSON body of the import job request.

```c#
var job = await client.ImportTranslationMemoryFromFilepathAsync(
    "legal.tmx",
    new ImportTranslationMemoryOptions {
      DisplayName = "Legal",
      Timeout = TimeSpan.FromMinutes(5)
    });
```

If you need more control, the three steps are also available separately. Note
that the upload URL is a pre-signed storage URL outside the DeepL API, so your
authentication key is not sent to it. `UploadTranslationMemoryFileAsync()`
throws an `ArgumentException` if the upload URL is empty or not an absolute
`http` or `https` URL:

```c#
var fileInfo = new FileInfo("legal.tmx");
var created = await client.CreateTranslationMemoryImportAsync(
    fileInfo.Name,
    fileInfo.Length,
    new CreateTranslationMemoryImportOptions { DisplayName = "Legal" });

using (var fileStream = fileInfo.OpenRead()) {
  await client.UploadTranslationMemoryFileAsync(created, fileStream);
}

var job = await client.WaitUntilTranslationMemoryJobDoneAsync(created.JobId);
```

`CreateTranslationMemoryImportAsync()` takes the content type and display name
either as positional parameters or as a `CreateTranslationMemoryImportOptions`
object (`ContentType`, `DisplayName`, and `ExtraBodyParameters`, added last to
the JSON request body).

#### Exporting a translation memory

Use `ExportTranslationMemoryToFilepathAsync()` to export a translation memory as
a TMX file. It creates the output file, creates the export job, waits for it to
finish, and writes the result to the file. The output file must not exist yet.
Every failure throws a `TranslationMemoryJobException` with the cause as
`InnerException`, like the import: if the file exists, its directory does not
exist or it is not writable, it is thrown before the export job is created,
with the `IOException` or `UnauthorizedAccessException` as `InnerException`;
errors of the export job, the download and writing the file are wrapped the same
way, with `JobId` and `Job` set once the job was created. If the export fails,
the file is deleted again:

```c#
await client.ExportTranslationMemoryToFilepathAsync("YOUR_TM_ID", "exported.tmx");

// Throws a TranslationMemoryJobException if the export job has not finished within 5 minutes.
await client.ExportTranslationMemoryToFilepathAsync("YOUR_TM_ID", "exported.tmx", TimeSpan.FromMinutes(5));
```

The individual steps are available as `CreateTranslationMemoryExportAsync()`,
`WaitUntilTranslationMemoryJobDoneAsync()` and
`DownloadTranslationMemoryExportAsync()`. If the DeepL API reuses a previously
completed export instead of starting a new one, `ReusedExisting` is `true`.
`DownloadTranslationMemoryExportAsync()` throws a `DeepLException` if the job has
no download URL, for example because it has not completed yet:

```c#
var created = await client.CreateTranslationMemoryExportAsync("YOUR_TM_ID");
Console.WriteLine($"Reused a previous export: {created.ReusedExisting}");

var job = await client.WaitUntilTranslationMemoryJobDoneAsync(created.JobId);
await client.DownloadTranslationMemoryExportAsync(job, "exported.tmx");
```

#### Checking import and export jobs

Use `GetTranslationMemoryJobAsync()` to query the status of an import or export
job without waiting for it, and `WaitUntilTranslationMemoryJobDoneAsync()` to
poll it until it finishes. `Done` is `true` once the job has completed
(`TranslationMemoryJobStatus.Completed`); a failed or expired job has `Ok` set
to `false`, and the wait throws a `DeepLException` with the API's error message
for it. Note that an import job keeps reporting
`AwaitingInput` for a while after its file has been uploaded, because the DeepL
API detects the upload asynchronously; that status is polled through like any
other non-terminal one. A status this library does not know is reported as
`TranslationMemoryJobStatus.Unknown`, with the API's value in `StatusValue`, and
is also polled through. Neither a job whose file is never uploaded nor a job
with an unknown status finishes the wait on its own, so pass a timeout (a
`TimeSpan`, after which a `DeepLException` is thrown) or a `CancellationToken`
to bound the wait. Both methods take the job ID or a `TranslationMemoryJob`:

```c#
var job = await client.GetTranslationMemoryJobAsync("YOUR_JOB_ID");
Console.WriteLine($"{job.Operation} job is {job.StatusValue}");
if (job.Status == TranslationMemoryJobStatus.AwaitingInput) {
  Console.WriteLine($"Required action: {job.Result!.RequiredAction}");
}

job = await client.WaitUntilTranslationMemoryJobDoneAsync(job, TimeSpan.FromMinutes(5));
```

A `TranslationMemoryJob` converts implicitly to its job ID, so it can be passed
wherever a job ID is taken.

#### Deleting a translation memory

Use `DeleteTranslationMemoryAsync()` to delete a translation memory by ID:

```c#
await client.DeleteTranslationMemoryAsync("YOUR_TM_ID");
```

#### Using a translation memory in translations

You can use up to 5 translation memories for text translation by adding
`TranslationMemoryCustomization` entries to `Customizations.TranslationMemories`
of `TextTranslateOptions`. Each takes the translation memory's ID or a
`TranslationMemoryInfo`, and optionally a threshold, the minimum similarity score
for matches. One threshold applies to all entries:

```c#
var translationMemories = await client.ListTranslationMemoriesAsync();
var tm = translationMemories[0];

var result = await client.TranslateTextAsync(
    "Hello, world!",
    "EN",
    "DE",
    new TextTranslateOptions {
      Customizations = new TranslationCustomizations {
        TranslationMemories = new[] {
          new TranslationMemoryCustomization("YOUR_TM_ID", 80), new TranslationMemoryCustomization(tm)
        }
      }
    });
Console.WriteLine(result.Text);
Console.WriteLine(result.Customizations?.TranslationMemorySearchCapped);
```

Set `ShowTranslationMemoryMatches` to see which translation memory segments
contributed to the translation:

```c#
var result = await client.TranslateTextAsync(
    "Hello, world!",
    "EN",
    "DE",
    new TextTranslateOptions {
      Customizations = new TranslationCustomizations {
        TranslationMemories = new[] { new TranslationMemoryCustomization("YOUR_TM_ID") }
      },
      ShowTranslationMemoryMatches = true
    });
foreach (var match in result.Customizations?.TranslationMemoryMatches ?? new TranslationMemoryMatch[0]) {
  Console.WriteLine($"{match.SegmentId}: {match.MatchScore}");
}
```

Translation memories are also supported for document translation. Set the
`TranslationMemory` property or the `TranslationMemoryIds` list (and optionally
`TranslationMemoryThreshold`), or construct `DocumentTranslateOptions` using a
`TranslationMemoryInfo` object:

```c#
await client.TranslateDocumentAsync(
    inFile,
    outFile,
    "EN",
    "DE",
    new DocumentTranslateOptions {
      TranslationMemory = "YOUR_TM_ID",
      TranslationMemoryThreshold = 80
    });
```

### Example documents

Example documents are sample texts in the style you want. Pass them in
translation customizations to guide translations into the document's language.

Each method that takes an example document accepts either its ID as a string,
or an `ExampleDocumentInfo` object as returned by `ListExampleDocumentsAsync()`.
A `null` object throws an `ArgumentNullException` without sending a request.

#### Importing an example document

Use `ImportExampleDocumentFromFilepathAsync()` to create a new example document
from a file. It reads the file, creates the import job, uploads the file, and
waits for processing to finish. The file name, including its extension, is sent
to the API, which uses the extension to decide how to read the file. The returned
job's `ExampleDocumentId` is the ID of the new example document. The API detects
the document's language during import.
`Result.SkippedChunkCount` is the number of passages that were not stored; a
non-zero value does not mean the import failed. A missing file throws an
`ArgumentException` before any request is sent. Every other failure throws an
`ExampleDocumentJobException` with the cause as `InnerException`: a file that
is empty or cannot be read (checked before the import job is created), a failed
import job, an expired timeout, or an error communicating with the DeepL API.
Once the import job was created, its `JobId` is set, and `Job` holds the last
retrieved job state. `HttpStatusCode` and `ShouldRetry` are copied from a
`DeepLException` cause. Cancellation through the `CancellationToken` is not
wrapped:

```c#
var job = await client.ImportExampleDocumentFromFilepathAsync(
    "member-newsletter.txt",
    displayName: "Member newsletter");
Console.WriteLine($"Imported example document: {job.ExampleDocumentId}");
```

To set more than the display name, pass an `ImportExampleDocumentOptions`
object:

- `DisplayName`: name for the new example document, defaults to the file name.
- `ContentType`: MIME type of the file, declared on the import job and sent
  with the upload. When not set, it is not declared and the file is uploaded as
  `application/octet-stream`.
- `Timeout`: maximum time to wait for the import job to finish; an
  `ExampleDocumentJobException` is thrown when it expires. When not set, waits
  without limit.
- `ExtraBodyParameters`: added last to the JSON body of the import job request.

The three steps are also available separately:
`CreateExampleDocumentImportAsync()` (with an optional
`CreateExampleDocumentImportOptions`: `ContentType`, `DisplayName` and
`ExtraBodyParameters`), `UploadExampleDocumentFileAsync()` and
`WaitUntilExampleDocumentJobDoneAsync()`. The upload URL is a pre-signed
storage URL outside the DeepL API, so your authentication key is not sent to it:

```c#
var fileInfo = new FileInfo("member-newsletter.txt");
var created = await client.CreateExampleDocumentImportAsync(
    fileInfo.Name,
    fileInfo.Length,
    new CreateExampleDocumentImportOptions { DisplayName = "Member newsletter", ContentType = "text/plain" });

using (var fileStream = fileInfo.OpenRead()) {
  await client.UploadExampleDocumentFileAsync(created, fileStream, "text/plain");
}

var job = await client.WaitUntilExampleDocumentJobDoneAsync(created.JobId, TimeSpan.FromMinutes(5));
```

Use `GetExampleDocumentJobAsync()` to query an import job without waiting. Its
status is an `ExampleDocumentJobStatus`; a status this library does not know is
reported as `Unknown`, with the API's value in `StatusValue`. `Done` is `true`
once the job has completed, and `Ok` is `false` for a failed or expired job.
`WaitUntilExampleDocumentJobDoneAsync()` throws a `DeepLException` for a failed
or expired job, or when its timeout expires. Both methods take the job ID or an
`ExampleDocumentJob`.

#### Listing and retrieving example documents

`ListExampleDocumentsAsync()` returns one page of example documents, newest
first; pass `page` (0-indexed) and `pageSize` to page through them.
`GetExampleDocumentAsync()` retrieves a single example document:

```c#
var documents = await client.ListExampleDocumentsAsync(page: 0, pageSize: 25);
foreach (var document in documents) {
  Console.WriteLine($"{document.Name} ({document.ExampleDocumentId}): {document.SourceLanguage}");
}

var exampleDocument = await client.GetExampleDocumentAsync("YOUR_EXAMPLE_DOCUMENT_ID");
```

#### Deleting an example document

Use `DeleteExampleDocumentAsync()` to delete an example document. Deleting an
already deleted example document succeeds:

```c#
await client.DeleteExampleDocumentAsync("YOUR_EXAMPLE_DOCUMENT_ID");
```

#### Using an example document in translations

Add example documents to `Customizations.ExampleDocumentIds` of
`TextTranslateOptions`, as IDs or `ExampleDocumentInfo` objects:

```c#
var exampleDocument = await client.GetExampleDocumentAsync("YOUR_EXAMPLE_DOCUMENT_ID");
var result = await client.TranslateTextAsync(
    "Dear members, we warmly invite you to our annual meeting.",
    null,
    exampleDocument.SourceLanguage,
    new TextTranslateOptions {
      Customizations = new TranslationCustomizations {
        ExampleDocumentIds = new List<string> { exampleDocument }
      }
    });
```

### Check account usage

```c#
var usage = await client.GetUsageAsync();
if (usage.AnyCharacterLimitReached) {
  Console.WriteLine("Character limit reached.");
} else if (usage.Character != null) {
  Console.WriteLine($"Character usage: {usage.Character}");
} else {
  Console.WriteLine($"{usage}");
}
```

For API Pro accounts, `Usage` also contains the following fields; they are `null` for other account types:

- `ApiKeyCharacter`: the character usage of the API key used for the request. `Character` covers the whole account.
- `SpeechToTextMinutes` and `SpeechToSpeechMinutes`: speech usage in minutes, as `Usage.Detail` like `Character`.
- `StartTime` and `EndTime`: the start and end of the current billing period, as `DateTime`.
- `Products`: the usage per product, as an array of `Usage.Product` with `ProductType` (for example `"translate"`,
  `"write"`, `"speechToText"`, `"speechToSpeech"`), `BillingUnit` (`"characters"` or `"minutes"`),
  `ApiKeyUnitCount` and `AccountUnitCount`. Each of these four is `null` when the response omits it.

`AnyCharacterLimitReached` is `true` if the account's character limit (`Character`) or this API key's character
limit (`ApiKeyCharacter`) is reached. The speech minutes have their own details; check `LimitReached` on them
directly, e.g. `usage.SpeechToTextMinutes?.LimitReached`.

```c#
var usage = await client.GetUsageAsync();
Console.WriteLine($"Account: {usage.Character?.Count} of {usage.Character?.Limit} characters");
if (usage.ApiKeyCharacter != null) {
  Console.WriteLine($"This API key: {usage.ApiKeyCharacter.Count} of {usage.ApiKeyCharacter.Limit} characters");
  Console.WriteLine($"Billing period: {usage.StartTime:u} to {usage.EndTime:u}");
  foreach (var product in usage.Products ?? Array.Empty<Usage.Product>()) {
    Console.WriteLine($"{product.ProductType}: {product.ApiKeyUnitCount} {product.BillingUnit} by this key, " +
                      $"{product.AccountUnitCount} {product.BillingUnit} by the account");
  }
}
```

### Listing available languages

You can request the list of languages supported by DeepL for text and documents
using the `GetSourceLanguagesAsync()` and `GetTargetLanguagesAsync()` functions.
They both return a list of `Language` objects.

The `Name` property gives the name of the language in English, and the `Code`
property gives the language code. The `SupportsFormality` property only appears
for target languages, and indicates whether the target language supports the
optional `Formality` parameter.

```c#
// Source and target languages
var sourceLanguages = await client.GetSourceLanguagesAsync();
foreach (var lang in sourceLanguages) {
  Console.WriteLine($"{lang.Name} ({lang.Code})"); // Example: "English (en)"
}
var targetLanguages = await client.GetTargetLanguagesAsync();
foreach (var lang in targetLanguages) {
  if (lang.SupportsFormality) {
    Console.WriteLine($"{lang.Name} ({lang.Code}) supports formality");
     // Example: "German (de) supports formality"
  }
}
```

#### Listing available glossary languages

Glossaries are supported for a subset of language pairs. To retrieve those
languages use the `GetGlossaryLanguagesAsync()` function, which returns an array
of `GlossaryLanguagePair` objects. Use the `SourceLanguageCode` and
`TargetLanguageCode` properties to check the pair of language codes supported.

```c#

// Glossary languages
var glossaryLanguages = await client.GetGlossaryLanguagesAsync();
foreach (var languagePair in glossaryLanguages) {
  Console.WriteLine($"{languagePair.SourceLanguageCode} to {languagePair.TargetLanguageCode}");
  // Example: "en to de", "de to en", etc.
}
```

You can also find the list of supported glossary language pairs in the
[API documentation][api-docs-glossary-lang-list].

Note that glossaries work for all target regional-variants: a glossary for the
target language English (`"EN"`) supports translations to both American English
(`"EN-US"`) and British English (`"EN-GB"`).

#### Listing languages and features per resource

`DeepLClient.GetLanguagesForResourceAsync()` returns the languages supported by
one DeepL API resource (`LanguageResource.TranslateText`,
`LanguageResource.TranslateDocument`, `LanguageResource.Glossary`,
`LanguageResource.Write`, …) as `LanguageSupport` objects, each with
`UsableAsSource`, `UsableAsTarget`, `Status` and a `Features` map. By default
only stable languages and features are returned; add
`LanguageSupport.IncludeBeta` and/or `LanguageSupport.IncludeExternal` to
`GetLanguagesForResourceOptions.Include` (or pass them directly as the `include`
list) to include more.

`DeepLClient.GetLanguageResourcesAsync()` lists the resources and their
features, and whether each feature must be supported by the source language,
the target language, or both.

```c#
var languages = await client.GetLanguagesForResourceAsync(
      LanguageResource.TranslateText,
      new GetLanguagesForResourceOptions { Include = { LanguageSupport.IncludeBeta } });
foreach (var lang in languages) {
  if (lang.UsableAsTarget && lang.Supports(LanguageFeature.Formality)) {
    Console.WriteLine($"{lang.Name} ({lang.Code}) supports formality"); // Example: "German (de) supports formality"
  }
}

var resources = await client.GetLanguageResourcesAsync();
foreach (var resource in resources) {
  foreach (var feature in resource.Features.Values) {
    Console.WriteLine(
          $"{resource.Name}/{feature.Name}: source={feature.NeedsSourceSupport} target={feature.NeedsTargetSupport}");
  }
}
```

### Admin API

The Admin API lets you manage the developer keys of your organization and
retrieve usage analytics. It requires an admin API key, which you can create in
the "Admin API Keys" tab of your DeepL account. Admin keys cannot be used for
translation; developer keys cannot access the Admin API.

Create a `DeepLAdminClient` with your admin key. It uses the
`https://api.deepl.com` server by default. `DeepLAdminClientOptions` offers the
same connection settings as `DeepLClientOptions`, for example `ServerUrl`,
`Headers`, `Proxy`, `ClientFactory` and `appInfo`.

```c#
using DeepL; // this imports the DeepL namespace. Use the code below in your main program.

var adminClient = new DeepLAdminClient("YOUR_ADMIN_KEY");
```

#### Managing developer keys

```c#
var key = await adminClient.CreateDeveloperKeyAsync(
      new CreateDeveloperKeyOptions { Label = "Staging Team Key" });
Console.WriteLine($"Created {key.Label} ({key.KeyId})");

foreach (var developerKey in await adminClient.ListDeveloperKeysAsync()) {
  Console.WriteLine($"{developerKey.Label}: deactivated={developerKey.IsDeactivated}");
}

key = await adminClient.RenameDeveloperKeyAsync(key, "Production Team Key");

// Limits the key to 500000 characters and removes its speech-to-text limit.
// The speech-to-speech limit keeps its current value.
key = await adminClient.SetDeveloperKeyUsageLimitsAsync(
      key,
      new DeveloperKeyUsageLimitsUpdate { Characters = 500000, SpeechToTextMilliseconds = null });

// Deactivation is permanent.
await adminClient.DeactivateDeveloperKeyAsync(key);
```

`DeactivateDeveloperKeyAsync()`, `RenameDeveloperKeyAsync()` and
`SetDeveloperKeyUsageLimitsAsync()` accept either a key ID or a `DeveloperKey`
object. All functions that change a key return the updated `DeveloperKey`.
`CreateDeveloperKeyAsync()` takes an optional `CreateDeveloperKeyOptions` with
the `Label` of the new key; without a label the API uses "DeepL API Key".
`DeactivateDeveloperKeyAsync()`, `RenameDeveloperKeyAsync()` and
`SetDeveloperKeyUsageLimitsAsync()` take an optional
`DeactivateDeveloperKeyOptions`, `RenameDeveloperKeyOptions` or
`SetDeveloperKeyUsageLimitsOptions`. All four options classes derive from
`BaseRequestOptions`: their `ExtraBodyParameters` are added last to the JSON
request body.
`DeveloperKey.Label` and `DeveloperKey.UsageLimits` are `null` if the API does
not return them; within `UsageLimits`, a `null` limit means unlimited.

`SetDeveloperKeyUsageLimitsAsync()` changes only the limits you assign in the
`DeveloperKeyUsageLimitsUpdate`: `Characters`, `SpeechToTextMilliseconds` and
`SpeechToSpeechMilliseconds`. Limits you do not assign keep their current value,
`null` removes a limit and `0` blocks that usage.

To avoid duplicate keys, `CreateDeveloperKeyAsync()` is retried only when the
API cannot have processed the request: after HTTP 429, and after a network
failure before any request byte is written, such as a failure to resolve the
server name, a refused, reset or timed-out connection, an unreachable host or
network, or a reset or timeout in the TLS handshake or the proxy tunnel. Server
errors, timeouts and broken connections after the request was written, and
response bodies cut off mid-read, are not retried. If it throws, check
`ListDeveloperKeysAsync()` before trying again.

#### Retrieving usage analytics

`GetUsageAnalyticsAsync()` returns an `AdminUsageReport`.

**Dates.** Usage is counted per UTC calendar day, and both the start and the
end day are included. Pass `"yyyy-MM-dd"` strings or `DateTime` values. For a
`DateTime` the SDK sends the UTC date of that moment: `Local` values are
converted to UTC and `Unspecified` values are treated as UTC, so local midnight
on 2026-10-20 in UTC+2 is sent as `2026-10-19`. The end date must be after the
start date, so a report covers at least two days, and at most 366 days after
it. The API rejects other ranges, which throws a `DeepLException`.
The same rules apply to `GetCustomTagUsageAnalyticsAsync()`.

Use
`groupBy` to break the usage down by key (`AdminUsageGroupBy.Key`, see
`KeyUsages`) or by key and day (`AdminUsageGroupBy.KeyAndDay`, see
`KeyAndDayUsages`, whose `KeyUsage` entries also contain the `UsageDate`).
`groupBy` also accepts the API value as a string (`"key"`, `"key_and_day"`),
sent as given, for values the enum does not have.
`report.GroupBy` is the raw grouping string returned by the API (`key` or
`keyAndDay` at the time of writing). The usage breakdowns contain the
characters per product, `SpeechToTextMinutes` and `SpeechToSpeechMinutes`.
`SpeechToSpeechMinutes` is `null` if the API does not report it.
`KeyUsage.ApiKeyLabel` is `null` if the API does not return a label.

```c#
var report = await adminClient.GetUsageAnalyticsAsync(
      "2026-06-01",
      "2026-07-01",
      AdminUsageGroupBy.Key);
Console.WriteLine($"Total characters: {report.TotalUsage?.TotalCharacters}");
foreach (var keyUsage in report.KeyUsages) {
  Console.WriteLine($"{keyUsage.ApiKeyLabel}: {keyUsage.Usage.TotalCharacters}");
}
```

`GetCustomTagUsageAnalyticsAsync()` returns a `CustomTagUsageReport` with the
usage per custom tag. Use `aggregateBy` to choose between the whole period
(`CustomTagUsageAggregateBy.Period`, the default) and per-day usage
(`CustomTagUsageAggregateBy.Day`); `aggregateBy` also accepts the API value
as a string (`"period"`, `"day"`), sent as given. The results are paginated: pass the
`NextPage` value of a report as `page` to get the next page.

```c#
int? page = null;
do {
  var report = await adminClient.GetCustomTagUsageAnalyticsAsync(
        new DateTime(2026, 6, 1),
        new DateTime(2026, 7, 1),
        page: page);
  foreach (var tagUsage in report.Usage) {
    Console.WriteLine($"{tagUsage.CustomTag}: {tagUsage.Breakdown.TotalCharacters}");
  }
  page = report.NextPage;
} while (page != null);
```

`GetLanguagePairUsageAnalyticsAsync()` returns a `LanguagePairUsageReport` with
the usage per source and target language pair in `LanguagePairUsages`. Use
`groupBy` to break the usage down by API key (`LanguagePairUsageGroupBy.Key`,
which sets `ApiKey` and `ApiKeyLabel` on each entry) and `aggregateBy` to
choose between the whole period (`CustomTagUsageAggregateBy.Period`, the
default) and per-day usage (`CustomTagUsageAggregateBy.Day`, which sets
`UsageDate`). Both also accept the API value as a string (`"key"`, `"day"`),
sent as given. `report.GroupBy` is empty when the request had no grouping. The
results are paginated like the custom tag usage. Dates follow the same
`DateTime` and string rules as above, but the API only accepts a `startDate`
that is not after the current UTC day and at most 63 days before it, and has
data up to the previous UTC day; other start dates throw a `DeepLException`.
Accounts without language pair-level data get an empty `LanguagePairUsages`.

```c#
var report = await adminClient.GetLanguagePairUsageAnalyticsAsync(
      DateTime.UtcNow.AddDays(-14),
      DateTime.UtcNow.AddDays(-1),
      LanguagePairUsageGroupBy.Key,
      CustomTagUsageAggregateBy.Day);
foreach (var pairUsage in report.LanguagePairUsages) {
  Console.WriteLine(
        $"{pairUsage.UsageDate:yyyy-MM-dd} {pairUsage.SourceLanguage}->{pairUsage.TargetLanguage} " +
        $"{pairUsage.ApiKeyLabel}: {pairUsage.Usage.TotalCharacters}");
}
```

### Exceptions

All library functions may raise `DeepLException` or one of its subclasses.
Invalid arguments throw an `ArgumentException` without sending a request. A
`null` required argument, such as an ID, a name, a text, a stream or a resource
object like a `MultilingualGlossaryInfo` or `StyleProfile`, and a `null` entry
of a list argument or option, such as the texts, `GlossaryIds` or the glossary
dictionaries, throw an `ArgumentNullException` naming the parameter, a subclass
of `ArgumentException`. A `null` optional argument or option is unset, like an
omitted one; in `TextTranslateOptions` and `DocumentTranslateOptions` this holds
for the resource properties (`Glossary = null`), while their constructors
require the resource. An empty or whitespace-only ID or required language code
throws an `ArgumentException`, and so does an optional language code given as an
empty or whitespace-only string. `TranslateDocumentAsync()` and
`ExportTranslationMemoryToFilepathAsync()` throw these errors as the
`InnerException` of their `DocumentTranslationException` /
`TranslationMemoryJobException`; a missing or `null` input file of
`TranslateDocumentAsync()` is thrown directly.

| Exception | Raised when |
|---|---|
| `AuthorizationException` | HTTP 401 or 403: the key is invalid or not authorized |
| `NotFoundException` | HTTP 404 |
| `TooManyRequestsException` | HTTP 429 after all retries |
| `QuotaExceededException` | HTTP 456: the quota is exceeded |
| `DocumentNotReadyException` | HTTP 503 while downloading a document |
| `DocumentTranslationException` | any failure of `TranslateDocumentAsync()`; carries the `DocumentHandle` once the document was uploaded |
| `TranslationMemoryJobException` | any failure of `ImportTranslationMemoryFromFilepathAsync()` or `ExportTranslationMemoryToFilepathAsync()` except a missing input file; carries the `JobId` and the last retrieved `Job` once the job was created |
| `ConnectionException` | no HTTP response, for example a timeout or a failed connection |
| `DeepLException` | any other status than 2xx (including a 3xx redirect that was not followed), or a malformed response |

The exception message contains the error message of the API response, read from
its `message` field or from a nested `error.message` field.
`DeepLException.HttpStatusCode` holds the HTTP status of the failed response, or
`null` if there was no response. `DeepLException.ShouldRetry` is `true` if
repeating the request could succeed (HTTP 429, 5xx, timeouts, failed and reset
connections), `false` for other HTTP statuses, for TLS and certificate errors
and for an error answer of a proxy, and `null` if unknown.
Operations that create a resource are not safe to repeat after a server error or
a timeout, because the resource may already exist; for them, `ShouldRetry` is
`true` only for HTTP 429 and for a transient network failure before any request
byte was written (name resolution, connecting to the server or proxy, the proxy
tunnel, the TLS handshake), and for a response body cut off mid-read, which they
do not retry themselves. They are
`TranslateDocumentAsync()` and `TranslateDocumentUploadAsync()`,
`DeepLAdminClient.CreateDeveloperKeyAsync()`,
the glossary, style rule, custom instruction, style profile and spoken terms
creates, and `CreateTranslationMemoryImportAsync()` and
`CreateTranslationMemoryExportAsync()`.

```c#
try {
  await client.GetUsageAsync();
} catch (DeepLException exception) when (exception.ShouldRetry == true) {
  Console.WriteLine($"Temporary failure (HTTP status {exception.HttpStatusCode}), try again later");
}
```

### Writing a Plugin

If you use this library in an application, please identify the application with
`DeepLClientOptions.appInfo`, which needs the name and version of the app:

```c#
var options = new DeepLClientOptions {
  appInfo =  new AppInfo { AppName = "my-dotnet-test-app", AppVersion = "1.2.3"}
};
var client = new DeepLClient(AuthKey, options);
```

This information is passed along when the library makes calls to the DeepL API.
Both name and version are required. Please note that setting the `User-Agent` header
via `DeepLClientOptions.Headers` will override this setting, if you need to use this,
please manually identify your Application in the `User-Agent` header.

### Configuration

The `DeepLClient` constructor accepts `DeepLClientOptions` as a second argument,
for example:

```c#
var options = new DeepLClientOptions {
      MaximumNetworkRetries = 5,
      PerRetryConnectionTimeout = TimeSpan.FromSeconds(10),
};
var client = new DeepLClient(authKey, options);
```

The available options:

- `MaximumNetworkRetries`: the number of retries after the first attempt, by
  default 5. Only HTTP 429, 5xx responses and transient network failures
  (timeouts, failed and reset connections, a response body cut off mid-read,
  name resolution failures) are retried, with exponential backoff: the first wait is 1 second, each next one
  1.6 times the previous, at most 120 seconds, with ±23 % jitter. TLS and
  certificate errors and an error answer of a proxy are not retried. Operations
  that create a resource are retried only when the request was not sent: after
  HTTP 429, and after a transient network failure before any request byte is
  written, also through a proxy (see [Exceptions](#exceptions)).
- `PerRetryConnectionTimeout`: the timeout of each attempt, by default 10
  seconds. An attempt may run longer, until the time the client would wait
  before retrying it (the backoff delay), when that is longer. On .NET 8 and
  later, connecting to the server (or proxy), including the proxy tunnel and the
  TLS handshake, is limited to half of this timeout, so that a hanging
  connection attempt is given up and the retry opens a new one. With the
  netstandard2.0 build (.NET Framework, and .NET 5, 6 and 7) connecting has no
  separate limit: a hanging connection attempt ends with the attempt's timeout
  and is retried, but the retry may wait for the same attempt.
- `OverallConnectionTimeout`: the timeout of a request including all retries
  and the waits between them, by default 100 seconds.
  `Timeout.InfiniteTimeSpan` disables it.
- `ServerUrl`: overrides the DeepL API server URL. A value that is not an
  absolute `http` or `https` URL throws an `ArgumentException` when the client
  is created.
- `Headers`: extra HTTP headers sent with every request to the DeepL API. A
  `User-Agent` or `Authorization` header (names compared case-insensitively)
  replaces the one the client sends by default. `Content-Type`,
  `Content-Length`, `Transfer-Encoding` and `Host` entries are ignored: the
  client sets these for the request it builds. An `Accept` entry is ignored on
  requests for which the client sets its own. Headers that .NET classes as
  content headers (for example `Content-Language` or `Content-Encoding`) go on
  the content of requests with a body and are not sent on requests without
  one. Pre-signed storage URLs
  (translation memory upload and export download) get none of the caller's
  headers except `User-Agent`, and no `Authorization`.
- `Proxy`: see [Proxy configuration](#proxy-configuration).
- `sendPlatformInfo` and `appInfo`: see
  [Anonymous platform information](#anonymous-platform-information) and
  [Writing a Plugin](#writing-a-plugin).
- `ClientFactory`: an escape hatch to supply your own `HttpClient`, see
  [Custom HTTP client](#custom-http-client).

#### Proxy configuration

To use the library with a proxy, set the `Proxy` option to the proxy URL. Credentials in the URL are sent to the
proxy. The built-in retries and timeouts still apply.

```c#
var options = new DeepLClientOptions {
      Proxy = new Uri("http://user:password@localhost:3001"),
};
var client = new DeepLClient(authKey, options);
```

Without the `Proxy` option, the system proxy settings are used. A `Proxy` that is not an absolute `http` or `https`
URL throws an `ArgumentException` when the client is created.

#### Custom HTTP client

For needs the options above do not cover, `ClientFactory` returns your own `HttpClient`. This disables the built-in
retries and timeouts (`MaximumNetworkRetries`, `PerRetryConnectionTimeout`) and the `Proxy` option, so your
`HttpClient` must provide them:

```c#
var handler = new System.Net.Http.HttpClientHandler { /* your settings */ };
var options = new DeepLClientOptions {
      ClientFactory = () => new HttpClientAndDisposeFlag {
            HttpClient = new HttpClient(handler), DisposeClient = true,
      }
};
var client = new DeepLClient(authKey, options);
```

#### Anonymous platform information

By default, we send some basic information about the platform the client library is running
on with each request,
see [here for an explanation](https://developer.mozilla.org/en-US/docs/Web/HTTP/Headers/User-Agent).
This data is completely anonymous and only used to improve our product, not track any
individual users. If you do not wish to send this data, you can opt-out when creating
your `DeepLClient` object by setting the `sendPlatformInfo` flag in the
`DeepLClientOptions` to `false` like so:

```c#
var options = new DeepLClientOptions { sendPlatformInfo = false };
var client = new DeepLClient(authKey, options);
```

## Issues

If you experience problems using the library, or would like to request a new feature, please open an
[issue][issues].

## Development

We welcome Pull Requests, please read the [contributing guidelines](CONTRIBUTING.md).

### Tests

The tests are split into two groups in the `DeepLTests` project, selected by namespace:

- `dotnet test --filter "FullyQualifiedName~DeepLTests.Offline."` runs `DeepLTests/Offline`. These tests intercept all
  HTTP traffic with [MockHttp][mockhttp], so they need no network and no authentication key. They check the requests
  that the library sends for every option, and how it handles errors, retries and polling.
- `dotnet test --filter "FullyQualifiedName~DeepLTests.RealApi."` runs `DeepLTests/RealApi`. These tests send one
  request per API endpoint to the DeepL API, using the authentication key and server URL defined by the
  `DEEPL_AUTH_KEY` and `DEEPL_SERVER_URL` environment variables. They create and delete glossaries, style rules and
  translation memories named `sdktest-dotnet-...`. The `DeepLAdminClient` tests use the admin key in
  `DEEPL_ADMIN_KEY` instead; they create a developer key named `sdktest-dotnet-...`, rename it, set its limits and deactivate it.

`dotnet test` runs both groups. Be aware that the real-API tests make DeepL API requests that contribute toward your
API usage.


[api-docs-context-param]: https://www.deepl.com/docs-api/translating-text/?utm_source=github&utm_medium=github-dotnet-readme

[api-docs-csv-format]: https://www.deepl.com/docs-api/managing-glossaries/supported-glossary-formats/?utm_source=github&utm_medium=github-dotnet-readme

[api-docs-glossary-lang-list]: https://www.deepl.com/docs-api/managing-glossaries/?utm_source=github&utm_medium=github-dotnet-readme

[api-docs-outputformat-param]: https://www.deepl.com/docs-api/documents/format-conversions/?utm_source=github&utm_medium=github-dotnet-readme

[api-docs-xml-handling]: https://www.deepl.com/docs-api/handling-xml/?utm_source=github&utm_medium=github-dotnet-readme

[issues]: https://github.com/DeepL/deepl-dotnet/issues

[mockhttp]: https://github.com/richardszalay/mockhttp
