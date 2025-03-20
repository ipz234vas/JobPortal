using Microsoft.EntityFrameworkCore;

namespace JobPortal.Models
{
	public static class SeedData
	{
		public static void EnsurePopulated(IApplicationBuilder app)
		{
			PortalDbContext context = app.ApplicationServices.
				CreateScope().ServiceProvider.
				GetRequiredService<PortalDbContext>();

			if (context.Database.GetPendingMigrations().Any())
			{
				context.Database.Migrate();
			}

			if (!context.Jobs.Any())
			{
				context.Jobs.AddRange(
					new Job
					{
						Title = "ASP.NET Junior Developer",
						Description = "Looking for a young and ambitious ASP.NET developer.",
						Company = "ASP.NET Programming Company",
						Location = "Kyiv, Ukraine",
						PostedDate = DateTime.Now,
						Salary = 300
					},
					new Job
					{
						Title = "PHP Senior Developer",
						Description = "Looking for an old and wise PHP developer.",
						Company = "PHP Programming Company",
						Location = "Zhytomyr, Ukraine",
						PostedDate = DateTime.Now,
						Salary = 7000
					});
				context.SaveChanges();
			}
		}
	}
}