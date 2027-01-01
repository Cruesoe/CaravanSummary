using System.Collections.Generic;
using RimWorld;
using Verse;

namespace CaravanSummary.Lists;

// Sorts the rows of a list's sections into the headings they are shown under, keeping their order
public static class ListGroups
{
    // Section titles are null on the game's Items and Travel supplies lists
    public static List<ListGroup> Build(ListKind kind, List<(string? title, List<TransferableOneWay> rows)> sections)
    {
        var groups = new List<ListGroup>();
        if (kind == ListKind.Pawns)
        {
            foreach ((string? title, List<TransferableOneWay> rows) in sections)
            {
                var group = new ListGroup("pawns:" + title, title ?? Keyed.Get("CaravanSummary_Others"), true);
                group.rows.AddRange(rows);
                groups.Add(group);
            }
        }
        else
        {
            string prefix = kind == ListKind.Items ? "items:" : "supplies:";
            var favorites = new ListGroup(prefix + "*favorites", Keyed.Get("CaravanSummary_Favorites"), false);
            groups.Add(favorites);
            foreach ((string key, string title) in Headings(kind)) groups.Add(new ListGroup(prefix + key, title, false));
            var others = new ListGroup(prefix + "*others", Keyed.Get("CaravanSummary_Others"), false);
            groups.Add(others);

            foreach ((string? title, List<TransferableOneWay> rows) in sections)
            {
                ListGroup? own = title == null ? null : new ListGroup(prefix + "*title:" + title, title, false);
                if (own != null) groups.Add(own);
                foreach (TransferableOneWay row in rows)
                {
                    ThingDef def = ItemOf(row);
                    string key = prefix + (kind == ListKind.Items ? ItemHeading(def) : SupplyHeading(def));
                    ListGroup group = Settings.ListMemory.IsFavorite(def.defName) ? favorites : own ?? groups.Find(other => other.key == key) ?? others;
                    group.rows.Add(row);
                }
            }
        }
        groups.RemoveAll(group => group.rows.Count == 0);
        return groups;
    }

    public static ThingDef ItemOf(TransferableOneWay row) => row.AnyThing.GetInnerIfMinified().def;

    private static IEnumerable<(string key, string title)> Headings(ListKind kind)
    {
        if (kind == ListKind.Items)
        {
            foreach (ThingCategoryDef category in ThingCategoryDefOf.Root.childCategories) yield return (category.defName, category.LabelCap);
            yield break;
        }
        yield return ("food", ThingCategoryDefOf.Foods.LabelCap);
        yield return ("medicine", ThingCategoryDefOf.Medicine.LabelCap);
        yield return ("bedrolls", Keyed.Get("CaravanSummary_Bedrolls"));
    }

    // The category directly under the root one
    private static string ItemHeading(ThingDef def)
    {
        ThingCategoryDef? category = def.FirstThingCategory;
        while (category != null && category.parent != ThingCategoryDefOf.Root) category = category.parent;
        return category?.defName ?? "*others";
    }

    private static string SupplyHeading(ThingDef def)
    {
        if (def.IsBed) return "bedrolls";
        return !def.thingCategories.NullOrEmpty() && def.thingCategories.Contains(ThingCategoryDefOf.Medicine) ? "medicine" : "food";
    }
}
