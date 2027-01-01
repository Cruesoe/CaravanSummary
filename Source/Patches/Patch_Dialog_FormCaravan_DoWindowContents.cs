using System;
using CaravanSummary.Lists;
using CaravanSummary.Templates;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace CaravanSummary.Patches;

[HarmonyPatch(typeof(Dialog_FormCaravan), nameof(Dialog_FormCaravan.DoWindowContents))]
public static class Patch_Dialog_FormCaravan_DoWindowContents
{
    // skin is null when the window isn't ours to change
    public struct Layout
    {
        public Skin? skin;
        public Rect lists;
        public Rect panel;
    }

    [HarmonyPriority(Priority.First)]
    public static void Prefix(Dialog_FormCaravan __instance, ref Rect inRect, out Layout __state)
    {
        __state = default;
        if (__instance.GetType() != typeof(Dialog_FormCaravan)) return;
        Skin skin = Skin.Form;
        try
        {
            inRect = skin.BeginForm(__instance, inRect);
        }
        catch (Exception exception) when (Skin.Themed)
        {
            Skin.FallBack(exception);
            skin = Skin.Form;
        }
        OpenForm.Begin(__instance);
        float width = Patch_Dialog_FormCaravan_InitialSize.PanelWidth;
        __state.skin = skin;
        __state.panel = inRect.RightPartPixels(width);
        inRect.width -= width;
        __state.lists = inRect;
    }

    public static void Postfix(Dialog_FormCaravan __instance, Layout __state)
    {
        if (__state.skin == null || __instance.transferables == null) return;
        try
        {
            TemplateButton.Draw(__state.lists, __instance);
            if (__state.panel.width > 0f) SummaryPanel.Draw(__state.panel, __instance.transferables);
        }
        catch (Exception exception) when (Skin.Themed)
        {
            Skin.FallBack(exception);
        }
    }

    public static void Finalizer(Layout __state)
    {
        if (__state.skin == null) return;
        OpenForm.End();
        __state.skin.EndForm();
    }
}
