namespace JobPortal.Models
{
    public class DeleteButtonModel
    {
        public long? Id { get; set; }
        public string Action { get; set; } = "Delete";
        public string Controller { get; set; } = "Job";
        public string? ButtonText { get; set; } = null;
        public string? IconClass { get; set; } = null;
        public string ButtonClass { get; set; } = "btn btn-sm btn-outline-danger";
        public string FormClass { get; set; } = "d-inline";
        public bool ShowText { get; set; } = true;
    }
}
