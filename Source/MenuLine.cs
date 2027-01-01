using System;

namespace CaravanSummary;

public class MenuLine
{
    public string label = "";
    public string tip = "";
    public string icon = "";
    // Null for a line that can't be picked
    public Action? act;
}
