using Microsoft.EntityFrameworkCore;

namespace JobPortal.Models
{
    public static class SeedData
    {
        public static void EnsurePopulated(IApplicationBuilder app)
        {
            PortalDbContext context = app.ApplicationServices
                .CreateScope().ServiceProvider
                .GetRequiredService<PortalDbContext>();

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
                        Company = "Tech Solutions",
                        Location = "Kyiv, Ukraine",
                        PostedDate = DateTime.Now,
                        Salary = 3000,
                        EmploymentType = "Full-time",
                        ExperienceLevel = "Junior",
                        Category = "IT & Software Development"
                    },
                    new Job
                    {
                        Title = "Frontend Engineer",
                        Description = "Expertise in HTML, CSS, and JavaScript required.",
                        Company = "Web Creatives",
                        Location = "Odesa, Ukraine",
                        PostedDate = DateTime.Now.AddDays(-2),
                        Salary = 4500,
                        EmploymentType = "Full-time",
                        ExperienceLevel = "Middle",
                        Category = "IT & Software Development"
                    },
                    new Job
                    {
                        Title = "DevOps Engineer",
                        Description = "Experience with AWS and Azure preferred.",
                        Company = "CloudWorks",
                        Location = "Poltava, Ukraine",
                        PostedDate = DateTime.Now.AddDays(-6),
                        Salary = 6500,
                        EmploymentType = "Full-time",
                        ExperienceLevel = "Senior",
                        Category = "IT & Software Development"
                    },

                    new Job
                    {
                        Title = "Digital Marketing Specialist",
                        Description = "SEO and social media management experience required.",
                        Company = "Marketing Experts",
                        Location = "Lviv, Ukraine",
                        PostedDate = DateTime.Now.AddDays(-3),
                        Salary = 4000,
                        EmploymentType = "Full-time",
                        ExperienceLevel = "Middle",
                        Category = "Marketing & Design"
                    },
                    new Job
                    {
                        Title = "Graphic Designer",
                        Description = "Strong skills in Photoshop and Illustrator.",
                        Company = "Creative Studio",
                        Location = "Dnipro, Ukraine",
                        PostedDate = DateTime.Now.AddDays(-5),
                        Salary = 3800,
                        EmploymentType = "Part-time",
                        ExperienceLevel = "Junior",
                        Category = "Marketing & Design"
                    },
                    new Job
                    {
                        Title = "UI/UX Designer",
                        Description = "Experience with Figma and user experience research.",
                        Company = "DesignHub",
                        Location = "Zhytomyr, Ukraine",
                        PostedDate = DateTime.Now.AddDays(-7),
                        Salary = 4500,
                        EmploymentType = "Full-time",
                        ExperienceLevel = "Middle",
                        Category = "Marketing & Design"
                    },

                    new Job
                    {
                        Title = "Financial Analyst",
                        Description = "Analyze financial statements and market trends.",
                        Company = "FinanceCorp",
                        Location = "Kyiv, Ukraine",
                        PostedDate = DateTime.Now.AddDays(-4),
                        Salary = 6000,
                        EmploymentType = "Full-time",
                        ExperienceLevel = "Senior",
                        Category = "Finance & Business Analysis"
                    },
                    new Job
                    {
                        Title = "Business Analyst",
                        Description = "Translate business needs into technical solutions.",
                        Company = "Analytics Solutions",
                        Location = "Kharkiv, Ukraine",
                        PostedDate = DateTime.Now.AddDays(-8),
                        Salary = 5000,
                        EmploymentType = "Full-time",
                        ExperienceLevel = "Middle",
                        Category = "Finance & Business Analysis"
                    },
                    new Job
                    {
                        Title = "Accountant",
                        Description = "Prepare financial reports and tax documentation.",
                        Company = "Accounting Services",
                        Location = "Vinnytsia, Ukraine",
                        PostedDate = DateTime.Now.AddDays(-9),
                        Salary = 4500,
                        EmploymentType = "Part-time",
                        ExperienceLevel = "Junior",
                        Category = "Finance & Business Analysis"
                    },

                    new Job
                    {
                        Title = "Mechanical Engineer",
                        Description = "Experience in CAD software and product design.",
                        Company = "Manufacturing Corp",
                        Location = "Lviv, Ukraine",
                        PostedDate = DateTime.Now.AddDays(-10),
                        Salary = 7000,
                        EmploymentType = "Full-time",
                        ExperienceLevel = "Senior",
                        Category = "Engineering & Manufacturing"
                    },
                    new Job
                    {
                        Title = "Electrical Engineer",
                        Description = "Work with circuit design and power systems.",
                        Company = "ElectroTech",
                        Location = "Kharkiv, Ukraine",
                        PostedDate = DateTime.Now.AddDays(-11),
                        Salary = 6500,
                        EmploymentType = "Full-time",
                        ExperienceLevel = "Middle",
                        Category = "Engineering & Manufacturing"
                    },
                    new Job
                    {
                        Title = "Quality Control Specialist",
                        Description = "Ensure product meets industry standards.",
                        Company = "Quality Assurance Ltd.",
                        Location = "Odesa, Ukraine",
                        PostedDate = DateTime.Now.AddDays(-12),
                        Salary = 4200,
                        EmploymentType = "Full-time",
                        ExperienceLevel = "Junior",
                        Category = "Engineering & Manufacturing"
                    }
                );
                context.SaveChanges();
            }
        }
    }
}
