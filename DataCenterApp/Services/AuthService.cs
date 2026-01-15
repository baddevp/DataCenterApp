using DataCenterApp.Entities;
using DataCenterApp.Repositories;
using System.Security.Cryptography;
using System.Text;

namespace DataCenterApp.Services
{
    public interface IAuthService
    {
        Task<bool> IsValidRequestAsync(string projectKey, string token);
        Task UpdateAsync(string projectKey, string hmacSecretKey, string rsaPublicKey);
    }
    public class AuthService : IAuthService
    {
        private readonly IClientRepository _clientRepository;

        public AuthService(IClientRepository clientRepository)
        {
            _clientRepository = clientRepository;
        }

        public async Task<bool> IsValidRequestAsync(string projectKey, string token)
        {
            var client = await _clientRepository.GetByProjectKeyAsync(projectKey);
            if (client == null)
            {
                return false;
            }

            var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(client.HmacSecretKey));
            var computedHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(projectKey));
            var computedToken = Convert.ToBase64String(computedHash);

            return computedToken.Equals(token);
        }

        public async Task UpdateAsync(string projectKey, string hmacSecretKey, string rsaPublicKey)
        {
            
            var clientEntity = new Client
            {
                ProjectKey = projectKey,
                HmacSecretKey = hmacSecretKey,
                RsaPublicKey = rsaPublicKey
            };

            await _clientRepository.UpdateAsync(clientEntity);
        }
    }
}

