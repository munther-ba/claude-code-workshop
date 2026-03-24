namespace ClientPortal.Api.Models;

public class Account
{
    public int Id { get; set; }
    public int ClientId { get; set; }
    public required string AccountNumber { get; set; }
    public required string Type { get; set; }
    public decimal Balance { get; set; }
    public DateTime OpenedAt { get; set; } = DateTime.UtcNow;
    public Client Client { get; set; } = null!;
    public ICollection<Transaction> Transactions { get; set; } = [];
}
