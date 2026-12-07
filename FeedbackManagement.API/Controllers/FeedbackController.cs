using FeedbackManagement.Core.DTOs;
using FeedbackManagement.Core.Models;
using FeedbackManagement.Core.Services;
using Microsoft.AspNetCore.Mvc;

namespace FeedbackManagement.API.Controllers
{
    [ApiController]                 // returns 400 automatically when the DTO validation fails
    [Route("api/[controller]")]     // -> /api/feedback
    public class FeedbackController : ControllerBase
    {
        private readonly IFeedbackService feedbackService;

        public FeedbackController(IFeedbackService _feedbackService)
        {
            feedbackService = _feedbackService;
        }

        // GET /api/feedback
        [HttpGet]
        public ActionResult<List<Feedback>> GetAllFeedback()
        {
            return Ok(feedbackService.GetAllFeedback());
        }

        // GET /api/feedback/5
        [HttpGet("{id:int}")]
        public ActionResult<Feedback> GetFeedbackById(int id)
        {
            var feedback = feedbackService.GetFeedbackById(id);
            if (feedback == null) return NotFound(new { message = "Feedback not found" });
            return Ok(feedback);
        }

        // POST /api/feedback
        [HttpPost]
        public IActionResult AddFeedback([FromBody] FeedbackRequestDTO feedback)
        {
            var newId = feedbackService.AddFeedback(feedback);
            return CreatedAtAction(nameof(GetFeedbackById), new { id = newId }, new { feedbackId = newId });
        }

        // PUT /api/feedback/5
        [HttpPut("{id:int}")]
        public IActionResult UpdateFeedback(int id, [FromBody] FeedbackRequestDTO feedback)
        {
            var rows = feedbackService.UpdateFeedback(id, feedback);
            if (rows == 0) return NotFound(new { message = "Feedback not found" });
            return NoContent();
        }

        // DELETE /api/feedback/5
        [HttpDelete("{id:int}")]
        public IActionResult DeleteFeedback(int id)
        {
            var rows = feedbackService.DeleteFeedback(id);
            if (rows == 0) return NotFound(new { message = "Feedback not found" });
            return NoContent();
        }
    }
}
