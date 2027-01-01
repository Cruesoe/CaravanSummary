using System;
using System.Collections.Generic;
using CaravanSummary;
using CaravanSummary.Settings;
using CaravanSummary.Templates;
using UIRethemed.Core;
using UnityEngine;
using Verse;

namespace CaravanSummaryUIRethemed;

[StaticConstructorOnStartup]
public static class CoreSettingsPage
{
    private const string TemplatesKey = "Templates";
    private const string FavoritesKey = "Favorites";
    private const string HeadingsKey = "Headings";
    private const float RowHeight = 28f;

    private static readonly HashSet<string> Open = new HashSet<string> { TemplatesKey, FavoritesKey, HeadingsKey };
    private static readonly SettingsCards Cards = new SettingsCards("CaravanSummary", () => Open);
    private static readonly Texture2D TemplatesTex = CoreWidgets.Icon("path");
    private static readonly Texture2D RenameTex = CoreWidgets.Icon("pencil-simple");
    private static readonly Func<float, float, float> Column = DrawColumn;
    private static readonly Action<Listing_Standard> TemplatesCard = DrawTemplates;
    private static readonly Action<Listing_Standard> FavoritesCard = DrawFavorites;
    private static readonly Action<Listing_Standard> HeadingsCard = DrawHeadings;

    private static Vector2 scroll;
    private static float height;

    public static void Draw(Rect rect)
    {
        SettingsRows.Refresh();
        try
        {
            height = Cards.Column(rect, ref scroll, height, Column);
        }
        finally
        {
            Theme.CloseScrolls();
            Theme.Reset();
        }
        Cards.Finish();
    }

    private static float DrawColumn(float y, float width)
    {
        y = Cards.Card(y, width, TemplatesKey, TemplatesTex, Keyed.Get("CaravanSummary_Templates"), SettingsRows.Templates.Count.ToStringCached(), TemplatesCard);
        y = Cards.Card(y, width, FavoritesKey, CoreWidgets.StarTex, Keyed.Get("CaravanSummary_Favorites"), SettingsRows.Favorites.Count.ToStringCached(), FavoritesCard);
        return Cards.Card(y, width, HeadingsKey, CoreWidgets.GroupByTex, Keyed.Get("CaravanSummary_SettingsHeadings"), "", HeadingsCard);
    }

    private static void DrawTemplates(Listing_Standard listing)
    {
        if (SettingsRows.Templates.Count == 0) SettingsCards.Hint(listing, Keyed.Get("CaravanSummary_SettingsNoTemplates"));
        for (int i = 0; i < SettingsRows.Templates.Count; i++)
        {
            SettingsRow<CaravanTemplate> row = SettingsRows.Templates[i];
            Rect line = Row(listing, row.label, row.tip, i, 2);
            if (Tool(line, 1, RenameTex, "CaravanSummary_TemplateRename")) TemplateStore.Rename(row.item);
            if (Tool(line, 0, CoreWidgets.DeleteTex, "CaravanSummary_TemplateDelete")) TemplateStore.Delete(row.item);
        }
    }

    private static void DrawFavorites(Listing_Standard listing)
    {
        if (SettingsRows.Favorites.Count == 0) SettingsCards.Hint(listing, Keyed.Get("CaravanSummary_SettingsNoFavorites"));
        for (int i = 0; i < SettingsRows.Favorites.Count; i++)
        {
            SettingsRow<string> row = SettingsRows.Favorites[i];
            if (Tool(Row(listing, row.label, row.tip, i, 1), 0, CoreWidgets.CloseTex, "CaravanSummary_SettingsRemove")) ListMemory.ToggleFavorite(row.item);
        }
    }

    private static void DrawHeadings(Listing_Standard listing)
    {
        if (SettingsCards.ResetButton(listing, Keyed.Get("CaravanSummary_SettingsOpenAll"), ListMemory.AnyFolded, Keyed.Get("CaravanSummary_SettingsOpenAllTip"), Keyed.Get("CaravanSummary_SettingsOpenAllNothing"))) ListMemory.OpenAll();
    }

    private static Rect Row(Listing_Standard listing, string label, string tip, int index, int tools)
    {
        Rect line = listing.GetRect(RowHeight);
        CoreWidgets.ListRow(line, false, index % 2 == 1, Theme.HighlightGray);
        var text = new Rect(line.x + 8f, line.y, line.width - 12f - tools * RowHeight, line.height);
        CoreWidgets.Line(text, label, Theme.TextBright);
        if (tip.Length > 0) CoreWidgets.Tip(text, label, tip);
        return line;
    }

    private static bool Tool(Rect line, int fromRight, Texture2D icon, string key)
    {
        return CoreWidgets.HeaderTool(new Rect(line.xMax - (fromRight + 1) * RowHeight, line.y + 2f, RowHeight - 4f, RowHeight - 4f), icon, Keyed.Get(key), null);
    }
}
