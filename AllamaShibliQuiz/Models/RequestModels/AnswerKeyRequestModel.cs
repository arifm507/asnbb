namespace AllamaShibliQuiz.Models.RequestModels
{
    public class AnswerKeyRequestModel
    {
        /// <summary>Paper code: 2126 = 21 Nov 2026 exam, 2226 = 22 Nov 2026 exam.</summary>
        public int PaperCode { get; set; }
        public int Class { get; set; }
        public string? Series { get; set; }
    }
}
