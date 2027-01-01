using Verse;

namespace CaravanSummary;

public class SummaryRow
{
    public string Label = "";
    public string CountText = "";
    public string Tooltip = "";
    public Thing? Icon;
    public bool Rideable;

    public bool IsHeader;
    // The next two are set on headers only
    public string FoldKey = "";
    public string FoldedCountText = "";
    public bool Missing;
}
