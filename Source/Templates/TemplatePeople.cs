using System.Collections.Generic;
using Verse;

namespace CaravanSummary.Templates;

// The people in each template, kept with each game because they only exist there.
// Saved as plain text, so a save loads cleanly without this mod.
public static class TemplatePeople
{
    private const char Separator = '|';

    // Game lifetime: emptied when another game is found
    private static readonly Dictionary<string, List<TemplatePerson>> People = new Dictionary<string, List<TemplatePerson>>();
    private static readonly List<TemplatePerson> None = new List<TemplatePerson>();
    private static System.WeakReference<Game?> game = new System.WeakReference<Game?>(null);
    private static int version;

    // Changes when another game is open or a template's people do
    public static int Version
    {
        get
        {
            MatchGame();
            return version;
        }
    }

    public static List<TemplatePerson> Of(CaravanTemplate template)
    {
        MatchGame();
        return People.TryGetValue(template.id, out List<TemplatePerson>? people) ? people : None;
    }

    public static void Set(CaravanTemplate template, List<TemplatePerson> people)
    {
        MatchGame();
        People[template.id] = people;
        version++;
    }

    public static void Forget(CaravanTemplate template) => People.Remove(template.id);

    public static void ExposeData()
    {
        MatchGame();
        List<string>? lines = null;
        if (Scribe.mode == LoadSaveMode.Saving)
        {
            lines = ToLines();
            if (lines.Count == 0) return;
        }
        Scribe_Collections.Look(ref lines, "CaravanSummary_TemplatePeople", LookMode.Value);
        if (Scribe.mode == LoadSaveMode.LoadingVars) FromLines(lines);
    }

    // Leaves out the people of templates that were deleted while another game was open
    private static List<string> ToLines()
    {
        var lines = new List<string>();
        foreach (CaravanTemplate template in CaravanSummaryMod.Settings.templates)
        {
            foreach (TemplatePerson person in Of(template)) lines.Add(template.id + Separator + person.thingId + Separator + person.name);
        }
        return lines;
    }

    private static void FromLines(List<string>? lines)
    {
        People.Clear();
        version++;
        if (lines == null) return;
        foreach (string line in lines)
        {
            string[] parts = line.Split(Separator, 3);
            if (parts.Length < 3) continue;
            if (!People.TryGetValue(parts[0], out List<TemplatePerson>? people)) People[parts[0]] = people = new List<TemplatePerson>();
            people.Add(new TemplatePerson(parts[1], parts[2]));
        }
    }

    private static void MatchGame()
    {
        game.TryGetTarget(out Game? known);
        if (known == Current.Game) return;
        game = new System.WeakReference<Game?>(Current.Game);
        People.Clear();
        version++;
    }
}
