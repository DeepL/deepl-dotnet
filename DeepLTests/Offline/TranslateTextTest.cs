// Copyright 2025 DeepL SE (https://www.deepl.com)
// Use of this source code is governed by an MIT
// license that can be found in the LICENSE file.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using DeepL;
using DeepL.Model;
using RichardSzalay.MockHttp;
using Xunit;

// Tests of the deprecated text options, which keep working until the next major version.
#pragma warning disable CS0618

namespace DeepLTests.Offline {
  public sealed class TranslateTextTest : OfflineTest {
    private const string Reply =
          "{\"translations\":[{\"detected_source_language\":\"EN\",\"text\":\"Hallo\",\"billed_characters\":5," +
          "\"model_type_used\":\"quality_optimized\"}]}";

    private Task<TextResult> Translate(TextTranslateOptions? options, params (string Key, object Value)[] expected) {
      var fields = new List<(string Key, object Value)> {
        ("target_lang", "de"), ("show_billed_characters", true), ("text", new[] { "Hello" })
      };
      fields.AddRange(expected);
      ExpectJsonFields(HttpMethod.Post, "v2/translate", fields.ToArray()).RespondJson(Reply);
      return CreateClient().TranslateTextAsync("Hello", null, "DE", options);
    }

    [Fact]
    public async Task SendsOnlyRequiredFieldsByDefault() {
      await Translate(null);
      await Translate(new TextTranslateOptions());
    }

    [Fact]
    public async Task SendsLanguageCodesStandardized() {
      ExpectJsonFields(
                  HttpMethod.Post,
                  "v2/translate",
                  ("source_lang", "de"),
                  ("target_lang", "en-US"),
                  ("show_billed_characters", true),
                  ("text", new[] { "Hallo" }))
            .RespondJson(Reply);
      await CreateClient().TranslateTextAsync("Hallo", "dE", "EN-us");
    }

    [Fact]
    public async Task ParsesBilledCharactersAboveInt32() {
      ExpectJsonFields(
                  HttpMethod.Post,
                  "v2/translate",
                  ("target_lang", "de"),
                  ("show_billed_characters", true),
                  ("text", new[] { "Hello" }))
            .RespondJson(
                  "{\"translations\":[{\"detected_source_language\":\"EN\",\"text\":\"Hallo\"," +
                  "\"billed_characters\":3000000000}]}");
      var result = await CreateClient().TranslateTextAsync("Hello", null, "DE");
      Assert.Equal(3_000_000_000L, result.BilledCharacters);
    }

    [Fact]
    public async Task SendsTextArrayInOrder() {
      ExpectJsonFields(
                  HttpMethod.Post,
                  "v2/translate",
                  ("target_lang", "de"),
                  ("show_billed_characters", true),
                  ("text", new[] { "a b", "ä" }))
            .RespondJson(
                  "{\"translations\":[{\"detected_source_language\":\"EN\",\"text\":\"x\",\"billed_characters\":3}," +
                  "{\"detected_source_language\":\"DE\",\"text\":\"y\",\"billed_characters\":1}]}");
      var results = await CreateClient().TranslateTextAsync(new[] { "a b", "ä" }, null, "DE");
      Assert.Equal(new[] { "en", "de" }, results.Select(result => result.DetectedSourceLanguageCode));
    }

    [Theory]
    [InlineData(Formality.Less, "less")]
    [InlineData(Formality.More, "more")]
    [InlineData(Formality.PreferLess, "prefer_less")]
    [InlineData(Formality.PreferMore, "prefer_more")]
    public Task SendsFormality(Formality formality, string expected) =>
          Translate(new TextTranslateOptions { Formality = formality }, ("formality", expected));

    [Theory]
    [InlineData(SentenceSplittingMode.Off, "0")]
    [InlineData(SentenceSplittingMode.NoNewlines, "nonewlines")]
    public Task SendsSentenceSplittingMode(SentenceSplittingMode mode, string expected) =>
          Translate(new TextTranslateOptions { SentenceSplittingMode = mode }, ("split_sentences", expected));

    [Theory]
    [InlineData(ModelType.LatencyOptimized, "latency_optimized")]
    [InlineData(ModelType.QualityOptimized, "quality_optimized")]
    [InlineData(ModelType.PreferQualityOptimized, "prefer_quality_optimized")]
    public Task SendsModelType(ModelType modelType, string expected) =>
          Translate(new TextTranslateOptions { ModelType = modelType }, ("model_type", expected));

    [Fact]
    public Task SendsPreserveFormatting() =>
          Translate(new TextTranslateOptions { PreserveFormatting = true }, ("preserve_formatting", true));

