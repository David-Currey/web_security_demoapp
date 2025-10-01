using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using StudentPortal.Data;
using StudentPortal.Models;

namespace StudentPortal.Pages.Courses;

public class IndexModel(AppDbContext db, IConfiguration config) : PageModel
{
    public List<Course> Results { get; set; } = new();
    [BindProperty(SupportsGet = true)] public string? q { get; set; }
    public bool Vulnerable { get; } = config.GetValue<bool>("Vulnerable");

    public async Task OnGet()
    {
        string term = q ?? "";
        Results = await db.Courses
            .Where(c => c.Title.Contains(term) || c.Code.Contains(term))
            .OrderBy(c => c.Code)
            .ToListAsync();
    }
}
