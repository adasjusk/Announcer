using Announcer.Langs;
using LabApi.Events.Arguments.ServerEvents;
using LabApi.Events.Arguments.WarheadEvents;
using LabApi.Events.Handlers;
using LabApi.Features;
using LabApi.Features.Console;
using LabApi.Features.Wrappers;
using LabApi.Loader;
using LabApi.Loader.Features.Plugins;
using MEC;
using PlayerRoles;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

namespace Announcer
{
    public class Announcer : Plugin<Config>
    {
        private CoroutineHandle _scanRoutine;
        public static bool ScanInProgress;
        public override string Name => "Announcer";
        public override string Description => "Announces via CASSIE how many classes are left and how many players are in each class";
        public override string Author => "adasjusk";
        public override Version Version => new Version(5, 0, 0);
        public override Version RequiredApiVersion => new Version(LabApi.Features.LabApiProperties.CompiledVersion);
        public static Announcer Instance { get; private set; }
        private readonly Dictionary<string, ILang> _languages = new Dictionary<string, ILang>(StringComparer.OrdinalIgnoreCase);
        private ILang _lang;
        public override void Enable()
        {
            Instance = this;
            RegisterLanguages();
            if (Config.AutoDetectLanguage)
            {
                string detectedLang = DetectLanguageFromGame();
                if (detectedLang != null && _languages.ContainsKey(detectedLang))
                {
                    Config.Language = detectedLang;
                    Logger.Info($"Auto-detected language: {detectedLang}");
                }
                else
                {
                    Config.AutoDetectLanguage = false;
                    Config.Language = "EN";
                    Logger.Warn("Failed to auto-detect a supported language, defaulting to English");
                }
            }
            ApplyLanguage(Config.Language);
            ServerEvents.RoundStarted += OnRoundStarted;
            ServerEvents.RoundEnded += OnRoundEnded;
            WarheadEvents.Detonated += OnWarheadDetonated;
            Logger.Info($"{Name} v{Version} has been enabled!");
        }

        public override void Disable()
        {
            ServerEvents.RoundStarted -= OnRoundStarted;
            ServerEvents.RoundEnded -= OnRoundEnded;
            WarheadEvents.Detonated -= OnWarheadDetonated;
            StopScan();
            _languages.Clear();
            _lang = null;
            Instance = null;
            Logger.Info($"{Name} has been disabled!");
        }