    [Fact]
    public Task SendsOutlineDetectionOnlyWhenDisabled() =>
          Translate(new TextTranslateOptions { OutlineDetection = false }, ("outline_detection", false));

    [Fact]
    public Task SendsContext() => Translate(new TextTranslateOptions { Context = "a knife" }, ("context", "a knife"));

    [Fact]
    public Task SendsTagHandlingAndVersion() =>
          Translate(
                new TextTranslateOptions { TagHandling = "html", TagHandlingVersion = "v2" },
                ("tag_handling", "html"),
                ("tag_handling_version", "v2"));

    [Fact]
    public Task SendsTagHandlingModeAndVersionConstants() =>
          Translate(
                new TextTranslateOptions { TagHandling = TagHandlingMode.Xml, TagHandlingVersion = TagHandlingVersion.V1 },
                ("tag_handling", "xml"),
                ("tag_handling_version", "v1"));

    [Fact]
    public Task SendsStringValuesUnchangedInsteadOfEnums() =>
          Translate(
                new TextTranslateOptions {
                  Formality = Formality.Less,
                  FormalityValue = "new_formality",
                  SentenceSplittingMode = SentenceSplittingMode.Off,
                  SplitSentences = "new_mode",
                  ModelType = ModelType.LatencyOptimized,
                  ModelTypeValue = "new_model"
                },
                ("formality", "new_formality"),
                ("split_sentences", "new_mode"),
                ("model_type", "new_model"));

    [Fact]
    public Task SendsTagListsAsArrays() =>
          Translate(
                new TextTranslateOptions {
                  TagHandling = "xml",
                  IgnoreTags = { "raw", "code" },
                  NonSplittingTags = { "span" },
                  SplittingTags = { "title", "par" }
                },
                ("tag_handling", "xml"),
                ("ignore_tags", new[] { "raw", "code" }),
                ("non_splitting_tags", new[] { "span" }),
                ("splitting_tags", new[] { "title", "par" }));

    [Fact]
    public Task SplitsCommaSeparatedTagsIntoArrayEntries() =>
          Translate(
                new TextTranslateOptions { TagHandling = "xml", IgnoreTags = { "raw, code", "pre" } },
                ("tag_handling", "xml"),
                ("ignore_tags", new[] { "raw", "code", "pre" }));

    [Fact]
    public Task SendsCustomInstructions() =>
          Translate(
                new TextTranslateOptions { CustomInstructions = { "Use informal language", "Be concise" } },
                ("custom_instructions", new[] { "Use informal language", "Be concise" }));

    [Fact]
    public Task SendsGlossary() =>
          Translate(new TextTranslateOptions { Glossary = "g1" }, ("glossary_id", "g1"));

    [Fact]
    public Task SendsGlossaryOfGlossaryInfo() {
      var glossary = new MultilingualGlossaryInfo("g1", "n", new MultilingualGlossaryDictionaryInfo[0], DateTime.UtcNow);
      return Translate(new TextTranslateOptions { Glossary = glossary }, ("glossary_id", "g1"));
    }

    [Fact]
    public async Task NullResourceObjectsLeaveTheOptionsUnset() {
      GlossaryInfo? glossary = null;
      StyleRuleInfo? styleRule = null;
      StyleProfile? styleProfile = null;
      TranslationMemoryInfo? translationMemory = null;
      var options = new TextTranslateOptions {
        Glossary = glossary, StyleRule = styleRule, StyleProfile = styleProfile, TranslationMemory = translationMemory
      };
      Assert.Null(options.Glossary);
      Assert.Null(options.StyleRule);
      Assert.Null(options.StyleProfile);
      Assert.Null(options.TranslationMemory);
      await Translate(options);
    }

    [Fact]
    public Task SendsGlossaryIdsMixingIdsAndGlossaryObjects() {
      var glossary = new GlossaryInfo("g2", "n", true, "en", "de", DateTime.UtcNow, 1);
      var multilingualGlossary =
            new MultilingualGlossaryInfo("g3", "n", new MultilingualGlossaryDictionaryInfo[0], DateTime.UtcNow);
      // The C# 8 compiler of the .NET Core 3.1 SDK ignores [NotNullIfNotNull] on the conversion, hence the "!".
      var options = new TextTranslateOptions { GlossaryIds = { "g1", ((string)glossary)! } };
      options.GlossaryIds.Add(((string)multilingualGlossary)!);
      return Translate(options, ("glossary_ids", new[] { "g1", "g2", "g3" }));
    }

