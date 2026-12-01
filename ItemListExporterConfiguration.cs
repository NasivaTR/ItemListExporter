using Rocket.API;

namespace ItemListExporter
{
    public class ItemListExporterConfiguration : IRocketPluginConfiguration
    {
        public bool SilentMode { get; set; }
        public bool ExportOnStartup { get; set; }
        public bool AutoUnloadAfterExport { get; set; }

        public bool ExportTxt { get; set; }
        public bool ExportCsv { get; set; }
        public bool ExportHtml { get; set; }
        public bool ExportWorkshopList { get; set; }
        public string SortBy { get; set; }

        public bool EnableWebhook { get; set; }
        public string WebhookUrl { get; set; }

        public void LoadDefaults()
        {
            SilentMode = true;
            ExportOnStartup = true;
            AutoUnloadAfterExport = true;

            ExportTxt = true;
            ExportCsv = true;
            ExportHtml = true;
            ExportWorkshopList = true;
            SortBy = "Id";

            EnableWebhook = false;
            WebhookUrl = "";
        }
    }
}
