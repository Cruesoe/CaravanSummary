using CaravanSummary.Templates;
using UnityEngine;
using Verse;

namespace CaravanSummary.Settings;

public static class SettingsPage
{
    private const float RowHeight = 30f;
    private const float ButtonWidth = 110f;

    private static Vector2 scroll;
    private static float height;

    public static void Draw(Rect rect)
    {
        SettingsRows.Refresh();
        var view = new Rect(0f, 0f, rect.width - 16f, height);
        Widgets.BeginScrollView(rect, ref scroll, view);
        var listing = new Listing_Standard { ColumnWidth = Mathf.Min(view.width, 560f) };
        listing.Begin(new Rect(0f, 0f, view.width, 99999f));

        Heading(listing, "CaravanSummary_Templates", SettingsRows.Templates.Count == 0 ? "CaravanSummary_SettingsNoTemplates" : null);
        foreach (SettingsRow<CaravanTemplate> row in SettingsRows.Templates)
        {
            Rect line = Row(listing, row.label, row.tip);
            if (Widgets.ButtonText(line.RightPartPixels(ButtonWidth), Keyed.Get("CaravanSummary_TemplateDelete"))) TemplateStore.Delete(row.item);
            line.xMax -= ButtonWidth + 6f;
            if (Widgets.ButtonText(line.RightPartPixels(ButtonWidth), Keyed.Get("CaravanSummary_TemplateRename"))) TemplateStore.Rename(row.item);
        }

        listing.Gap();
        Heading(listing, "CaravanSummary_Favorites", SettingsRows.Favorites.Count == 0 ? "CaravanSummary_SettingsNoFavorites" : null);
        foreach (SettingsRow<string> row in SettingsRows.Favorites)
        {
            if (Widgets.ButtonText(Row(listing, row.label, row.tip).RightPartPixels(ButtonWidth), Keyed.Get("CaravanSummary_SettingsRemove"))) ListMemory.ToggleFavorite(row.item);
        }

        listing.Gap();
        Heading(listing, "CaravanSummary_SettingsHeadings", null);
        Rect open = listing.GetRect(RowHeight).LeftPartPixels(200f);
        bool any = ListMemory.AnyFolded;
        TooltipHandler.TipRegion(open, Keyed.Get(any ? "CaravanSummary_SettingsOpenAllTip" : "CaravanSummary_SettingsOpenAllNothing"));
        if (Widgets.ButtonText(open, Keyed.Get("CaravanSummary_SettingsOpenAll"), active: any) && any) ListMemory.OpenAll();

        height = listing.CurHeight;
        listing.End();
        Widgets.EndScrollView();
    }

    private static void Heading(Listing_Standard listing, string key, string? emptyKey)
    {
        Skin.Label(listing.GetRect(34f), Keyed.Get(key), TextAnchor.MiddleLeft, Color.white, GameFont.Medium);
        if (emptyKey != null) Skin.Label(listing.GetRect(RowHeight), Keyed.Get(emptyKey), TextAnchor.MiddleLeft, Color.gray);
    }

    private static Rect Row(Listing_Standard listing, string label, string tip)
    {
        Rect line = listing.GetRect(RowHeight);
        Widgets.DrawHighlightIfMouseover(line);
        Skin.Label(line, label, TextAnchor.MiddleLeft, Color.white);
        if (tip.Length > 0) TooltipHandler.TipRegion(line, tip);
        return line.ContractedBy(0f, 1f);
    }
}
