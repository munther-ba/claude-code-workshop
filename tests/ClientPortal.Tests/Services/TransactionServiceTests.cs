// tests/ClientPortal.Tests/Services/TransactionServiceTests.cs
using ClientPortal.Api.Data;
using ClientPortal.Api.Models;
using ClientPortal.Api.Services;
using Microsoft.EntityFrameworkCore;

namespace ClientPortal.Tests.Services;

public class TransactionServiceTests : IDisposable
{
    private readonly AppDbContext _db;
    private readonly TransactionService _sut;

    public TransactionServiceTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        _db = new AppDbContext(options);
        _sut = new TransactionService(_db);
    }

    [Fact]
    public async Task CreateAsync_AddsTransactionToDatabase()
    {
        var tx = new Transaction { AccountId = 1, Type = "deposit", Amount = 500m };
        var result = await _sut.CreateAsync(tx);
        Assert.Equal(500m, result.Amount);
        Assert.Equal(1, await _db.Transactions.CountAsync());
    }

    [Fact]
    public async Task GetByAccountIdAsync_FiltersCorrectly()
    {
        _db.Transactions.Add(new Transaction { AccountId = 1, Type = "deposit", Amount = 100m });
        _db.Transactions.Add(new Transaction { AccountId = 2, Type = "trade", Amount = 200m });
        await _db.SaveChangesAsync();
        var result = await _sut.GetByAccountIdAsync(1);
        Assert.Single(result);
    }

    public void Dispose() => _db.Dispose();
}
