using HarmonyLib;
using Verse;

namespace CaravanSummary;

// Patched here rather than in the Mod constructor: TransferableOneWayWidget loads textures in its static fields
[StaticConstructorOnStartup]
public static class Startup
{
    // Caravan Item Selection Enhanced draws its own lists and keeps its own presets, so only the side panel is added beside them
    public static readonly bool ListsReplaced = ModsConfig.IsActive("Kopp.CaravanItemSelectionEnhanced");

    static Startup()
    {
        new Harmony(CaravanSummaryMod.Instance.Content.PackageId).PatchAll(typeof(Startup).Assembly);
    }
}
