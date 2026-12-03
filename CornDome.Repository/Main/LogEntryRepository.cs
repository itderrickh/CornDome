using CornDome.Common.Repository;
using CornDome.Models.Main;
using Microsoft.EntityFrameworkCore;

namespace CornDome.Repository.Main
{
    public class LogEntryRepository(MainContext context) : ILogEntryRepository
    {
        public async Task InsertAsync(LogEntry log)
        {
            context.LogEntries.Add(log);
            await context.SaveChangesAsync();
        }

        public async Task<PagedResult<LogEntry>> GetLogs(int page, int pageSize)
        {
            var query = context.LogEntries
                .AsNoTracking()
                .OrderByDescending(x => x.Timestamp)
                .Where(x => x.Timestamp > DateTime.Now.AddDays(-14));

            var totalCount = await query.CountAsync();

            var logs = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResult<LogEntry>(
                logs,
                totalCount,
                page,
                pageSize);
        }
    }
}
