using System.ComponentModel.DataAnnotations;

namespace FeedbackApi.Models;

// What the API returns (matches the FEEDBACK table)
public class Feedback
{
    public int FeedbackId { get; set; }
    public string CustomerName { get; set; } = "";
    public string Subject { get; set; } = "";
    public string Description { get; set; } = "";
    public int Rating { get; set; }
    public DateTime FeedbackDate { get; set; }
    public string Status { get; set; } = "New";
}

// What the mobile app sends in POST and PUT (no FeedbackId)
public class FeedbackRequest
{
    [Required, StringLength(100)]
    public string CustomerName { get; set; } = "";

    [Required, StringLength(150)]
    public string Subject { get; set; } = "";

    [Required, StringLength(500)]
    public string Description { get; set; } = "";

    [Range(1, 5, ErrorMessage = "Rating must be between 1 and 5")]
    public int Rating { get; set; }

    // Optional: the package uses SYSDATE / 'New' when these are null
    public DateTime? FeedbackDate { get; set; }

    [StringLength(20)]
    public string? Status { get; set; }
}
