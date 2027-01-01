using System.Collections.Generic;
using Verse;

namespace CaravanSummary.Templates;

public class CaravanTemplate : IExposable
{
    // Never changes, as each save remembers the template's people by it
    public string id = "";
    public string name = "";
    public List<TemplateEntry> animals = new List<TemplateEntry>();
    public List<TemplateEntry> items = new List<TemplateEntry>();

    public void ExposeData()
    {
        Scribe_Values.Look(ref id!, "id", "");
        Scribe_Values.Look(ref name!, "name", "");
        Scribe_Collections.Look(ref animals, "animals", LookMode.Deep);
        Scribe_Collections.Look(ref items, "items", LookMode.Deep);
        if (Scribe.mode != LoadSaveMode.PostLoadInit) return;
        animals ??= new List<TemplateEntry>();
        items ??= new List<TemplateEntry>();
    }
}
