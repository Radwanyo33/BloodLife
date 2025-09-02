using BloodDonor.Mvc.Data;
using BloodDonor.Mvc.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Drawing;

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
        public IActionResult Index(string bloodGroup, string address, bool? isEligibleToDonate)
        {
            IQueryable<Models.BloodDonor> query = _context.BloodDonors;
            if(!string.IsNullOrEmpty(bloodGroup))
            {
                query = query.Where(d => d.BloodGroup.ToString() == bloodGroup);
                //if(Enum.TryParse<BloodGroup>(bloodGroup, out var bg))
                //{
                //    query = query.Where(d => d.BloodGroup == bg);
                //}
            }
            if(!string.IsNullOrEmpty(address))
            {
                query = query.Where(d => d.Address != null && d.Address.Contains(address));
            }
            var donors = query.Select(d => new BloodDonorListViewModel 
            {
                Id = d.Id,
                FullName = d.FullName,
                ContactNumber = d.ContactNumber,
                Age = DateTime.Now.Year - d.DateOfBirth.Year,
                Email = d.Email,
                BloodGroup = d.BloodGroup.ToString(),
                Address = d.Address,
                LastDonationDate = d.LastDonationDate.HasValue ? $"{(DateTime.Today - d.LastDonationDate.Value).Days} days ago" : "Never",
                ProfilePicture = d.ProfilePicture,
                IsEligibleToDonate = (d.Weight>=40 && d.Weight <= 150) && (!d.LastDonationDate.HasValue || (DateTime.Now - d.LastDonationDate.Value).TotalDays >= 90)
            }).ToList();

            if(isEligibleToDonate.HasValue)
            {
                donors = donors.Where(d => d.IsEligibleToDonate == isEligibleToDonate).ToList();
            }

            return View(donors);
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
                donorEntity.ProfilePicture = Path.Combine("profiles", fileName);

            }
            // Save the blood donor to the database
            _context.BloodDonors.Add(donorEntity);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
        public IActionResult Details(int id)
        {
            var donor = _context.BloodDonors.FirstOrDefault(d=>d.Id == id);
            if(donor == null)
            {
                return NotFound();
            }
            var donorViewModel = new BloodDonorListViewModel
            {
                Id = donor.Id,
                FullName = donor.FullName,
                ContactNumber = donor.ContactNumber,
                Age = DateTime.Now.Year - donor.DateOfBirth.Year,
                Email = donor.Email,
                BloodGroup = donor.BloodGroup.ToString(),
                Address = donor.Address,
                LastDonationDate = donor.LastDonationDate.HasValue ? $"{(DateTime.Today - donor.LastDonationDate.Value).Days} days ago" : "Never",
                ProfilePicture = donor.ProfilePicture,
                IsEligibleToDonate = (donor.Weight >= 40 && donor.Weight <= 150) && (!donor.LastDonationDate.HasValue || (DateTime.Now - donor.LastDonationDate.Value).TotalDays >= 90)
            };
            return View(donorViewModel);
        }

        public IActionResult Edit(int id)
        {
            var donor = _context.BloodDonors.FirstOrDefault(d => d.Id == id);
            if (donor == null)
            {
                return NotFound();
            }
            var donorEditModel = new BloodDonorEditViewModel
            {
                Id = donor.Id,
                FullName = donor.FullName,
                ContactNumber = donor.ContactNumber,
                DateOfBirth = donor.DateOfBirth,
                Email = donor.Email,
                BloodGroup = donor.BloodGroup,
                Address = donor.Address,
                LastDonationDate = donor.LastDonationDate,
                ExistingProfilePicture = donor.ProfilePicture
            };
            
            return View(donorEditModel);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(BloodDonorEditViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            // Retrieve the existing donor from the database
            var donorEntity = await _context.BloodDonors.FindAsync(model.Id);

            if (donorEntity == null)
            {
                return NotFound();
            }

            // Update the properties
            donorEntity.FullName = model.FullName;
            donorEntity.BloodGroup = model.BloodGroup;
            donorEntity.ContactNumber = model.ContactNumber;
            donorEntity.DateOfBirth = model.DateOfBirth;
            donorEntity.Weight = model.Weight;
            donorEntity.Email = model.Email;
            donorEntity.Address = model.Address;
            donorEntity.LastDonationDate = model.LastDonationDate;

            if (model.ProfilePicture != null && model.ProfilePicture.Length > 0)
            {
                var fileName = $"{Guid.NewGuid()}{Path.GetExtension(model.ProfilePicture.FileName)}";
                var folderPath = Path.Combine(_env.WebRootPath, "profiles");

                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                var fullPath = Path.Combine(folderPath, fileName);
                using (var stream = new FileStream(fullPath, FileMode.Create))
                {
                    await model.ProfilePicture.CopyToAsync(stream);
                }

                // Delete the old profile picture if it exists
                if (!string.IsNullOrEmpty(donorEntity.ProfilePicture))
                {
                    var oldImagePath = Path.Combine(_env.WebRootPath, donorEntity.ProfilePicture);
                    if (System.IO.File.Exists(oldImagePath))
                    {
                        System.IO.File.Delete(oldImagePath);
                    }
                }

                donorEntity.ProfilePicture = Path.Combine("profiles", fileName);
            }

            // Mark the entity as modified and save changes
            _context.BloodDonors.Update(donorEntity);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }
        public IActionResult Delete(int id)
        {
            var donor = _context.BloodDonors.FirstOrDefault(d => d.Id == id);
            if (donor == null)
            {
                return NotFound();
            }
            var donorViewModel = new BloodDonorListViewModel
            {
                Id = donor.Id,
                FullName = donor.FullName,
                ContactNumber = donor.ContactNumber,
                Age = DateTime.Now.Year - donor.DateOfBirth.Year,
                Email = donor.Email,
                BloodGroup = donor.BloodGroup.ToString(),
                Address = donor.Address,
                LastDonationDate = donor.LastDonationDate.HasValue ? $"{(DateTime.Today - donor.LastDonationDate.Value).Days} days ago" : "Never",
                ProfilePicture = donor.ProfilePicture,
                IsEligibleToDonate = (donor.Weight >= 40 && donor.Weight <= 150) && (!donor.LastDonationDate.HasValue || (DateTime.Now - donor.LastDonationDate.Value).TotalDays >= 90)
            };
            return View(donorViewModel);
        }
        [HttpDelete]
        [ActionName("DeleteConfirmed")]
        public IActionResult DeleteConfirmed(int id)
        {
            var donor = _context.BloodDonors.FirstOrDefault(d => d.Id == id);
            if (donor == null)
            {
                return NotFound();
            }
            _context.BloodDonors.Remove(donor);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
