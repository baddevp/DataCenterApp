using DataCenterApp.Entities;
using Microsoft.EntityFrameworkCore;

namespace DataCenterApp.Repositories
{
    public interface IConnectionStringRepository
    {
        Task<ConnectionString> GetByProjectKeyAsync(string projectKey);
        Task UpdateAsync(ConnectionString connectionString);
    }
    public class ConnectionStringRepository : IConnectionStringRepository
    {
        private readonly ApplicationDbContext _context;

        public ConnectionStringRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<ConnectionString> GetByProjectKeyAsync(string projectKey)
        {
            return await _context.ConnectionStrings.FirstOrDefaultAsync(cs => cs.ProjectKey == projectKey);
        }

        public async Task UpdateAsync(ConnectionString connectionString)
        {
            var existing = await GetByProjectKeyAsync(connectionString.ProjectKey);
            if (existing != null)
            {
                existing.EncryptedConnectionString = connectionString.EncryptedConnectionString;
                existing.LastModified = DateTime.UtcNow;
            }
            else
            {
                await _context.ConnectionStrings.AddAsync(connectionString);
            }
            await _context.SaveChangesAsync();
        }
    }
}
