using System.Collections.Generic;
using CaravanSummary.Templates;
using Verse;

namespace CaravanSummary.Settings;

public class CaravanSummarySettings : ModSettings
{
    // Def names of the items themselves, never of their minified form
    public HashSet<string> favorites = new HashSet<string>();
    public HashSet<string> folded = new HashSet<string>();
    public List<CaravanTemplate> templates = new List<CaravanTemplate>();

    public override void ExposeData()
    {
        Scribe_Collections.Look(ref favorites, "favorites", LookMode.Value);
        Scribe_Collections.Look(ref folded, "folded", LookMode.Value);
        Scribe_Collections.Look(ref templates, "templates", LookMode.Deep);
        if (Scribe.mode != LoadSaveMode.PostLoadInit) return;
        favorites ??= new HashSet<string>();
        folded ??= new HashSet<string>();
        templates ??= new List<CaravanTemplate>();
        templates.RemoveAll(template => template == null || template.id.NullOrEmpty());
    }
}
