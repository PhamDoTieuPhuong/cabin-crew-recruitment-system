using System.ComponentModel.DataAnnotations;

namespace CcrpmBackend.DTOs.Candidate
{
    public class UpdateProfileDto
    {
        [Phone]
        public string? PhoneNumber { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string? Address { get; set; }
        
        [Range(100, 250)]
        public double? Height { get; set; }
        
        [Range(30, 150)]
        public double? Weight { get; set; }
        
        public string? IdentificationNumber { get; set; }
    }
}