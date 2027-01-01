using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace CaravanSummary.Templates;

// Sits at the right end of the forming window's row of tabs
public static class TemplateButton
{
    private const float Width = 150f;
    private const float Height = 28f;

    private static readonly AccessTools.FieldRef<Dialog_FormCaravan, bool> Reforming = AccessTools.FieldRefAccess<Dialog_FormCaravan, bool>("reform");

    public static void Draw(Rect window, Dialog_FormCaravan dialog)
    {
        if (Startup.ListsReplaced) return;
        bool enabled = !Reforming(dialog);
        var rect = new Rect(window.xMax - Width - 6f, window.y + SummaryPanel.ListTop - Height - 4f, Width, Height);
        string tip = Keyed.Get(enabled ? "CaravanSummary_TemplatesTip" : "CaravanSummary_TemplatesReforming");
        if (Skin.Current.Button(rect, "path", Keyed.Get("CaravanSummary_Templates"), tip, enabled)) TemplateMenu.Open(dialog);
    }
}
