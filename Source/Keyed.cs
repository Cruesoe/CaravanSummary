using System.Collections.Generic;
using Verse;

namespace CaravanSummary;

// Translated once per language
public static class Keyed
{
    private static readonly Dictionary<string, string> Cache = new Dictionary<string, string>();

    private static LoadedLanguage? language;

    public static string Get(string key)
    {
        if (language != LanguageDatabase.activeLanguage)
        {
            language = LanguageDatabase.activeLanguage;
            Cache.Clear();
        }
        if (!Cache.TryGetValue(key, out string? text))
        {
            text = key.Translate();
            Cache[key] = text;
        }
        return text;
    }
}
