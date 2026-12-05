# 📦 ItemListExporter

**Export every vanilla and Workshop item on your server to TXT, CSV and a searchable HTML catalog.**

![RocketMod](https://img.shields.io/badge/RocketMod-LDM-2563eb?style=for-the-badge) [![Release](https://img.shields.io/github/v/release/NasivaTR/ItemListExporter?style=for-the-badge&color=16a34a)](https://github.com/NasivaTR/ItemListExporter/releases/latest) [![License](https://img.shields.io/badge/License-MIT-64748b?style=for-the-badge)](https://github.com/NasivaTR/ItemListExporter/blob/main/LICENSE)

[**⬇️ Download**](https://github.com/NasivaTR/ItemListExporter/releases/latest) · [OpenMod version](https://github.com/NasivaTR/ItemListExporter.OpenMod)

## ✨ Features

- Runs by itself after the server and Workshop mods finish loading, then unloads.
- `items.txt`, `items.csv`, `workshop_mods.txt` and a dark-mode `items.html` catalog.
- Catalog with live search, filters, Basic / Advanced view, ID, GUID and `/give` copy buttons.
- Optional Discord webhook summary.

## ⚡ Setup

1. Download the zip from [Releases](https://github.com/NasivaTR/ItemListExporter/releases/latest).
2. Copy `ItemListExporter.dll` to `U3DS/Servers/<Server>/Rocket/Plugins/`.
3. Restart the server, edit the files in `Plugins/ItemListExporter/`, then run `/rocket reload ItemListExporter`.

## 🎮 Commands

| Command | Permission | What it does |
| --- | --- | --- |
| `/exportitems` | `itemlistexporter.export` | Runs the export again (`/exportitem`, `/dumpitems`). |
| `/exportitems nowebhook` | `itemlistexporter.export` | Exports without sending the webhook. |

Permission example:

```xml
<!-- Staff only -->
<Permission Cooldown="0">itemlistexporter.export</Permission>
```

## ⚙️ Configuration

`ItemListExporter.configuration.xml`

```xml
<?xml version="1.0" encoding="utf-8"?>
<ItemListExporterConfiguration>
  <!-- Print startup and diagnostic logs -->
  <DebugMode>false</DebugMode>
  <!-- Export once the server has loaded -->
  <ExportOnStartup>true</ExportOnStartup>
  <!-- Unload after the startup export -->
  <AutoUnloadAfterExport>true</AutoUnloadAfterExport>
  <!-- items.txt -->
  <ExportTxt>true</ExportTxt>
  <!-- items.csv -->
  <ExportCsv>true</ExportCsv>
  <!-- items.html -->
  <ExportHtml>true</ExportHtml>
  <!-- workshop_mods.txt -->
  <ExportWorkshopList>true</ExportWorkshopList>
  <!-- Id or Name -->
  <SortBy>Id</SortBy>
  <!-- Send a Discord summary -->
  <EnableWebhook>false</EnableWebhook>
  <!-- Discord webhook URL -->
  <WebhookUrl />
</ItemListExporterConfiguration>
```

## 💬 Translations

`ItemListExporter.en.translation.xml`

```xml
<?xml version="1.0" encoding="utf-8"?>
<Translations>
  <Translation Id="export_started" Value="Exporting item list..." />
  <Translation Id="export_command_success" Value="Exported {0} items ({1} vanilla, {2} workshop)." />
  <Translation Id="export_already_running" Value="An export is already in progress." />
  <Translation Id="export_failed" Value="Export failed: {0}" />
</Translations>
```

## 📌 Good to Know

- Files are written to `Plugins/ItemListExporter/Exports/`.
- To use `/exportitems`, set `AutoUnloadAfterExport` to `false`.

## 🤝 Support & Contact

Discord: `nasiva` · [Report an issue](https://github.com/NasivaTR/ItemListExporter/issues)

MIT licensed, provided "as is" without warranty.
