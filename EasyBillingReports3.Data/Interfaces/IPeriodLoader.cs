namespace EasyBillingReports3.Data
{
    public interface IPeriodLoader
    {
        Task Load();

        List<Period> WorkPeriods { get; }
    }
}
