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
                    },
                    new Job
                    {
                        Title = "Java Developer",
                        Description = "Join our team of Java experts.",
                        Company = "Java Solutions Inc.",
                        Location = "Lviv, Ukraine",
                        PostedDate = DateTime.Now.AddDays(-1),
                        Salary = 5000
                    },
                    new Job
                    {
                        Title = "Frontend Engineer",
                        Description = "Expertise in HTML, CSS, and JavaScript required.",
                        Company = "Web Creatives",
                        Location = "Odesa, Ukraine",
                        PostedDate = DateTime.Now.AddDays(-2),
                        Salary = 4500
                    },
                    new Job
                    {
                        Title = "Backend Developer",
                        Description = "C# and SQL experience is a must.",
                        Company = "DataDriven Ltd.",
                        Location = "Kharkiv, Ukraine",
                        PostedDate = DateTime.Now.AddDays(-3),
                        Salary = 5500
                    },
                    new Job
                    {
                        Title = "Full Stack Developer",
                        Description = "Work on both frontend and backend projects.",
                        Company = "Innovative Tech",
                        Location = "Dnipro, Ukraine",
                        PostedDate = DateTime.Now.AddDays(-4),
                        Salary = 6000
                    },
                    new Job
                    {
                        Title = "Mobile App Developer",
                        Description = "Looking for expertise in Android and iOS development.",
                        Company = "MobileMakers",
                        Location = "Vinnytsia, Ukraine",
                        PostedDate = DateTime.Now.AddDays(-5),
                        Salary = 5200
                    },
                    new Job
                    {
                        Title = "DevOps Engineer",
                        Description = "Experience with AWS and Azure preferred.",
                        Company = "CloudWorks",
                        Location = "Poltava, Ukraine",
                        PostedDate = DateTime.Now.AddDays(-6),
                        Salary = 6500
                    },
                    new Job
                    {
                        Title = "QA Automation Engineer",
                        Description = "Strong knowledge of Selenium and test frameworks.",
                        Company = "QualityFirst",
                        Location = "Chernihiv, Ukraine",
                        PostedDate = DateTime.Now.AddDays(-7),
                        Salary = 4800
                    },
                    new Job
                    {
                        Title = "UX/UI Designer",
                        Description = "Creative designer with experience in Figma and Sketch.",
                        Company = "DesignHub",
                        Location = "Lviv, Ukraine",
                        PostedDate = DateTime.Now.AddDays(-8),
                        Salary = 4000
                    },
                    new Job
                    {
                        Title = "Project Manager",
                        Description = "Looking for an experienced project manager in IT.",
                        Company = "Agile Solutions",
                        Location = "Kyiv, Ukraine",
                        PostedDate = DateTime.Now.AddDays(-9),
                        Salary = 7000
                    },
                    new Job
                    {
                        Title = "Data Scientist",
                        Description = "Expertise in machine learning and Python required.",
                        Company = "Data Insights",
                        Location = "Kharkiv, Ukraine",
                        PostedDate = DateTime.Now.AddDays(-10),
                        Salary = 8000
                    },
                    new Job
                    {
                        Title = "System Administrator",
                        Description = "Manage and maintain our IT infrastructure.",
                        Company = "NetSecure",
                        Location = "Odesa, Ukraine",
                        PostedDate = DateTime.Now.AddDays(-11),
                        Salary = 3500
                    },
                    new Job
                    {
                        Title = "Technical Writer",
                        Description = "Produce high-quality documentation for our software products.",
                        Company = "DocuTech",
                        Location = "Dnipro, Ukraine",
                        PostedDate = DateTime.Now.AddDays(-12),
                        Salary = 3000
                    },
                    new Job
                    {
                        Title = "Business Analyst",
                        Description = "Analyze business requirements and translate them to technical solutions.",
                        Company = "Insightful Analytics",
                        Location = "Vinnytsia, Ukraine",
                        PostedDate = DateTime.Now.AddDays(-13),
                        Salary = 4500
                    },
                    new Job
                    {
                        Title = "C++ Developer",
                        Description = "Work on high-performance computing applications.",
                        Company = "TechDynamics",
                        Location = "Zhytomyr, Ukraine",
                        PostedDate = DateTime.Now.AddDays(-14),
                        Salary = 5500
                    },
                    new Job
                    {
                        Title = "Python Developer",
                        Description = "Develop scalable applications with Django and Flask.",
                        Company = "Pythonic Solutions",
                        Location = "Cherkasy, Ukraine",
                        PostedDate = DateTime.Now.AddDays(-15),
                        Salary = 5000
                    },
                    new Job
                    {
                        Title = "Ruby on Rails Developer",
                        Description = "Experience in Ruby on Rails development required.",
                        Company = "RailsFactory",
                        Location = "Lviv, Ukraine",
                        PostedDate = DateTime.Now.AddDays(-16),
                        Salary = 5200
                    },
                    new Job
                    {
                        Title = "Go Developer",
                        Description = "Looking for a Go developer to work on microservices.",
                        Company = "GoTech",
                        Location = "Kyiv, Ukraine",
                        PostedDate = DateTime.Now.AddDays(-17),
                        Salary = 6000
                    },
                    new Job
                    {
                        Title = "JavaScript Developer",
                        Description = "Experience with React and Node.js required.",
                        Company = "JS Innovations",
                        Location = "Kharkiv, Ukraine",
                        PostedDate = DateTime.Now.AddDays(-18),
                        Salary = 4800
                    },
                    new Job
                    {
                        Title = "Scrum Master",
                        Description = "Certified Scrum Master to lead agile teams.",
                        Company = "Agile Minds",
                        Location = "Odesa, Ukraine",
                        PostedDate = DateTime.Now.AddDays(-19),
                        Salary = 6500
                    },
                    new Job
                    {
                        Title = "Machine Learning Engineer",
                        Description = "Develop machine learning models for predictive analytics.",
                        Company = "ML Innovations",
                        Location = "Dnipro, Ukraine",
                        PostedDate = DateTime.Now.AddDays(-20),
                        Salary = 7500
                    }
                );
                context.SaveChanges();
            }
        }
    }
}
