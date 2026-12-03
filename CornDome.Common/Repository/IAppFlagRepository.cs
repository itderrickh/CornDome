using CornDome.Repository.Main;

namespace CornDome.Common.Repository
{
    public interface IAppFlagRepository
    {
        List<AppFlag> GetAll();
        void Update(AppFlag flag);
        bool IsActive(string name);
    }
}
