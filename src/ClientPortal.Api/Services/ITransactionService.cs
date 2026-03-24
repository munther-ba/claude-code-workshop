// src/ClientPortal.Api/Services/ITransactionService.cs
using ClientPortal.Api.Models;

namespace ClientPortal.Api.Services;

public interface ITransactionService
{
    Task<IEnumerable<Transaction>> GetByAccountIdAsync(int accountId);
    Task<Transaction?> GetByIdAsync(int id);
    Task<Transaction> CreateAsync(Transaction transaction);
    Task<bool> DeleteAsync(int id);
}
