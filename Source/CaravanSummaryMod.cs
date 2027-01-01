using System;
using CaravanSummary.Settings;
using UnityEngine;
using Verse;

namespace CaravanSummary;

public class CaravanSummaryMod : Mod
{
    public static CaravanSummaryMod Instance { get; private set; } = null!;
    public static CaravanSummarySettings Settings { get; private set; } = null!;

    public CaravanSummaryMod(ModContentPack content) : base(content)
    {
        Instance = this;
        Settings = GetSettings<CaravanSummarySettings>();
    }

    public override string SettingsCategory() => Content.Name;

    public override void DoSettingsWindowContents(Rect inRect)
    {
        try
        {
            Skin.Current.DrawSettings(inRect);
        }
        catch (Exception exception) when (Skin.Themed)
        {
            Skin.FallBack(exception);
        }
    }
}
