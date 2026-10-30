using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ValorantPorting.AppUtils;

namespace ValorantPorting.Services;

// When Valorant's files can't be read (no agents in the Agents tab, exports coming out empty) the cause is almost always
// one of: the Game Installation folder isn't Valorant's Paks folder, Valorant isn't updated, or its last update didn't
// install properly (the files are there but broken: repairing Valorant in the Riot Client fixes it). The app updates
// itself, Valorant doesn't, so users don't think of the last two. This finds what it can and says what to do, once.
public static class GameInstallCheck
{
    private static int shown;

    // Problems with the Paks folder that can be seen without reading the game files: wrong folder, or files Valorant's
    // own install manifest lists (live\Manifest_UFSFiles_Win64.txt) missing or empty
    public static List<string> FindProblems(string paksFolder)
    {
        var problems = new List<string>();
        var paks = new DirectoryInfo(paksFolder);
        if (!paks.Exists)
        {
            problems.Add($"The Game Installation folder doesn't exist: {paksFolder}");
            return problems;
        }

        var gameFiles = paks.GetFiles("*", SearchOption.AllDirectories)
            .Where(f => f.Extension is ".pak" or ".utoc" or ".ucas").ToList();
        if (gameFiles.Count == 0)
        {
            problems.Add($"The Game Installation folder has no Valorant game files (.pak/.utoc): {paksFolder}");
            return problems;
        }

        var empty = gameFiles.Where(f => f.Length == 0).Select(f => f.Name).ToList();
        if (empty.Count > 0)
            problems.Add($"{empty.Count} game file(s) are empty: {string.Join(", ", empty.Take(5))}");

        // ...\VALORANT\live\ShooterGame\Content\Paks -> ...\VALORANT\live
        var live = paks.Parent?.Parent?.Parent;
        var manifest = live == null ? null : Path.Combine(live.FullName, "Manifest_UFSFiles_Win64.txt");
        if (manifest != null && File.Exists(manifest))
        {
            try
            {
                var missing = File.ReadLines(manifest)
                    .Select(line => line.Split('\t')[0])
                    .Where(path => path.StartsWith("ShooterGame/Content/Paks/", StringComparison.OrdinalIgnoreCase))
                    .Where(path => !File.Exists(Path.Combine(live!.FullName, path)))
                    .Select(Path.GetFileName)
                    // only the game's own chunks: language (de_DE_Audio-...) and region (KRRating-...) files are installed
                    // only where they're used
                    .Where(name => name!.StartsWith("pakchunk", StringComparison.OrdinalIgnoreCase))
                    .ToList();
                if (missing.Count > 0)
                    problems.Add($"{missing.Count} game file(s) Valorant's install lists are missing: {string.Join(", ", missing.Take(5))}");
            }
            catch (Exception ex)
            {
                AppLog.Warning($"Could not read Valorant's install manifest: {ex.Message}");
            }
        }
        return problems;
    }

    // what = what went wrong ("No agents were found"); found = FindProblems' results, if known; first = a likelier cause
    // to try before the usual ones
    public static void Explain(string what, List<string>? found = null, string? first = null)
    {
        if (System.Threading.Interlocked.Exchange(ref shown, 1) == 1) return;
        var folder = AppSettings.Current.ArchivePath;
        found ??= AppSettings.Current.InstallType == EInstallType.Local ? FindProblems(folder) : [];
        AppLog.Warning($"{what}. Game folder: {folder}. " + (found.Count > 0 ? string.Join("; ", found) : "No problem found with the folder."));

        var message = what + ".\n\n" +
                      (found.Count > 0 ? "Found: " + string.Join("\n", found) + "\n\n" : "") +
                      (first != null ? first + "\n\n" : "") +
                      "1. Check the folder: Settings > Game Installation must be Valorant's Paks folder, e.g.\n" +
                      "   C:\\Riot Games\\VALORANT\\live\\ShooterGame\\Content\\Paks\n" +
                      $"   (now: {folder})\n\n" +
                      "2. Update Valorant: open the Riot Client and let Valorant finish updating. Valorant Porting updates " +
                      "itself, Valorant doesn't, and both need to be on the latest version.\n\n" +
                      "3. If both are right and it still happens, Valorant's last update didn't install properly. In the Riot " +
                      "Client, repair Valorant (or reinstall the update), then restart Valorant Porting.";
        System.Windows.Application.Current?.Dispatcher.BeginInvoke(() =>
            AdonisUI.Controls.MessageBox.Show(message, "Valorant's files couldn't be read", AdonisUI.Controls.MessageBoxButton.OK,
                AdonisUI.Controls.MessageBoxImage.Warning));
    }
}
