using System.ComponentModel.DataAnnotations;

namespace BloodDonor.Mvc.Models
{
    public class BloodDonorListViewModel
    {
        public int Id { get; set; }
        public required string FullName { get; set; }
        public required string BloodGroup { get; set; }
        public required string ContactNumber { get; set; }
        public required int Age { get; set; }
        public required string Email { get; set; }
        public string? Address { get; set; }
        public string? LastDonationDate { get; set; }

        public string? ProfilePicture { get; set; }
        public bool IsEligibleToDonate { get; set; }//=> !LastDonationDate.HasValue || (DateTime.Now - LastDonationDate.Value).TotalDays >= 90;
    }
}