    [Fact]
    public Task SendsGlossaryIdOfGlossaryInfo() {
      var glossary = new GlossaryInfo("g1", "n", true, "en", "de", DateTime.UtcNow, 1);
      return Translate(new TextTranslateOptions(glossary), ("glossary_id", "g1"));
    }

    [Fact]
    public Task SendsGlossaryIdsAsArray() =>
          Translate(new TextTranslateOptions { GlossaryIds = { "g1", "g2" } }, ("glossary_ids", new[] { "g1", "g2" }));

    [Fact]
    public Task SendsGlossaryIdsOfMultilingualGlossaryInfos() {
      var glossaries = new[] {
        new MultilingualGlossaryInfo("g1", "a", new MultilingualGlossaryDictionaryInfo[0], DateTime.UtcNow),
        new MultilingualGlossaryInfo("g2", "b", new MultilingualGlossaryDictionaryInfo[0], DateTime.UtcNow)
      };
      return Translate(new TextTranslateOptions(glossaries), ("glossary_ids", new[] { "g1", "g2" }));
    }

    [Fact]
    public Task SendsStyleRule() => Translate(new TextTranslateOptions { StyleRule = "s1" }, ("style_id", "s1"));

    [Fact]
    public Task SendsStyleRuleOfStyleRuleInfo() {
      var styleRule = new StyleRuleInfo("s1", "n", DateTime.UtcNow, DateTime.UtcNow, "en", 1, null, null);
      return Translate(new TextTranslateOptions { StyleRule = styleRule }, ("style_id", "s1"));
    }

    [Fact]
    public Task SendsStyleIdOfStyleRuleInfo() {
      var styleRule = new StyleRuleInfo("s1", "n", DateTime.UtcNow, DateTime.UtcNow, "en", 1, null, null);
      return Translate(new TextTranslateOptions(styleRule), ("style_id", "s1"));
    }

    // Translate() passes no source language: a style profile must not require one.
    [Fact]
    public Task SendsStyleProfile() =>
          Translate(new TextTranslateOptions { StyleProfile = "sp1" }, ("style_profile_id", "sp1"));

    [Fact]
    public Task SendsStyleProfileOfStyleProfileObject() {
      var styleProfile = new StyleProfile("sp1", "n", null, null, null, null, null, false, DateTime.UtcNow, DateTime.UtcNow);
      return Translate(new TextTranslateOptions { StyleProfile = styleProfile }, ("style_profile_id", "sp1"));
    }

    [Fact]
    public Task SendsStyleProfileIdOfStyleProfile() {
      var styleProfile = new StyleProfile("sp1", "n", null, null, null, null, null, false, DateTime.UtcNow, DateTime.UtcNow);
      return Translate(new TextTranslateOptions(styleProfile), ("style_profile_id", "sp1"));
    }

    [Fact]
    public Task SendsTranslationMemoryAndThreshold() =>
          Translate(
                new TextTranslateOptions { TranslationMemory = "tm1", TranslationMemoryThreshold = 80 },
                ("translation_memory_id", "tm1"),
                ("translation_memory_threshold", 80));

    [Fact]
    public Task SendsTranslationMemoryOfTranslationMemoryInfoAndThreshold() {
      var translationMemory = new TranslationMemoryInfo("tm1", "n", "en", new[] { "de" }, 1);
      return Translate(
            new TextTranslateOptions { TranslationMemory = translationMemory, TranslationMemoryThreshold = 80 },
            ("translation_memory_id", "tm1"),
            ("translation_memory_threshold", 80));
    }

    [Fact]
    public Task SendsTranslationMemoryIdOfTranslationMemoryInfo() {
      var translationMemory = new TranslationMemoryInfo("tm1", "n", "en", new[] { "de" }, 1);
      return Translate(new TextTranslateOptions(translationMemory), ("translation_memory_id", "tm1"));
    }

    // SendsOnlyRequiredFieldsByDefault covers the unset option.
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public Task SendsShowTranslationMemoryMatches(bool value) =>
          Translate(
                new TextTranslateOptions { ShowTranslationMemoryMatches = value },
                ("show_translation_memory_matches", value));

    [Fact]
    public Task SendsShowTranslationMemoryMatchesWithCustomizations() =>
          Translate(
                new TextTranslateOptions {
                  Customizations = new TranslationCustomizations {
                    TranslationMemories = new[] { new TranslationMemoryCustomization("tm1") }
                  },
                  ShowTranslationMemoryMatches = true
                },
                ("customizations", Json("{\"translation_memories\":[{\"id\":\"tm1\"}]}")),
                ("show_translation_memory_matches", true));

