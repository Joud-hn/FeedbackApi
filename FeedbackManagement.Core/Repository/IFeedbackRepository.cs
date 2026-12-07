using FeedbackManagement.Core.DTOs;
using FeedbackManagement.Core.Models;

namespace FeedbackManagement.Core.Repository
{
    public interface IFeedbackRepository
    {
        List<Feedback> GetAllFeedback();
        Feedback? GetFeedbackById(int feedbackId);
        int AddFeedback(FeedbackRequestDTO feedback);                   // returns the new ID
        int UpdateFeedback(int feedbackId, FeedbackRequestDTO feedback); // returns rows updated
        int DeleteFeedback(int feedbackId);                              // returns rows deleted
    }
}
