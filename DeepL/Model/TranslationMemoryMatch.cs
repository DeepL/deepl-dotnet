// Copyright 2026 DeepL SE (https://www.deepl.com)
// Use of this source code is governed by an MIT
// license that can be found in the LICENSE file.

using System.Text.Json.Serialization;

namespace DeepL.Model {
  /// <summary>
  ///   A translation memory segment that contributed to a translation, in
  ///   <see cref="TextResultCustomizations.TranslationMemoryMatches" />.
  /// </summary>
  public sealed class TranslationMemoryMatch {
    /// <summary>Initializes a new instance of <see cref="TranslationMemoryMatch" />.</summary>
    /// <param name="translationMemoryId">ID of the translation memory the segment belongs to.</param>
    /// <param name="segmentId">ID of the matched segment.</param>
    /// <param name="matchScore">Similarity score of the match, up to 100.</param>
    /// <param name="textRanges">Ranges of the translated text that come from the segment.</param>
    /// <remarks>
    ///   The constructor for this class (and all other Model classes) should not be used by library users. Ideally it
    ///   would be marked <see langword="internal" />, but needs to be <see langword="public" /> for JSON deserialization.
    ///   In future this function may have backwards-incompatible changes.
    /// </remarks>
    [JsonConstructor]
    public TranslationMemoryMatch(
          string? translationMemoryId,
          string? segmentId,
          double? matchScore,
          TextRange[]? textRanges) {
      TranslationMemoryId = translationMemoryId;
      SegmentId = segmentId;
      MatchScore = matchScore;
      TextRanges = textRanges;
    }

    /// <summary>ID of the translation memory the segment belongs to; null if the response does not contain it.</summary>
    [JsonPropertyName("translation_memory_id")]
    public string? TranslationMemoryId { get; }

    /// <summary>ID of the matched segment; null if the response does not contain it.</summary>
    [JsonPropertyName("segment_id")]
    public string? SegmentId { get; }

    /// <summary>Similarity score of the match, up to 100 (for example <c>87.5</c>); null if the response does not contain it.</summary>
    [JsonPropertyName("match_score")]
    public double? MatchScore { get; }

    /// <summary>
    ///   Ranges of the translated text that come from the segment, as Unicode code point offsets (see
    ///   <see cref="TextRange" />); null if the response does not contain them, for example with
    ///   <see cref="TextTranslateOptions.TagHandling" />.
    /// </summary>
    [JsonPropertyName("text_ranges")]
    public TextRange[]? TextRanges { get; }
  }
}
