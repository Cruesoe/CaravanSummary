using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace CaravanSummary.Templates;

// Everything that changes the saved templates, each written to the mod settings at once
public static class TemplateStore
{
    // Changes with every template added, changed or deleted
    public static int Version { get; private set; }

    private static List<CaravanTemplate> Templates => CaravanSummaryMod.Settings.templates;

    public static void SaveNew(Dialog_FormCaravan dialog)
    {
        AskFreeName(Keyed.Get("CaravanSummary_TemplateName"), "", null, name =>
        {
            var template = new CaravanTemplate { id = Guid.NewGuid().ToString("N"), name = name };
            TemplateCapture.Fill(template, dialog.transferables);
            Templates.Add(template);
            Save();
        });
    }

    public static void Update(CaravanTemplate template, Dialog_FormCaravan dialog)
    {
        Skin.Current.Confirm("CaravanSummary_TemplateUpdateConfirm".Translate(template.name), () =>
        {
            TemplateCapture.Fill(template, dialog.transferables);
            Save();
        });
    }

    public static void Rename(CaravanTemplate template)
    {
        AskFreeName(Keyed.Get("CaravanSummary_TemplateRename"), template.name, template, name =>
        {
            template.name = name;
            Save();
        });
    }

    public static void Delete(CaravanTemplate template)
    {
        Skin.Current.Confirm("CaravanSummary_TemplateDeleteConfirm".Translate(template.name), () =>
        {
            Remove(template);
            Save();
        });
    }

    // Offers to replace another template that already has the name
    private static void AskFreeName(string title, string name, CaravanTemplate? self, Action<string> accept)
    {
        Skin.Current.AskName(title, name, chosen =>
        {
            CaravanTemplate? taken = Templates.Find(template => template != self && template.name.EqualsIgnoreCase(chosen));
            if (taken == null)
            {
                accept(chosen);
                return;
            }
            Skin.Current.Confirm("CaravanSummary_TemplateReplaceConfirm".Translate(taken.name), () =>
            {
                Remove(taken);
                accept(chosen);
            });
        });
    }

    private static void Remove(CaravanTemplate template)
    {
        Templates.Remove(template);
        TemplatePeople.Forget(template);
    }

    private static void Save()
    {
        Templates.SortBy(template => template.name);
        Version++;
        CaravanSummaryMod.Instance.WriteSettings();
    }
}
