// Copyright 2026 DeepL SE (https://www.deepl.com)
// Use of this source code is governed by an MIT
// license that can be found in the LICENSE file.

namespace DeepL {
  /// <summary>
  ///   Values for <see cref="TranslationCustomizations.OnNoMatch" />: what happens to a text when a glossary in
  ///   <see cref="TranslationCustomizations.GlossaryIds" /> has no dictionary for its language pair. The option also
  ///   accepts any other string, which is sent unchanged.
  /// </summary>
  public static class OnNoMatch {
    /// <summary>The API rejects the request (the API default).</summary>
    public const string Fail = "fail";

    /// <summary>The text is translated without that glossary.</summary>
    public const string Skip = "skip";
  }
}