    [Fact]
    public Task SendsShowTranslationMemoryMatchesWithStyleProfile() =>
          Translate(
                new TextTranslateOptions { StyleProfile = "sp1", ShowTranslationMemoryMatches = true },
                ("style_profile_id", "sp1"),
                ("show_translation_memory_matches", true));

    [Fact]
    public async Task SendsExtraBodyParametersLast() {
      ExpectJsonFields(
                  HttpMethod.Post,
                  "v2/translate",
                  ("target_lang", "FR"),
                  ("show_billed_characters", true),
                  ("text", new[] { "Hello" }),
                  ("debug", "1"))
            .RespondJson(Reply);
      await CreateClient().TranslateTextAsync(
            "Hello",
            null,
            "DE",
            new TextTranslateOptions {
              ExtraBodyParameters = new Dictionary<string, object?> { { "target_lang", "FR" }, { "debug", "1" } }
            });
    }

    [Fact]
    public async Task SendsExtraBodyParametersWithTheirJsonTypes() {
      ExpectJsonFields(
                  HttpMethod.Post,
                  "v2/translate",
                  ("target_lang", "de"),
                  ("translation_memory_id", "tm1"),
                  ("show_billed_characters", false),
                  ("translation_memory_threshold", 80),
                  ("text", new[] { "Hello" }))
            .RespondJson(Reply);
      await CreateClient().TranslateTextAsync(
            "Hello",
            null,
            "DE",
            new TextTranslateOptions {
              TranslationMemory = "tm1",
              ExtraBodyParameters = new Dictionary<string, object?> {
                ["show_billed_characters"] = false, ["translation_memory_threshold"] = 80
              }
            });
    }

    [Fact]
    public async Task SendsNullExtraBodyParameterAsJsonNull() {
      ExpectJsonFields(
                  HttpMethod.Post,
                  "v2/translate",
                  ("target_lang", "de"),
                  ("text", new[] { "Hello" }),
                  ("show_billed_characters", null!))
            .RespondJson(Reply);
      await CreateClient().TranslateTextAsync(
            "Hello",
            null,
            "DE",
            new TextTranslateOptions {
              ExtraBodyParameters = new Dictionary<string, object?> { ["show_billed_characters"] = null }
            });
    }

    [Fact]
    public async Task ExtraTextParameterReplacesTexts() {
      ExpectJsonFields(
                  HttpMethod.Post,
                  "v2/translate",
                  ("target_lang", "de"),
                  ("show_billed_characters", true),
                  ("text", "x"))
            .RespondJson(Reply);
      await CreateClient().TranslateTextAsync(
            new[] { "a", "b" },
            null,
            "DE",
            new TextTranslateOptions { ExtraBodyParameters = new Dictionary<string, object?> { { "text", "x" } } });
    }

    [Theory]
    [InlineData("{}")]
    [InlineData("{\"translations\":[]}")]
    [InlineData("{\"translations\":[{\"detected_source_language\":\"EN\",\"text\":\"x\"}]}")]
    public async Task ThrowsDeepLExceptionWhenTranslationsAreMissing(string reply) {
      Expect(HttpMethod.Post, "v2/translate").RespondJson(reply);
      await Assert.ThrowsAsync<DeepLException>(
            () => CreateClient().TranslateTextAsync(new[] { "a", "b" }, null, "DE"));
    }

    [Theory]
    [InlineData("{}")]
    [InlineData("{\"translations\":[]}")]
    public async Task ThrowsDeepLExceptionForSingleTextWhenTranslationsAreMissing(string reply) {
      Expect(HttpMethod.Post, "v2/translate").RespondJson(reply);
      await Assert.ThrowsAsync<DeepLException>(() => CreateClient().TranslateTextAsync("a", null, "DE"));
    }

    [Fact]
    public async Task ThrowsDeepLExceptionWhenDetectedSourceLanguageIsMissing() {
      Expect(HttpMethod.Post, "v2/translate").RespondJson("{\"translations\":[{\"text\":\"Hallo\"}]}");
      await Assert.ThrowsAsync<DeepLException>(() => CreateClient().TranslateTextAsync("Hello", null, "DE"));
    }

    [Theory]
    [InlineData(",\"tag_handling_version\":\"v2\"", "v2")]
    [InlineData(",\"tag_handling_version\":\"v3\"", "v3")]
    [InlineData("", null)]
    [InlineData(",\"tag_handling_version\":2", null)]
    public async Task ParsesTagHandlingVersion(string field, string? expected) {
      Expect(HttpMethod.Post, "v2/translate")
            .RespondJson(
                  "{\"translations\":[{\"detected_source_language\":\"EN\",\"text\":\"Hallo\"," +
                  "\"billed_characters\":5" + field + "}]}");
      var result = await CreateClient().TranslateTextAsync("Hello", null, "DE");
      Assert.Equal(expected, result.TagHandlingVersion);
      Assert.Equal("Hallo", result.Text);
      Assert.Equal(5, result.BilledCharacters);
    }

