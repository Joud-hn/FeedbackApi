using FeedbackManagement.Core.DTOs;
using FeedbackManagement.Core.Models;

namespace FeedbackManagement.Core.Services
{
    public interface IFeedbackService
    {
        List<Feedback> GetAllFeedback();
        Feedback? GetFeedbackById(int feedbackId);
        int AddFeedback(FeedbackRequestDTO feedback);
        int UpdateFeedback(int feedbackId, FeedbackRequestDTO feedback);
        int DeleteFeedback(int feedbackId);
    }
}
