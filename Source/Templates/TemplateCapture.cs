using System.Collections.Generic;
using RimWorld;
using Verse;

namespace CaravanSummary.Templates;

public static class TemplateCapture
{
    public static bool AnyPicked(List<TransferableOneWay> transferables) =>
        transferables.Exists(row => row.HasAnyThing && row.CountToTransfer > 0 && !SummaryData.IsVehicle(row.AnyThing));

    // Replaces what the template holds with what is picked. Vehicles are left out.
    public static void Fill(CaravanTemplate template, List<TransferableOneWay> transferables)
    {
        var people = new List<TemplatePerson>();
        template.animals.Clear();
        template.items.Clear();
        foreach (TransferableOneWay row in transferables)
        {
            if (!row.HasAnyThing || row.CountToTransfer <= 0 || SummaryData.IsVehicle(row.AnyThing)) continue;
            if (row.AnyThing is not Pawn pawn)
            {
                Thing item = row.AnyThing.GetInnerIfMinified();
                Add(template.items, item.def, item.Stuff, row.CountToTransfer);
            }
            else if (pawn.IsAnimal)
            {
                Add(template.animals, pawn.def, null, row.CountToTransfer);
            }
            else
            {
                for (int i = 0; i < row.CountToTransfer && i < row.things.Count; i++) people.Add(new TemplatePerson(row.things[i].ThingID, ((Pawn)row.things[i]).LabelShortCap));
            }
        }
        TemplatePeople.Set(template, people);
    }

    private static void Add(List<TemplateEntry> entries, ThingDef def, ThingDef? stuff, int count)
    {
        string stuffName = stuff?.defName ?? "";
        TemplateEntry? entry = entries.Find(other => other.def == def.defName && other.stuff == stuffName);
        if (entry == null)
        {
            entry = new TemplateEntry { def = def.defName, stuff = stuffName, label = GenLabel.ThingLabel(def, stuff).CapitalizeFirst() };
            entries.Add(entry);
        }
        entry.count += count;
    }
}
