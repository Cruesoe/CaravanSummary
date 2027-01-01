using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using CaravanSummary;
using HarmonyLib;
using RimWorld;
using UIRethemed.Core;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace CaravanSummaryUIRethemed;

// Stand-ins for the draw calls of the game's forming window. Each calls the original when that window isn't drawing themed.
[StaticConstructorOnStartup]
internal static class FormWidgets
{
    private const string TickGroup = "CaravanSummary";
    private const float TabsAbove = 32f;
    private const float TabHeight = 28f;
    private const float TabGap = 4f;
    private const float TickSize = 20f;
    private const int MaxAmountLength = 9;

    private static readonly Texture2D TradeArrow = ContentFinder<Texture2D>.Get("UI/Widgets/TradeArrow");

    private static readonly Dictionary<MethodInfo, MethodInfo> Swaps = new Dictionary<MethodInfo, MethodInfo>
    {
        [Of(typeof(Widgets), nameof(Widgets.Label), typeof(Rect), typeof(string))] = Own(nameof(Label)),
        [Of(typeof(Widgets), nameof(Widgets.Label), typeof(Rect), typeof(TaggedString))] = Own(nameof(LabelTagged)),
        [Of(typeof(Widgets), nameof(Widgets.Checkbox), typeof(Vector2), typeof(bool).MakeByRefType(), typeof(float), typeof(bool), typeof(bool), typeof(Texture2D), typeof(Texture2D))] = Own(nameof(Checkbox)),
        [Of(typeof(Widgets), nameof(Widgets.CheckboxLabeled))] = Own(nameof(CheckboxLabeled)),
        [Of(typeof(Widgets), nameof(Widgets.DrawMenuSection), typeof(Rect))] = Own(nameof(Section)),
        [Of(typeof(Widgets), nameof(Widgets.DrawLightHighlight), typeof(Rect))] = Own(nameof(LightHighlight)),
        [Of(typeof(Widgets), nameof(Widgets.DrawHighlight), typeof(Rect))] = Own(nameof(Highlight)),
        [Of(typeof(Widgets), nameof(Widgets.DrawHighlightIfMouseover), typeof(Rect))] = Own(nameof(HighlightIfMouseover)),
        [Of(typeof(Widgets), nameof(Widgets.ButtonText), typeof(Rect), typeof(string), typeof(bool), typeof(bool), typeof(bool), typeof(TextAnchor?))] = Own(nameof(Button)),
        [Of(typeof(Widgets), nameof(Widgets.TextFieldNumeric)).GetGenericMethodDefinition()] = Own(nameof(Amount)),
        [Of(typeof(GUI), nameof(GUI.DrawTexture), typeof(Rect), typeof(Texture))] = Own(nameof(Picture)),
        [typeof(TabDrawer).GetMethods().Single(m => m.Name == nameof(TabDrawer.DrawTabs) && m.GetParameters().Length == 3)] = Own(nameof(Tabs))
    };

    // Window lifetime: a name for each amount box, so only the one being typed in is focused
    private static readonly Dictionary<Transferable, string> AmountNames = new Dictionary<Transferable, string>();
    private static Transferable? amountOf;

    private static MethodInfo Of(Type type, string name, params Type[] parameters) => AccessTools.Method(type, name, parameters.Length == 0 ? null : parameters);

    private static MethodInfo Own(string name) => AccessTools.Method(typeof(FormWidgets), name);

    public static IEnumerable<CodeInstruction> Swap(IEnumerable<CodeInstruction> instructions, MethodBase original)
    {
        bool title = original.DeclaringType == typeof(Dialog_FormCaravan) && original.Name == nameof(Window.DoWindowContents);
        foreach (CodeInstruction code in instructions)
        {
            if (code.operand is MethodInfo called)
            {
                MethodInfo key = called.IsGenericMethod ? called.GetGenericMethodDefinition() : called;
                if (Swaps.TryGetValue(key, out MethodInfo? own))
                {
                    if (title && own.Name == nameof(Label)) own = Own(nameof(Title));
                    else if (title && own.Name == nameof(LabelTagged)) own = Own(nameof(TitleTagged));
                    code.operand = own.IsGenericMethodDefinition ? own.MakeGenericMethod(called.GetGenericArguments()) : own;
                }
            }
            yield return code;
        }
    }

