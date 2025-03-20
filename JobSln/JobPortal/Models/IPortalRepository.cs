namespace JobPortal.Models
{
	public interface IPortalRepository
	{
		IQueryable<Job> Jobs { get; }
	}
}
