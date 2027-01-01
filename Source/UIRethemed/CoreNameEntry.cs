using System;
using CaravanSummary;
using CaravanSummary.Templates;
using UIRethemed.Core;
using UnityEngine;
using Verse;

namespace CaravanSummaryUIRethemed;

public class CoreNameEntry : Dialog_NameEntry
{
    private const float Inset = 6f;
    private const float Pad = 12f;
    private const float TitleHeight = 40f;

    private readonly Action close;
    private float openedAt;

    public CoreNameEntry(string title, string name, Action<string> accept) : base(title, name, accept)
    {
        doWindowBackground = false;
        close = () => Close();
    }

    public override Vector2 InitialSize => new Vector2(380f, 152f);

    protected override float Margin => 0f;

    public override void PostOpen()
    {
        base.PostOpen();
        openedAt = Time.realtimeSinceStartup;
    }

    public override void DoWindowContents(Rect inRect)
    {
        Theme.BeginMod(CaravanSummaryMod.Instance);
        try
        {
            Rounded.WindowBackground(inRect);
            float age = ThemeMotion.On ? Time.realtimeSinceStartup - openedAt : float.MaxValue;
            CoreWidgets.TitleBar(new Rect(Inset, Inset, inRect.width - 2f * Inset, TitleHeight), CoreSkin.Icon("path"), title, age, close);
            SearchField.TextBox(new Rect(Pad, Inset + TitleHeight + 12f, inRect.width - 2f * Pad, 30f), ref name, ControlName, "", MaxNameLength);
            FocusOnce();
            float width = (inRect.width - 3f * Pad) / 2f;
            var cancel = new Rect(Pad, inRect.yMax - Pad - 32f, width, 32f);
            if (CoreWidgets.Button(cancel, Keyed.Get("Cancel"), CoreWidgets.CloseTex)) Close();
            var ok = new Rect(cancel.xMax + Pad, cancel.y, width, 32f);
            if (CoreWidgets.Button(ok, Keyed.Get("OK"), CoreWidgets.CheckTex, Theme.HighlightGreen, Valid, Valid ? null : Keyed.Get("CaravanSummary_NameNeeded"), raised: true)) OnAcceptKeyPressed();
        }
        finally
        {
            Theme.EndMod();
            Theme.Reset();
        }
    }
}
