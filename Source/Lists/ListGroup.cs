using System.Collections.Generic;
using RimWorld;
using Verse;

namespace CaravanSummary.Lists;

public class ListGroup
{
    public readonly string key;
    public readonly List<TransferableOneWay> rows = new List<TransferableOneWay>();

    private readonly string title;
    private readonly bool countPawns;
    private int total = -1;
    private int headingPicked = -1;
    private string heading = "";

    public ListGroup(string key, string title, bool countPawns)
    {
        this.key = key;
        this.title = title;
        this.countPawns = countPawns;
    }

    public string Heading(bool folded)
    {
        if (total < 0) total = Total();
        int picked = folded ? Picked() : 0;
        if (picked != headingPicked)
        {
            headingPicked = picked;
            heading = picked > 0 ? "CaravanSummary_HeadingPicked".Translate(title, picked, total) : "CaravanSummary_Heading".Translate(title, total);
        }
        return heading;
    }

    private int Total()
    {
        if (!countPawns) return rows.Count;
        int count = 0;
        foreach (TransferableOneWay row in rows) count += row.MaxCount;
        return count;
    }

    private int Picked()
    {
        int count = 0;
        for (int i = 0; i < rows.Count; i++)
        {
            int picked = rows[i].CountToTransfer;
            if (picked > 0) count += countPawns ? picked : 1;
        }
        return count;
    }
}
