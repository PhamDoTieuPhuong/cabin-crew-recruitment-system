namespace CcrpmBackend.DTOs.Evaluation
{
    public class EvaluationScoreDto
    {
        public int CriteriaId { get; set; } // Thêm trường này
        public double Score { get; set; }
        public string Comment { get; set; } = string.Empty;
    }
}