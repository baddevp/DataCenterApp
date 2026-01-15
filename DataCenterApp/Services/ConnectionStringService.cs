using DataCenterApp.Entities;
using DataCenterApp.Repositories;
using System.Security.Cryptography;
using System.Text;

namespace DataCenterApp.Services
{

    public interface IConnectionStringService
    {
        Task<string> GetEncryptedConnectionStringAsync(string projectKey);
        Task SaveConnectionStringAsync(string projectKey, string connectionString);
    }
    public class ConnectionStringService : IConnectionStringService
    {
        private readonly IConnectionStringRepository _connectionStringRepository;
        private readonly IClientRepository _clientRepository;
        public ConnectionStringService(IConnectionStringRepository connectionStringRepository, IClientRepository clientRepository)
        {
            _connectionStringRepository = connectionStringRepository;
            _clientRepository = clientRepository;
        }

        public async Task<string> GetEncryptedConnectionStringAsync(string projectKey)
        {
            
            var result = await _connectionStringRepository.GetByProjectKeyAsync(projectKey);
            if (result == null)
            {
                return null;
            }
            return result.EncryptedConnectionString;


        }

        public async Task SaveConnectionStringAsync(string projectKey, string connectionString)
        {
            var client = await _clientRepository.GetByProjectKeyAsync(projectKey);
            if (client == null || string.IsNullOrEmpty(client.RsaPublicKey))
            {
                return;
            }
            var rsa = new RSACryptoServiceProvider();
            rsa.FromXmlString(client.RsaPublicKey);

            var encryptedBytes = rsa.Encrypt(Encoding.UTF8.GetBytes(connectionString), false);
            var encrypteStringConnection = Convert.ToBase64String(encryptedBytes);
            var connectionStringEntity = new ConnectionString
            {
                ProjectKey = projectKey,
                EncryptedConnectionString = encrypteStringConnection,
                LastModified = DateTime.UtcNow
            };

            await _connectionStringRepository.UpdateAsync(connectionStringEntity);
        }
    }
}
