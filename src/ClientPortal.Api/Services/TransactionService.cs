// src/ClientPortal.Api/Services/TransactionService.cs
using ClientPortal.Api.Data;
using ClientPortal.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace ClientPortal.Api.Services;

public class TransactionService : ITransactionService
{
    private readonly AppDbContext _db;
    public TransactionService(AppDbContext db) => _db = db;

    public async Task<IEnumerable<Transaction>> GetByAccountIdAsync(int accountId) =>
        await _db.Transactions.Where(t => t.AccountId == accountId).ToListAsync();

    public async Task<Transaction?> GetByIdAsync(int id) =>
        await _db.Transactions.FindAsync(id);

    public async Task<Transaction> CreateAsync(Transaction transaction)
    {
        _db.Transactions.Add(transaction);
        await _db.SaveChangesAsync();
        return transaction;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var transaction = await _db.Transactions.FindAsync(id);
        if (transaction is null) return false;
        _db.Transactions.Remove(transaction);
        await _db.SaveChangesAsync();
        return true;
    }
}
