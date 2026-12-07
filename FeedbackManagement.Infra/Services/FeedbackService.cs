using FeedbackManagement.Core.DTOs;
using FeedbackManagement.Core.Models;
using FeedbackManagement.Core.Repository;
using FeedbackManagement.Core.Services;

namespace FeedbackManagement.Infra.Services
{
    public class FeedbackService : IFeedbackService
    {
        private readonly IFeedbackRepository feedbackRepository;

        public FeedbackService(IFeedbackRepository _feedbackRepository)
        {
            feedbackRepository = _feedbackRepository;
        }

        public List<Feedback> GetAllFeedback()
        {
            return feedbackRepository.GetAllFeedback();
        }

        public Feedback? GetFeedbackById(int feedbackId)
        {
            return feedbackRepository.GetFeedbackById(feedbackId);
        }

        public int AddFeedback(FeedbackRequestDTO feedback)
        {
            return feedbackRepository.AddFeedback(feedback);
        }

        public int UpdateFeedback(int feedbackId, FeedbackRequestDTO feedback)
        {
            return feedbackRepository.UpdateFeedback(feedbackId, feedback);
        }

        public int DeleteFeedback(int feedbackId)
        {
            return feedbackRepository.DeleteFeedback(feedbackId);
        }
    }
}
