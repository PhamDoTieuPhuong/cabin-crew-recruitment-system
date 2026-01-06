using System.ComponentModel.DataAnnotations;

namespace CcrpmBackend.DTOs.Promotion
{
    public class StartTestDto
    {
        [Required]
        public int ApplicationID { get; set; }
        
        [Required]
        public int TestID { get; set; }
    }
}