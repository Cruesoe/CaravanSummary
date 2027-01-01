using System.Collections.Generic;
using CaravanSummary.Settings;
using CaravanSummary.Templates;
using HarmonyLib;
using RimWorld;
using Verse;

namespace CaravanSummary.Lists;

// The forming window that is open. Emptied when it closes; what a template couldn't load is kept while the route is chosen.
public static class OpenForm
{
    private static readonly AccessTools.FieldRef<Dialog_FormCaravan, TransferableOneWayWidget> Pawns = AccessTools.FieldRefAccess<Dialog_FormCaravan, TransferableOneWayWidget>("pawnsTransfer");
    private static readonly AccessTools.FieldRef<Dialog_FormCaravan, TransferableOneWayWidget> Items = AccessTools.FieldRefAccess<Dialog_FormCaravan, TransferableOneWayWidget>("itemsTransfer");
    private static readonly AccessTools.FieldRef<Dialog_FormCaravan, TransferableOneWayWidget> Supplies = AccessTools.FieldRefAccess<Dialog_FormCaravan, TransferableOneWayWidget>("travelSuppliesTransfer");

    private static ListView? pawns;
    private static ListView? items;
    private static ListView? supplies;
    private static bool drawing;
    private static System.WeakReference<Dialog_FormCaravan>? missingFor;
    private static List<TransferableOneWay>? missingFrom;

    public static List<MissingEntry> Missing { get; private set; } = new List<MissingEntry>();

    public static string MissingTitle { get; private set; } = "";

    // Changes with every template loaded, and when its missing things are forgotten
    public static int MissingVersion { get; private set; }

    public static void Begin(Dialog_FormCaravan dialog)
    {
        drawing = true;
        Match(ref pawns, Pawns(dialog), ListKind.Pawns);
        Match(ref items, Items(dialog), ListKind.Items);
        Match(ref supplies, Supplies(dialog), ListKind.Supplies);
        // The window's Reset button makes a new list
        if (Missing.Count > 0 && (!IsMissingFrom(dialog) || missingFrom != null && missingFrom != dialog.transferables)) ForgetMissing();
        missingFrom = dialog.transferables;
    }

    public static void End() => drawing = false;

    public static ListView? ViewOf(TransferableOneWayWidget widget)
    {
        if (!drawing || Startup.ListsReplaced) return null;
        if (pawns?.widget == widget) return pawns;
        if (items?.widget == widget) return items;
        return supplies?.widget == widget ? supplies : null;
    }

    public static void SetMissing(Dialog_FormCaravan dialog, string template, List<MissingEntry> missing)
    {
        Missing = missing;
        MissingTitle = "CaravanSummary_Missing".Translate(template);
        MissingVersion++;
        missingFor = new System.WeakReference<Dialog_FormCaravan>(dialog);
        missingFrom = dialog.transferables;
    }

    public static void Close(Dialog_FormCaravan dialog)
    {
        drawing = false;
        pawns = items = supplies = null;
        missingFrom = null;
        if (!dialog.choosingRoute) ForgetMissing();
        ListMemory.Save();
    }

    private static bool IsMissingFrom(Dialog_FormCaravan dialog) => missingFor != null && missingFor.TryGetTarget(out Dialog_FormCaravan? target) && target == dialog;

    private static void ForgetMissing()
    {
        if (Missing.Count == 0) return;
        Missing = new List<MissingEntry>();
        MissingVersion++;
    }

    private static void Match(ref ListView? view, TransferableOneWayWidget? widget, ListKind kind)
    {
        if (view?.widget == widget) return;
        view = widget == null ? null : new ListView(widget, kind);
    }
}
