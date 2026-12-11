// Copyright 2026 DeepL SE (https://www.deepl.com)
// Use of this source code is governed by an MIT
// license that can be found in the LICENSE file.

using System;
using System.Text.Json.Serialization;
using DeepL.Internal;

namespace DeepL.Model {
  /// <summary>Language pair usage analytics report for a date range, as returned by the Admin API.</summary>
  public sealed class LanguagePairUsageReport {
    /// <summary>Initializes a new instance of <see cref="LanguagePairUsageReport" />.</summary>
    [JsonConstructor]
    public LanguagePairUsageReport(
          string[]? groupBy,
          string? aggregateBy,
          DateTime? startDate,
          DateTime? endDate,
          int? nextPage,
          LanguagePairUsage[]? languagePairUsages) {
      GroupBy = groupBy ?? Array.Empty<string>();
      AggregateBy = aggregateBy;
      StartDate = startDate;
      EndDate = endDate;
      NextPage = nextPage;
      LanguagePairUsages = languagePairUsages ?? Array.Empty<LanguagePairUsage>();
    }

    /// <summary>
    ///   Dimensions the usage is grouped by, as the API returns them, for example <c>key</c>; empty if the request had
    ///   no grouping.
    /// </summary>
    [JsonPropertyName("group_by")]
    [JsonConverter(typeof(LenientStringArrayConverter))]
    public string[] GroupBy { get; }

    /// <summary>Aggregation used for the report as returned by the API, or null if missing.</summary>
    [JsonPropertyName("aggregate_by")]
    [JsonConverter(typeof(LenientStringConverter))]
    public string? AggregateBy { get; }

    /// <summary>Start of the report period, in UTC, or null if the API did not return it.</summary>
    [JsonPropertyName("start_date")]
    [JsonConverter(typeof(LenientNullableDateTimeConverter))]
    public DateTime? StartDate { get; }

    /// <summary>End of the report period, in UTC, or null if the API did not return it.</summary>
    [JsonPropertyName("end_date")]
    [JsonConverter(typeof(LenientNullableDateTimeConverter))]
    public DateTime? EndDate { get; }

    /// <summary>Page number to request the next page, or null if this is the last page.</summary>
    [JsonPropertyName("next_page")]
    [JsonConverter(typeof(LenientNullableIntConverter))]
    public int? NextPage { get; }

    /// <summary>
    ///   Usage entries per language pair (and per API key and day, depending on the request); empty if there are none
    ///   or the account has no language pair-level data.
    /// </summary>
    [JsonPropertyName("language_pair_usages")]
    [JsonConverter(typeof(LenientArrayConverter<LanguagePairUsage>))]
    public LanguagePairUsage[] LanguagePairUsages { get; }
  }

  /// <summary>Usage of a single source and target language pair in a <see cref="LanguagePairUsageReport" />.</summary>
  public sealed class LanguagePairUsage {
    /// <summary>Initializes a new instance of <see cref="LanguagePairUsage" />.</summary>
    [JsonConstructor]
    public LanguagePairUsage(
          string? sourceLanguage,
          string? targetLanguage,
          string? apiKey,
          string? apiKeyLabel,
          DateTime? usageDate,
          AdminUsageBreakdown? usage) {
      SourceLanguage = sourceLanguage ?? "";
      TargetLanguage = targetLanguage ?? "";
      ApiKey = apiKey;
      ApiKeyLabel = apiKeyLabel;
      UsageDate = usageDate;
      Usage = usage ?? new AdminUsageBreakdown(0, 0, 0, 0, 0);
    }

    /// <summary>Source language of the language pair, as returned by the API.</summary>
    [JsonPropertyName("source_language")]
    [JsonConverter(typeof(LenientStringConverter))]
    public string SourceLanguage { get; }

    /// <summary>Target language of the language pair, as returned by the API.</summary>
    [JsonPropertyName("target_language")]
    [JsonConverter(typeof(LenientStringConverter))]
    public string TargetLanguage { get; }

    /// <summary>
    ///   Masked API key when grouped by <see cref="LanguagePairUsageGroupBy.Key" />, otherwise null. <c>-</c> for keys
    ///   that are no longer on the account.
    /// </summary>
    [JsonPropertyName("api_key")]
    [JsonConverter(typeof(LenientStringConverter))]
    public string? ApiKey { get; }

    /// <summary>
    ///   Label of the API key when grouped by <see cref="LanguagePairUsageGroupBy.Key" />, otherwise null.
    ///   <c>unknown</c> for keys that are no longer on the account.
    /// </summary>
    [JsonPropertyName("api_key_label")]
    [JsonConverter(typeof(LenientStringConverter))]
    public string? ApiKeyLabel { get; }

    /// <summary>
    ///   Day of the usage, in UTC, when aggregated by <see cref="CustomTagUsageAggregateBy.Day" />, otherwise null.
    /// </summary>
    [JsonPropertyName("usage_date")]
    [JsonConverter(typeof(LenientNullableDateTimeConverter))]
    public DateTime? UsageDate { get; }

    /// <summary>Usage of the language pair.</summary>
    [JsonPropertyName("usage")]
    [JsonConverter(typeof(LenientObjectConverter<AdminUsageBreakdown>))]
    public AdminUsageBreakdown Usage { get; }
  }
}
