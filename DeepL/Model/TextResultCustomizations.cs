// Copyright 2026 DeepL SE (https://www.deepl.com)
// Use of this source code is governed by an MIT
// license that can be found in the LICENSE file.

using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace DeepL.Model {
  /// <summary>
  ///   The customizations applied to one text, returned as <see cref="TextResult.Customizations" />. Every property is
  ///   null if the response does not contain it.
  /// </summary>
  public sealed class TextResultCustomizations {
    /// <summary>Initializes a new instance of <see cref="TextResultCustomizations" />.</summary>
    /// <param name="glossaryIds">IDs of the glossaries applied to the text.</param>
    /// <param name="skippedTranslationMemories">Translation memories that were left out.</param>
    /// <param name="translationMemorySearchCapped">Whether the translation memory search was capped.</param>
    /// <remarks>
    ///   The constructor for this class (and all other Model classes) should not be used by library users. Ideally it
    ///   would be marked <see langword="internal" />, but needs to be <see langword="public" /> for JSON deserialization.
    ///   In future this function may have backwards-incompatible changes.
    /// </remarks>
    public TextResultCustomizations(
          IReadOnlyList<string>? glossaryIds,
          IReadOnlyList<SkippedTranslationMemory>? skippedTranslationMemories,
          bool? translationMemorySearchCapped)
          : this(glossaryIds, skippedTranslationMemories, translationMemorySearchCapped, null) { }

    /// <summary>Initializes a new instance of <see cref="TextResultCustomizations" />.</summary>
    /// <param name="glossaryIds">IDs of the glossaries applied to the text.</param>
    /// <param name="skippedTranslationMemories">Translation memories that were left out.</param>
    /// <param name="translationMemorySearchCapped">Whether the translation memory search was capped.</param>
    /// <param name="translationMemoryMatches">Translation memory segments that contributed to the translation.</param>
    /// <remarks>
    ///   The constructor for this class (and all other Model classes) should not be used by library users. Ideally it
    ///   would be marked <see langword="internal" />, but needs to be <see langword="public" /> for JSON deserialization.
    ///   In future this function may have backwards-incompatible changes.
    /// </remarks>
    [JsonConstructor]
    public TextResultCustomizations(
          IReadOnlyList<string>? glossaryIds,
          IReadOnlyList<SkippedTranslationMemory>? skippedTranslationMemories,
          bool? translationMemorySearchCapped,
          TranslationMemoryMatch[]? translationMemoryMatches) {
      GlossaryIds = glossaryIds;
      SkippedTranslationMemories = skippedTranslationMemories;
      TranslationMemorySearchCapped = translationMemorySearchCapped;
      TranslationMemoryMatches = translationMemoryMatches;
    }

    /// <summary>
    ///   IDs of the glossaries applied to the text; empty if every glossary was skipped. Returned when the request sets
    ///   <see cref="TranslationCustomizations.OnNoMatch" /> together with a glossary.
    /// </summary>
    [JsonPropertyName("glossary_ids")]
    public IReadOnlyList<string>? GlossaryIds { get; }

    /// <summary>
    ///   Translation memories of the request that were left out, and why. Returned only for requests listing several
    ///   translation memories.
    /// </summary>
    [JsonPropertyName("skipped_translation_memories")]
    public IReadOnlyList<SkippedTranslationMemory>? SkippedTranslationMemories { get; }

    /// <summary>
    ///   <c>true</c> if the translation memories of the request were too large to search in full. Returned only for
    ///   requests listing several translation memories.
    /// </summary>
    [JsonPropertyName("translation_memory_search_capped")]
    public bool? TranslationMemorySearchCapped { get; }

    /// <summary>
    ///   Translation memory segments that contributed to the translation; empty if none reached the output. Returned
    ///   when the request sets <see cref="TextTranslateOptions.ShowTranslationMemoryMatches" /> to <c>true</c>.
    /// </summary>
    [JsonPropertyName("translation_memory_matches")]
    public TranslationMemoryMatch[]? TranslationMemoryMatches { get; }
  }
}