    public static void Forget()
    {
        AmountNames.Clear();
        amountOf = null;
    }

    public static void AmountPrefix(Transferable trad)
    {
        if (FormWindow.On) amountOf = trad;
    }

    // The game's text colors in the theme's own
    public static Color Themed(Color color)
    {
        if (color == Color.white) return Theme.TextBright;
        if (color == Color.gray || color == TransferableUIUtility.ZeroCountColor) return Theme.TextDim;
        if (color == TransferableOneWayWidget.ItemMassColor) return Theme.TextDim;
        if (color == Color.green) return Theme.TextGreen;
        if (color == Color.yellow) return Theme.TextYellow;
        if (color == Color.red || color == ColorLibrary.RedReadable) return Theme.TextRed;
        return color;
    }

    // The window's title, which the title bar shows instead
    private static void Title(Rect rect, string text)
    {
        if (!FormWindow.On) Widgets.Label(rect, text);
    }

    private static void TitleTagged(Rect rect, TaggedString text)
    {
        if (!FormWindow.On) Widgets.Label(rect, text);
    }

    private static void Label(Rect rect, string text)
    {
        Color color = GUI.color;
        if (FormWindow.On) GUI.color = Themed(color);
        Widgets.Label(rect, text);
        GUI.color = color;
    }

    private static void LabelTagged(Rect rect, TaggedString text)
    {
        Color color = GUI.color;
        if (FormWindow.On) GUI.color = Themed(color);
        Widgets.Label(rect, text);
        GUI.color = color;
    }

    private static void Checkbox(Vector2 corner, ref bool on, float size, bool disabled, bool paintable, Texture2D texChecked, Texture2D texUnchecked)
    {
        if (!FormWindow.On)
        {
            Widgets.Checkbox(corner, ref on, size, disabled, paintable, texChecked, texUnchecked);
            return;
        }
        try
        {
            on = CoreWidgets.Tick(new Rect(corner.x, corner.y, size, size).ContractedBy(1f), TickGroup, on, Theme.HighlightGreen, !disabled) ?? on;
        }
        catch (Exception exception)
        {
            Skin.FallBack(exception);
        }
    }

    private static void CheckboxLabeled(Rect rect, string label, ref bool on, bool disabled, Texture2D texChecked, Texture2D texUnchecked, bool nearText, bool paintable)
    {
        if (!FormWindow.On)
        {
            Widgets.CheckboxLabeled(rect, label, ref on, disabled, texChecked, texUnchecked, nearText, paintable);
            return;
        }
        try
        {
            if (nearText) rect.width = Mathf.Min(rect.width, CoreWidgets.Width(label) + TickSize + 12f);
            float hover = ThemeMotion.Hover(rect, 61521, !disabled && Mouse.IsOver(rect));
            CoreWidgets.TickFace(new Rect(rect.xMax - TickSize, Mathf.Round(rect.center.y - TickSize / 2f), TickSize, TickSize), on, Theme.HighlightGreen, hover, !disabled);
            Theme.Label(new Rect(rect.x, rect.y, rect.width - TickSize - 8f, rect.height), label, TextAnchor.MiddleLeft, disabled ? Theme.TextDim : Color.Lerp(Theme.TextBright, Color.white, hover));
            if (disabled || !Widgets.ButtonInvisible(rect)) return;
            on = !on;
            (on ? SoundDefOf.Checkbox_TurnedOn : SoundDefOf.Checkbox_TurnedOff).PlayOneShotOnCamera();
        }
        catch (Exception exception)
        {
            Skin.FallBack(exception);
        }
    }

    private static void Section(Rect rect)
    {
        if (FormWindow.On) Skin.Current.PanelBack(rect);
        else Widgets.DrawMenuSection(rect);
    }

