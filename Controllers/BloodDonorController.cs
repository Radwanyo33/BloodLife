using BloodDonor.Mvc.Data;
using BloodDonor.Mvc.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BloodDonor.Mvc.Controllers
{
    public class BloodDonorController : Controller
    {
        private readonly BloodDonorDbContext _context;
        public BloodDonorController(BloodDonorDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Create()
        {
            ViewBag.BloodGroups = new SelectList(Enum.GetValues(typeof(BloodGroup)));
            return View();
        }


        [HttpPost]
        public IActionResult Create(Models.BloodDonor donor)
        {
            if (ModelState.IsValid)
            {
                // Save the blood donor to the database
                 _context.BloodDonors.Add(donor);
                 _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(donor);
        }
    }
}
