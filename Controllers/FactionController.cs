using GunsStore.Data;
using GunsStore.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GunsStore.Controllers
{
    public class FactionController : Controller
    {
        private readonly GunDbContext _context;
        public FactionController(GunDbContext gunDbContext) {
        
        _context = gunDbContext;
        }
       
        public IActionResult Index()
        {
            var allFaction = _context.Factions
                           .Include(f => f.Guns) // eager load guns
                           .ToList();
            return View(allFaction);
        }
        public IActionResult Details(int id) {

            var faction = _context.Factions.Include(f => f.Guns)
                .FirstOrDefault(e => e.Id == id);
        return View(faction);

        }
        


    }
}
