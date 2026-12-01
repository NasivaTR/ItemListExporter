using System;
using System.Collections.Generic;

namespace ItemListExporter.Models
{
    public sealed class ItemExportRecord
    {
        public ushort Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public string Rarity { get; set; } = string.Empty;
        public byte SizeX { get; set; }
        public byte SizeY { get; set; }
        public bool IsWorkshop { get; set; }
        public ulong WorkshopFileId { get; set; }
        public string OriginName { get; set; } = "Vanilla";
        public string Guid { get; set; } = string.Empty;
    }

    public sealed class WorkshopModSummary
    {
        public ulong WorkshopFileId { get; set; }
        public string Name { get; set; } = string.Empty;
        public int ItemCount { get; set; }
    }

    public sealed class ItemExportSnapshot
    {
        public string ServerName { get; set; } = string.Empty;
        public string MapName { get; set; } = string.Empty;
        public DateTime CapturedAtUtc { get; set; }
        public List<ItemExportRecord> RawItems { get; set; } = new List<ItemExportRecord>();
    }

    public sealed class ItemExportSummary
    {
        public string ServerName { get; set; } = string.Empty;
        public string MapName { get; set; } = string.Empty;
        public DateTime ExportedAtUtc { get; set; }
        public int TotalItems { get; set; }
        public int VanillaItems { get; set; }
        public int WorkshopItems { get; set; }
        public int DistinctWorkshopMods { get; set; }
        public List<WorkshopModSummary> WorkshopMods { get; set; } = new List<WorkshopModSummary>();
        public string TxtPath { get; set; }
        public string CsvPath { get; set; }
        public string HtmlPath { get; set; }
        public string WorkshopListPath { get; set; }
    }
}
