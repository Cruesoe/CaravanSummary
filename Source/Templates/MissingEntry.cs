namespace CaravanSummary.Templates;

// wanted is 0 for a person, who is either here or not
public readonly record struct MissingEntry(string label, int found, int wanted);
