using JobPortal.Data.Constants;
using JobPortal.Data.Contexts;
using JobPortal.Data.Entities;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace JobPortal.Data.Seeding
{
    public static class SeedData
    {
        public static void EnsurePopulated(IApplicationBuilder app)
        {
            using var scope = app.ApplicationServices.CreateScope();
            var services = scope.ServiceProvider;

            var portalContext = services.GetRequiredService<PortalDbContext>();
            if (portalContext.Database.GetPendingMigrations().Any())
            {
                portalContext.Database.Migrate();
            }

            if (!portalContext.Jobs.Any())
            {
                portalContext.Jobs.AddRange(
                    new Job { Title = "ASP.NET Junior Developer", Description = "Looking for a young and ambitious ASP.NET developer.", Company = "Tech Solutions", Location = "Kyiv, Ukraine", PostedDate = DateTime.Now, Salary = 3000, EmploymentType = "Full-time", ExperienceLevel = "Junior", Category = "IT & Software Development" },
                    new Job { Title = "Frontend Engineer", Description = "Expertise in HTML, CSS, and JavaScript required.", Company = "Web Creatives", Location = "Odesa, Ukraine", PostedDate = DateTime.Now.AddDays(-2), Salary = 4500, EmploymentType = "Full-time", ExperienceLevel = "Middle", Category = "IT & Software Development" },
                    new Job { Title = "DevOps Engineer", Description = "Experience with AWS and Azure preferred.", Company = "CloudWorks", Location = "Poltava, Ukraine", PostedDate = DateTime.Now.AddDays(-6), Salary = 6500, EmploymentType = "Full-time", ExperienceLevel = "Senior", Category = "IT & Software Development" },
                    new Job { Title = "Digital Marketing Specialist", Description = "SEO and social media management experience required.", Company = "Marketing Experts", Location = "Lviv, Ukraine", PostedDate = DateTime.Now.AddDays(-3), Salary = 4000, EmploymentType = "Full-time", ExperienceLevel = "Middle", Category = "Marketing & Design" },
                    new Job { Title = "Graphic Designer", Description = "Strong skills in Photoshop and Illustrator.", Company = "Creative Studio", Location = "Dnipro, Ukraine", PostedDate = DateTime.Now.AddDays(-5), Salary = 3800, EmploymentType = "Part-time", ExperienceLevel = "Junior", Category = "Marketing & Design" },
                    new Job { Title = "UI/UX Designer", Description = "Experience with Figma and user experience research.", Company = "DesignHub", Location = "Zhytomyr, Ukraine", PostedDate = DateTime.Now.AddDays(-7), Salary = 4500, EmploymentType = "Full-time", ExperienceLevel = "Middle", Category = "Marketing & Design" },
                    new Job { Title = "Financial Analyst", Description = "Analyze financial statements and market trends.", Company = "FinanceCorp", Location = "Kyiv, Ukraine", PostedDate = DateTime.Now.AddDays(-4), Salary = 6000, EmploymentType = "Full-time", ExperienceLevel = "Senior", Category = "Finance & Business Analysis" },
                    new Job { Title = "Business Analyst", Description = "Translate business needs into technical solutions.", Company = "Analytics Solutions", Location = "Kharkiv, Ukraine", PostedDate = DateTime.Now.AddDays(-8), Salary = 5000, EmploymentType = "Full-time", ExperienceLevel = "Middle", Category = "Finance & Business Analysis" },
                    new Job { Title = "Accountant", Description = "Prepare financial reports and tax documentation.", Company = "Accounting Services", Location = "Vinnytsia, Ukraine", PostedDate = DateTime.Now.AddDays(-9), Salary = 4500, EmploymentType = "Part-time", ExperienceLevel = "Junior", Category = "Finance & Business Analysis" },
                    new Job { Title = "Mechanical Engineer", Description = "Experience in CAD software and product design.", Company = "Manufacturing Corp", Location = "Lviv, Ukraine", PostedDate = DateTime.Now.AddDays(-10), Salary = 7000, EmploymentType = "Full-time", ExperienceLevel = "Senior", Category = "Engineering & Manufacturing" },
                    new Job { Title = "Electrical Engineer", Description = "Work with circuit design and power systems.", Company = "ElectroTech", Location = "Kharkiv, Ukraine", PostedDate = DateTime.Now.AddDays(-11), Salary = 6500, EmploymentType = "Full-time", ExperienceLevel = "Middle", Category = "Engineering & Manufacturing" },
                    new Job { Title = "Quality Control Specialist", Description = "Ensure product meets industry standards.", Company = "Quality Assurance Ltd.", Location = "Odesa, Ukraine", PostedDate = DateTime.Now.AddDays(-12), Salary = 4200, EmploymentType = "Full-time", ExperienceLevel = "Junior", Category = "Engineering & Manufacturing" }
                );
                portalContext.SaveChanges();
            }

            var identityContext = services.GetRequiredService<AppIdentityDbContext>();
            if (identityContext.Database.GetPendingMigrations().Any())
            {
                identityContext.Database.Migrate();
            }

            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

            foreach (var role in new[] { RoleNames.Admin, RoleNames.Employer, RoleNames.Candidate })
            {
                if (!roleManager.RoleExistsAsync(role).GetAwaiter().GetResult())
                {
                    roleManager.CreateAsync(new IdentityRole(role)).GetAwaiter().GetResult();
                }
            }

            var adminEmail = "admin@jobportal.com";
            var adminUser = userManager.FindByEmailAsync(adminEmail).GetAwaiter().GetResult();
            if (adminUser == null)
            {
                adminUser = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FirstName = "Super",
                    LastName = "Admin"
                };
                var result = userManager.CreateAsync(adminUser, "Admin123!").GetAwaiter().GetResult();
                if (result.Succeeded)
                {
                    userManager.AddToRoleAsync(adminUser, RoleNames.Admin).GetAwaiter().GetResult();
                }
            }
        }
    }
}
