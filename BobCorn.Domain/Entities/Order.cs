namespace BobCorn.Domain.Entities;

public class Order
{
    public Guid OrderId { get; set; }
    public Guid ClientId { get; set; }
    public DateTime CreatedDate { get; set; }
    public List<OrderLine> Lines { get; set; } = new List<OrderLine>();
}
