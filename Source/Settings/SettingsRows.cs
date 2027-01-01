using System.Collections.Generic;
using CaravanSummary.Templates;
using Verse;

namespace CaravanSummary.Settings;

// What the settings page lists, rebuilt when it changes, the language does or another game is open
public static class SettingsRows
{
    private static (int favorites, int templates, int people, LoadedLanguage? language) built = (-1, -1, -1, null);

    public static List<SettingsRow<string>> Favorites { get; private set; } = new List<SettingsRow<string>>();

    public static List<SettingsRow<CaravanTemplate>> Templates { get; private set; } = new List<SettingsRow<CaravanTemplate>>();

    public static void Refresh()
    {
        (int, int, int, LoadedLanguage?) now = (ListMemory.FavoritesVersion, TemplateStore.Version, TemplatePeople.Version, LanguageDatabase.activeLanguage);
        if (now == built) return;
        built = now;
        Favorites = new List<SettingsRow<string>>();
        foreach (string defName in CaravanSummaryMod.Settings.favorites)
        {
            ThingDef? def = DefDatabase<ThingDef>.GetNamedSilentFail(defName);
            Favorites.Add(new SettingsRow<string>(defName, def == null ? "CaravanSummary_NotLoaded".Translate(defName) : def.LabelCap, ""));
        }
        Favorites.SortBy(row => row.label);
        Templates = CaravanSummaryMod.Settings.templates.ConvertAll(template => new SettingsRow<CaravanTemplate>(template, template.name, TemplateMenu.Contents(template)));
    }
}
