using System;
using System.Collections.Generic;
using Rocket.API;
using Rocket.Unturned.Chat;
using UnityEngine;

namespace ItemListExporter.Commands
{
    public class ExportItemsCommand : IRocketCommand
    {
        private static readonly List<string> CommandAliases = new List<string> { "exportitem", "dumpitems" };
        private static readonly List<string> CommandPermissions = new List<string> { "itemlistexporter.export" };

        public AllowedCaller AllowedCaller => AllowedCaller.Both;
        public string Name => "exportitems";
        public string Help => "Exports all loaded vanilla and Steam Workshop items to TXT, CSV, and HTML.";
        public string Syntax => "/exportitems [nowebhook]";
        public List<string> Aliases => CommandAliases;
        public List<string> Permissions => CommandPermissions;

        public void Execute(IRocketPlayer caller, string[] command)
        {
            ItemListExporterPlugin plugin = ItemListExporterPlugin.Instance;
            if (plugin == null)
            {
                return;
            }

            if (plugin.IsExportInProgress)
            {
                if (caller is not ConsolePlayer)
                {
                    UnturnedChat.Say(caller, plugin.Translate("export_already_running"), Color.yellow);
                }

                return;
            }

            bool skipWebhook = command != null
                && command.Length > 0
                && string.Equals(command[0], "nowebhook", StringComparison.OrdinalIgnoreCase);

            if (caller is not ConsolePlayer)
            {
                UnturnedChat.Say(caller, plugin.Translate("export_started"), Color.cyan);
            }

            plugin.StartAsyncExport(caller, sendWebhook: !skipWebhook, allowAutoUnload: false);
        }
    }
}
