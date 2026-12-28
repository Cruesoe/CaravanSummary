using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace CaravanSummary
{
    [StaticConstructorOnStartup]
    public static class SummaryPanel
    {
        // The game's own lists start this far down the window, below its title, travel figures and tabs
        private const float ListTop = 119f;
        private const float Gap = 10f;
        private const float Padding = 12f;
        private const float TitleHeight = 32f;
        private const float HeaderHeight = 34f;
        private const float RowHeight = 30f;
        private const float IconSize = 26f;
        private const float MarkSize = 24f;
        private const float CountWidth = 56f;
        private const float FooterHeight = 38f;
        private const float ScrollBarWidth = 16f;

        private static readonly Texture2D RideableTex = ContentFinder<Texture2D>.Get("UI/Icons/Animal/Rideable");

        // Window lifetime: cleared when the forming window closes, rebuilt when its list or counts change
        private static List<TransferableOneWay>? source;
        private static int checksum;
        private static List<SummaryRow> rows = new List<SummaryRow>();
        private static readonly Dictionary<string, string> truncated = new Dictionary<string, string>();
        private static string title = "";
        private static string emptyText = "";
        private static string totalLabel = "";
        private static string totalText = "";
        private static float totalWidth;
        private static float contentHeight;
        private static Vector2 scroll;

        public static void Clear()
        {
            source = null;
            rows = new List<SummaryRow>();
            truncated.Clear();
            scroll = Vector2.zero;
        }

        public static void Draw(Rect strip, List<TransferableOneWay>? transferables)
        {
            if (transferables == null) return;
            Refresh(transferables);

            Rect panel = strip;
            panel.yMin += ListTop;
            panel.xMin += Gap;
            Widgets.DrawMenuSection(panel);
            Text.Font = GameFont.Medium;
            Text.Anchor = TextAnchor.MiddleLeft;
            Widgets.Label(new Rect(panel.x + 2f, panel.y - TitleHeight, panel.width, TitleHeight), title);
            Text.Font = GameFont.Small;

            Rect inner = panel.ContractedBy(Padding);
            Rect footer = inner.BottomPartPixels(FooterHeight);
            inner.yMax = footer.y - 4f;
            if (rows.Count == 0)
            {
                GUI.color = Color.gray;
                Text.Anchor = TextAnchor.UpperLeft;
                Widgets.Label(inner, emptyText);
                GUI.color = Color.white;
            }
            else
            {
                DrawRows(inner);
            }
            DrawFooter(footer);
            Text.Anchor = TextAnchor.UpperLeft;
        }

        private static void Refresh(List<TransferableOneWay> transferables)
        {
            int current = SummaryData.Checksum(transferables);
            if (source == transferables && checksum == current) return;
            source = transferables;
            checksum = current;
            rows = SummaryData.Build(transferables, out float totalValue);
            title = "CaravanSummary_Title".Translate();
            emptyText = "CaravanSummary_Empty".Translate();
            totalLabel = "CaravanSummary_TotalValue".Translate();
            totalText = totalValue.ToStringMoney();
            Text.Font = GameFont.Small;
            totalWidth = Text.CalcSize(totalText).x;
            truncated.Clear();
            contentHeight = 0f;
            foreach (SummaryRow row in rows) contentHeight += row.IsHeader ? HeaderHeight : RowHeight;
        }

        private static void DrawRows(Rect outRect)
        {
            float width = contentHeight > outRect.height ? outRect.width - ScrollBarWidth : outRect.width;
            Widgets.BeginScrollView(outRect, ref scroll, new Rect(0f, 0f, width, contentHeight));
            float y = 0f;
            bool shaded = false;
            foreach (SummaryRow row in rows)
            {
                float height = row.IsHeader ? HeaderHeight : RowHeight;
                if (y + height >= scroll.y && y <= scroll.y + outRect.height)
                {
                    var rect = new Rect(0f, y, width, height);
                    if (row.IsHeader) DrawHeader(rect, row);
                    else DrawRow(rect, row, shaded);
                }
                shaded = !row.IsHeader && !shaded;
                y += height;
            }
            Widgets.EndScrollView();
        }

        private static void DrawHeader(Rect rect, SummaryRow row)
        {
            Text.Anchor = TextAnchor.LowerLeft;
            GUI.color = Widgets.SeparatorLabelColor;
            var labelRect = new Rect(rect.x, rect.y, rect.width, rect.height - 4f);
            if (row.CountText.Length > 0)
            {
                Text.Anchor = TextAnchor.LowerRight;
                Widgets.Label(new Rect(labelRect.x, labelRect.y, labelRect.width - 6f, labelRect.height), row.CountText);
                labelRect.width -= CountWidth;
                Text.Anchor = TextAnchor.LowerLeft;
            }
            Widgets.Label(labelRect, row.Label.Truncate(labelRect.width, truncated));
            GUI.color = Widgets.SeparatorLineColor;
            Widgets.DrawLineHorizontal(rect.x, rect.yMax - 2f, rect.width);
            GUI.color = Color.white;
        }

        private static void DrawRow(Rect rect, SummaryRow row, bool shaded)
        {
            if (shaded) Widgets.DrawLightHighlight(rect);
            Widgets.DrawHighlightIfMouseover(rect);
            TooltipHandler.TipRegion(rect, row.Tooltip);

            float x = rect.x + 4f;
            if (row.Icon != null)
            {
                Widgets.ThingIcon(new Rect(x, rect.y + (rect.height - IconSize) / 2f, IconSize, IconSize), row.Icon);
                x += IconSize + 6f;
            }
            float right = rect.xMax - (row.CountText.Length > 0 ? CountWidth : 6f);
            if (row.Rideable)
            {
                right -= MarkSize;
                GUI.DrawTexture(new Rect(right, rect.y + (rect.height - MarkSize) / 2f, MarkSize, MarkSize), RideableTex);
            }

            Text.Anchor = TextAnchor.MiddleLeft;
            Widgets.Label(new Rect(x, rect.y, right - x, rect.height), row.Label.Truncate(right - x, truncated));
            Text.Anchor = TextAnchor.MiddleRight;
            Widgets.Label(new Rect(rect.xMax - CountWidth, rect.y, CountWidth - 6f, rect.height), row.CountText);
        }

        private static void DrawFooter(Rect rect)
        {
            GUI.color = Widgets.SeparatorLineColor;
            Widgets.DrawLineHorizontal(rect.x, rect.y, rect.width);
            GUI.color = Color.white;
            Text.Anchor = TextAnchor.MiddleLeft;
            float labelWidth = rect.width - totalWidth - Gap;
            Widgets.Label(new Rect(rect.x, rect.y, labelWidth, rect.height), totalLabel.Truncate(labelWidth, truncated));
            Text.Anchor = TextAnchor.MiddleRight;
            Widgets.Label(rect, totalText);
        }
    }
}
