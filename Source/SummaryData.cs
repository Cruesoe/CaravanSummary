using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RimWorld;
using RimWorld.Planet;
using Verse;

namespace CaravanSummary
{
    public static class SummaryData
    {
        private enum Section
        {
            People,
            Animals,
            Mechs,
            Entities,
            Vehicles,
            Others,
            FoodAndMedicine,
            Gear,
            Goods
        }

        private class Group
        {
            public string Label = "";
            public Thing? Icon;
            public int Order;
            public int Count;
            public float Value;
            public int PackAnimals;
            public int Rideable;
            public readonly Dictionary<string, int> Contents = new Dictionary<string, int>();
        }

        private static readonly Type? VehicleType = GenTypes.GetTypeInAnyAssembly("Vehicles.VehiclePawn");

        // Changes whenever a selected count does; allocates nothing, so it can run every frame
        public static int Checksum(List<TransferableOneWay> transferables)
        {
            unchecked
            {
                int hash = transferables.Count;
                for (int i = 0; i < transferables.Count; i++) hash = hash * 16777619 + transferables[i].CountToTransfer;
                return hash;
            }
        }

        public static List<SummaryRow> Build(List<TransferableOneWay> transferables, out float totalValue)
        {
            totalValue = 0f;
            var sections = new SortedDictionary<Section, Dictionary<object, Group>>();
            foreach (TransferableOneWay transferable in transferables)
            {
                if (!transferable.HasAnyThing || transferable.CountToTransfer <= 0) continue;
                if (transferable.AnyThing is Pawn)
                {
                    for (int i = 0; i < transferable.CountToTransfer && i < transferable.things.Count; i++)
                    {
                        AddPawn(sections, (Pawn)transferable.things[i]);
                    }
                }
                else
                {
                    totalValue += AddItem(sections, transferable);
                }
            }
            return sections.SelectMany(section => Rows(section.Key, section.Value.Values)).ToList();
        }

        // The same tests, in the same order, as CaravanUIUtility.AddPawnsSections
        private static void AddPawn(SortedDictionary<Section, Dictionary<object, Group>> sections, Pawn pawn)
        {
            Group group;
            if (VehicleType != null && VehicleType.IsInstanceOfType(pawn))
                group = GroupFor(sections, Section.Vehicles, pawn.def, pawn.def.LabelCap, pawn);
            else if (pawn.IsFreeNonSlaveColonist) group = PersonGroup(sections, pawn, 0, null);
            else if (pawn.IsSlave) group = PersonGroup(sections, pawn, 1, "CaravanSummary_Slave");
            else if (pawn.IsPrisoner) group = PersonGroup(sections, pawn, 2, "CaravanSummary_Prisoner");
            else if (pawn.Downed && CaravanUtility.ShouldAutoCapture(pawn, Faction.OfPlayer)) group = PersonGroup(sections, pawn, 3, "CaravanSummary_Capture");
            else if (pawn.IsAnimal) group = GroupFor(sections, Section.Animals, pawn.def, pawn.def.LabelCap, pawn);
            else if (pawn.IsColonyMech) group = GroupFor(sections, Section.Mechs, pawn.def, pawn.def.LabelCap, pawn);
            else if (pawn.IsColonySubhuman) group = GroupFor(sections, Section.Entities, pawn.mutant.Def, pawn.mutant.Def.LabelCap, pawn);
            else group = GroupFor(sections, Section.Others, pawn.def, pawn.def.LabelCap, pawn);

            Add(group, pawn.LabelShortCap, 1);
            if (!pawn.IsAnimal) return;
            if (pawn.RaceProps.packAnimal) group.PackAnimals++;
            if (pawn.IsCaravanRideable()) group.Rideable++;
        }

        private static Group PersonGroup(SortedDictionary<Section, Dictionary<object, Group>> sections, Pawn pawn, int order, string? statusKey)
        {
            string name = pawn.LabelShortCap;
            Group group = GroupFor(sections, Section.People, pawn, statusKey == null ? name : statusKey.Translate(name), pawn);
            group.Order = order;
            return group;
        }

