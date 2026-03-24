// src/ClientPortal.Api/Services/AccountService.cs
using ClientPortal.Api.Data;
using ClientPortal.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace ClientPortal.Api.Services;

public class AccountService : IAccountService
{
    private readonly AppDbContext _db;
    public AccountService(AppDbContext db) => _db = db;

    public async Task<IEnumerable<Account>> GetByClientIdAsync(int clientId) =>
        await _db.Accounts.Where(a => a.ClientId == clientId).ToListAsync();

    public async Task<Account?> GetByIdAsync(int id) =>
        await _db.Accounts.FindAsync(id);

    public async Task<Account> CreateAsync(Account account)
    {
        _db.Accounts.Add(account);
        await _db.SaveChangesAsync();
        return account;
    }

    public async Task<Account?> UpdateAsync(int id, Account account)
    {
        var existing = await _db.Accounts.FindAsync(id);
        if (existing is null) return null;
        existing.AccountNumber = account.AccountNumber;
        existing.Type = account.Type;
        existing.Balance = account.Balance;
        await _db.SaveChangesAsync();
        return existing;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var account = await _db.Accounts.FindAsync(id);
        if (account is null) return false;
        _db.Accounts.Remove(account);
        await _db.SaveChangesAsync();
        return true;
    }
}
