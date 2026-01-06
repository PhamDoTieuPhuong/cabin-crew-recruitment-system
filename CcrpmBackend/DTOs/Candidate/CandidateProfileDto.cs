namespace CcrpmBackend.DTOs.Candidate
{
    public class CandidateProfileDto
    {
        public int UserID { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string? Address { get; set; }
        public double? Height { get; set; }
        public double? Weight { get; set; }
        public string? IdentificationNumber { get; set; } // CCCD/CMND
        public string? AvatarUrl { get; set; }
    }
}