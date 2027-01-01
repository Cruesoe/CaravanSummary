namespace CaravanSummary.Settings;

public class SettingsRow<T>
{
    public readonly T item;
    public readonly string label;
    public readonly string tip;

    public SettingsRow(T item, string label, string tip)
    {
        this.item = item;
        this.label = label;
        this.tip = tip;
    }
}
