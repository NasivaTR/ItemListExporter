using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using ItemListExporter.Models;
using Rocket.Core.Utils;
using Logger = Rocket.Core.Logging.Logger;

namespace ItemListExporter.Services
{
    public static class WebhookSender
    {
        private const int DiscordSafeMaxFileBytes = 8 * 1024 * 1024;
        private const int RequestTimeoutSeconds = 6;

        private static readonly HttpClient Http = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(RequestTimeoutSeconds)
        };

        private sealed class AttachmentData
        {
            public string FileName { get; set; }
            public string MimeType { get; set; }
            public byte[] Bytes { get; set; }
        }

        public static async Task SendAsync(ItemExportSummary summary, ItemListExporterConfiguration config)
        {
            if (!config.EnableWebhook || string.IsNullOrWhiteSpace(config.WebhookUrl))
            {
                return;
            }

            string url = config.WebhookUrl.Trim();

            try
            {
                // 1. Send summary embed (+ items.txt / workshop_mods.txt if available)
                var attachments = new List<AttachmentData>();
                TryAddFile(summary.TxtPath, "text/plain", attachments);
                TryAddFile(summary.WorkshopListPath, "text/plain", attachments);

                string summaryJson = BuildSummaryEmbedJson(summary, attachments);
                await PostWithTimeoutAsync(url, summaryJson, attachments).ConfigureAwait(false);

                // 2. Send Workshop Mods embeds sequentially in clean chunks
                if (summary.WorkshopMods.Count > 0)
                {
                    foreach (string modsJson in BuildWorkshopEmbedPayloads(summary))
                    {
                        await Task.Delay(350).ConfigureAwait(false);
                        await PostWithTimeoutAsync(url, modsJson, null).ConfigureAwait(false);
                    }
                }

                if (!config.SilentMode)
                {
                    TaskDispatcher.QueueOnMainThread(() =>
                        Logger.Log("[ItemListExporter] Discord webhook delivered.", ConsoleColor.Green));
                }
            }
            catch (Exception ex)
            {
                // Fast-fail cleanly when Discord is blocked or unreachable; never freeze the server
                if (!config.SilentMode)
                {
                    TaskDispatcher.QueueOnMainThread(() =>
                        Logger.LogWarning($"[ItemListExporter] Discord webhook skipped ({ex.GetType().Name}): {ex.Message}"));
                }
            }
        }

        private static async Task PostWithTimeoutAsync(string url, string payloadJson, List<AttachmentData> attachments)
        {
            if (attachments == null || attachments.Count == 0)
            {
                using var content = new StringContent(payloadJson, Encoding.UTF8, "application/json");
                using HttpResponseMessage res = await Http.PostAsync(url, content).ConfigureAwait(false);
                res.EnsureSuccessStatusCode();
                return;
            }

            using var multipart = new MultipartFormDataContent();
            multipart.Add(new StringContent(payloadJson, Encoding.UTF8, "application/json"), "payload_json");

            for (int i = 0; i < attachments.Count; i++)
            {
                var fileContent = new ByteArrayContent(attachments[i].Bytes);
                fileContent.Headers.ContentType = new MediaTypeHeaderValue(attachments[i].MimeType);
                multipart.Add(fileContent, $"files[{i}]", attachments[i].FileName);
            }

            using HttpResponseMessage mRes = await Http.PostAsync(url, multipart).ConfigureAwait(false);
            mRes.EnsureSuccessStatusCode();
        }

        private static void TryAddFile(string path, string mime, List<AttachmentData> target)
        {
            if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
            {
                return;
            }

            string name = Path.GetFileName(path);
            byte[] raw = File.ReadAllBytes(path);
            if (raw.Length <= DiscordSafeMaxFileBytes)
            {
                target.Add(new AttachmentData { FileName = name, MimeType = mime, Bytes = raw });
                return;
            }

            using var ms = new MemoryStream();
            using (var zip = new ZipArchive(ms, ZipArchiveMode.Create, leaveOpen: true))
            {
                ZipArchiveEntry entry = zip.CreateEntry(name, CompressionLevel.Optimal);
                using Stream s = entry.Open();
                s.Write(raw, 0, raw.Length);
            }

            byte[] zipped = ms.ToArray();
            if (zipped.Length <= DiscordSafeMaxFileBytes)
            {
                target.Add(new AttachmentData
                {
                    FileName = Path.ChangeExtension(name, ".zip"),
                    MimeType = "application/zip",
                    Bytes = zipped
                });
            }
        }

