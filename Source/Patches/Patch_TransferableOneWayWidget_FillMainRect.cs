using System;
using CaravanSummary.Lists;
using HarmonyLib;
using RimWorld;
using UnityEngine;

namespace CaravanSummary.Patches;

[HarmonyPatch(typeof(TransferableOneWayWidget), "FillMainRect")]
public static class Patch_TransferableOneWayWidget_FillMainRect
{
    public static bool Prefix(TransferableOneWayWidget __instance, Rect mainRect, ref bool anythingChanged)
    {
        ListView? view = OpenForm.ViewOf(__instance);
        if (view == null) return true;
        try
        {
            anythingChanged = view.Draw(mainRect);
        }
        catch (Exception exception) when (Skin.Themed)
        {
            Skin.FallBack(exception);
            anythingChanged = false;
        }
        return false;
    }
}
