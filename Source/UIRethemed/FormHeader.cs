using System;
using System.Collections.Generic;
using CaravanSummary;
using HarmonyLib;
using RimWorld;
using UIRethemed.Core;
using UnityEngine;
using Verse;

namespace CaravanSummaryUIRethemed;

// Replaces the game's sort buttons, search box and travel figures while the themed forming window draws them
[StaticConstructorOnStartup]
internal static class FormHeader
{
    private const float ToolHeight = 27f;
    private const float SortersWidth = 350f;
    private const float SearchLeft = 360f;
    private const float SearchWidth = 170f;
    private const float FigureWidth = 230f;
    private const float FigureGap = 4f;

    private static readonly AccessTools.FieldRef<QuickSearchWidget, string> ControlName = AccessTools.FieldRefAccess<QuickSearchWidget, string>("controlName");
    private static readonly Texture2D DividerTex = ContentFinder<Texture2D>.Get("UI/Widgets/Divider");

    public static bool SortersPrefix(TransferableSorterDef sorter1, TransferableSorterDef sorter2, Action<TransferableSorterDef> sorter1Setter, Action<TransferableSorterDef> sorter2Setter)
    {
        if (!FormWindow.On) return true;
        try
        {
            string label = Keyed.Get("SortBy");
            float labelWidth = CoreWidgets.Width(label) + 10f;
            float width = Mathf.Floor((SortersWidth - labelWidth - FigureGap) / 2f);
            Theme.Label(new Rect(0f, 0f, labelWidth, ToolHeight), label, TextAnchor.MiddleLeft, Theme.TextDim);
            Sorter(new Rect(labelWidth, 0f, width, ToolHeight), sorter1, sorter1Setter);
            Sorter(new Rect(labelWidth + width + FigureGap, 0f, width, ToolHeight), sorter2, sorter2Setter);
            return false;
        }
        catch (Exception exception)
        {
            Skin.FallBack(exception);
            return true;
        }
    }

    private static void Sorter(Rect rect, TransferableSorterDef current, Action<TransferableSorterDef> set)
    {
        if (CoreWidgets.Button(rect, current.LabelCap)) OpenSorters(current, set);
    }

    private static void OpenSorters(TransferableSorterDef current, Action<TransferableSorterDef> set)
    {
        var section = new ChoiceSection();
        foreach (TransferableSorterDef sorter in DefDatabase<TransferableSorterDef>.AllDefsListForReading)
        {
            section.items.Add(new ChoiceItem { label = sorter.LabelCap, accent = Theme.HighlightGreen, on = sorter == current, action = () => set(sorter) });
        }
        var sections = new List<ChoiceSection> { section };
        Failsafe.Later(() => Find.WindowStack.Add(new ChoiceMenu(Keyed.Get("SortBy"), CoreWidgets.SortAscendingTex, () => sections)));
    }

    public static bool SearcherPrefix(QuickSearchWidget searchWidget, Action onSearchChange)
    {
        if (!FormWindow.On) return true;
        bool changed;
        try
        {
            SearchField.StopOnClickAway();
            string text = searchWidget.filter.Text;
            changed = SearchField.Draw(new Rect(SearchLeft, 0f, SearchWidth, ToolHeight), ref text, ControlName(searchWidget), Keyed.Get("CaravanSummary_Search"));
            if (changed) searchWidget.filter.Text = text;
        }
        catch (Exception exception)
        {
            Skin.FallBack(exception);
            return true;
        }
        if (changed) onSearchChange?.Invoke();
        return false;
    }

    public static bool FiguresPrefix(List<TransferableUIUtility.ExtraInfo> info, Rect rect)
    {
        if (!FormWindow.On) return true;
        if (info.Count == 0) return false;
        try
        {
            float width = Mathf.Floor(Mathf.Min(FigureWidth, rect.width / info.Count));
            float x = rect.x + Mathf.Floor((rect.width - width * info.Count) / 2f);
            foreach (TransferableUIUtility.ExtraInfo figure in info)
            {
                Figure(new Rect(x + FigureGap / 2f, rect.y, width - FigureGap, rect.height), figure);
                x += width;
            }
            return false;
        }
        catch (Exception exception)
        {
            Skin.FallBack(exception);
            return true;
        }
    }

    private static void Figure(Rect rect, TransferableUIUtility.ExtraInfo figure)
    {
        bool flashing = Time.time - figure.lastFlashTime < 1f;
        Rounded.FillBordered(rect, flashing ? Theme.BGRed : Theme.BG, flashing ? Theme.HighlightRed : Theme.BGLight);
        float half = rect.height / 2f;
        CoreWidgets.Line(new Rect(rect.x + 4f, rect.y, rect.width - 8f, half + 1f), figure.key, Theme.TextDim, GameFont.Small, TextAnchor.MiddleCenter);
        var line = new Rect(rect.x + 4f, rect.y + half - 1f, rect.width - 8f, half + 1f);
        if (figure.secondValue.NullOrEmpty())
        {
            CoreWidgets.Line(line, figure.value, FormWidgets.Themed(figure.color), GameFont.Small, TextAnchor.MiddleCenter);
        }
        else
        {
            CoreWidgets.Line(line.LeftPartPixels(line.width / 2f - 12f), figure.value, FormWidgets.Themed(figure.color), GameFont.Small, TextAnchor.MiddleRight);
            GUI.DrawTexture(Theme.Centered(line.center, 15f), DividerTex);
            CoreWidgets.Line(line.RightPartPixels(line.width / 2f - 12f), figure.secondValue, FormWidgets.Themed(figure.secondColor));
        }
        CoreWidgets.Tip(rect, figure.key, figure.tip);
    }
}
