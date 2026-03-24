namespace ClientPortal.Api.Models;

public class Transaction
{
    public int Id { get; set; }
    public int AccountId { get; set; }
    public required string Type { get; set; }
    public decimal Amount { get; set; }
    public string? Description { get; set; }
    public DateTime ExecutedAt { get; set; } = DateTime.UtcNow;
    public Account Account { get; set; } = null!;
}
