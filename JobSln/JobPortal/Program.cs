using JobPortal.Data.Contexts;
using JobPortal.Data.Entities;
using JobPortal.Data.Factory;
using JobPortal.Data.Repositories;
using JobPortal.Data.Seeding;
using JobPortal.Data.Services;
using JobPortal.Hubs;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<PortalDbContext>(opts =>
{
    opts.UseSqlServer(builder.Configuration["ConnectionStrings:JobPortalConnection"]);
});

builder.Services.AddDbContext<AppIdentityDbContext>(opt =>
    opt.UseSqlServer(
        builder.Configuration["ConnectionStrings:IdentityConnection"]
    ));

builder.Services.AddIdentity<ApplicationUser, IdentityRole>()
    .AddEntityFrameworkStores<AppIdentityDbContext>()
    .AddDefaultTokenProviders();

builder.Services.Configure<IdentityOptions>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequireUppercase = true;
    options.Password.RequiredLength = 8;
    options.Password.RequireNonAlphanumeric = false;

    options.User.RequireUniqueEmail = true;
});

builder.Services.AddScoped<IEmailSender, EmailSender>();
builder.Services.AddScoped<IRepository<Job>, EFRepository<Job>>();
builder.Services.AddScoped<IRepository<JobApplication>, EFRepository<JobApplication>>();
builder.Services.AddRazorPages();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession();
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.AccessDeniedPath = "/Account/AccessDenied"; 
        options.LoginPath = "/Account/Login";
    });

builder.Services.AddScoped<IUserClaimsPrincipalFactory<ApplicationUser>, CustomClaimsPrincipalFactory>();
builder.Services.AddSignalR();

var app = builder.Build();

app.UseStaticFiles();
app.UseSession();

app.UseAuthentication();
app.UseAuthorization();

app.MapDefaultControllerRoute();
app.MapRazorPages();
app.MapHub<PortalHub>("/portalhub");

SeedData.EnsurePopulated(app);

app.Run();