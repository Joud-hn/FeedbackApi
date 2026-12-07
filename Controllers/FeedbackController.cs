using FeedbackApi.Data;
using FeedbackApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace FeedbackApi.Controllers;

[ApiController]                 // returns 400 automatically when FeedbackRequest validation fails
[Route("api/[controller]")]     // -> /api/feedback
public class FeedbackController : ControllerBase
{
    private readonly FeedbackRepository _repo;

    public FeedbackController(FeedbackRepository repo)
    {
        _repo = repo;
    }

    // GET /api/feedback
    [HttpGet]
    public ActionResult<List<Feedback>> GetAll()
    {
        return Ok(_repo.GetAll());
    }

    // GET /api/feedback/5
    [HttpGet("{id:int}")]
    public ActionResult<Feedback> GetById(int id)
    {
        var feedback = _repo.GetById(id);
        if (feedback is null) return NotFound(new { message = "Feedback not found" });
        return Ok(feedback);
    }

    // POST /api/feedback
    [HttpPost]
    public IActionResult Add([FromBody] FeedbackRequest request)
    {
        var newId = _repo.Add(request);
        return CreatedAtAction(nameof(GetById), new { id = newId }, new { feedbackId = newId });
    }

    // PUT /api/feedback/5
    [HttpPut("{id:int}")]
    public IActionResult Update(int id, [FromBody] FeedbackRequest request)
    {
        var rows = _repo.Update(id, request);
        if (rows == 0) return NotFound(new { message = "Feedback not found" });
        return NoContent();
    }

    // DELETE /api/feedback/5
    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var rows = _repo.Delete(id);
        if (rows == 0) return NotFound(new { message = "Feedback not found" });
        return NoContent();
    }
}
