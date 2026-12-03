using CornDome.Models.Main;

namespace CornDome.Common.Repository
{
    public interface IFeedbackRepository
    {
        Task<bool> AddFeedbackAsync(FeedbackRequest feedbackRequest);
        Task<IEnumerable<FeedbackRequest>> GetAllFeedback();
        Task<bool> DeleteFeedback(int id);
    }
}
