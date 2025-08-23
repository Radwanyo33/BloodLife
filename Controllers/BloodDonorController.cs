using BloodDonor.Mvc.Data;
using BloodDonor.Mvc.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BloodDonor.Mvc.Controllers
{
    public class BloodDonorController : Controller
    {
        private readonly BloodDonorDbContext _context;
        private readonly IWebHostEnvironment _env;
        public BloodDonorController(BloodDonorDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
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
        public async Task<IActionResult> CreateAsync(BloodDonorCreateViewModel donor)
        {
            //ViewBag.Message = "Donor Created Successfully";
            if (!ModelState.IsValid)
                return View(donor);

            var donorEntity = new Models.BloodDonor
            {
                FullName = donor.FullName,
                BloodGroup = donor.BloodGroup,
                ContactNumber = donor.ContactNumber,
                DateOfBirth = donor.DateOfBirth,
                Weight = donor.Weight,
                Email = donor.Email,
                Address = donor.Address,
                LastDonationDate = donor.LastDonationDate
            };
            if(donor.ProfilePicture != null && donor.ProfilePicture.Length >0 )
            {

                var fileName = $"{Guid.NewGuid()}{Path.GetExtension(donor.ProfilePicture.FileName)}";
                var folderPath = Path.Combine(_env.WebRootPath, "profiles");
                if(!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }
                var fullPath = Path.Combine(folderPath, fileName);
                using (var stream = new FileStream(fullPath, FileMode.Create))
                {
                   await donor.ProfilePicture.CopyToAsync(stream);
                }
                donorEntity.ProfilePicture = fileName;
                //var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot","uploads", fileName);
                //using(var stream = new FileStream(filePath, FileMode.Create))
                //{
                //    donor.ProfilePicture.CopyTo(stream);
                //}
                //donorEntity.ProfilePicture = $"/uploads/{fileName}";
            }
            // Save the blood donor to the database
            _context.BloodDonors.Add(donorEntity);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
