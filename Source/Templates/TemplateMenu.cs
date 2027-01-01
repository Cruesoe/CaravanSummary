using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;

namespace CaravanSummary.Templates;

public static class TemplateMenu
{
    private static List<CaravanTemplate> Templates => CaravanSummaryMod.Settings.templates;

    public static void Open(Dialog_FormCaravan dialog)
    {
        bool picked = TemplateCapture.AnyPicked(dialog.transferables);
        var lines = new List<MenuLine>
        {
            new MenuLine
            {
                label = Keyed.Get("CaravanSummary_TemplateSave"),
                tip = Keyed.Get(picked ? "CaravanSummary_TemplateSaveTip" : "CaravanSummary_TemplateNothing"),
                icon = "floppy-disk",
                act = picked ? () => TemplateStore.SaveNew(dialog) : null
            }
        };
        foreach (CaravanTemplate template in Templates)
        {
            lines.Add(new MenuLine
            {
                label = "CaravanSummary_TemplateLoad".Translate(template.name),
                tip = Contents(template) + "\n\n" + Keyed.Get("CaravanSummary_TemplateLoadTip"),
                icon = "path",
                act = () => TemplateLoader.Load(dialog, template)
            });
        }
        if (Templates.Count > 0)
        {
            lines.Add(new MenuLine
            {
                label = Keyed.Get("CaravanSummary_TemplateChange"),
                tip = Keyed.Get("CaravanSummary_TemplateChangeTip"),
                icon = "pencil-simple",
                act = () => OpenChange(dialog)
            });
        }
        Skin.Current.OpenMenu(Keyed.Get("CaravanSummary_Templates"), lines);
    }

    public static string Contents(CaravanTemplate template)
    {
        int people = TemplatePeople.Of(template).Count;
        string animals = template.animals.Select(entry => entry.count + " " + entry.label).ToCommaList();
        string items = template.items.Select(entry => entry.count + " " + entry.label).ToCommaList();
        var lines = new List<string>();
        if (Current.Game != null) lines.Add(people > 0 ? TemplatePeople.Of(template).Select(person => person.name).ToCommaList() : Keyed.Get("CaravanSummary_TemplateNoPeople"));
        if (animals.Length > 0) lines.Add(animals);
        if (items.Length > 0) lines.Add(items);
        return lines.Count > 0 ? string.Join("\n\n", lines) : Keyed.Get("CaravanSummary_TemplateNoPeople");
    }

    private static void OpenChange(Dialog_FormCaravan dialog)
    {
        List<MenuLine> lines = Templates.ConvertAll(template => new MenuLine
        {
            label = template.name,
            tip = Contents(template),
            icon = "path",
            act = () => OpenChange(dialog, template)
        });
        Skin.Current.OpenMenu(Keyed.Get("CaravanSummary_TemplateChange"), lines);
    }

    private static void OpenChange(Dialog_FormCaravan dialog, CaravanTemplate template)
    {
        bool picked = TemplateCapture.AnyPicked(dialog.transferables);
        Skin.Current.OpenMenu(template.name, new List<MenuLine>
        {
            new MenuLine
            {
                label = Keyed.Get("CaravanSummary_TemplateUpdate"),
                tip = Keyed.Get(picked ? "CaravanSummary_TemplateUpdateTip" : "CaravanSummary_TemplateNothing"),
                icon = "floppy-disk",
                act = picked ? () => TemplateStore.Update(template, dialog) : null
            },
            new MenuLine { label = Keyed.Get("CaravanSummary_TemplateRename"), icon = "pencil-simple", act = () => TemplateStore.Rename(template) },
            new MenuLine { label = Keyed.Get("CaravanSummary_TemplateDelete"), icon = "trash", act = () => TemplateStore.Delete(template) }
        });
    }
}
