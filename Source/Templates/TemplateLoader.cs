using System;
using System.Collections.Generic;
using System.Linq;
using CaravanSummary.Lists;
using CaravanSummary.Patches;
using HarmonyLib;
using RimWorld;
using Verse;

namespace CaravanSummary.Templates;

public static class TemplateLoader
{
    private static readonly AccessTools.FieldRef<Dialog_FormCaravan, bool> AutoSupplies = AccessTools.FieldRefAccess<Dialog_FormCaravan, bool>("autoSelectTravelSupplies");
    private static readonly AccessTools.FieldRef<Dialog_FormCaravan, TransferableOneWayWidget> SuppliesList = AccessTools.FieldRefAccess<Dialog_FormCaravan, TransferableOneWayWidget>("travelSuppliesTransfer");
    private static readonly Action<Dialog_FormCaravan> Changed = AccessTools.MethodDelegate<Action<Dialog_FormCaravan>>(AccessTools.Method(typeof(Dialog_FormCaravan), "Notify_TransferablesChanged"));

    public static void Load(Dialog_FormCaravan dialog, CaravanTemplate template)
    {
        // While on, the game sets food, medicine and bedrolls back to 0 after every change
        AutoSupplies(dialog) = false;
        SuppliesList(dialog).readOnly = false;

        List<TransferableOneWay> rows = dialog.transferables.FindAll(row => row.HasAnyThing && row.Interactive && !SummaryData.IsVehicle(row.AnyThing));
        List<TransferableOneWay> people = rows.FindAll(row => row.AnyThing is Pawn { IsAnimal: false });
        List<TransferableOneWay> animals = rows.FindAll(row => row.AnyThing is Pawn { IsAnimal: true });
        List<TransferableOneWay> items = rows.FindAll(row => row.AnyThing is not Pawn);
        List<TemplatePerson> wanted = TemplatePeople.Of(template);
        // People already seated in a picked vehicle keep their place
        bool vehicles = dialog.transferables.Exists(row => row.HasAnyThing && row.CountToTransfer > 0 && SummaryData.IsVehicle(row.AnyThing));
        if (wanted.Count > 0 && !vehicles) people.ForEach(Clear);
        animals.ForEach(Clear);
        items.ForEach(Clear);

        var missing = new List<MissingEntry>();
        foreach (TemplatePerson person in wanted)
        {
            if (!Pick(people, person.thingId)) missing.Add(new MissingEntry(person.name, 0, 0));
        }
        foreach (TemplateEntry entry in template.animals)
        {
            Pick(entry, animals.Where(row => row.AnyThing.def.defName == entry.def).OrderByDescending(row => Health((Pawn)row.AnyThing)), missing);
        }
        foreach (TemplateEntry entry in template.items)
        {
            Pick(entry, items.Where(row => Matches(row, entry)).OrderBy(TicksToRot).ThenByDescending(Quality).ThenByDescending(Condition), missing);
        }

        Changed(dialog);
        OpenForm.SetMissing(dialog, template.name, missing);
        if (missing.Count > 0 && Patch_Dialog_FormCaravan_InitialSize.PanelWidth <= 0f)
        {
            Messages.Message("CaravanSummary_MissingMessage".Translate(template.name, missing.Select(Describe).ToCommaList()), MessageTypeDefOf.CautionInput, historical: false);
        }
    }

    public static string CountOf(MissingEntry entry) =>
        entry.wanted == 0 ? Keyed.Get("CaravanSummary_NotHere") : "CaravanSummary_FoundOf".Translate(entry.found, entry.wanted);

    private static string Describe(MissingEntry entry) => entry.label + " (" + CountOf(entry) + ")";

    private static void Clear(TransferableOneWay row) => row.AdjustTo(0);

    // A row takes its things from the front, so someone grouped with others is moved there
    private static bool Pick(List<TransferableOneWay> people, string thingId)
    {
        foreach (TransferableOneWay row in people)
        {
            int index = row.things.FindIndex(thing => thing.ThingID == thingId);
            if (index < 0) continue;
            int picked = row.CountToTransfer;
            if (index < picked) return true;
            (row.things[index], row.things[picked]) = (row.things[picked], row.things[index]);
            row.AdjustTo(picked + 1);
            return true;
        }
        return false;
    }

    private static void Pick(TemplateEntry entry, IEnumerable<TransferableOneWay> rows, List<MissingEntry> missing)
    {
        int left = entry.count;
        foreach (TransferableOneWay row in rows)
        {
            if (left <= 0) break;
            int take = Math.Min(left, row.MaxCount);
            row.AdjustTo(take);
            left -= take;
        }
        if (left > 0) missing.Add(new MissingEntry(entry.label, entry.count - left, entry.count));
    }

    private static bool Matches(TransferableOneWay row, TemplateEntry entry)
    {
        Thing item = row.AnyThing.GetInnerIfMinified();
        return item.def.defName == entry.def && (item.Stuff?.defName ?? "") == entry.stuff;
    }

    private static float Health(Pawn animal)
    {
        float health = animal.health.summaryHealth.SummaryHealthPercent;
        if (animal.health.hediffSet.AnyHediffMakesSickThought) health -= 1f;
        return animal.Downed ? health - 2f : health;
    }

    // Soonest first, with what has already gone off after everything else
    private static float TicksToRot(TransferableOneWay row)
    {
        float soonest = float.MaxValue / 2f;
        foreach (Thing thing in row.things)
        {
            CompRottable? rot = thing.TryGetComp<CompRottable>();
            if (rot == null) continue;
            if (rot.Stage != RotStage.Fresh) return float.MaxValue;
            soonest = Math.Min(soonest, rot.PropsRot.TicksToRotStart - rot.RotProgress);
        }
        return soonest;
    }

    private static int Quality(TransferableOneWay row) => row.AnyThing.GetInnerIfMinified().TryGetQuality(out QualityCategory quality) ? (int)quality : -1;

    private static float Condition(TransferableOneWay row)
    {
        Thing item = row.AnyThing.GetInnerIfMinified();
        float condition = item.def.useHitPoints ? (float)item.HitPoints / item.MaxHitPoints : 1f;
        return item is Apparel { WornByCorpse: true } ? condition - 1f : condition;
    }
}
