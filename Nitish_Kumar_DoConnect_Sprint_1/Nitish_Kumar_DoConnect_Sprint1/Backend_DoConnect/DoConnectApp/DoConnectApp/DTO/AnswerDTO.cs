namespace DoConnectApp.DTO
{
    public class AnswerDTO
    {
        public string AnswerText { get; set; }
        public int QuestionId { get; set; }
        public IFormFile? ImageFile { get; set; }
    }
}
