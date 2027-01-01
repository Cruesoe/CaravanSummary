using System;
using System.Collections.Generic;
using CaravanSummary.Settings;
using CaravanSummary.Templates;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace CaravanSummary;

// The vanilla look; the UI Rethemed add-on replaces it with its own
[StaticConstructorOnStartup]
public class Skin
{
    private const float FoldIconSize = 18f;
    private const float StarSize = 18f;

    private static readonly Texture2D StarTex = ContentFinder<Texture2D>.Get("CaravanSummary/Star");
    private static readonly Color StarOn = new Color(1f, 0.82f, 0.3f);
    private static readonly Color StarOff = new Color(1f, 1f, 1f, 0.22f);
    private static readonly Skin Vanilla = new Skin();

    private static Skin? themed;

    public static Skin Current => themed is { Works: true } ? themed : Vanilla;

    public static bool Themed => Current != Vanilla;

    public static void Use(Skin skin) => themed = skin;

    // For the forming window, whose contents keep the game's look beside a mod that draws its own
    public static Skin Form => Startup.ListsReplaced ? Vanilla : Current;

    public static void FallBack(Exception cause)
    {
        if (!Themed) return;
        Skin failed = Current;
        failed.Failed(cause);
        if (failed.Works) themed = null;
    }

    // False from a failure on
    protected virtual bool Works => true;

    protected virtual void Failed(Exception cause)
    {
    }

    public virtual Color TextColor => Color.white;

    public virtual Color DimColor => Color.gray;

    public virtual Color WarningColor => ColorLibrary.RedReadable;

    public virtual float ScrollBarWidth => 16f;

    // Returns the room left for the window's contents, in the coordinates they are then drawn in. EndForm always follows.
    public virtual Rect BeginForm(Dialog_FormCaravan dialog, Rect window) => window;

    public virtual void EndForm()
    {
    }

    public virtual void FormClosed()
    {
    }

    public virtual void BeginScroll(Rect outRect, ref Vector2 scroll, float height)
    {
        Widgets.BeginScrollView(outRect, ref scroll, new Rect(0f, 0f, outRect.width - ScrollBarWidth, height));
    }

    public virtual void EndScroll() => Widgets.EndScrollView();

    public virtual void PanelBack(Rect rect) => Widgets.DrawMenuSection(rect);

    public virtual void RowBack(Rect rect, bool odd)
    {
        if (odd) Widgets.DrawLightHighlight(rect);
        Widgets.DrawHighlightIfMouseover(rect);
    }

    public virtual void Line(Rect rect)
    {
        GUI.color = Widgets.SeparatorLineColor;
        Widgets.DrawLineHorizontal(rect.x, rect.y, rect.width);
        GUI.color = Color.white;
    }

    // Returns true when clicked
    public virtual bool Heading(Rect rect, string text, string count, bool folded, bool canFold, bool warning)
    {
        float middle = rect.y + (rect.height - 2f) / 2f;
        Color color = warning ? WarningColor : Widgets.SeparatorLabelColor;
        GUI.color = color;
        if (canFold) GUI.DrawTexture(new Rect(rect.x, middle - FoldIconSize / 2f, FoldIconSize, FoldIconSize), folded ? TexButton.Reveal : TexButton.Collapse);
        GUI.color = Color.white;
        var line = new Rect(rect.x + FoldIconSize + 4f, rect.y, rect.width - FoldIconSize - 10f, rect.height - 2f);
        Label(line, text, TextAnchor.MiddleLeft, color);
        if (count.Length > 0) Label(line, count, TextAnchor.MiddleRight, color);
        Line(new Rect(rect.x, rect.yMax - 2f, rect.width, 1f));
        if (!canFold) return false;
        Widgets.DrawHighlightIfMouseover(rect);
        if (!Widgets.ButtonInvisible(rect)) return false;
        (folded ? SoundDefOf.TabOpen : SoundDefOf.TabClose).PlayOneShotOnCamera();
        return true;
    }

    // Returns true when clicked
    public virtual bool Star(Rect rect, bool on, string tip)
    {
        TooltipHandler.TipRegion(rect, tip);
        var icon = new Rect(rect.center.x - StarSize / 2f, rect.center.y - StarSize / 2f, StarSize, StarSize);
        return Widgets.ButtonImage(icon, StarTex, on ? StarOn : StarOff, Color.white);
    }

    public virtual bool Button(Rect rect, string icon, string label, string tip, bool enabled)
    {
        TooltipHandler.TipRegion(rect, tip);
        if (enabled) return Widgets.ButtonText(rect, label);
        Widgets.ButtonText(rect, label, true, false, Widgets.InactiveColor, false);
        return false;
    }

    public virtual void Tip(Rect rect, string tip) => TooltipHandler.TipRegion(rect, tip);

    public virtual void Empty(Rect rect, string text) => Label(rect, text, TextAnchor.UpperCenter, DimColor);

    public virtual void OpenMenu(string title, List<MenuLine> lines)
    {
        Find.WindowStack.Add(new FloatMenu(lines.ConvertAll(line => new FloatMenuOption(line.label, line.act) { tooltip = line.tip }), title));
    }

    public virtual void AskName(string title, string name, Action<string> accept) => Find.WindowStack.Add(new Dialog_NameEntry(title, name, accept));

    public virtual void Confirm(string text, Action act) => Find.WindowStack.Add(Dialog_MessageBox.CreateConfirmation(text, act, destructive: true));

    public virtual void DrawSettings(Rect rect) => SettingsPage.Draw(rect);

    public static void Label(Rect rect, string text, TextAnchor anchor, Color color, GameFont font = GameFont.Small)
    {
        Text.Font = font;
        Text.Anchor = anchor;
        GUI.color = color;
        Widgets.Label(rect, text);
        GUI.color = Color.white;
        Text.Anchor = TextAnchor.UpperLeft;
        Text.Font = GameFont.Small;
    }
}
