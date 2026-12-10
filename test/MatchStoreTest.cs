using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Kopfgeld
{
    // Self-check for MatchStore: match numbers are never given twice, also after every match was
    // deleted, and the CSV export writes half stars with a comma in German.
    // Usage: MatchStoreTest.exe – uses a fresh Daten folder next to the exe.
    static class MatchStoreTest
    {
        static int failed;

        static int Main()
        {
            AppInfo.Init();
            if (File.Exists(AppInfo.MatchesFile)) File.Delete(AppInfo.MatchesFile);
            Lang.Set("de");
            var calibration = Calibration.CreateDefault();

            // An empty store that once had 12 matches (Settings.LastMatchId) goes on with 13.
            var store = new MatchStore();
            store.Load();
            store.LastId = 12;
            var first = Add(store, calibration, 3, 4.5);
            Check("Nummer nach Leeren", first.Id, 13);
            var second = Add(store, calibration, 5, 6L);
            Check("nächste Nummer", second.Id, 14);

            // A store without a saved number counts on from its highest match (14 in the file).
            var fresh = new MatchStore();
            fresh.Load();
            Check("ohne gespeicherte Nummer", Add(fresh, calibration, 7, 5L).Id, 15);

            string csv = Path.Combine(AppInfo.DataDir, "test.csv");
            store.ExportCsv(csv, calibration);
            string text = File.ReadAllText(csv, Encoding.UTF8);
            Check("CSV mit 4,5", text.Contains(";4,5") ? 1 : 0, 1);
            Check("CSV ohne 4.5", text.Contains("4.5") ? 1 : 0, 0);

            Console.WriteLine(failed == 0 ? "all ok" : failed + " failed");
            return failed;
        }

        static Match Add(MatchStore store, Calibration calibration, long kills, object stars)
        {
            var values = new Dictionary<string, object> { { "hunterKills", kills }, { "bounty", kills * 100 }, { "ownMmr", stars } };
            AddResult result;
            var match = store.AddIfNew(new PendingMatch { Values = values, Manual = true }, calibration, out result);
            Check("gespeichert", result == AddResult.Saved ? 1 : 0, 1);
            return match;
        }

        static void Check(string what, int got, int expected)
        {
            bool ok = got == expected;
            if (!ok) failed++;
            Console.WriteLine((ok ? "ok   " : "FAIL ") + what + ": " + got + (ok ? "" : " (erwartet " + expected + ")"));
        }
    }
}