        private static float AddItem(SortedDictionary<Section, Dictionary<object, Group>> sections, TransferableOneWay transferable)
        {
            Thing thing = transferable.AnyThing.GetInnerIfMinified();
            (Section section, int order) = Place(transferable.ThingDef, thing.def);
            Group group = GroupFor(sections, section, (thing.def, thing.Stuff), GenLabel.ThingLabel(thing.def, thing.Stuff).CapitalizeFirst(), thing);
            group.Order = order;
            // The game's lists show no value for untradeable things either
            float value = transferable.ThingDef.tradeability == Tradeability.None ? 0f : transferable.AnyThing.MarketValue * transferable.CountToTransfer;
            group.Value += value;
            Add(group, transferable.LabelCap, transferable.CountToTransfer);
            return value;
        }

        // Food, medicine and beds follow CaravanUIUtility.GetTransferableCategory
        private static (Section section, int order) Place(ThingDef def, ThingDef inner)
        {
            if (!def.thingCategories.NullOrEmpty() && def.thingCategories.Contains(ThingCategoryDefOf.Medicine)) return (Section.FoodAndMedicine, 1);
            if (def.IsIngestible && !def.IsDrug && !def.IsCorpse && (def.plant == null || !def.plant.IsTree)) return (Section.FoodAndMedicine, 0);
            if (inner.IsBed && inner.building.bed_caravansCanUse) return (Section.Gear, 0);
            if (inner.IsWithinCategory(ThingCategoryDefOf.Weapons)) return (Section.Gear, 1);
            if (inner.IsApparel) return (Section.Gear, 2);
            return (Section.Goods, inner == ThingDefOf.Silver ? 0 : 1);
        }

        private static Group GroupFor(SortedDictionary<Section, Dictionary<object, Group>> sections, Section section, object key, string label, Thing? icon)
        {
            if (!sections.TryGetValue(section, out Dictionary<object, Group>? groups)) sections[section] = groups = new Dictionary<object, Group>();
            if (!groups.TryGetValue(key, out Group? group)) groups[key] = group = new Group { Label = label, Icon = icon };
            return group;
        }

        private static void Add(Group group, string content, int count)
        {
            group.Count += count;
            group.Contents.TryGetValue(content, out int already);
            group.Contents[content] = already + count;
        }

        private static IEnumerable<SummaryRow> Rows(Section section, ICollection<Group> groups)
        {
            bool people = section == Section.People;
            yield return new SummaryRow { Label = Title(section), CountText = people ? groups.Count.ToStringCached() : "", IsHeader = true };
            IOrderedEnumerable<Group> ordered = groups.OrderBy(group => group.Order);
            ordered = section == Section.Goods ? ordered.ThenByDescending(group => group.Value) : ordered.ThenByDescending(group => group.Count);
            foreach (Group group in ordered.ThenBy(group => group.Label))
            {
                yield return new SummaryRow
                {
                    Label = group.PackAnimals > 0 ? "CaravanSummary_PackLabel".Translate(group.Label) : group.Label,
                    CountText = people ? "" : group.Count.ToStringCached(),
                    Tooltip = people ? group.Icon!.LabelCap : Tooltip(group),
                    Icon = group.Icon,
                    Rideable = group.Rideable > 0
                };
            }
        }

        private static string Tooltip(Group group)
        {
            var text = new StringBuilder(group.Label);
            text.AppendLine().AppendLine();
            foreach (KeyValuePair<string, int> content in group.Contents)
            {
                text.AppendLine(content.Value > 1 ? content.Key + " x" + content.Value : content.Key);
            }
            if (group.PackAnimals > 0 || group.Rideable > 0) text.AppendLine();
            if (group.PackAnimals > 0) text.AppendLine("CaravanSummary_PackAnimals".Translate(group.PackAnimals));
            if (group.Rideable > 0) text.AppendLine("CaravanSummary_Rideable".Translate(group.Rideable));
            if (group.Value > 0f) text.AppendLine().Append("MarketValueTip".Translate()).Append(": ").Append(group.Value.ToStringMoney());
            return text.ToString().TrimEnd();
        }

        private static string Title(Section section) => section switch
        {
            Section.People => "CaravanSummary_People".Translate(),
            Section.Animals => "AnimalsSection".Translate(),
            Section.Mechs => "MechsSection".Translate(),
            Section.Entities => "EntitiesSection".Translate(),
            Section.Vehicles => "CaravanSummary_Vehicles".Translate(),
            Section.FoodAndMedicine => "CaravanSummary_FoodAndMedicine".Translate(),
            Section.Gear => "CaravanSummary_Gear".Translate(),
            Section.Goods => "CaravanSummary_Goods".Translate(),
            _ => "CaravanSummary_Others".Translate()
        };
    }
}
