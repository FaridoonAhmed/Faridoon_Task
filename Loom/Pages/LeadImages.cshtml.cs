using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Loom.Data;
using Loom.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;

public class LeadImagesModel : PageModel
{
    private readonly LoomDbContext _db;
    public LeadImagesModel(LoomDbContext db) { _db = db; }
    [BindProperty(SupportsGet = true)] public int Id { get; set; }
    public List<LeadImage> Images { get; set; } = new();
    [BindProperty] public List<IFormFile> ImagesUpload { get; set; }
    public string Error { get; set; }
    public async Task OnGetAsync()
    {
        Images = await _db.LeadImages.Where(i => i.LeadId == Id).ToListAsync();
    }
    public async Task<IActionResult> OnPostAsync()
    {
        var lead = await _db.Leads.Include(l => l.Images).FirstOrDefaultAsync(l => l.Id == Id);
        if (lead == null) return NotFound();
        if (lead.Images.Count + (ImagesUpload?.Count ?? 0) > 10)
        {
            await OnGetAsync();
            Error = "Maximum 10 images allowed.";
            return Page();
        }
        if (ImagesUpload != null)
        {
            foreach (var file in ImagesUpload)
            {
                using var ms = new MemoryStream();
                await file.CopyToAsync(ms);
                var base64 = Convert.ToBase64String(ms.ToArray());
                lead.Images.Add(new LeadImage { Base64Data = base64 });
            }
            await _db.SaveChangesAsync();
        }
        return RedirectToPage(new { id = Id });
    }
    public async Task<IActionResult> OnPostDeleteAsync(int imageId)
    {
        var img = await _db.LeadImages.FirstOrDefaultAsync(i => i.Id == imageId && i.LeadId == Id);
        if (img != null)
        {
            _db.LeadImages.Remove(img);
            await _db.SaveChangesAsync();
        }
        return RedirectToPage(new { id = Id });
    }
}
