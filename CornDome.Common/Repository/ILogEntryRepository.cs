using CornDome.Models.Main;

namespace CornDome.Common.Repository
{
    public record PagedResult<T>(
        IEnumerable<T> Items,
        int TotalCount,
        int Page,
        int PageSize);

    public interface ILogEntryRepository
    {
        Task InsertAsync(LogEntry log);
        Task<PagedResult<LogEntry>> GetLogs(int page, int pageSize);
    }
}
