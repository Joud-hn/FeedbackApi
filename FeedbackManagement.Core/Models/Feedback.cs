namespace FeedbackManagement.Core.Models
{
    // One row of the FEEDBACK table
    public class Feedback
    {
        public int FeedbackId { get; set; }
        public string CustomerName { get; set; } = null!;
        public string Subject { get; set; } = null!;
        public string Description { get; set; } = null!;
        public int Rating { get; set; }
        public DateTime FeedbackDate { get; set; }
        public string Status { get; set; } = "New";
    }
}
