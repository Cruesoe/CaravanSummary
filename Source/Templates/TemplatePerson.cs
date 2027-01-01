namespace CaravanSummary.Templates;

// thingId is Thing.ThingID, unique within a save
public readonly record struct TemplatePerson(string thingId, string name);
