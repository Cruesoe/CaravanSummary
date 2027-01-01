using System;
using System.Reflection;
using CaravanSummary;
using HarmonyLib;
using RimWorld;
using UIRethemed.Core;
using UnityEngine;
using Verse;

namespace CaravanSummaryUIRethemed;

// Draws the game's forming window with Core's widgets, keeping its size and layout.
internal static class FormWindow
{
    private const string LogPrefix = "[Caravan Summary] ";
    private const float Inset = 6f;
    private const float TitleBarHeight = 40f;
    // Moves the game's contents down so its travel figures, 35 below its top, clear the title bar
    private const float ContentTop = 15f;

    private static readonly Func<Dialog_FormCaravan, bool> ShowsCancel = AccessTools.MethodDelegate<Func<Dialog_FormCaravan, bool>>(AccessTools.PropertyGetter(typeof(Dialog_FormCaravan), "ShowCancelButton"));
    private static readonly AccessTools.FieldRef<Dialog_FormCaravan, bool> Reforming = AccessTools.FieldRefAccess<Dialog_FormCaravan, bool>("reform");

    // Lifetime of the open forming window
    private static Dialog_FormCaravan? open;
    private static Action? close;
    private static string title = "";
    private static float openedAt;

    private static bool drawing;

    public static bool On => drawing && Skin.Themed;

    public static void Apply()
    {
        // The window keeps the game's look beside Caravan Item Selection Enhanced, which draws its own contents
        if (Startup.ListsReplaced) return;
        var harmony = new Harmony(CaravanSummaryMod.Instance.Content.PackageId + ".uirethemed");
        Type dialog = typeof(Dialog_FormCaravan);
        Type list = typeof(TransferableOneWayWidget);
        Type shared = typeof(TransferableUIUtility);
        Patch(harmony, typeof(Window), "InnerWindowOnGUI", typeof(FormWindow), nameof(BackgroundPrefix));
        Swap(harmony, dialog, nameof(Window.DoWindowContents));
        Swap(harmony, dialog, "DoBottomButtons");
        Swap(harmony, dialog, nameof(Dialog_FormCaravan.DrawAutoSelectCheckbox));
        foreach (string cell in new[] { "DoRow", "DrawDaysUntilRot", "DrawItemNutrition", "DrawGrazeability", "DrawForagedFoodPerDay", "DrawNutritionEatenPerDay", "DrawMechEnergy", "DrawMarketValue", "DrawMass", "DrawEquippedWeapon" })
        {
            Swap(harmony, list, cell);
        }
        Swap(harmony, shared, nameof(TransferableUIUtility.DrawTransferableInfo));
        Swap(harmony, shared, "DoCountAdjustInterfaceInternal");
        Patch(harmony, shared, "DoCountAdjustInterfaceInternal", typeof(FormWidgets), nameof(FormWidgets.AmountPrefix));
        Patch(harmony, shared, nameof(TransferableUIUtility.DoTransferableSorters), typeof(FormHeader), nameof(FormHeader.SortersPrefix));
        Patch(harmony, shared, nameof(TransferableUIUtility.DoTransferableSearcher), typeof(FormHeader), nameof(FormHeader.SearcherPrefix));
        Patch(harmony, shared, nameof(TransferableUIUtility.DrawExtraInfo), typeof(FormHeader), nameof(FormHeader.FiguresPrefix));
        // Vehicle Framework draws the window's tabs itself
        Type? vehicles = GenTypes.GetTypeInAnyAssembly("Vehicles.Patch_FormCaravanDialog");
        if (vehicles != null) Swap(harmony, vehicles, "DrawTabList");
    }

    // Last, so other mods' changes to the game's own calls and figures are made first
    private static void Patch(Harmony harmony, Type type, string method, Type owner, string prefix)
    {
        if (Target(type, method) is { } target) harmony.Patch(target, prefix: new HarmonyMethod(owner, prefix) { priority = Priority.Last });
    }

    private static void Swap(Harmony harmony, Type type, string method)
    {
        if (Target(type, method) is { } target) harmony.Patch(target, transpiler: new HarmonyMethod(typeof(FormWidgets), nameof(FormWidgets.Swap)) { priority = Priority.Last });
    }

    private static MethodInfo? Target(Type type, string method)
    {
        MethodInfo? target = AccessTools.DeclaredMethod(type, method);
        if (target == null) Log.Warning(LogPrefix + type.Name + "." + method + " not found; that part of the forming window keeps the game's look.");
        return target;
    }

    public static Rect Begin(Dialog_FormCaravan dialog, Rect window)
    {
        if (open != dialog) Opened(dialog);
        Theme.BeginMod(CaravanSummaryMod.Instance);
        try
        {
            float age = ThemeMotion.On ? Time.realtimeSinceStartup - openedAt : float.MaxValue;
            Action? closes = dialog.transferables != null && ShowsCancel(dialog) ? close : null;
            CoreWidgets.TitleBar(new Rect(Inset, Inset, window.width - 2f * Inset, TitleBarHeight), CoreSkin.Icon("path"), title, age, closes, CaravanSummaryMod.Instance);
        }
        catch
        {
            Theme.EndMod();
            throw;
        }
        drawing = true;
        var room = new Rect(Inset, ContentTop, window.width - 2f * Inset, window.height - ContentTop - Inset);
        Widgets.BeginGroup(room);
        return room.AtZero();
    }

    private static void Opened(Dialog_FormCaravan dialog)
    {
        open = dialog;
        openedAt = Time.realtimeSinceStartup;
        title = Keyed.Get(Reforming(dialog) ? "ReformCaravan" : "FormCaravan");
        close = () => dialog.Close();
    }

    public static void End()
    {
        if (!drawing) return;
        drawing = false;
        Widgets.EndGroup();
        Theme.EndMod();
        Theme.Reset();
    }

    public static void Closed()
    {
        open = null;
        close = null;
        FormWidgets.Forget();
    }

    private static void BackgroundPrefix(Window __instance)
    {
        if (__instance.GetType() != typeof(Dialog_FormCaravan)) return;
        __instance.doWindowBackground = !Skin.Themed;
        if (!Skin.Themed) return;
        Theme.BeginMod(CaravanSummaryMod.Instance);
        try
        {
            Rounded.WindowBackground(__instance.windowRect.AtZero());
        }
        catch (Exception exception)
        {
            Skin.FallBack(exception);
        }
        finally
        {
            Theme.EndMod();
        }
    }
}
