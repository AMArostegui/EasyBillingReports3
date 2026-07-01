using EasyBillingReports3.Data.Interfaces;
using Octokit;

namespace EasyBillingReports3.Data
{
    public class PeriodLoaderGitHub : IPeriodLoader
    {
        private readonly ISettings _settings;
        private static List<Period> _workPeriods = null;

        public PeriodLoaderGitHub(ISettings settings)
        {
            _settings = settings;
            Load();
        }

        public List<Period> WorkPeriods => _workPeriods;

        public void Load()
        {
            if (_workPeriods != null)
            {
                return;
            }

            var client = new GitHubClient(new ProductHeaderValue("EasyBillingReports3"));

            try
            {
                var settingsGitHub = _settings as SettingsGitHub;

                var owner = settingsGitHub.Owner;
                var repo = _settings.Repo;

                // TODO: I know I should be awaiting, but time presses. To change in the future
                var commits = client.Repository.Commit.GetAll(owner, repo).Result;

                _workPeriods = new List<Period>();

                var commitsByShortDate = commits.GroupBy(x => x.Commit.Author.Date.DateTime.ToShortDateString());
                foreach (var kvp in commitsByShortDate)
                {
                    var dt = DateTime.Parse(kvp.Key);
                    var period = new Period()
                    {
                        Text = $"{kvp.Key} {kvp.Count()} commits"
                    };

                    foreach (var commit in kvp)
                    {
                        var activity = new Activity()
                        {
                            Name = commit.Commit.Message,
                            Dt = commit.Commit.Author.Date.DateTime
                        };

                        period.Activities.Add(activity);
                    }

                    period.Activities.Sort((x, y) => x.Dt.CompareTo(y.Dt));
                    
                    var first = period.Activities.First();
                    period.Start = first.Dt;
                    var last = period.Activities.Last();
                    period.End = last.Dt;                    

                    _workPeriods.Add(period);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching commits: {ex.Message}");
            }
        }
    }
}