        private static string BuildSummaryEmbedJson(ItemExportSummary summary, List<AttachmentData> attachments)
        {
            string title = Truncate($"{summary.ServerName} — Item Export", 256);
            string desc = Truncate($"Export completed for map **{summary.MapName}**.", 4096);

            var sb = new StringBuilder(512);
            sb.Append("{\"username\":\"ItemListExporter\",\"embeds\":[{")
              .Append("\"title\":").Append(JsonHelper.Quote(title)).Append(',')
              .Append("\"description\":").Append(JsonHelper.Quote(desc)).Append(',')
              .Append("\"color\":3718904,")
              .Append("\"fields\":[")
              .Append("{\"name\":\"Total Items\",\"value\":").Append(JsonHelper.Quote(summary.TotalItems.ToString("N0"))).Append(",\"inline\":true},")
              .Append("{\"name\":\"Vanilla\",\"value\":").Append(JsonHelper.Quote(summary.VanillaItems.ToString("N0"))).Append(",\"inline\":true},")
              .Append("{\"name\":\"Workshop\",\"value\":").Append(JsonHelper.Quote(summary.WorkshopItems.ToString("N0"))).Append(",\"inline\":true},")
              .Append("{\"name\":\"Workshop Mods\",\"value\":").Append(JsonHelper.Quote(summary.DistinctWorkshopMods.ToString("N0"))).Append(",\"inline\":true}");

            if (attachments.Count > 0)
            {
                var files = new StringBuilder();
                foreach (AttachmentData att in attachments)
                {
                    if (files.Length > 0) files.Append('\n');
                    files.Append("• `").Append(att.FileName).Append('`');
                }
                sb.Append(",{\"name\":\"Attachments\",\"value\":").Append(JsonHelper.Quote(Truncate(files.ToString(), 1024))).Append(",\"inline\":false}");
            }

            sb.Append("],\"timestamp\":").Append(JsonHelper.Quote(summary.ExportedAtUtc.ToString("o"))).Append("}]}");
            return sb.ToString();
        }

        private static List<string> BuildWorkshopEmbedPayloads(ItemExportSummary summary)
        {
            var payloads = new List<string>();
            var chunk = new StringBuilder();
            int page = 1;

            foreach (WorkshopModSummary mod in summary.WorkshopMods)
            {
                string line = $"• [{mod.Name}](https://steamcommunity.com/sharedfiles/filedetails/?id={mod.WorkshopFileId}) — `{mod.WorkshopFileId}` ({mod.ItemCount} items)\n";
                if (chunk.Length + line.Length > 3600)
                {
                    payloads.Add(FormatModsChunk(summary.DistinctWorkshopMods, page++, chunk.ToString().Trim()));
                    chunk.Clear();
                }
                chunk.Append(line);
            }

            if (chunk.Length > 0)
            {
                payloads.Add(FormatModsChunk(summary.DistinctWorkshopMods, page, chunk.ToString().Trim()));
            }

            return payloads;
        }

        private static string FormatModsChunk(int totalMods, int page, string description)
        {
            string title = page == 1
                ? $"Loaded Workshop Mods ({totalMods})"
                : $"Loaded Workshop Mods (Page {page})";

            return $"{{\"username\":\"ItemListExporter\",\"embeds\":[{{\"title\":{JsonHelper.Quote(Truncate(title, 256))},\"description\":{JsonHelper.Quote(Truncate(description, 4096))},\"color\":12616956}}]}}";
        }

        private static string Truncate(string value, int max)
        {
            if (string.IsNullOrEmpty(value) || value.Length <= max) return value ?? string.Empty;
            return max <= 3 ? value.Substring(0, max) : value.Substring(0, max - 3) + "...";
        }
    }
}
