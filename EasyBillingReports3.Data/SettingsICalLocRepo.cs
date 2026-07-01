using EasyBillingReports3.Data.Interfaces;
using System.Reflection;
using System.Text.Json;

namespace EasyBillingReports3.Data
{
    public class SettingsICalLocRepo : ISettings
    {
        private class SettingsICalLocRepoFields
        {
            public string Url { get; set; }
            public string Repo { get; set; }
            public List<string> Tags { get; set; }
            public int AmountPerHour { get; set; }
        }

        private static SettingsICalLocRepoFields _fields = null;

        public SettingsICalLocRepo()
        {
            Load();
        }

        public string Url => _fields.Url;
        public string Repo => _fields.Repo;
        public List<string> Tags => _fields.Tags;
        public int AmountPerHour => _fields.AmountPerHour;

        public void Load()
        {
            if (_fields != null)
            {
                return;
            }

            var assembly = Assembly.GetExecutingAssembly();
            var stream = assembly.GetManifestResourceStream("EasyBillingReports3.Data.GradingCompany.settings.json");
            var reader = new StreamReader(stream);
            var json = reader.ReadToEnd();

            _fields = JsonSerializer.Deserialize<SettingsICalLocRepoFields>(json);
        }
    }
}