        private void RegisterLanguages()
        {
            _languages["EN"] = LoadLang<EN>("EN");
            _languages["DE"] = LoadLang<DE>("DE");
            _languages["PL"] = LoadLang<PL>("PL");
            _languages["LT"] = LoadLang<LT>("LT");
            _languages["FR"] = LoadLang<FR>("FR");
        }
        private T LoadLang<T>(string code) where T : class, ILang, new()
        {
            // LoadConfig creates missing files
            try
            {
                T loaded = ConfigurationLoader.LoadConfig<T>(this, $"Langs_{code}", false);
                if (loaded != null)
                    return loaded;
                Logger.Error($"Langs_{code} could not be read. Using the default text, the file was not changed.");
            }
            catch (Exception ex)
            {Logger.Error($"Langs_{code} could not be read. Using the default text, the file was not changed. {ex}");}
            return new T();
        }
        private void ApplyLanguage(string lang)
        {
            if (lang == null || !_languages.TryGetValue(lang, out _lang) || _lang == null)
            {
                _lang = _languages["EN"];
                Logger.Warn($"Language '{lang}' is not supported, using English");
            }
        }
        // config, translation, system
        private string DetectLanguageFromGame()
        {
            try
            {
                string appData = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "SCP Secret Laboratory");
                string configPath = Path.Combine(appData, "config_gameplay.txt");
                if (File.Exists(configPath))
                {
                    foreach (string line in File.ReadAllLines(configPath))
                    {
                        string[] parts = line.Split(new[] { '=', ':' }, 2);
                        if (parts.Length == 2 && parts[0].Trim().Equals("language", StringComparison.OrdinalIgnoreCase))
                        {
                            string configured = ToLanguageCode(parts[1]);
                            if (configured != null)
                                return configured;
                        }
                    }
                }

                string[] translationPaths =
                { Path.Combine(appData, "Translations"), Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Translations")};
                List<string> installed = translationPaths
                    .Where(Directory.Exists)
                    .SelectMany(Directory.GetFileSystemEntries)
                    .Select(path => ToLanguageCode(Path.GetFileNameWithoutExtension(path)))
                    .Where(code => code != null && code != "EN")
                    .Distinct()
                    .ToList();
                if (installed.Count == 1)
                    return installed[0];
            }
            catch (Exception ex)
            {
                Logger.Warn($"Language detection error: {ex.Message}");
            }
            return ToLanguageCode(CultureInfo.CurrentUICulture.TwoLetterISOLanguageName);
        }
        private static string ToLanguageCode(string name)
        {
            switch (name.Trim().Trim('"').ToUpperInvariant())
            {
                case "EN": case "ENGLISH": return "EN";
                case "DE": case "GERMAN": case "DEUTSCH": return "DE";
                case "PL": case "POLISH": case "POLSKI": return "PL";
                case "LT": case "LITHUANIAN": case "LIETUVIU": case "LIETUVIŲ": return "LT";
                case "FR": case "FRENCH": case "FRANCAIS": case "FRANÇAIS": return "FR";
                default: return null;
            }
        }
        private void OnRoundStarted()
        {
            StopScan();
            if (Config.RegularScanning)
                _scanRoutine = Timing.RunCoroutine(ScanLoop());
        }
        private void OnRoundEnded(RoundEndedEventArgs _)
        { StopScan(); }
        private void OnWarheadDetonated(WarheadDetonatedEventArgs _)
        {
            if (!Config.ScanAfterNuke)
                StopScan();
        }
        private void StopScan()
        {
            Timing.KillCoroutines(_scanRoutine);
            ScanInProgress = false;
        }
        private IEnumerator<float> ScanLoop()
        {
            while (true)
            {
                while (ScanInProgress || !Player.List.Any(p => p.IsAlive))
                    yield return Timing.WaitForSeconds(1f);

                ScanInProgress = true;
                string length = Config.ScanLength.ToString(CultureInfo.InvariantCulture);
                Broadcast(_lang.ScanStartMessageCassie.Replace("{LENGTH}", length), _lang.ScanStartMessageCaption.Replace("{LENGTH}", length));
                yield return Timing.WaitForSeconds(Math.Max(0f, Config.ScanLength));
                PerformScan();
                yield return Timing.WaitForSeconds(Math.Max(1f, Config.DelayAfterScanMinutes * 60f));
            }
        }
        public void PerformScan()
        {
            try
            {
                int scpCount = 0;
                int classDCount = 0;
                int scientistCount = 0;
                int guardCount = 0;
                int mtfCount = 0;
                int chaosCount = 0;
                int otherCount = 0;
                foreach (Player item in Player.List)
                {
                    if (!item.IsAlive)
                        continue;

                    switch (item.Team)
                    {
                        case Team.SCPs:
                            scpCount++;
                            break;
                        case Team.ClassD:
                            classDCount++;
                            break;
                        case Team.Scientists:
                            scientistCount++;
                            break;
                        case Team.FoundationForces:
                            if (item.Role == RoleTypeId.FacilityGuard)
                                guardCount++;
                            else
                                mtfCount++;
                            break;
                        case Team.ChaosInsurgency:
                            chaosCount++;
                            break;
                        default:
                            otherCount++;
                            break;
                    }
                }
                if (scpCount + classDCount + scientistCount + guardCount + mtfCount + chaosCount + otherCount == 0)
                {
                    Broadcast(_lang.ScanNobodyMessageCassie, _lang.ScanNobodyMessageCaption);
                    ScanInProgress = false;
                    return;
                }
                List<string> cassieParts = new List<string>();
                List<string> captionParts = new List<string>();
                AddCount(cassieParts, captionParts, scpCount, _lang.ScpSingularCassie, _lang.ScpPluralCassie, _lang.ScpSingularCaption, _lang.ScpPluralCaption);
                AddCount(cassieParts, captionParts, classDCount, _lang.ClassDSingularCassie, _lang.ClassDPluralCassie, _lang.ClassDSingularCaption, _lang.ClassDPluralCaption);
                AddCount(cassieParts, captionParts, guardCount, _lang.GuardSingularCassie, _lang.GuardPluralCassie, _lang.GuardSingularCaption, _lang.GuardPluralCaption);
                AddCount(cassieParts, captionParts, chaosCount, _lang.ChaosSingularCassie, _lang.ChaosPluralCassie, _lang.ChaosSingularCaption, _lang.ChaosPluralCaption);
                AddCount(cassieParts, captionParts, mtfCount, _lang.MtfSingularCassie, _lang.MtfPluralCassie, _lang.MtfSingularCaption, _lang.MtfPluralCaption);
                AddCount(cassieParts, captionParts, scientistCount, _lang.ScientistSingularCassie, _lang.ScientistPluralCassie, _lang.ScientistSingularCaption, _lang.ScientistPluralCaption);
                AddCount(cassieParts, captionParts, otherCount, _lang.OtherSingularCassie, _lang.OtherPluralCassie, _lang.OtherSingularCaption, _lang.OtherPluralCaption);
                string cassie = new StringBuilder(_lang.ScanCompleteCassie).Append(string.Join(" . ", cassieParts)).ToString();
                string caption = new StringBuilder(_lang.ScanCompleteCaption).Append(string.Join(", ", captionParts)).ToString();
                Broadcast(cassie, caption);
                ScanInProgress = false;
            }
            catch (Exception ex)
            {
                Logger.Error($"Error during scan: {ex}");
                ScanInProgress = false;
            }
        }
        public void ForceScan()
        {
            if (ScanInProgress)
            {
                Logger.Warn("A scan is already in progress!");
                return;
            }
            Logger.Info("Force scan initiated by external call");
            ScanInProgress = true;
            PerformScan();
        }
        private void AddCount(List<string> cassieParts, List<string> captionParts, int count,
            string singularCassie, string pluralCassie, string singularCaption, string pluralCaption)
        {
            if (count <= 0)
                return;

            cassieParts.Add((count == 1 ? singularCassie : pluralCassie).Replace("{COUNT}", count.ToString()));
            captionParts.Add((count == 1 ? singularCaption : pluralCaption).Replace("{COUNT}", count.ToString()));
        }

        private static void Broadcast(string cassie, string caption)
        {
            LabApi.Features.Wrappers.Announcer.Message(cassie, caption, true, 0f, 1f);
}   }   }