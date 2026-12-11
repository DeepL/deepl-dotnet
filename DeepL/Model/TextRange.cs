// Copyright 2026 DeepL SE (https://www.deepl.com)
// Use of this source code is governed by an MIT
// license that can be found in the LICENSE file.

using System.Text.Json.Serialization;

namespace DeepL.Model {
  /// <summary>
  ///   A half-open range <c>[Start, End)</c> of the translated text, in <see cref="TranslationMemoryMatch.TextRanges" />.
  ///   The offsets count Unicode code points, not .NET <see cref="string" /> (UTF-16) indices, and are passed through
  ///   unchanged; for text with characters outside the Basic Multilingual Plane they differ from <c>string</c> indices.
  /// </summary>
  public sealed class TextRange {
    /// <summary>Initializes a new instance of <see cref="TextRange" />.</summary>
    /// <param name="start">Code point offset of the first character of the range.</param>
    /// <param name="end">Code point offset after the last character of the range.</param>
    /// <remarks>
    ///   The constructor for this class (and all other Model classes) should not be used by library users. Ideally it
    ///   would be marked <see langword="internal" />, but needs to be <see langword="public" /> for JSON deserialization.
    ///   In future this function may have backwards-incompatible changes.
    /// </remarks>
    [JsonConstructor]
    public TextRange(int start, int end) {
      Start = start;
      End = end;
    }

    /// <summary>Unicode code point offset of the first character of the range (inclusive).</summary>
    [JsonPropertyName("start")]
    public int Start { get; }

    /// <summary>Unicode code point offset after the last character of the range (exclusive).</summary>
    [JsonPropertyName("end")]
    public int End { get; }
  }
}
