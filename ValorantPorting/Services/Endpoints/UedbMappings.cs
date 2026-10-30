using System;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Security.Cryptography;
using Newtonsoft.Json.Linq;
using ValorantPorting.AppUtils;

namespace ValorantPorting.Services.Endpoints;

// Keeps the mappings (and AES key) in sync with the latest Valorant version published on uedb.dev,
// so the app keeps working after game patches without manual file swaps.
public static class UedbMappings
{
    private const string GameApiUrl = "https://uedb.dev/api/games/valorant";
    private const string CdnRoot = "https://data.uedb.dev/";
    private const string FallbackAesKey = "0x4BE71AF2459CF83899EC9DC2CB60E22AC4B3047E0211034BBABE9D174C069DD6";

    public static string AesKey { get; private set; } = FallbackAesKey;

    // the Valorant version of the mappings in use ("VALORANT_13.08"), or the local file's name when uedb.dev couldn't
    // be reached
    public static string? LoadedVersion { get; private set; }

    public static string? ResolveMappings(string mappingsDir)
    {
        Directory.CreateDirectory(mappingsDir);

        try
        {
            using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(20) };
            var game = JObject.Parse(http.GetStringAsync(GameApiUrl).GetAwaiter().GetResult());

            var latest = game["versions"]?.Children<JObject>()
                .Where(v => v["mappings"]?.HasValues == true)
                .OrderBy(v => v.Value<DateTime?>("updated") ?? DateTime.MinValue)
                .LastOrDefault();

            if (latest is not null)
            {
                var key = latest.Value<string>("mainAesKey");
                if (!string.IsNullOrWhiteSpace(key)) AesKey = key;

                var mappings = latest["mappings"]!.Children<JObject>().ToList();
                var mapping = mappings.FirstOrDefault(m => m.Value<string>("compressionType") == "ZStandard") ?? mappings[0];
                var cdnPath = mapping.Value<string>("cdnPath")!;
                var hash = mapping.Value<string>("fileHash");
                var version = latest.Value<string>("versionString");
                var target = Path.Combine(mappingsDir, Path.GetFileName(cdnPath));

                if (File.Exists(target) && HashMatches(File.ReadAllBytes(target), hash))
                {
                    AppLog.Information($"Mappings are up to date ({version}).");
                    LoadedVersion = version;
                    return target;
                }

                AppLog.Information($"Downloading mappings for {version} from uedb.dev...");
                var bytes = http.GetByteArrayAsync(CdnRoot + cdnPath).GetAwaiter().GetResult();
                if (HashMatches(bytes, hash))
                {
                    File.WriteAllBytes(target, bytes);
                    AppLog.Information($"Mappings updated to {version}.");
                    LoadedVersion = version;
                    return target;
                }

                AppLog.Warning($"Downloaded mappings for {version} failed the checksum check and were discarded.");
            }
        }
        catch (Exception ex)
        {
            AppLog.Warning($"Could not check uedb.dev for new mappings ({ex.Message}). Using the newest local mappings instead.");
        }

        var local = new DirectoryInfo(mappingsDir).GetFiles("*.usmap")
            .OrderByDescending(f => f.LastWriteTimeUtc)
            .FirstOrDefault();
        LoadedVersion = local?.Name;
        return local?.FullName;
    }

    // A game file failed to read (CUE4Parse's ParserException): almost always Valorant updated and the mappings in
    // use are older than its files, so the newer agents' exports come out empty. The first time in a session, uedb.dev
    // is checked again: newer mappings are downloaded and used straight away (no restart); otherwise the user is told
    // the mappings for this patch aren't out yet.
    private static int checkedAfterError;

    public static void CheckAfterReadError(string mappingsDir)
    {
        if (System.Threading.Interlocked.Exchange(ref checkedAfterError, 1) == 1) return;
        System.Threading.Tasks.Task.Run(() =>
        {
            var before = LoadedVersion;
            AppLog.Warning("A game file couldn't be read: checking uedb.dev for newer mappings (Valorant may have been updated)...");
            var path = ResolveMappings(mappingsDir);
            var reached = LoadedVersion != null && !LoadedVersion.EndsWith(".usmap");
            string message;
            if (path != null && reached && LoadedVersion != before)
            {
                AppVM.CUE4ParseVM.Provider.MappingsContainer = new CUE4Parse.MappingsProvider.Usmap.FileUsmapTypeMappingsProvider(path);
                AppLog.Information($"Now using the mappings for {LoadedVersion}.");
                message = $"Valorant was updated, so some of its files couldn't be read with the old mappings ({before}).\n\n" +
                          $"The mappings for the new version ({LoadedVersion}) were downloaded and are used now: export again.";
            }
            else if (reached)
            {
                // the newest mappings are already in use: either they aren't out for this patch yet, or Valorant's own
                // files are the problem (wrong folder, not updated, or an update that didn't install properly)
                GameInstallCheck.Explain("Some game files couldn't be read",
                    first: $"The newest mappings ({LoadedVersion}) are already in use. If Valorant was updated in the last day, " +
                           "the mappings for it may not be out yet: restart the app later and it downloads them by itself. " +
                           "Otherwise:");
                return;
            }
            else
            {
                message = "Some game files couldn't be read: Valorant was probably updated, and uedb.dev couldn't be reached to " +
                          "check for new mappings.\n\nCheck your internet connection and restart the app: it downloads the " +
                          "new mappings by itself.";
            }
            System.Windows.Application.Current?.Dispatcher.BeginInvoke(() =>
                AdonisUI.Controls.MessageBox.Show(message, "Valorant was updated", AdonisUI.Controls.MessageBoxButton.OK,
                    AdonisUI.Controls.MessageBoxImage.Warning));
        });
    }

    private static bool HashMatches(byte[] data, string? expectedSha256) =>
        string.IsNullOrEmpty(expectedSha256) ||
        Convert.ToHexString(SHA256.HashData(data)).Equals(expectedSha256, StringComparison.OrdinalIgnoreCase);
}

// Watches the log for game files that failed to read (see UedbMappings.CheckAfterReadError)
public class ReadErrorWatch(string mappingsDir) : Serilog.Core.ILogEventSink
{
    public void Emit(Serilog.Events.LogEvent logEvent)
    {
        if (logEvent.Level < Serilog.Events.LogEventLevel.Error) return;
        for (var error = logEvent.Exception; error != null; error = error.InnerException)
        {
            if (error is CUE4Parse.UE4.Exceptions.ParserException)
            {
                UedbMappings.CheckAfterReadError(mappingsDir);
                return;
            }
        }
    }
}
