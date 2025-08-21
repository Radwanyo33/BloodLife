using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BloodDonor.Mvc.Models
{
    public class BloodDonor
    {
        [Key]
        public int Id { get; set; }
        public required string FullName { get; set; }
        public required BloodGroup BloodGroup { get; set; }

        [Phone]
        [StringLength(15, MinimumLength = 10)]
        public required string ContactNumber { get; set; }
        public required DateTime DateOfBirth { get; set; }

        [Range(40, 150)]
        [Display(Name ="Weight(kg)")]
        public float Weight { get; set; }

        [EmailAddress]
        public required string Email { get; set; }
        public string? Address { get; set; }
        public DateTime? LastDonationDate { get; set; }

        public string? ProfilePicture { get; set; }
        public Collection<Donation> Donations { get; set; } = new Collection<Donation>();
    }

    public enum BloodGroup
    {
        APositive,
        ANegative,
        BPositive,
        BNegative,
        ABPositive,
        ABNegative,
        OPositive,
        ONegative
    }

    public class Donation
    {
        [Key]
        public int Id { get; set; }
        // public required BloodDonor Donor { get; set; }
        public required DateTime DonationDate { get; set; }

        [ForeignKey("BloodDonor")]
        public required int BloodDonorId { get; set; } // Foreign key to the BloodDonor
    }
}
