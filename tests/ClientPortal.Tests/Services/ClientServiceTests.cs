// tests/ClientPortal.Tests/Services/ClientServiceTests.cs
using ClientPortal.Api.Data;
using ClientPortal.Api.Models;
using ClientPortal.Api.Services;
using Microsoft.EntityFrameworkCore;

namespace ClientPortal.Tests.Services;

public class ClientServiceTests : IDisposable
{
    private readonly AppDbContext _db;
    private readonly ClientService _sut;

    public ClientServiceTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        _db = new AppDbContext(options);
        _sut = new ClientService(_db);
    }

    [Fact]
    public async Task CreateAsync_AddsClientToDatabase()
    {
        var client = new Client { Name = "John Doe", Email = "john@example.com" };
        var result = await _sut.CreateAsync(client);
        Assert.Equal("John Doe", result.Name);
        Assert.Equal(1, await _db.Clients.CountAsync());
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsNull_WhenNotFound()
    {
        var result = await _sut.GetByIdAsync(999);
        Assert.Null(result);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsAllClients()
    {
        _db.Clients.Add(new Client { Name = "A", Email = "a@test.com" });
        _db.Clients.Add(new Client { Name = "B", Email = "b@test.com" });
        await _db.SaveChangesAsync();
        var result = await _sut.GetAllAsync();
        Assert.Equal(2, result.Count());
    }

    [Fact]
    public async Task DeleteAsync_ReturnsFalse_WhenNotFound()
    {
        var result = await _sut.DeleteAsync(999);
        Assert.False(result);
    }

    public void Dispose() => _db.Dispose();
}
