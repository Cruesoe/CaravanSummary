using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace CaravanSummary.Patches
{
    [HarmonyPatch(typeof(Dialog_FormCaravan), nameof(Dialog_FormCaravan.DoWindowContents))]
    public static class Patch_Dialog_FormCaravan_DoWindowContents
    {
        public static void Prefix(Dialog_FormCaravan __instance, ref Rect inRect, out Rect? __state)
        {
            __state = null;
            float width = Patch_Dialog_FormCaravan_InitialSize.PanelWidth;
            if (width <= 0f || __instance.GetType() != typeof(Dialog_FormCaravan)) return;
            __state = inRect.RightPartPixels(width);
            inRect.width -= width;
        }

        public static void Postfix(Dialog_FormCaravan __instance, Rect? __state)
        {
            if (__state.HasValue) SummaryPanel.Draw(__state.Value, __instance.transferables);
        }
    }
}
