
namespace JobPortal.Models
{
	public class EFPortalRepository : IPortalRepository
	{
		private PortalDbContext _dbContext;
		public EFPortalRepository(PortalDbContext dbContext)
		{
			_dbContext = dbContext;
		}
		public IQueryable<Job> Jobs => _dbContext.Jobs;
	}
}
