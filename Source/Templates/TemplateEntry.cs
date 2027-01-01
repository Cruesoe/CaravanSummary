using Verse;

namespace CaravanSummary.Templates;

// A kind of animal or item and how many of it. Saved as names, so it survives the mod it came from being removed.
public class TemplateEntry : IExposable
{
    public string def = "";
    public string stuff = "";
    public string label = "";
    public int count;

    public void ExposeData()
    {
        Scribe_Values.Look(ref def!, "def", "");
        Scribe_Values.Look(ref stuff!, "stuff", "");
        Scribe_Values.Look(ref label!, "label", "");
        Scribe_Values.Look(ref count, "count");
    }
}
