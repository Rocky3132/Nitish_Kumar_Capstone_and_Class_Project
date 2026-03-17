
using DoConnectApp.DTO;
using DoConnectModel.Model;
using DoConnectRepo.IRepository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace DoConnectApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class QuestionController : ControllerBase
    {
        private readonly IQuestionRepository _repo;
        private readonly IWebHostEnvironment _env;

        public QuestionController(IQuestionRepository repo, IWebHostEnvironment env)
        {
            _repo = repo;
            _env = env;
        }

        [Authorize(Roles = "User")]
        [HttpPost("ask")]
        public async Task<IActionResult> Ask([FromForm] QuestionDTO dto)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);

            var question = new Question
            {
                QuestionTitle = dto.QuestionTitle,
                QuestionText = dto.QuestionText,
                UserId = userId,
                Status = "Pending"
            };

            await _repo.AddQuestion(question);

            if (dto.ImageFile != null)
            {
                string fileName = Guid.NewGuid().ToString() + "_" + dto.ImageFile.FileName;
                string folder = Path.Combine(_env.WebRootPath, "uploads");
                if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);

                string path = Path.Combine(folder, fileName);
                using (var stream = new FileStream(path, FileMode.Create))
                {
                    await dto.ImageFile.CopyToAsync(stream);
                }

                await _repo.AddImage(new Image
                {
                    ImagePath = "/uploads/" + fileName,
                    QuestionId = question.QuestionId
                });
            }
            return Ok(new { message = "Question submitted. Awaiting Admin Approval." });
        }

   
        [Authorize(Roles = "User")]
        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string query)
        {
            return Ok(await _repo.SearchQuestions(query));
        }

        [Authorize(Roles = "User")]
        [HttpGet("all-approved")]
        public async Task<IActionResult> GetApproved()
        {
            return Ok(await _repo.GetApprovedQuestions());
        }

      
        [Authorize(Roles = "User")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var question = await _repo.GetQuestionById(id);
            if (question == null)
            {
                return NotFound(new { message = "Question not found" });
            }
            return Ok(question);
        }

 
        [Authorize(Roles = "Admin")]
        [HttpGet("pending")]
        public async Task<IActionResult> GetPending()
        {
            return Ok(await _repo.GetPendingQuestions());
        }

        [Authorize(Roles = "Admin")]
        [HttpPatch("approve/{id}")]
        public async Task<IActionResult> Approve(int id, [FromBody] string status)
        {
           
            
            var q = await _repo.GetRawQuestionById(id);
            if (q == null) return NotFound(new { message = "Question not found" });

            q.Status = status;
            await _repo.UpdateQuestion(q);
            return Ok(new { message = $"Question is now {status}" });
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            
            var q = await _repo.GetRawQuestionById(id);
            if (q == null) return NotFound(new { message = "Question not found" });

            await _repo.DeleteQuestion(id);
            return Ok(new { message = "Question deleted by admin" });
        }
    }
}



