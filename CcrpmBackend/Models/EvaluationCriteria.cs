using System.ComponentModel.DataAnnotations;

namespace CcrpmBackend.Models
{
    public class EvaluationCriteria
    {
        [Key]
        public int CriteriaID { get; set; }
        public string Name { get; set; } = string.Empty;
        
        // QUAN TRỌNG: Đổi sang string để khớp với Controller
        public string Type { get; set; } = string.Empty; 
        
        public int MaxScore { get; set; }
        public string Description { get; set; } = string.Empty;
    }
}