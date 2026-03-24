// src/ClientPortal.Api/Services/IClientService.cs
using ClientPortal.Api.Models;

namespace ClientPortal.Api.Services;

public interface IClientService
{
    Task<IEnumerable<Client>> GetAllAsync();
    Task<Client?> GetByIdAsync(int id);
    Task<Client> CreateAsync(Client client);
    Task<Client?> UpdateAsync(int id, Client client);
    Task<bool> DeleteAsync(int id);
}
