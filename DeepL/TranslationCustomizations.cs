// Copyright 2026 DeepL SE (https://www.deepl.com)
// Use of this source code is governed by an MIT
// license that can be found in the LICENSE file.

using System.Collections.Generic;
using DeepL.Model;

namespace DeepL {
  /// <summary>The <c>customizations</c> object of <see cref="TextTranslateOptions.Customizations" />; only set properties
  /// are sent (an empty object as <c>{}</c>), and limits and values are checked by the API, not this library.</summary>
  public sealed class TranslationCustomizations {
    /// <summary>
    ///   Glossaries to use (up to 5): their IDs, or <see cref="GlossaryInfo" /> and
    ///   <see cref="MultilingualGlossaryInfo" /> objects, which convert to their IDs. An entry must not be <c>null</c>.
    /// </summary>
    public List<string>? GlossaryIds { get; set; }

    /// <summary>Style rule to use: its ID, or a <see cref="StyleRuleInfo" />, which converts to its ID.</summary>
    public string? StyleRule { get; set; }

    /// <summary>
    ///   Instructions to guide the translation (up to 10, each up to 300 characters). An entry must not be <c>null</c>.
    /// </summary>
    public List<string>? CustomInstructions { get; set; }

    /// <summary>
    ///   Translation memories to use (up to 5); the API applies the best match across all of them. One threshold
    ///   applies to all: set it on the first entry or give every entry the same value. An entry must not be
    ///   <c>null</c>.
    /// </summary>
    public IEnumerable<TranslationMemoryCustomization>? TranslationMemories { get; set; }

    /// <summary>
    ///   Example documents to use: their IDs, or <see cref="ExampleDocumentInfo" /> objects, which convert to their IDs.
    ///   An entry must not be <c>null</c>.
    /// </summary>
    public List<string>? ExampleDocumentIds { get; set; }

    /// <summary>
    ///   What happens to a text when a glossary in <see cref="GlossaryIds" /> has no dictionary for its language pair:
    ///   <see cref="DeepL.OnNoMatch.Fail" /> (the API default), <see cref="DeepL.OnNoMatch.Skip" />, or any other string,
    ///   which is sent unchanged. It affects glossaries only.
    /// </summary>
    public string? OnNoMatch { get; set; }
  }

  /// <summary>A translation memory entry of <see cref="TranslationCustomizations.TranslationMemories" />.</summary>
  public sealed class TranslationMemoryCustomization {
    /// <summary>Initializes a new <see cref="TranslationMemoryCustomization" /> object.</summary>
    public TranslationMemoryCustomization() { }

    /// <summary>Initializes a new <see cref="TranslationMemoryCustomization" /> object.</summary>
    /// <param name="translationMemory">
    ///   The translation memory: its ID, or a <see cref="TranslationMemoryInfo" />, which converts to its ID.
    /// </param>
    /// <param name="threshold">Minimum matching percentage (50 to 100); <c>null</c> uses the API default of 75.</param>
    public TranslationMemoryCustomization(string translationMemory, int? threshold = null) {
      TranslationMemory = translationMemory;
      Threshold = threshold;
    }

    /// <summary>
    ///   The translation memory: its ID, or a <see cref="TranslationMemoryInfo" />, which converts to its ID. Must not
    ///   be <c>null</c> when the options are used.
    /// </summary>
    public string? TranslationMemory { get; set; }

    /// <summary>
    ///   Minimum matching percentage (50 to 100); <c>null</c> is not sent, so the API default of 75 applies.
    /// </summary>
    public int? Threshold { get; set; }
  }
}
