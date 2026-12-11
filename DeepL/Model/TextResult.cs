// Copyright 2022 DeepL SE (https://www.deepl.com)
// Use of this source code is governed by an MIT
// license that can be found in the LICENSE file.

using System.Text.Json.Serialization;
using DeepL.Internal;

namespace DeepL.Model {
  /// <summary>The result of a text translation.</summary>
  public sealed class TextResult {
    /// <summary>Initializes a new instance of <see cref="TextResult" />.</summary>
    /// <param name="text">Translated text.</param>
    /// <param name="detectedSourceLanguageCode">The detected language code of the input text.</param>
    /// <param name="billedCharacters">The number of characters billed for the text.</param>
    /// <param name="modelTypeUsed">Indicates the translation model used, but is null unless the modelType option is specified.</param>
    /// <remarks>
    ///   The constructor for this class (and all other Model classes) should not be used by library users. Ideally it
    ///   would be marked <see langword="internal" />, but needs to be <see langword="public" /> for JSON deserialization.
    ///   In future this function may have backwards-incompatible changes.
    /// </remarks>
    public TextResult(string text, string detectedSourceLanguageCode, long billedCharacters, string? modelTypeUsed)
          : this(text, detectedSourceLanguageCode, billedCharacters, modelTypeUsed, null) { }

    /// <summary>Initializes a new instance of <see cref="TextResult" />.</summary>
    /// <param name="text">Translated text.</param>
    /// <param name="detectedSourceLanguageCode">The detected language code of the input text.</param>
    /// <param name="billedCharacters">The number of characters billed for the text.</param>
    /// <param name="modelTypeUsed">Indicates the translation model used, but is null unless the modelType option is specified.</param>
    /// <param name="tagHandlingVersion">The tag handling version used, or null if the response does not contain it.</param>
    /// <remarks>
    ///   The constructor for this class (and all other Model classes) should not be used by library users. Ideally it
    ///   would be marked <see langword="internal" />, but needs to be <see langword="public" /> for JSON deserialization.
    ///   In future this function may have backwards-incompatible changes.
    /// </remarks>
    public TextResult(
          string text,
          string detectedSourceLanguageCode,
          long billedCharacters,
          string? modelTypeUsed,
          string? tagHandlingVersion)
          : this(text, detectedSourceLanguageCode, billedCharacters, modelTypeUsed, tagHandlingVersion, null) { }

    /// <summary>Initializes a new instance of <see cref="TextResult" />.</summary>
    /// <param name="text">Translated text.</param>
    /// <param name="detectedSourceLanguageCode">The detected language code of the input text.</param>
    /// <param name="billedCharacters">The number of characters billed for the text.</param>
    /// <param name="modelTypeUsed">Indicates the translation model used, but is null unless the modelType option is specified.</param>
    /// <param name="tagHandlingVersion">The tag handling version used, or null if the response does not contain it.</param>
    /// <param name="customizations">The customizations applied to the text, or null if the response does not contain them.</param>
    /// <remarks>
    ///   The constructor for this class (and all other Model classes) should not be used by library users. Ideally it
    ///   would be marked <see langword="internal" />, but needs to be <see langword="public" /> for JSON deserialization.
    ///   In future this function may have backwards-incompatible changes.
    /// </remarks>
    /// <exception cref="DeepLException">If <paramref name="detectedSourceLanguageCode" /> is null.</exception>
    [JsonConstructor]
    public TextResult(
          string text,
          string detectedSourceLanguageCode,
          long billedCharacters,
          string? modelTypeUsed,
          string? tagHandlingVersion,
          TextResultCustomizations? customizations) {
      Text = text;
      // Raised here so that a response without the field fails with a DeepLException, not a NullReferenceException.
      DetectedSourceLanguageCode = LanguageCode.Standardize(
            detectedSourceLanguageCode ??
            throw new DeepLException("Text translation result is missing detected_source_language"));
      BilledCharacters = billedCharacters;
      ModelTypeUsed = modelTypeUsed;
      TagHandlingVersion = tagHandlingVersion;
      Customizations = customizations;
    }

    /// <summary>The translated text.</summary>
    public string Text { get; }

    /// <summary>The language code of the source text detected by DeepL.</summary>
    [JsonPropertyName("detected_source_language")]
    public string DetectedSourceLanguageCode { get; }

    /// <summary>The number of characters billed for the text.</summary>
    [JsonPropertyName("billed_characters")]
    public long BilledCharacters { get; }

    /// <summary>Indicated translation model used, if available.</summary>
    [JsonPropertyName("model_type_used")]
    public string? ModelTypeUsed { get; }

    /// <summary>
    ///   The tag handling version used, for example <see cref="DeepL.TagHandlingVersion.V2" />; null if the response
    ///   does not contain it.
    /// </summary>
    [JsonPropertyName("tag_handling_version")]
    [JsonConverter(typeof(LenientStringConverter))]
    public string? TagHandlingVersion { get; }

    /// <summary>
    ///   The customizations applied to the text, for example the glossaries used with
    ///   <see cref="DeepL.TranslationCustomizations.OnNoMatch" /> or the translation memory matches requested with
    ///   <see cref="DeepL.TextTranslateOptions.ShowTranslationMemoryMatches" />; null if the response does not contain them.
    /// </summary>
    [JsonPropertyName("customizations")]
    public TextResultCustomizations? Customizations { get; }

    /// <summary>Returns the translated text.</summary>
    /// <returns>The translated text.</returns>
    public override string ToString() => Text;
  }
}
