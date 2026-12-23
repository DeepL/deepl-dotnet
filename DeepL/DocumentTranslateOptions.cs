// Copyright 2022 DeepL SE (https://www.deepl.com)
// Use of this source code is governed by an MIT
// license that can be found in the LICENSE file.

using System;
using System.Collections.Generic;
using System.IO;
using DeepL.Internal;
using DeepL.Model;

namespace DeepL {
  /// <summary>
  ///   Options to control document translation behaviour. These options may be provided to <see cref="DeepLClient" />
  ///   document translate functions.
  /// </summary>
  public sealed class DocumentTranslateOptions : BaseRequestOptions {
    /// <summary>Initializes a new <see cref="DocumentTranslateOptions" /> object.</summary>
    public DocumentTranslateOptions() { }

    /// <summary>Initializes a new <see cref="DocumentTranslateOptions" /> object including the given v2 glossary.</summary>
    /// <param name="glossary">Glossary to use in translation. Must not be <c>null</c>.</param>
    /// <exception cref="ArgumentNullException">If <paramref name="glossary" /> is <c>null</c>.</exception>
    public DocumentTranslateOptions(GlossaryInfo glossary) : this() {
      Glossary = Argument.NotNull(glossary, nameof(glossary)).GlossaryId;
    }

    /// <summary>Initializes a new <see cref="DocumentTranslateOptions" /> object including the given v3 glossary.</summary>
    /// <param name="glossary">Glossary to use in translation. Must not be <c>null</c>.</param>
    /// <exception cref="ArgumentNullException">If <paramref name="glossary" /> is <c>null</c>.</exception>
    public DocumentTranslateOptions(MultilingualGlossaryInfo glossary) : this() {
      Glossary = Argument.NotNull(glossary, nameof(glossary)).GlossaryId;
    }

    /// <summary>
    ///   Initializes a new <see cref="DocumentTranslateOptions" /> object including the given v2 glossaries. Multiple
    ///   glossaries are applied in order, with the first matching term taking precedence.
    /// </summary>
    /// <param name="glossaries">
    ///   Glossaries to use in translation (maximum of 5). Neither the list nor an entry may be <c>null</c>.
    /// </param>
    /// <exception cref="ArgumentNullException">
    ///   If <paramref name="glossaries" /> or one of its entries is <c>null</c>.
    /// </exception>
    public DocumentTranslateOptions(IEnumerable<GlossaryInfo> glossaries) : this() {
      foreach (var glossary in Argument.NoNullEntries(glossaries, nameof(glossaries))) {
        GlossaryIds.Add(glossary.GlossaryId);
      }
    }

    /// <summary>
    ///   Initializes a new <see cref="DocumentTranslateOptions" /> object including the given multilingual glossaries.
    ///   Multiple glossaries are applied in order, with the first matching term taking precedence.
    /// </summary>
    /// <param name="glossaries">
    ///   Glossaries to use in translation (maximum of 5). Neither the list nor an entry may be <c>null</c>.
    /// </param>
    /// <exception cref="ArgumentNullException">
    ///   If <paramref name="glossaries" /> or one of its entries is <c>null</c>.
    /// </exception>
    public DocumentTranslateOptions(IEnumerable<MultilingualGlossaryInfo> glossaries) : this() {
      foreach (var glossary in Argument.NoNullEntries(glossaries, nameof(glossaries))) {
        GlossaryIds.Add(glossary.GlossaryId);
      }
    }

    /// <summary>Initializes a new <see cref="DocumentTranslateOptions" /> object including the given style rule.</summary>
    /// <param name="styleRule">Style rule to use in translation. Must not be <c>null</c>.</param>
    /// <exception cref="ArgumentNullException">If <paramref name="styleRule" /> is <c>null</c>.</exception>
    public DocumentTranslateOptions(StyleRuleInfo styleRule) : this() {
      StyleRule = Argument.NotNull(styleRule, nameof(styleRule)).StyleId;
    }

    /// <summary>Initializes a new <see cref="DocumentTranslateOptions" /> object including the given style profile.</summary>
    /// <param name="styleProfile">Style profile to use in translation. Must not be <c>null</c>.</param>
    /// <exception cref="ArgumentNullException">If <paramref name="styleProfile" /> is <c>null</c>.</exception>
    public DocumentTranslateOptions(StyleProfile styleProfile) : this() {
      StyleProfile = Argument.NotNull(styleProfile, nameof(styleProfile)).StyleProfileId;
    }

    /// <summary>Initializes a new <see cref="DocumentTranslateOptions" /> object including the given translation memory.</summary>
    /// <param name="translationMemory">Translation memory to use in translation. Must not be <c>null</c>.</param>
    /// <exception cref="ArgumentNullException">If <paramref name="translationMemory" /> is <c>null</c>.</exception>
    public DocumentTranslateOptions(TranslationMemoryInfo translationMemory) : this() {
      TranslationMemory = Argument.NotNull(translationMemory, nameof(translationMemory)).TranslationMemoryId;
    }

    /// <summary>Controls whether translations should lean toward formal or informal language.</summary>
    /// This option is only applicable for target languages that support the formality option.
    /// <seealso cref="TargetLanguage.SupportsFormality" />
    /// <seealso cref="FormalityValue" />
    public Formality Formality { get; set; } = Formality.Default;

