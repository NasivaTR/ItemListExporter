# ItemListExporter

![Game](https://img.shields.io/badge/Game-Unturned-2ea44f?style=flat-square)
![Framework](https://img.shields.io/badge/Framework-RocketMod%20%2F%20LDM-38bdf8?style=flat-square)
![Category](https://img.shields.io/badge/Category-Utility%20%2F%20Admin%20Plugin-c084fc?style=flat-square)

**Tags:** `Unturned` · `RocketMod Plugin` · `Workshop Item IDs` · `U3DS`

A lightweight **RocketMod** plugin for **Unturned** dedicated servers that automatically exports every loaded item (Vanilla + Steam Workshop mods) into easy-to-read files and an interactive web catalog.

---

## What Does It Do?

Running a modded Unturned server makes it hard to keep track of hundreds or thousands of custom Steam Workshop item IDs. **ItemListExporter** solves this automatically:

1. **Waits for all mods to load:** Once your server finishes loading the map and Steam Workshop items, it scans every registered item asset in memory.
2. **Generates clean reference lists:** Writes a simple `ID - Item Name` text file (`items.txt`), a spreadsheet file (`items.csv`), a loaded Workshop mod summary (`workshop_mods.txt`), and a searchable offline web catalog (`items.html`).
3. **Optional Discord delivery:** Can post summary embeds and the exported item/mod lists directly to your Discord channel via webhook.
4. **Stays out of your way:** Runs off the main server thread and automatically unloads itself after exporting so it consumes zero resources while players are playing.

---

## Download

- Click **[Releases](https://github.com/NasivaTR/ItemListExporter/releases/latest)** on GitHub (or open the **[release/](./release)** folder) to download **`ItemListExporter.dll`** or **`ItemListExporter-v1.1.0.zip`**.
- Only the single `ItemListExporter.dll` file is needed — no extra libraries required.

---

## Features

- **Automatic Startup Export:** Runs automatically once the server and Steam Workshop mods finish loading.
- **Zero Server Lag & Auto-Unload:** Processes and writes files in the background, then automatically unloads itself when done (`AutoUnloadAfterExport = true`) so it uses zero resources while players are online.
- **Silent Mode:** Keeps your server console completely clean (`SilentMode = true`).
- **Four Clean Outputs (`Plugins/ItemListExporter/Exports/`):**
  - `items.txt` — Simple `ID - Item Name` list.
  - `items.csv` — Spreadsheet format (`ID,Name,Type,Rarity,SizeX,SizeY,Origin,WorkshopFileId,GUID,Description`).
  - `workshop_mods.txt` — List of loaded Steam Workshop mods, item counts, Workshop IDs, and Steam links.
  - `items.html` — Modern dark-mode catalog you can open in any browser:
    - **Basic / Advanced Mode Toggle:** Switch between a compact ID list (`Basic`) and full item specs (`Advanced`) showing **GUIDs**, internal **Asset Names**, **Slots**, **Max Stack**, **Flags**, and a full **Details** inspector modal.
    - **ID List** tab with live search (by ID, GUID, asset name, item name, or mod), filters, sorting, and one-click `/give <id>` / GUID copy.
    - **Loaded Workshop Mods** tab with Steam links on mod names (hover to preview URL), copyable Workshop IDs on the right, and click-to-filter mod cards.
- **Discord Webhook Embeds:** Paste your Discord webhook URL and set `EnableWebhook` to `true` to receive summary and Workshop mod embeds automatically (safe 6-second timeout so unreachable networks never freeze your server).

---

## Installation

1. Download **`ItemListExporter.dll`** from the **[Releases](https://github.com/NasivaTR/ItemListExporter/releases/latest)** page (or [`release/`](./release)).
2. Place it inside your server's plugins folder:
   ```text
   U3DS/Servers/<YourServer>/Rocket/Plugins/ItemListExporter.dll
   ```
3. Start your server (or run `/rocket reload`).
4. Find your exported files in:
   ```text
   U3DS/Servers/<YourServer>/Rocket/Plugins/ItemListExporter/Exports/
   ```

---

## Commands & Permissions

| Command | Aliases | Permission | Caller | Description |
| --- | --- | --- | --- | --- |
| `/exportitems` | `/exportitem`, `/dumpitems` | `itemlistexporter.export` | Player / Console | Manually re-runs the export (available when `AutoUnloadAfterExport` is `false` or after `/rocket reload ItemListExporter`). |
| `/exportitems nowebhook` | — | `itemlistexporter.export` | Player / Console | Runs the export without sending a Discord webhook. |

---

## Configuration (`ItemListExporter.configuration.xml`)

| Option | Default | Description |
| --- | --- | --- |
| `SilentMode` | `true` | Hides normal console logs (`true` = silent). |
| `ExportOnStartup` | `true` | Automatically exports after server and Workshop mods finish loading. |
| `AutoUnloadAfterExport` | `true` | Automatically unloads the plugin after the startup export finishes. |
| `ExportTxt` | `true` | Creates `items.txt` (`ID - Item Name`). |
| `ExportCsv` | `true` | Creates `items.csv`. |
| `ExportHtml` | `true` | Creates `items.html`. |
| `ExportWorkshopList` | `true` | Creates `workshop_mods.txt`. |
| `SortBy` | `Id` | Sort items by `Id` or `Name`. |
| `EnableWebhook` | `false` | Enables Discord webhook embeds after export (`true`/`false`). |
| `WebhookUrl` | `""` | Your Discord webhook URL. |

---

## License & Disclaimer

Licensed under the **[MIT License](./LICENSE)**. Provided **"as is"**, without warranty or liability of any kind.

