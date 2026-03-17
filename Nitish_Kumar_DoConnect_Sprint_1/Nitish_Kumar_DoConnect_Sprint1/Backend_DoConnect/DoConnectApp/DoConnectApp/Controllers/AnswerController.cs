
using DoConnectApp.DTO;
using DoConnectModel.Model;
using DoConnectRepo.IRepository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace DoConnectApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AnswerController : ControllerBase
    {
        private readonly IAnswerRepository _repo;
        private readonly IWebHostEnvironment _env;

        public AnswerController(IAnswerRepository repo, IWebHostEnvironment env)
        {
            _repo = repo;
            _env = env;
        }

        [Authorize(Roles = "User")]
        [HttpPost("submit-answer")]
        public async Task<IActionResult> SubmitAnswer([FromForm] AnswerDTO dto)
        {
            try
            {
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
                if (userIdClaim == null) return Unauthorized("User not identified.");

                var userId = int.Parse(userIdClaim.Value);

               
                var answer = new Answer
                {
                    AnswerText = dto.AnswerText,
                    QuestionId = dto.QuestionId,
                    UserId = userId,
                    Status = "Pending"
                };

               
                await _repo.AddAnswer(answer);

             
                if (dto.ImageFile != null && dto.ImageFile.Length > 0)
                {
                    string fileName = Guid.NewGuid().ToString() + Path.GetExtension(dto.ImageFile.FileName);
                    string folder = Path.Combine(_env.WebRootPath, "uploads");

                    if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);

                    string filePath = Path.Combine(folder, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await dto.ImageFile.CopyToAsync(stream);
                    }

                    var imageModel = new Image
                    {
                        ImagePath = "/uploads/" + fileName,
                        AnswerId = answer.AnswerId, 
                        QuestionId = null
                    };
                    await _repo.AddImage(imageModel);
                }

                return Ok(new { message = "Answer submitted for approval" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [Authorize(Roles = "User")]
        [HttpGet("question-get-answer/{id}")]
        public async Task<IActionResult> GetByQuestion(int id)
        {
           
            var answers = await _repo.GetApprovedAnswersByQuestionId(id);
            return Ok(answers);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("pending")]
        public async Task<IActionResult> GetPending()
        {
            return Ok(await _repo.GetPendingAnswers());
        }

        [Authorize(Roles = "Admin")]
        [HttpPatch("approve/{id}")]
        public async Task<IActionResult> Approve(int id, [FromBody] string status)
        {
            var answer = await _repo.GetAnswerById(id);
            if (answer == null) return NotFound();

            answer.Status = status;
            await _repo.UpdateAnswer(answer);
            return Ok(new { message = $"Answer {status}" });
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _repo.DeleteAnswer(id);
            return Ok(new { message = "Answer deleted" });
        }
    }
}

