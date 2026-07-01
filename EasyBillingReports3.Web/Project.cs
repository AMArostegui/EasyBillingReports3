namespace EasyBillingReports3
{
    public enum ProjectLst
    {
        SecurityCompany,
        GradingCompany
    }

    public class Project
    {
        public ProjectLst Selected { get; set; } = ProjectLst.GradingCompany;
    }

    public static class ProjectEm
    {
        public static string ToDesc(this ProjectLst project)
        {
            return project switch
            {
                ProjectLst.SecurityCompany => "Security Company",
                ProjectLst.GradingCompany => "Grading Company",
                _ => throw new NotImplementedException(),
            };
        }

        public static ProjectLst ToEnum(this string project)
        {
            return project switch
            {
                "Security Company" => ProjectLst.SecurityCompany,
                "Grading Company" => ProjectLst.GradingCompany,
                _ => throw new NotImplementedException(),
            };
        }
    }
}