// src/ClientPortal.Api/Services/IAccountService.cs
using ClientPortal.Api.Models;

namespace ClientPortal.Api.Services;

public interface IAccountService
{
    Task<IEnumerable<Account>> GetByClientIdAsync(int clientId);
    Task<Account?> GetByIdAsync(int id);
    Task<Account> CreateAsync(Account account);
    Task<Account?> UpdateAsync(int id, Account account);
    Task<bool> DeleteAsync(int id);
}
