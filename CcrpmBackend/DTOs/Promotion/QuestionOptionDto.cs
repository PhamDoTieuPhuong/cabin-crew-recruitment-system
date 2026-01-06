namespace CcrpmBackend.DTOs.Promotion
{
    public class QuestionOptionDto
    {
        public int OptionID { get; set; }
        public string OptionText { get; set; } = string.Empty;
        public bool IsCorrect { get; set; }
    }
}