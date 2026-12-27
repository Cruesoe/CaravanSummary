using HarmonyLib;
using Verse;

namespace CaravanSummary
{
    public class CaravanSummaryMod : Mod
    {
        public CaravanSummaryMod(ModContentPack content) : base(content)
        {
            new Harmony("cruesoe.caravansummary").PatchAll(typeof(CaravanSummaryMod).Assembly);
        }
    }
}
