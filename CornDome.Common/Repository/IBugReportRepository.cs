using CornDome.Models.Main;

namespace CornDome.Common.Repository
{
    public interface IBugReportRepository
    {
        Task<IEnumerable<BugReport>> GetBugReports();
        Task<bool> AddBugReport(BugReport bugReport);
        Task<bool> RemoveBugReport(BugReport bugReport);
        Task<bool> RemoveBugReport(int id);
    }
}