    /// <summary>
    ///   Formality as the string sent to the API (for example <c>"prefer_more"</c>), for values that
    ///   <see cref="DeepL.Formality" /> does not have. If set, it is sent unchanged instead of <see cref="Formality" />.
    /// </summary>
    public string? FormalityValue { get; set; }

    /// <summary>
    ///   Specifies a glossary to use with the translation: its ID, or a <see cref="GlossaryInfo" /> or
    ///   <see cref="MultilingualGlossaryInfo" />, which converts to its ID. Using this option requires the source
    ///   language to be specified.
    /// </summary>
    /// <remarks>Cannot be used together with <see cref="GlossaryIds" />.</remarks>
    public string? Glossary { get; set; }

    /// <summary>
    ///   Specifies multiple glossaries to use with the translation (maximum of 5): their IDs, or
    ///   <see cref="GlossaryInfo" /> and <see cref="MultilingualGlossaryInfo" /> objects, which convert to their IDs.
    ///   Glossaries are applied in order, with the first matching term taking precedence. Using this option requires the
    ///   source language to be specified, and it cannot be combined with <see cref="Glossary" />.
    /// </summary>
    public List<string> GlossaryIds { get; set; } = new List<string>();

    /// <summary>
    ///   Specifies a style rule to use with the translation: its ID, or a <see cref="StyleRuleInfo" />, which
    ///   converts to its ID.
    /// </summary>
    public string? StyleRule { get; set; }

    /// <summary>
    ///   Specifies a style profile to use with the translation: its ID, or a <see cref="Model.StyleProfile" />, which
    ///   converts to its ID. The style profile applies its glossaries, style rules and translation memories through
    ///   one ID.
    /// </summary>
    /// <remarks>
    ///   The API rejects combining it with glossaries, style rules, translation memories or custom instructions.
    /// </remarks>
    public string? StyleProfile { get; set; }

    /// <summary>
    ///   Specifies a translation memory to use with the translation: its ID, or a <see cref="TranslationMemoryInfo" />,
    ///   which converts to its ID.
    /// </summary>
    /// <remarks>The API rejects combining it with <see cref="TranslationMemoryIds" />.</remarks>
    public string? TranslationMemory { get; set; }

    /// <summary>
    ///   Specifies multiple translation memories to use with the translation (maximum of 5): their IDs, or
    ///   <see cref="TranslationMemoryInfo" /> objects, which convert to their IDs. Each segment is compared against all
    ///   of them and the best match is applied; the order of the list does not set a priority. The API leaves out
    ///   translation memories that it cannot use, without an error. An empty list is not sent. An entry must not be
    ///   <c>null</c>.
    /// </summary>
    /// <remarks>The API rejects combining it with <see cref="TranslationMemory" /> or <see cref="StyleProfile" />.</remarks>
    public List<string> TranslationMemoryIds { get; set; } = new List<string>();

    /// <summary>
    ///   Specifies the minimum similarity threshold for translation memory matches (0-100). It applies to
    ///   <see cref="TranslationMemory" /> or to every entry of <see cref="TranslationMemoryIds" />, one of which must
    ///   be set.
    /// </summary>
    public int? TranslationMemoryThreshold { get; set; }

    /// <summary>
    ///   Specifies instructions to customize the translation behavior, for example "Use a friendly, diplomatic tone".
    ///   The API accepts up to 10 instructions with a maximum of 300 characters each. An empty list is not sent. An
    ///   entry must not be <c>null</c>.
    /// </summary>
    /// <remarks>The API rejects combining it with <see cref="StyleProfile" />.</remarks>
    public List<string> CustomInstructions { get; set; } = new List<string>();

    /// <summary>
    ///   File extension of desired format of translated file, for example: docx. If unspecified, by default the
    ///   translated file will be in the same format as the input file.
    /// </summary>
    public string? OutputFormat { get; set; }

    /// <summary>
    ///   When <c>true</c>, adds a "Translated by DeepL" watermark to the translated document. Only supported for
    ///   <c>docx</c> and <c>pdf</c> output; ignored by the API for other formats. If unset, the parameter is not sent.
    /// </summary>
    public bool? EnableWatermark { get; set; }

    /// <summary>
    ///   Name of the input file sent with the upload; the file extension determines the file type. Required by the
    ///   <see cref="Stream" /> overloads without an <c>inputFileName</c> parameter. The <see cref="FileInfo" /> overloads
    ///   use it instead of the file's name if set; the overloads with an <c>inputFileName</c> parameter ignore it.
    /// </summary>
    public string? Filename { get; set; }

    /// <summary>
    ///   Client-side limit for the wait between upload and download in
    ///   <see cref="DeepLClient.TranslateDocumentAsync(Stream, Stream, string?, string, DocumentTranslateOptions?, System.Threading.CancellationToken)" />
    ///   and its overloads. If the document is not translated in time, a <see cref="DocumentTranslationException" />
    ///   is thrown, carrying the <see cref="DocumentHandle" /> so the translation can be resumed. If unset, the wait is
    ///   not limited. Not sent to the API.
    /// </summary>
    public TimeSpan? Timeout { get; set; }
  }
}
