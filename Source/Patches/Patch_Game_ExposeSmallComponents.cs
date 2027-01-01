using CaravanSummary.Templates;
using HarmonyLib;
using Verse;

namespace CaravanSummary.Patches;

[HarmonyPatch(typeof(Game), "ExposeSmallComponents")]
public static class Patch_Game_ExposeSmallComponents
{
    public static void Postfix() => TemplatePeople.ExposeData();
}
