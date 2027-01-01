using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using CaravanSummary.Settings;
using HarmonyLib;
using RimWorld;
using UnityEngine;

namespace CaravanSummary.Lists;

// Draws one of the forming window's lists under collapsing headings. Lives as long as the widget it stands in for is shown.
public class ListView
{
    private const float FirstRowTop = 6f;
    private const float RowHeight = 30f;
    private const float HeadingHeight = 30f;
    private const float HeadingGap = 5f;
    private const float StarRoom = 28f;

    private static readonly FieldInfo SectionsField = AccessTools.Field(typeof(TransferableOneWayWidget), "sections");
    private static readonly Type SectionType = AccessTools.Inner(typeof(TransferableOneWayWidget), "Section");
    private static readonly FieldInfo SectionTitle = AccessTools.Field(SectionType, "title");
    private static readonly FieldInfo SectionRows = AccessTools.Field(SectionType, "cachedTransferables");
    private static readonly AccessTools.FieldRef<TransferableOneWayWidget, Func<float>> AvailableMass = AccessTools.FieldRefAccess<TransferableOneWayWidget, Func<float>>("availableMassGetter");
    private static readonly AccessTools.FieldRef<TransferableOneWayWidget, QuickSearchWidget> Search = AccessTools.FieldRefAccess<TransferableOneWayWidget, QuickSearchWidget>("quickSearchWidget");
    private static readonly Action<TransferableOneWayWidget, Rect, TransferableOneWay, int, float> DrawRow =
        AccessTools.MethodDelegate<Action<TransferableOneWayWidget, Rect, TransferableOneWay, int, float>>(AccessTools.Method(typeof(TransferableOneWayWidget), "DoRow"));

    public readonly TransferableOneWayWidget widget;

    private readonly ListKind kind;
    private readonly IList sections;
    private readonly List<(string? title, List<TransferableOneWay> rows)> sources = new List<(string? title, List<TransferableOneWay> rows)>();
    private List<ListGroup> groups = new List<ListGroup>();
    private int contents;
    private Vector2 scroll;

    public ListView(TransferableOneWayWidget widget, ListKind kind)
    {
        this.widget = widget;
        this.kind = kind;
        sections = (IList)SectionsField.GetValue(widget)!;
    }

    // Returns true when a selected count changed
    public bool Draw(Rect outRect)
    {
        Refresh();
        Skin skin = Skin.Current;
        if (groups.Count == 0)
        {
            skin.Empty(outRect, Keyed.Get("NoneBrackets"));
            return false;
        }

        bool searching = Search(widget).filter.Active;
        float height = FirstRowTop;
        foreach (ListGroup group in groups)
        {
            height += HeadingHeight + HeadingGap;
            if (searching || !ListMemory.IsFolded(group.key)) height += group.rows.Count * RowHeight;
        }

        float availableMass = AvailableMass(widget)?.Invoke() ?? float.MaxValue;
        float width = outRect.width - skin.ScrollBarWidth;
        bool changed = false;
        string? clickedHeading = null;
        string? clickedStar = null;
        skin.BeginScroll(outRect, ref scroll, height);
        float top = scroll.y - RowHeight;
        float bottom = scroll.y + outRect.height;
        float y = FirstRowTop;
        foreach (ListGroup group in groups)
        {
            bool folded = !searching && ListMemory.IsFolded(group.key);
            if (y > top && y < bottom && skin.Heading(new Rect(0f, y, width, HeadingHeight), group.Heading(folded), "", folded, !searching, false)) clickedHeading = group.key;
            y += HeadingHeight + HeadingGap;
            if (folded) continue;
            for (int i = 0; i < group.rows.Count; i++, y += RowHeight)
            {
                if (y <= top || y >= bottom) continue;
                TransferableOneWay row = group.rows[i];
                float indent = 0f;
                if (kind != ListKind.Pawns)
                {
                    indent = StarRoom;
                    string item = ListGroups.ItemOf(row).defName;
                    bool favorite = ListMemory.IsFavorite(item);
                    if (skin.Star(new Rect(0f, y, StarRoom, RowHeight), favorite, Keyed.Get(favorite ? "CaravanSummary_FavoriteRemove" : "CaravanSummary_FavoriteAdd"))) clickedStar = item;
                }
                int count = row.CountToTransfer;
                DrawRow(widget, new Rect(indent, y, width - indent, RowHeight), row, i, availableMass);
                if (count != row.CountToTransfer) changed = true;
            }
        }
        skin.EndScroll();

        if (clickedHeading != null) ListMemory.ToggleFold(clickedHeading);
        if (clickedStar != null) ListMemory.ToggleFavorite(clickedStar);
        return changed;
    }

    private void Refresh()
    {
        if (sources.Count != sections.Count)
        {
            sources.Clear();
            foreach (object? section in sections) sources.Add(((string?)SectionTitle.GetValue(section), (List<TransferableOneWay>)SectionRows.GetValue(section)!));
        }
        int current = Contents();
        if (current == contents) return;
        contents = current;
        groups = ListGroups.Build(kind, sources);
    }

    // Changes when the lists are searched, sorted or refilled, by the game or by another mod
    private int Contents()
    {
        unchecked
        {
            int hash = ListMemory.FavoritesVersion + 17;
            for (int i = 0; i < sources.Count; i++)
            {
                List<TransferableOneWay> rows = sources[i].rows;
                hash = hash * 16777619 + rows.Count;
                for (int j = 0; j < rows.Count; j++) hash = hash * 16777619 + RuntimeHelpers.GetHashCode(rows[j]);
            }
            return hash;
        }
    }
}
