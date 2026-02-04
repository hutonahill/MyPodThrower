namespace MyPodThrower.Pages;

using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Data;
using Models;

public class IndexModel : PageModel {
    private readonly ThrowerDataContext _context;
    
    // List exposed to Razor
    public List<Episode> Episodes { get; private set; } = new ();
    
    public IndexModel(ThrowerDataContext context) {
        _context = context;
    }
    
    public async Task OnGetAsync() {
        // Get newest first — typical podcast ordering
        Episodes = await _context.Episodes
           .OrderByDescending(e => e.PublishTime)
           .ToListAsync();
    }
}