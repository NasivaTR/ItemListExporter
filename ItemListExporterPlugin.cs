using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using ItemListExporter.Models;
using ItemListExporter.Services;
using Rocket.API;
using Rocket.API.Collections;
using Rocket.Core.Plugins;
using Rocket.Core.Utils;
using Rocket.Unturned.Chat;
using SDG.Unturned;
using UnityEngine;
using Logger = Rocket.Core.Logging.Logger;

namespace ItemListExporter
{
    public class ItemListExporterPlugin : RocketPlugin<ItemListExporterConfiguration>
    {
        public static ItemListExporterPlugin Instance { get; private set; }
        private volatile bool _exportInProgress;
        public bool IsExportInProgress => _exportInProgress;

        public override TranslationList DefaultTranslations => new TranslationList
        {
            { "export_started", "Exporting item list..." },
            { "export_command_success", "Exported {0} items ({1} vanilla, {2} workshop)." },
            { "export_already_running", "An export is already in progress." },
            { "export_failed", "Export failed: {0}" }
        };

        protected override void Load()
        {
            Instance = this;
            Level.onPostLevelLoaded += OnPostLevelLoaded;

            if (Configuration.Instance.DebugMode)
            {
                Logger.Log($"[ItemListExporter] v{Assembly.GetName().Version} loaded.", ConsoleColor.Green);
            }

            if (Level.isLoaded && Configuration.Instance.ExportOnStartup)
            {
                Level.onPostLevelLoaded -= OnPostLevelLoaded;
                TaskDispatcher.QueueOnMainThread(() => StartAsyncExport(null, sendWebhook: true, allowAutoUnload: true));
            }
        }

        protected override void Unload()
        {
            Level.onPostLevelLoaded -= OnPostLevelLoaded;
            Instance = null;

            if (Configuration.Instance.DebugMode)
            {
                Logger.Log("[ItemListExporter] Unloaded.", ConsoleColor.Yellow);
            }
        }

        private void OnPostLevelLoaded(int levelIndex)
        {
            Level.onPostLevelLoaded -= OnPostLevelLoaded;

            if (!Configuration.Instance.ExportOnStartup)
            {
                return;
            }

            StartAsyncExport(null, sendWebhook: true, allowAutoUnload: true);
        }

        public void StartAsyncExport(IRocketPlayer caller, bool sendWebhook, bool allowAutoUnload)
        {
            if (_exportInProgress)
            {
                return;
            }

            _exportInProgress = true;
            ItemListExporterConfiguration config = Configuration.Instance;
            string exportDirectory = Path.Combine(Directory, "Exports");
            ItemExportSnapshot snapshot = ItemCollector.CaptureSnapshot();

            Task.Run(async () =>
            {
                try
                {
                    List<ItemExportRecord> items = ItemCollector.BuildSortedAndSummarize(snapshot, config, out ItemExportSummary summary);
                    ExportWriter.WriteAll(items, summary, config, exportDirectory);

                    if (sendWebhook && config.EnableWebhook)
                    {
                        await WebhookSender.SendAsync(summary, config).ConfigureAwait(false);
                    }

                    TaskDispatcher.QueueOnMainThread(() =>
                    {
                        _exportInProgress = false;
                        if (config.DebugMode)
                        {
                            Logger.Log(
                                $"[ItemListExporter] Exported {summary.TotalItems} items ({summary.VanillaItems} vanilla, {summary.WorkshopItems} workshop, {summary.DistinctWorkshopMods} mods).",
                                ConsoleColor.Green);
                        }

                        if (caller != null && caller is not ConsolePlayer)
                        {
                            UnturnedChat.Say(caller,
                                Translate("export_command_success", summary.TotalItems, summary.VanillaItems, summary.WorkshopItems),
                                Color.green);
                        }

                        if (allowAutoUnload && config.AutoUnloadAfterExport && Instance == this)
                        {
                            UnloadPlugin(PluginState.Unloaded);
                        }
                    });
                }
                catch (Exception ex)
                {
                    TaskDispatcher.QueueOnMainThread(() =>
                    {
                        _exportInProgress = false;
                        if (config.DebugMode)
                        {
                            Logger.LogError($"[ItemListExporter] Export failed: {ex.Message}");
                        }

                        if (caller != null && caller is not ConsolePlayer)
                        {
                            UnturnedChat.Say(caller, Translate("export_failed", ex.Message), Color.red);
                        }
                    });
                }
            });
        }
    }
}
