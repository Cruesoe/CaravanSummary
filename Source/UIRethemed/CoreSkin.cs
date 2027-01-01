using System;
using System.Collections.Generic;
using CaravanSummary;
using RimWorld;
using UIRethemed.Core;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace CaravanSummaryUIRethemed;

[StaticConstructorOnStartup]
public class CoreSkin : Skin
{
    private const string Part = "Caravan Summary";
    private const float StarSize = 24f;

    // Session lifetime: icons by name, loaded on first use
    private static readonly Dictionary<string, Texture2D> Icons = new Dictionary<string, Texture2D>();

    static CoreSkin()
    {
        Failsafe.Label(Part, "CaravanSummary_WindowPart");
        FormWindow.Apply();
        Use(new CoreSkin());
        SettingsWindow.UseTheme(CaravanSummaryMod.Instance);
    }

    protected override bool Works => !Failsafe.Failed(Part);

    protected override void Failed(Exception cause)
    {
        Theme.CloseScrolls();
        Theme.Reset();
        Failsafe.Fail(Part, cause.ToString());
    }

    public override Color TextColor => Theme.TextBright;

    public override Color DimColor => Theme.TextDim;

    public override Color WarningColor => Theme.TextRed;

    public override float ScrollBarWidth => Theme.ScrollBarRoom;

    public override Rect BeginForm(Dialog_FormCaravan dialog, Rect window) => FormWindow.Begin(dialog, window);

    public override void EndForm() => FormWindow.End();

    public override void FormClosed() => FormWindow.Closed();

    public override void BeginScroll(Rect outRect, ref Vector2 scroll, float height) => Theme.BeginScroll(outRect, ref scroll, height);

    public override void EndScroll() => Theme.EndScroll();

    public override void PanelBack(Rect rect) => Rounded.FillBordered(rect, Theme.BG, Theme.BGLight);

    public override void RowBack(Rect rect, bool odd) => CoreWidgets.ListRow(rect, false, odd, Theme.HighlightGray);

    public override void Line(Rect rect) => Theme.Divider(rect.x, rect.y, rect.width);

    public override bool Heading(Rect rect, string text, string count, bool folded, bool canFold, bool warning)
    {
        rect.height -= 2f;
        float hover = CoreWidgets.GroupRow(rect, folded);
        Color color = warning ? Theme.TextRed : Color.Lerp(Theme.TextBright, Color.white, hover);
        var line = new Rect(rect.x + 26f, rect.y, rect.width - 34f, rect.height);
        Theme.Label(line, text, TextAnchor.MiddleLeft, color);
        if (count.Length > 0) Theme.Label(line, count, TextAnchor.MiddleRight, color);
        if (!canFold || !Widgets.ButtonInvisible(rect)) return false;
        (folded ? SoundDefOf.TabOpen : SoundDefOf.TabClose).PlayOneShotOnCamera();
        return true;
    }

    public override bool Star(Rect rect, bool on, string tip)
    {
        return CoreWidgets.IconButton(Theme.Centered(rect.center, StarSize), CoreWidgets.StarTex, "", tip, on, Theme.HighlightYellow);
    }

    public override bool Button(Rect rect, string icon, string label, string tip, bool enabled)
    {
        return CoreWidgets.Button(rect, label, Icon(icon), enabled: enabled, tip: tip);
    }

    public override void Tip(Rect rect, string tip) => CoreWidgets.Tip(rect, "", tip);

    public override void Empty(Rect rect, string text) => CoreWidgets.Empty(rect, text);

    public override void OpenMenu(string title, List<MenuLine> lines)
    {
        var section = new ChoiceSection();
        foreach (MenuLine line in lines)
        {
            section.items.Add(new ChoiceItem { label = line.label, tip = line.tip, icon = Icon(line.icon), action = line.act, enabled = line.act != null });
        }
        var sections = new List<ChoiceSection> { section };
        Failsafe.Later(() => Find.WindowStack.Add(new ChoiceMenu(title, Icon("path"), () => sections)));
    }

    public override void AskName(string title, string name, Action<string> accept)
    {
        Failsafe.Later(() => Find.WindowStack.Add(new CoreNameEntry(title, name, accept)));
    }

    public override void Confirm(string text, Action act) => Failsafe.Later(() => CoreWidgets.Confirm(text, act));

    public override void DrawSettings(Rect rect)
    {
        CoreSettingsPage.Draw(rect);
        SettingsCards.ThemeButton(rect, CaravanSummaryMod.Instance.SettingsCategory());
    }

    public static Texture2D Icon(string name)
    {
        if (!Icons.TryGetValue(name, out Texture2D? icon)) Icons[name] = icon = CoreWidgets.Icon(name);
        return icon;
    }
}
