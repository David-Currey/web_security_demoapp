using Microsoft.EntityFrameworkCore;
using NWebsec.AspNetCore.Mvc;
using StudentPortal.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();

// EF Core + SQLite
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Default")));

// Security headers (only when hardened)
bool vulnerable = builder.Configuration.GetValue<bool>("Vulnerable");
if (!vulnerable)
{
    builder.Services.AddControllersWithViews(options =>
    {
        options.Filters.Add(new XFrameOptionsAttribute() { Policy = XFrameOptionsPolicy.Deny });
        options.Filters.Add(new XContentTypeOptionsAttribute());
        options.Filters.Add(new ReferrerPolicyAttribute(ReferrerPolicy.NoReferrer));
        options.Filters.Add(new XDownloadOptionsAttribute());
        options.Filters.Add(new XXssProtectionAttribute { Policy = XXssProtectionPolicy.FilterEnabled, BlockMode = true });
    });
}

var app = builder.Build();

app.UseStaticFiles();
app.UseRouting();

app.MapRazorPages();

// Seed DB
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    DbInitializer.Initialize(db, app.Configuration);
}

app.Run();