    [Fact]
    public async Task ParsesResponseLargerThanReadBuffer() {
      // The response stream is read in 16 KB blocks; the first translation's fields lie before the final block.
      var longText = new string('a', 40_000);
      Expect(HttpMethod.Post, "v2/translate")
            .RespondJson(
                  "{\"translations\":[{\"detected_source_language\":\"EN\",\"text\":\"Hallo\",\"billed_characters\":5," +
                  "\"model_type_used\":\"quality_optimized\",\"tag_handling_version\":\"v2\"}," +
                  "{\"detected_source_language\":\"EN\",\"text\":\"" + longText + "\",\"billed_characters\":7," +
                  "\"model_type_used\":\"quality_optimized\",\"tag_handling_version\":\"v2\"}]}");
      var results = await CreateClient().TranslateTextAsync(new[] { "Hello", "World" }, null, "DE");
      Assert.Equal(new[] { "v2", "v2" }, results.Select(result => result.TagHandlingVersion));
      Assert.Equal(new[] { "Hallo", longText }, results.Select(result => result.Text));
      Assert.Equal(new long[] { 5, 7 }, results.Select(result => result.BilledCharacters));
    }

    [Fact]
    public async Task ParsesResult() {
      ExpectJsonFields(
                  HttpMethod.Post,
                  "v2/translate",
                  ("target_lang", "de"),
                  ("show_billed_characters", true),
                  ("text", new[] { "Hello" }))
            .RespondJson(
                  "{\"translations\":[{\"detected_source_language\":\"PT-BR\",\"text\":\"Hallo\"," +
                  "\"billed_characters\":5,\"model_type_used\":\"latency_optimized\"}]}");
      var result = await CreateClient().TranslateTextAsync("Hello", null, "DE");
      Assert.Equal("pt-BR", result.DetectedSourceLanguageCode);
      Assert.Equal("Hallo", $"{result}");
    }

    [Fact]
    public async Task ThrowsArgumentExceptionWhenTextIsEmpty() =>
          await Assert.ThrowsAsync<ArgumentException>(() => CreateClient().TranslateTextAsync("", null, "DE"));

    [Fact]
    public async Task ThrowsArgumentExceptionWhenTargetLanguageIsEmpty() =>
          await Assert.ThrowsAsync<ArgumentException>(() => CreateClient().TranslateTextAsync("a", null, ""));

    [Fact]
    public async Task ThrowsArgumentExceptionWhenSourceLanguageIsEmpty() =>
          await Assert.ThrowsAsync<ArgumentException>(() => CreateClient().TranslateTextAsync("a", "", "DE"));

    [Fact]
    public async Task ThrowsArgumentNullExceptionWhenTargetLanguageIsNull() {
      var exception = await Assert.ThrowsAsync<ArgumentNullException>(
            () => CreateClient().TranslateTextAsync("a", null, (string)null!));
      Assert.Equal("targetLanguageCode", exception.ParamName);
    }

    [Fact]
    public async Task ThrowsArgumentNullExceptionNamingTheNullArgument() {
      var client = CreateClient();
      Task<TextResult> TranslateWith(TextTranslateOptions options) => client.TranslateTextAsync("a", null, "DE", options);
      var calls = new (string Param, Func<Task> Call)[] {
        ("text", () => client.TranslateTextAsync((string)null!, null, "DE")),
        ("texts", () => client.TranslateTextAsync((IEnumerable<string>)null!, null, "DE")),
        ("texts", () => client.TranslateTextAsync(new[] { "a", null! }, null, "DE")),
        ("GlossaryIds", () => TranslateWith(new TextTranslateOptions { GlossaryIds = { "g1", null! } })),
        ("IgnoreTags", () => TranslateWith(new TextTranslateOptions { IgnoreTags = { null! } })),
        ("NonSplittingTags", () => TranslateWith(new TextTranslateOptions { NonSplittingTags = { null! } })),
        ("SplittingTags", () => TranslateWith(new TextTranslateOptions { SplittingTags = { null! } })),
        ("CustomInstructions", () => TranslateWith(new TextTranslateOptions { CustomInstructions = { null! } })),
        ("glossary", () => Task.FromResult(new TextTranslateOptions((GlossaryInfo)null!))),
        ("glossary", () => Task.FromResult(new TextTranslateOptions((MultilingualGlossaryInfo)null!))),
        ("glossaries", () => Task.FromResult(new TextTranslateOptions((IEnumerable<GlossaryInfo>)null!))),
        ("glossaries", () => Task.FromResult(new TextTranslateOptions(new GlossaryInfo[] { null! }))),
        ("glossaries", () => Task.FromResult(new TextTranslateOptions((IEnumerable<MultilingualGlossaryInfo>)null!))),
        ("glossaries", () => Task.FromResult(new TextTranslateOptions(new MultilingualGlossaryInfo[] { null! }))),
        ("styleRule", () => Task.FromResult(new TextTranslateOptions((StyleRuleInfo)null!))),
        ("styleProfile", () => Task.FromResult(new TextTranslateOptions((StyleProfile)null!))),
        ("translationMemory", () => Task.FromResult(new TextTranslateOptions((TranslationMemoryInfo)null!))),
      };
      foreach (var (param, call) in calls) {
        var exception = await Assert.ThrowsAsync<ArgumentNullException>(call);
        Assert.Equal(param, exception.ParamName);
      }
    }

