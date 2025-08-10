namespace BobCorn.Domain.Entities;

public class Client
{
    public Guid ClientId { get; set; }
    public string Email { get; set; } = string.Empty;
}
