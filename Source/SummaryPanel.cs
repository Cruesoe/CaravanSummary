using System.Collections.Generic;
using CaravanSummary.Lists;
using CaravanSummary.Settings;
using CaravanSummary.Templates;
using RimWorld;
using UnityEngine;
using Verse;

namespace CaravanSummary;

[StaticConstructorOnStartup]
public static class SummaryPanel
{
    // The game's own lists start this far down the window, below its title, travel figures and tabs
    public const float ListTop = 119f;

    private const float Gap = 10f;
    private const float Padding = 12f;
    private const float TitleHeight = 32f;
    private const float HeaderHeight = 30f;
    private const float HeaderGap = 4f;
    private const float RowHeight = 30f;
    private const float IconSize = 26f;
    private const float MarkSize = 24f;
    private const float CountWidth = 56f;
    private const float FooterHeight = 38f;

    private static readonly Texture2D RideableTex = ContentFinder<Texture2D>.Get("UI/Icons/Animal/Rideable");

    // Window lifetime: cleared when the forming window closes, rebuilt when its list, counts or missing things change
    private static List<TransferableOneWay>? source;
    private static int checksum;
    private static int missingVersion;
    private static List<SummaryRow> rows = new List<SummaryRow>();
    private static readonly Dictionary<(string text, float width), string> truncated = new Dictionary<(string text, float width), string>();
    private static string totalText = "";
    private static float totalWidth;
    private static float missingCountWidth;
    private static Vector2 scroll;

    public static void Clear()
    {
        source = null;
        rows = new List<SummaryRow>();
        truncated.Clear();
        scroll = Vector2.zero;
    }

    public static void Draw(Rect strip, List<TransferableOneWay> transferables)
    {
        Refresh(transferables);
        Skin skin = Skin.Form;
        Rect panel = strip;
        panel.yMin += ListTop;
        panel.xMin += Gap;
        skin.PanelBack(panel);
        Skin.Label(new Rect(panel.x + 2f, panel.y - TitleHeight, panel.width, TitleHeight), Keyed.Get("CaravanSummary_Title"), TextAnchor.MiddleLeft, skin.TextColor, GameFont.Medium);

        Rect inner = panel.ContractedBy(Padding);
        Rect footer = inner.BottomPartPixels(FooterHeight);
        inner.yMax = footer.y - 4f;
        if (rows.Count == 0) skin.Empty(inner, Keyed.Get("CaravanSummary_Empty"));
        else DrawRows(skin, inner);
        DrawFooter(skin, footer);
    }

    private static void Refresh(List<TransferableOneWay> transferables)
    {
        int current = SummaryData.Checksum(transferables);
        if (source == transferables && checksum == current && missingVersion == OpenForm.MissingVersion) return;
        source = transferables;
        checksum = current;
        missingVersion = OpenForm.MissingVersion;
        Text.Font = GameFont.Small;
        rows = MissingRows();
        rows.AddRange(SummaryData.Build(transferables, out float totalValue));
        totalText = totalValue.ToStringMoney();
        totalWidth = Text.CalcSize(totalText).x;
        truncated.Clear();
    }

    private static List<SummaryRow> MissingRows()
    {
        var list = new List<SummaryRow>();
        missingCountWidth = CountWidth;
        if (OpenForm.Missing.Count == 0) return list;
        string count = OpenForm.Missing.Count.ToStringCached();
        list.Add(new SummaryRow { Label = OpenForm.MissingTitle, CountText = count, FoldedCountText = count, FoldKey = "panel:Missing", IsHeader = true, Missing = true });
        foreach (MissingEntry entry in OpenForm.Missing)
        {
            string found = TemplateLoader.CountOf(entry);
            missingCountWidth = Mathf.Max(missingCountWidth, Text.CalcSize(found).x + Padding);
            list.Add(new SummaryRow { Label = entry.label, CountText = found, Tooltip = entry.label + ": " + found, Missing = true });
        }
        return list;
    }

    private static void DrawRows(Skin skin, Rect outRect)
    {
        float contentHeight = 0f;
        bool folded = false;
        foreach (SummaryRow row in rows)
        {
            if (row.IsHeader) folded = ListMemory.IsFolded(row.FoldKey);
            contentHeight += row.IsHeader ? HeaderHeight + HeaderGap : folded ? 0f : RowHeight;
        }

        float width = outRect.width - skin.ScrollBarWidth;
        string? clicked = null;
        skin.BeginScroll(outRect, ref scroll, contentHeight);
        float y = 0f;
        bool odd = false;
        foreach (SummaryRow row in rows)
        {
            if (row.IsHeader)
            {
                folded = ListMemory.IsFolded(row.FoldKey);
                odd = false;
                var header = new Rect(0f, y, width, HeaderHeight);
                string count = folded ? row.FoldedCountText : row.CountText;
                if (Visible(header, outRect.height) && skin.Heading(header, Shorten(row.Label, width - CountWidth - 30f), count, folded, true, row.Missing)) clicked = row.FoldKey;
                y += HeaderHeight + HeaderGap;
                continue;
            }
            if (folded) continue;
            var rect = new Rect(0f, y, width, RowHeight);
            if (Visible(rect, outRect.height)) DrawRow(skin, rect, row, odd);
            odd = !odd;
            y += RowHeight;
        }
        skin.EndScroll();
        if (clicked != null) ListMemory.ToggleFold(clicked);
    }

    private static string Shorten(string text, float width)
    {
        if (!truncated.TryGetValue((text, width), out string? shortened)) truncated[(text, width)] = shortened = text.Truncate(width);
        return shortened;
    }

    private static bool Visible(Rect rect, float height) => rect.yMax >= scroll.y && rect.y <= scroll.y + height;

    private static void DrawRow(Skin skin, Rect rect, SummaryRow row, bool odd)
    {
        skin.RowBack(rect, odd);
        skin.Tip(rect, row.Tooltip);

        float x = rect.x + 4f;
        if (row.Icon != null)
        {
            Widgets.ThingIcon(new Rect(x, rect.y + (rect.height - IconSize) / 2f, IconSize, IconSize), row.Icon);
            x += IconSize + 6f;
        }
        float countWidth = row.Missing ? missingCountWidth : CountWidth;
        float right = rect.xMax - (row.CountText.Length > 0 ? countWidth : 6f);
        if (row.Rideable)
        {
            right -= MarkSize;
            GUI.DrawTexture(new Rect(right, rect.y + (rect.height - MarkSize) / 2f, MarkSize, MarkSize), RideableTex);
        }
        Skin.Label(new Rect(x, rect.y, right - x, rect.height), Shorten(row.Label, right - x), TextAnchor.MiddleLeft, skin.TextColor);
        Skin.Label(new Rect(rect.xMax - countWidth, rect.y, countWidth - 6f, rect.height), row.CountText, TextAnchor.MiddleRight, row.Missing ? skin.WarningColor : skin.TextColor);
    }

    private static void DrawFooter(Skin skin, Rect rect)
    {
        skin.Line(rect);
        float labelWidth = rect.width - totalWidth - Gap;
        Skin.Label(new Rect(rect.x, rect.y, labelWidth, rect.height), Shorten(Keyed.Get("CaravanSummary_TotalValue"), labelWidth), TextAnchor.MiddleLeft, skin.TextColor);
        Skin.Label(rect, totalText, TextAnchor.MiddleRight, skin.TextColor);
    }
}
