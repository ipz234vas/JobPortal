namespace JobPortal.Models.Constants
{
    public static class RoleNames
    {
        public const string Admin = "Admin";
        public const string Employer = "Employer";
        public const string Candidate = "Candidate";

        public static readonly List<string> All = new()
        {
            Admin,
            Employer,
            Candidate
        };

        public static readonly List<string> Available = new()
        {
            Employer,
            Candidate
        };
    }
}