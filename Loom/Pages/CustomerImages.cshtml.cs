using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Loom.Data;
using Loom.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;

public class CustomerImagesModel : PageModel
{
    private readonly LoomDbContext _db;
    public CustomerImagesModel(LoomDbContext db) { _db = db; }
    [BindProperty(SupportsGet = true)] public int Id { get; set; }
    public List<CustomerImage> Images { get; set; } = new();
    [BindProperty] public List<IFormFile> ImagesUpload { get; set; }
    public string Error { get; set; }
    public async Task OnGetAsync()
    {
        Images = await _db.CustomerImages.Where(i => i.CustomerId == Id).ToListAsync();
    }
    public async Task<IActionResult> OnPostAsync()
    {
        var customer = await _db.Customers.Include(c => c.Images).FirstOrDefaultAsync(c => c.Id == Id);
        if (customer == null) return NotFound();
        if (customer.Images.Count + (ImagesUpload?.Count ?? 0) > 10)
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
                customer.Images.Add(new CustomerImage { Base64Data = base64 });
            }
            await _db.SaveChangesAsync();
        }
        return RedirectToPage(new { id = Id });
    }
    public async Task<IActionResult> OnPostDeleteAsync(int imageId)
    {
        var img = await _db.CustomerImages.FirstOrDefaultAsync(i => i.Id == imageId && i.CustomerId == Id);
        if (img != null)
        {
            _db.CustomerImages.Remove(img);
            await _db.SaveChangesAsync();
        }
        return RedirectToPage(new { id = Id });
    }
}
