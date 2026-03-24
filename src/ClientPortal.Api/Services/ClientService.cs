// src/ClientPortal.Api/Services/ClientService.cs
using ClientPortal.Api.Data;
using ClientPortal.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace ClientPortal.Api.Services;

public class ClientService : IClientService
{
    private readonly AppDbContext _db;
    public ClientService(AppDbContext db) => _db = db;

    public async Task<IEnumerable<Client>> GetAllAsync() =>
        await _db.Clients.ToListAsync();

    public async Task<Client?> GetByIdAsync(int id) =>
        await _db.Clients.FindAsync(id);

    public async Task<Client> CreateAsync(Client client)
    {
        _db.Clients.Add(client);
        await _db.SaveChangesAsync();
        return client;
    }

    public async Task<Client?> UpdateAsync(int id, Client client)
    {
        var existing = await _db.Clients.FindAsync(id);
        if (existing is null) return null;
        existing.Name = client.Name;
        existing.Email = client.Email;
        existing.Phone = client.Phone;
        await _db.SaveChangesAsync();
        return existing;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var client = await _db.Clients.FindAsync(id);
        if (client is null) return false;
        _db.Clients.Remove(client);
        await _db.SaveChangesAsync();
        return true;
    }
}
