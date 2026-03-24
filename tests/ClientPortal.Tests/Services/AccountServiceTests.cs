// tests/ClientPortal.Tests/Services/AccountServiceTests.cs
using ClientPortal.Api.Data;
using ClientPortal.Api.Models;
using ClientPortal.Api.Services;
using Microsoft.EntityFrameworkCore;

namespace ClientPortal.Tests.Services;

public class AccountServiceTests : IDisposable
{
    private readonly AppDbContext _db;
    private readonly AccountService _sut;

    public AccountServiceTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        _db = new AppDbContext(options);
        _sut = new AccountService(_db);
    }

    [Fact]
    public async Task CreateAsync_AddsAccountToDatabase()
    {
        var account = new Account { ClientId = 1, AccountNumber = "ACC-001", Type = "cash", Balance = 1000m };
        var result = await _sut.CreateAsync(account);
        Assert.Equal("ACC-001", result.AccountNumber);
        Assert.Equal(1, await _db.Accounts.CountAsync());
    }

    [Fact]
    public async Task GetByClientIdAsync_FiltersCorrectly()
    {
        _db.Accounts.Add(new Account { ClientId = 1, AccountNumber = "A1", Type = "cash" });
        _db.Accounts.Add(new Account { ClientId = 2, AccountNumber = "A2", Type = "margin" });
        await _db.SaveChangesAsync();
        var result = await _sut.GetByClientIdAsync(1);
        Assert.Single(result);
    }

    public void Dispose() => _db.Dispose();
}
