// Copyright 2026 DeepL SE (https://www.deepl.com)
// Use of this source code is governed by an MIT
// license that can be found in the LICENSE file.

using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;

namespace DeepL.Model {
  /// <summary>
  ///   Information about an example document. Only fully imported documents exist; their content cannot be retrieved.
  /// </summary>
  public sealed class ExampleDocumentInfo {
    /// <summary>Initializes a new instance of <see cref="ExampleDocumentInfo" />.</summary>
    [JsonConstructor]
    public ExampleDocumentInfo(
          string exampleDocumentId,
          string name,
          string sourceLanguage,
          DateTime creationTime) {
      ExampleDocumentId = exampleDocumentId;
      Name = name;
      SourceLanguage = sourceLanguage;
      CreationTime = creationTime;
    }

    /// <summary>Unique ID assigned to the example document.</summary>
    [JsonPropertyName("example_document_id")]
    public string ExampleDocumentId { get; }

    /// <summary>Name of the example document.</summary>
    [JsonPropertyName("name")]
    public string Name { get; }

    /// <summary>
    ///   Language the example document is written in, detected during import. The document applies to translations
    ///   into this language.
    /// </summary>
    [JsonPropertyName("source_language")]
    public string SourceLanguage { get; }

    /// <summary>Time when the example document was created.</summary>
    [JsonPropertyName("creation_time")]
    public DateTime CreationTime { get; }

    /// <summary>Returns a string describing the example document.</summary>
    public override string ToString() => $"ExampleDocument \"{Name}\" ({ExampleDocumentId})";

    /// <summary>
    ///   Implicitly converts the <see cref="ExampleDocumentInfo" /> to its ID, so it can be passed wherever the ID is
    ///   accepted, for example to <see cref="TranslationCustomizations.ExampleDocumentIds" />.
    /// </summary>
    /// <param name="exampleDocument"><see cref="ExampleDocumentInfo" /> object to convert.</param>
    /// <returns>
    ///   The value of <see cref="ExampleDocumentId" />, or <c>null</c> if <paramref name="exampleDocument" /> is
    ///   <c>null</c>.
    /// </returns>
    [return: NotNullIfNotNull("exampleDocument")]
    public static implicit operator string?(ExampleDocumentInfo? exampleDocument) =>
          exampleDocument?.ExampleDocumentId;
  }
}
