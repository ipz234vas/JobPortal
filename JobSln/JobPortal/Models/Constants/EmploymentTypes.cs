namespace JobPortal.Models.Constants
{
    public static class EmploymentTypes
    {
        public const string FullTime = "Full-Time";
        public const string PartTime = "Part-Time";

        public static readonly List<string> All = new()
    {
        FullTime,
        PartTime,
    };
    }
}