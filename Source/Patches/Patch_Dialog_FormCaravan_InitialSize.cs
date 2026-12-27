using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace CaravanSummary.Patches
{
    [HarmonyPatch(typeof(Dialog_FormCaravan), nameof(Dialog_FormCaravan.InitialSize), MethodType.Getter)]
    public static class Patch_Dialog_FormCaravan_InitialSize
    {
        private const float FullWidth = 420f;
        private const float MinWidth = 240f;

        // The width added to the open window; 0 when the screen has no room for the panel
        public static float PanelWidth { get; private set; }

        public static void Postfix(Dialog_FormCaravan __instance, ref Vector2 __result)
        {
            if (__instance.GetType() != typeof(Dialog_FormCaravan)) return;
            float room = Mathf.Min(FullWidth, UI.screenWidth - __result.x);
            PanelWidth = room < MinWidth ? 0f : room;
            __result.x += PanelWidth;
        }
    }
}
