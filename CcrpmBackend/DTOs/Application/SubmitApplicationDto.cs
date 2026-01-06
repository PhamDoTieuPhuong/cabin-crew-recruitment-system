using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace CcrpmBackend.DTOs.Application
{
    public class SubmitApplicationDto
    {
        [Required]
        public int CampaignId { get; set; }

        [Required]
        public double Height { get; set; }

        [Required]
        public double Weight { get; set; }

        public IFormFile? ResumeFile { get; set; }
        public IFormFile? IdentityCardFile { get; set; }
    }
}