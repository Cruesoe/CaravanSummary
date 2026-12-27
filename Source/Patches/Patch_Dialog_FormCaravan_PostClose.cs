using HarmonyLib;
using RimWorld;

namespace CaravanSummary.Patches
{
    [HarmonyPatch(typeof(Dialog_FormCaravan), nameof(Dialog_FormCaravan.PostClose))]
    public static class Patch_Dialog_FormCaravan_PostClose
    {
        public static void Postfix() => SummaryPanel.Clear();
    }
}
