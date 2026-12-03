using CornDome.Models.Main;

namespace CornDome.Common.Repository
{
    public interface ICustomCardRepository
    {
        Task<CustomCard> Add(CustomCard customCard);
        Task<CustomCard> GetByImageUrl(string imageUrl);
        Task<CustomCard> GetById(Guid id);
        Task<int> CountByUserId(int userId);
        Task<List<CustomCard>> GetByUserId(int userId);
        Task<bool> UpdateVisibility(Guid id, int userId, Visibility visibility);
        Task<bool> Delete(Guid id, int userId);
        Task<List<CustomCard>> GetUnapproved();
        Task<bool> Approve(Guid id, int adminUserId);
        Task<bool> Deny(Guid id);
        Task<List<CustomCard>> GetAllPublic();
        Task<List<CustomCard>> GetAll();
        Task<bool> Update(CustomCard customCard);
        Task<bool> Delete(Guid id);
    }
}
