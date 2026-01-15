using DataCenterApp.Entities;
using Microsoft.EntityFrameworkCore;

namespace DataCenterApp.Repositories
{

    public interface IClientRepository
    {
        Task<Client> GetByProjectKeyAsync(string projectKey);

        Task UpdateAsync(Client client);
    }
    public class ClientRepository : IClientRepository
    {
        private readonly ApplicationDbContext _context;

        public ClientRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Client> GetByProjectKeyAsync(string projectKey)
        {
            return await _context.Clients.FirstOrDefaultAsync(c => c.ProjectKey == projectKey);
        }
        public async Task UpdateAsync(Client client)
        {
            var existing = await GetByProjectKeyAsync(client.ProjectKey);
            if (existing != null)
            {
                existing.HmacSecretKey = client.HmacSecretKey;
                existing.RsaPublicKey = client.RsaPublicKey;
            }
            else
            {
                await _context.Clients.AddAsync(client);
            }
            await _context.SaveChangesAsync();
        }
    }
}
