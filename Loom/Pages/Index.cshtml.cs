using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Loom.Data;
using Loom.Models;
using System.Threading.Tasks;

namespace Loom.Pages
{
    public class IndexModel : PageModel
    {
        private readonly LoomDbContext _db;
        public IndexModel(LoomDbContext db) { _db = db; }
        public async Task OnGetAsync()
        {
            if (!await _db.Customers.AnyAsync())
            {
                _db.Customers.Add(new Customer { Name = "Demo Customer" });
                _db.Leads.Add(new Lead { Name = "Demo Lead" });
                await _db.SaveChangesAsync();
            }
        }
    }
}
