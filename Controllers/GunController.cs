using GunsStore.Data;
using GunsStore.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GunsStore.Controllers
{
    public class GunController : Controller
    {
        private readonly GunDbContext _context;
        public GunController(GunDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            var AllGuns=_context.Guns.Include(g=>g.faction).ToList();
           
            return View(AllGuns);
        }
        public IActionResult CreateGun()
        {
            return View();
        }
        [HttpPost]
        public IActionResult CreateGun(Gun gun)
        {
            var result = new Gun()
            {
                Name = gun.Name,
                Description = gun.Description,
              FactionId=gun.FactionId,
              ImagePath=gun.ImagePath
            };
           
                _context.Guns.Add(result);
                var sucsses = _context.SaveChanges();
                if (sucsses == 1)
                {
                    return Content("Successfully Added!");
                }

            
                return Content("Not Added!");
        }
        public IActionResult EditGun()
        {
            
            return View();
        }
        [HttpPost]
        public IActionResult EditGun(Gun gun)

        {
            var newGun = _context.Guns.Find(gun.Id);
            newGun.Name=gun.Name;
            newGun.Description=gun.Description;
            newGun.FactionId=gun.FactionId;
            newGun.ImagePath=gun.ImagePath;
            
            _context.Update(newGun);
            _context.SaveChanges();

            return Content("Updated");
        }
    
        public IActionResult Details(int id)
        {
            
            var gun = _context.Guns.Include(e=>e.faction).FirstOrDefault(e=>e.Id==id);
         
            return View(gun);
        }
        
    }
}
