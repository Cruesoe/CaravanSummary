using CaravanSummary.Lists;
using HarmonyLib;
using RimWorld;

namespace CaravanSummary.Patches;

[HarmonyPatch(typeof(Dialog_FormCaravan), nameof(Dialog_FormCaravan.PostClose))]
public static class Patch_Dialog_FormCaravan_PostClose
{
    public static void Postfix(Dialog_FormCaravan __instance)
    {
        SummaryPanel.Clear();
        OpenForm.Close(__instance);
        Skin.Current.FormClosed();
    }
}