    private static void LightHighlight(Rect rect)
    {
        if (FormWindow.On) Rounded.Fill(rect, CoreWidgets.ListRowDark);
        else Widgets.DrawLightHighlight(rect);
    }

    private static void Highlight(Rect rect)
    {
        if (FormWindow.On) Rounded.Fill(rect, new Color(1f, 1f, 1f, 0.06f));
        else Widgets.DrawHighlight(rect);
    }

    private static void HighlightIfMouseover(Rect rect)
    {
        if (!FormWindow.On) Widgets.DrawHighlightIfMouseover(rect);
        else if (Mouse.IsOver(rect)) Highlight(rect);
    }

    // The amount box is lit instead of crossed by the game's arrow
    private static void Picture(Rect rect, Texture image)
    {
        if (!FormWindow.On || image != TradeArrow) GUI.DrawTexture(rect, image);
    }

    private static TabRecord? Tabs<T>(Rect section, List<T> tabs, float maxTabWidth) where T : TabRecord
    {
        if (!FormWindow.On) return TabDrawer.DrawTabs(section, tabs, maxTabWidth);
        T? picked = null;
        try
        {
            float width = Mathf.Min(maxTabWidth, (section.width - TabGap * (tabs.Count - 1)) / tabs.Count);
            for (int i = 0; i < tabs.Count; i++)
            {
                var rect = new Rect(Mathf.Round(section.x + i * (width + TabGap)), section.y - TabsAbove, Mathf.Floor(width), TabHeight);
                bool selected = tabs[i].Selected;
                if (CoreWidgets.Button(rect, tabs[i].label, accent: selected ? Theme.HighlightGreen : null, on: selected) && !selected) picked = tabs[i];
            }
        }
        catch (Exception exception)
        {
            Skin.FallBack(exception);
        }
        picked?.clickedAction?.Invoke();
        return picked;
    }

    private static bool Button(Rect rect, string label, bool drawBackground, bool doMouseoverSound, bool active, TextAnchor? anchor)
    {
        if (!FormWindow.On) return Widgets.ButtonText(rect, label, drawBackground, doMouseoverSound, active, anchor);
        try
        {
            bool send = label == Keyed.Get("Send");
            return CoreWidgets.Button(rect.ContractedBy(1f), label, IconOf(label, send), send ? Theme.HighlightGreen : null, active, raised: send);
        }
        catch (Exception exception)
        {
            Skin.FallBack(exception);
            return false;
        }
    }

    private static Texture2D? IconOf(string label, bool send)
    {
        if (send) return CoreWidgets.CheckTex;
        if (label == Keyed.Get("CancelButton")) return CoreWidgets.CloseTex;
        if (label == Keyed.Get("ResetButton")) return CoreWidgets.ResetTex;
        return label == Keyed.Get("ChangeRouteButton") ? CoreSkin.Icon("compass") : null;
    }

    private static void Amount<T>(Rect rect, ref T value, ref string buffer, float min, float max) where T : struct
    {
        if (!FormWindow.On || amountOf == null || value is not int amount)
        {
            Widgets.TextFieldNumeric(rect, ref value, ref buffer, min, max);
            return;
        }
        try
        {
            if (!AmountNames.TryGetValue(amountOf, out string? name)) AmountNames[amountOf] = name = "CaravanSummary_Amount" + AmountNames.Count;
            // The room the game leaves for its arrow
            var box = new Rect(rect.x - 13f, rect.y, rect.width + 26f, rect.height);
            string text = buffer ?? amount.ToStringCached();
            if (SearchField.TextBox(box, ref text, name, "", MaxAmountLength, TextAnchor.MiddleCenter) && text.All(char.IsAsciiDigit))
            {
                buffer = text;
                if (text.Length > 0)
                {
                    amount = Mathf.RoundToInt(Mathf.Clamp(int.Parse(text), min, max));
                    value = (T)(object)amount;
                    buffer = amount.ToStringCached();
                }
            }
            if (amount > 0) Rounded.Border(box, Theme.HighlightGreen);
        }
        catch (Exception exception)
        {
            Skin.FallBack(exception);
        }
    }
}
