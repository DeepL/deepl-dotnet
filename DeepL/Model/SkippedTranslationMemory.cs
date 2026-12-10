// Copyright 2026 DeepL SE (https://www.deepl.com)
// Use of this source code is governed by an MIT
// license that can be found in the LICENSE file.

using System.Text.Json.Serialization;

namespace DeepL.Model {
  /// <summary>A translation memory left out of a translation, in <see cref="TextResultCustomizations" />.</summary>
  public sealed class SkippedTranslationMemory {
    /// <summary>Initializes a new instance of <see cref="SkippedTranslationMemory" />.</summary>
    /// <param name="translationMemoryId">ID of the translation memory.</param>
    /// <param name="reason">Why it was left out.</param>
    /// <remarks>
    ///   The constructor for this class (and all other Model classes) should not be used by library users. Ideally it
    ///   would be marked <see langword="internal" />, but needs to be <see langword="public" /> for JSON deserialization.
    ///   In future this function may have backwards-incompatible changes.
    /// </remarks>
    [JsonConstructor]
    public SkippedTranslationMemory(string? translationMemoryId, string? reason) {
      TranslationMemoryId = translationMemoryId;
      Reason = reason;
    }

    /// <summary>ID of the translation memory; null if the response does not contain it.</summary>
    [JsonPropertyName("translation_memory_id")]
    public string? TranslationMemoryId { get; }

    /// <summary>
    ///   Why the translation memory was left out, for example <c>"not_found"</c> or
    ///   <c>"language_pair_not_supported"</c>; null if the response does not contain it.
    /// </summary>
    [JsonPropertyName("reason")]
    public string? Reason { get; }
  }
}
