using System.Collections.Generic;

namespace CaravanSummary.Settings;

// The favorites and folded headings, written to the mod settings when the forming window closes
public static class ListMemory
{
    private static bool unsaved;

    private static CaravanSummarySettings Settings => CaravanSummaryMod.Settings;

    // Changes with every favorite added or removed
    public static int FavoritesVersion { get; private set; }

    // Changes with every heading folded or opened
    public static int FoldsVersion { get; private set; }

    public static bool AnyFolded => Settings.folded.Count > 0;

    public static bool IsFolded(string heading) => Settings.folded.Contains(heading);

    public static bool IsFavorite(string defName) => Settings.favorites.Contains(defName);

    public static void ToggleFold(string heading)
    {
        Toggle(Settings.folded, heading);
        FoldsVersion++;
    }

    public static void ToggleFavorite(string defName)
    {
        Toggle(Settings.favorites, defName);
        FavoritesVersion++;
    }

    public static void OpenAll()
    {
        Settings.folded.Clear();
        FoldsVersion++;
        unsaved = true;
    }

    public static void Save()
    {
        if (!unsaved) return;
        unsaved = false;
        CaravanSummaryMod.Instance.WriteSettings();
    }

    private static void Toggle(HashSet<string> set, string item)
    {
        if (!set.Remove(item)) set.Add(item);
        unsaved = true;
    }
}
