namespace DoConnectApp.DTO
{
    public class QuestionDTO
    {
        public string QuestionTitle { get; set; }
        public string QuestionText { get; set; }  
        public IFormFile? ImageFile { get; set; } 
    }
}