    [Fact]
    public async Task ThrowsArgumentExceptionWhenLanguageIsWhitespace() {
      var client = CreateClient();
      await Assert.ThrowsAsync<ArgumentException>(() => client.TranslateTextAsync("a", null, " "));
      await Assert.ThrowsAsync<ArgumentException>(() => client.TranslateTextAsync("a", " ", "DE"));
    }

    [Fact]
    public async Task ThrowsArgumentExceptionWhenThresholdHasNoTranslationMemory() {
      var options = new TextTranslateOptions { TranslationMemoryThreshold = 80 };
      await Assert.ThrowsAsync<ArgumentException>(() => CreateClient().TranslateTextAsync("a", null, "DE", options));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(101)]
    public async Task ThrowsArgumentOutOfRangeExceptionWhenThresholdIsOutOfRange(int threshold) {
      var options = new TextTranslateOptions { TranslationMemory = "tm1", TranslationMemoryThreshold = threshold };
      await Assert.ThrowsAsync<ArgumentOutOfRangeException>(
            () => CreateClient().TranslateTextAsync("a", null, "DE", options));
    }

    [Fact]
    public async Task ThrowsArgumentExceptionWhenGlossaryAndGlossaryIdsAreCombined() {
      var options = new TextTranslateOptions { Glossary = "g1", GlossaryIds = { "g2" } };
      var exception = await Assert.ThrowsAsync<ArgumentException>(
            () => CreateClient().TranslateTextAsync("a", null, "DE", options));
      Assert.Equal("Glossary and GlossaryIds cannot be used together", exception.Message);
    }

