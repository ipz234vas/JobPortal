namespace JobPortal.Models.Constants
{
    public static class ExperienceLevels
    {
        public const string Junior = "Junior";
        public const string Middle = "Middle";
        public const string Senior = "Senior";

        public static readonly List<string> All = new()
    {
        Junior,
        Middle,
        Senior
    };
    }
}