using System;
using UnityEngine;
using Verse;

namespace CaravanSummary.Templates;

public class Dialog_NameEntry : Window
{
    protected const int MaxNameLength = 40;
    protected const string ControlName = "CaravanSummary_NameEntry";

    protected readonly string title;
    protected string name;

    private readonly Action<string> accept;
    private bool focused;

    public Dialog_NameEntry(string title, string name, Action<string> accept)
    {
        this.title = title;
        this.name = name;
        this.accept = accept;
        closeOnClickedOutside = true;
        absorbInputAroundWindow = true;
    }

    public override Vector2 InitialSize => new Vector2(360f, 160f);

    protected bool Valid => !name.Trim().NullOrEmpty();

    public override void DoWindowContents(Rect inRect)
    {
        Text.Font = GameFont.Small;
        Widgets.Label(new Rect(inRect.x, inRect.y, inRect.width, 26f), title);
        GUI.SetNextControlName(ControlName);
        name = Widgets.TextField(new Rect(inRect.x, inRect.y + 30f, inRect.width, 30f), name, MaxNameLength);
        FocusOnce();
        Rect buttons = inRect.BottomPartPixels(32f);
        if (Widgets.ButtonText(buttons.LeftHalf().ContractedBy(4f, 0f), Keyed.Get("Cancel"))) Close();
        Rect ok = buttons.RightHalf().ContractedBy(4f, 0f);
        if (!Valid) TooltipHandler.TipRegion(ok, Keyed.Get("CaravanSummary_NameNeeded"));
        if (Widgets.ButtonText(ok, Keyed.Get("OK"), active: Valid) && Valid) OnAcceptKeyPressed();
    }

    public override void OnAcceptKeyPressed()
    {
        if (!Valid) return;
        Close();
        accept(name.Trim());
    }

    protected void FocusOnce()
    {
        if (focused) return;
        UI.FocusControl(ControlName, this);
        focused = true;
    }
}