    [Fact]
    public async Task ThrowsArgumentExceptionWhenMoreThanFiveGlossaryIdsAreGiven() {
      var options = new TextTranslateOptions { GlossaryIds = { "1", "2", "3", "4", "5", "6" } };
      await Assert.ThrowsAsync<ArgumentException>(() => CreateClient().TranslateTextAsync("a", null, "DE", options));
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public async Task ThrowsArgumentExceptionWhenResourceIdIsEmpty(string id) {
      var client = CreateClient();
      var options = new[] {
        new TextTranslateOptions { GlossaryIds = { "g1", id } },
        new TextTranslateOptions { Glossary = id },
        new TextTranslateOptions { StyleRule = id },
        new TextTranslateOptions { StyleProfile = id },
        new TextTranslateOptions { TranslationMemory = id },
      };
      foreach (var option in options) {
        await Assert.ThrowsAsync<ArgumentException>(() => client.TranslateTextAsync("a", null, "DE", option));
      }
    }

    private static JsonElement Json(string json) {
      using var document = JsonDocument.Parse(json);
      return document.RootElement.Clone();
    }

    [Fact]
    public Task SendsAllCustomizations() {
      var glossary = new GlossaryInfo("g2", "n", true, "en", "de", DateTime.UtcNow, 1);
      var multilingualGlossary =
            new MultilingualGlossaryInfo("g3", "n", new MultilingualGlossaryDictionaryInfo[0], DateTime.UtcNow);
      var styleRule = new StyleRuleInfo("s1", "n", DateTime.UtcNow, DateTime.UtcNow, "en", 1, null, null);
      var translationMemory = new TranslationMemoryInfo("tm1", "n", "en", new[] { "de" }, 1);
      var options = new TextTranslateOptions {
        Customizations = new TranslationCustomizations {
          GlossaryIds = new List<string> { "g1", glossary!, multilingualGlossary! },
          StyleRule = styleRule,
          CustomInstructions = new List<string> { "Be concise" },
          TranslationMemories = new[] {
            new TranslationMemoryCustomization(translationMemory!, 80), new TranslationMemoryCustomization("tm2")
          },
          ExampleDocumentIds = new List<string> { "d1" },
          OnNoMatch = OnNoMatch.Skip
        }
      };
      return Translate(
            options,
            ("customizations",
             Json(
                   "{\"glossary_ids\":[\"g1\",\"g2\",\"g3\"],\"style_rule_id\":\"s1\"," +
                   "\"custom_instructions\":[\"Be concise\"]," +
                   "\"translation_memories\":[{\"id\":\"tm1\",\"threshold\":80},{\"id\":\"tm2\"}]," +
                   "\"example_document_ids\":[\"d1\"],\"on_no_match\":\"skip\"}")));
    }

    [Fact]
    public Task SendsExampleDocumentInfoAsItsIdInCustomizations() {
      var exampleDocument = new ExampleDocumentInfo("d1", "n", "de", DateTime.UtcNow);
      return Translate(
            new TextTranslateOptions {
              Customizations = new TranslationCustomizations { ExampleDocumentIds = new List<string> { exampleDocument! } }
            },
            ("customizations", Json("{\"example_document_ids\":[\"d1\"]}")));
    }

    [Fact]
    public Task SendsOnlySetCustomizations() =>
          Translate(
                new TextTranslateOptions {
                  Customizations = new TranslationCustomizations { CustomInstructions = new List<string> { "Be concise" } }
                },
                ("customizations", Json("{\"custom_instructions\":[\"Be concise\"]}")));

    [Fact]
    public Task SendsEmptyCustomizationsAsEmptyObject() =>
          Translate(
                new TextTranslateOptions { Customizations = new TranslationCustomizations() },
                ("customizations", Json("{}")));

    [Theory]
    [InlineData("Glossary", "Specify either Glossary or Customizations, not both.")]
    [InlineData("GlossaryIds", "Specify either GlossaryIds or Customizations, not both.")]
    [InlineData("StyleRule", "Specify either StyleRule or Customizations, not both.")]
    [InlineData("StyleProfile", "Specify either StyleProfile or Customizations, not both.")]
    [InlineData("TranslationMemory", "Specify either TranslationMemory or Customizations, not both.")]
    [InlineData("TranslationMemoryThreshold", "Specify either TranslationMemoryThreshold or Customizations, not both.")]
    [InlineData("CustomInstructions", "Specify either CustomInstructions or Customizations, not both.")]
    public async Task ThrowsCustomizationsConflictExceptionWhenCombinedWithFlatOption(string option, string message) {
      var options = new TextTranslateOptions { Customizations = new TranslationCustomizations() };
      switch (option) {
        case "Glossary":
          options.Glossary = "g1";
          break;
        case "GlossaryIds":
          options.GlossaryIds.Add("g1");
          break;
        case "StyleRule":
          options.StyleRule = "s1";
          break;
        case "StyleProfile":
          options.StyleProfile = "sp1";
          break;
        case "TranslationMemory":
          options.TranslationMemory = "tm1";
          break;
        case "TranslationMemoryThreshold":
          options.TranslationMemoryThreshold = 80;
          break;
        case "CustomInstructions":
          options.CustomInstructions.Add("Be concise");
          break;
      }

      // No request is declared: a sent request would fail with InvalidOperationException instead.
      var exception = await Assert.ThrowsAsync<CustomizationsConflictException>(
            () => CreateClient().TranslateTextAsync("a", null, "DE", options));
      Assert.IsAssignableFrom<ArgumentException>(exception);
      Assert.Equal(message, exception.Message);
    }

    [Fact]
    public async Task ParsesCustomizations() {
      Expect(HttpMethod.Post, "v2/translate")
            .RespondJson(
                  "{\"translations\":[{\"detected_source_language\":\"EN\",\"text\":\"Hallo\",\"billed_characters\":5," +
                  "\"customizations\":{\"glossary_ids\":[\"g1\"],\"skipped_translation_memories\":" +
                  "[{\"translation_memory_id\":\"tm2\",\"reason\":\"language_pair_not_supported\"}]," +
                  "\"translation_memory_search_capped\":true}}," +
                  "{\"detected_source_language\":\"EN\",\"text\":\"Welt\",\"billed_characters\":5," +
                  "\"customizations\":{\"glossary_ids\":[]}}]}");
      var results = await CreateClient().TranslateTextAsync(new[] { "Hello", "World" }, null, "DE");

      var first = results[0].Customizations!;
      Assert.Equal(new[] { "g1" }, first.GlossaryIds);
      var skipped = Assert.Single(first.SkippedTranslationMemories!);
      Assert.Equal("tm2", skipped.TranslationMemoryId);
      Assert.Equal("language_pair_not_supported", skipped.Reason);
      Assert.True(first.TranslationMemorySearchCapped);

      var second = results[1].Customizations!;
      Assert.Empty(second.GlossaryIds!);
      Assert.Null(second.SkippedTranslationMemories);
      Assert.Null(second.TranslationMemorySearchCapped);
    }

    [Fact]
    public async Task ParsesMissingCustomizationsFieldsAsNull() {
      Expect(HttpMethod.Post, "v2/translate")
            .RespondJson(
                  "{\"translations\":[{\"detected_source_language\":\"EN\",\"text\":\"a\",\"billed_characters\":1}," +
                  "{\"detected_source_language\":\"DE\",\"text\":\"b\",\"billed_characters\":2," +
                  "\"customizations\":{}}," +
                  "{\"detected_source_language\":\"FR\",\"text\":\"c\",\"billed_characters\":3," +
                  "\"customizations\":{\"skipped_translation_memories\":[{}]}}]}");
      var results = await CreateClient().TranslateTextAsync(new[] { "a", "b", "c" }, null, "DE");

      Assert.Null(results[0].Customizations);
      Assert.Null(results[1].Customizations!.GlossaryIds);
      Assert.Null(results[1].Customizations!.SkippedTranslationMemories);
      Assert.Null(results[1].Customizations!.TranslationMemorySearchCapped);
      var skipped = Assert.Single(results[2].Customizations!.SkippedTranslationMemories!);
      Assert.Null(skipped.TranslationMemoryId);
      Assert.Null(skipped.Reason);
      Assert.Equal(new[] { "a", "b", "c" }, results.Select(result => result.Text));
      Assert.Equal(new[] { "en", "de", "fr" }, results.Select(result => result.DetectedSourceLanguageCode));
      Assert.Equal(new long[] { 1, 2, 3 }, results.Select(result => result.BilledCharacters));
    }

    [Fact]
    public async Task ParsesTranslationMemoryMatches() {
      Expect(HttpMethod.Post, "v2/translate")
            .RespondJson(
                  "{\"translations\":[{\"detected_source_language\":\"EN\",\"text\":\"Hallo Welt\",\"billed_characters\":5," +
                  "\"customizations\":{\"translation_memory_matches\":[{\"translation_memory_id\":\"tm1\"," +
                  "\"segment_id\":\"seg1\",\"match_score\":87.5," +
                  "\"text_ranges\":[{\"start\":0,\"end\":5},{\"start\":6,\"end\":10}]}]}}," +
                  "{\"detected_source_language\":\"EN\",\"text\":\"b\",\"billed_characters\":1," +
                  "\"customizations\":{\"translation_memory_matches\":[{\"translation_memory_id\":\"tm1\"," +
                  "\"segment_id\":\"seg2\",\"match_score\":100}]}}," +
                  "{\"detected_source_language\":\"EN\",\"text\":\"c\",\"billed_characters\":1," +
                  "\"customizations\":{\"translation_memory_matches\":[]}}," +
                  "{\"detected_source_language\":\"EN\",\"text\":\"d\",\"billed_characters\":1," +
                  "\"customizations\":{\"glossary_ids\":[]}}]}");
      var results = await CreateClient().TranslateTextAsync(new[] { "a", "b", "c", "d" }, null, "DE");

      var match = Assert.Single(results[0].Customizations!.TranslationMemoryMatches!);
      Assert.Equal("tm1", match.TranslationMemoryId);
      Assert.Equal("seg1", match.SegmentId);
      Assert.Equal(87.5, match.MatchScore);
      Assert.Equal(new[] { (0, 5), (6, 10) }, match.TextRanges!.Select(range => (range.Start, range.End)));

      var withoutRanges = Assert.Single(results[1].Customizations!.TranslationMemoryMatches!);
      Assert.Equal(100.0, withoutRanges.MatchScore);
      Assert.Null(withoutRanges.TextRanges);

      Assert.Empty(results[2].Customizations!.TranslationMemoryMatches!);
      Assert.Null(results[3].Customizations!.TranslationMemoryMatches);
    }

    [Fact]
    public void MapsEachModelTypeToDistinctApiValue() {
      var values = Enum.GetValues(typeof(ModelType)).Cast<ModelType>().Select(type => type.ToApiValue()).ToArray();
      Assert.Equal(values.Length, values.Distinct().Count());
    }
  }
}
