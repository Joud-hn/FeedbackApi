using System.ComponentModel.DataAnnotations;

namespace FeedbackManagement.Core.DTOs
{
    // What the mobile app sends in POST and PUT (no FeedbackId)
    public class FeedbackRequestDTO
    {
        [Required, StringLength(100)]
        public string CustomerName { get; set; } = null!;

        [Required, StringLength(150)]
        public string Subject { get; set; } = null!;

        [Required, StringLength(500)]
        public string Description { get; set; } = null!;

        [Range(1, 5, ErrorMessage = "Rating must be between 1 and 5")]
        public int Rating { get; set; }

        // Optional: the package uses SYSDATE / 'New' when these are null
        public DateTime? FeedbackDate { get; set; }

        [StringLength(20)]
        public string? Status { get; set; }
    }
}
