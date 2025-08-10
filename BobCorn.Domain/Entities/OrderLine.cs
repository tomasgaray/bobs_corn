namespace BobCorn.Domain.Entities;

public class OrderLine
{
    public Guid LineId { get; set; }
    public Guid OrderId { get; set; }
    public Order Order { get; set; }
    public Guid ItemId { get; set; }
    public int Quantity { get; set; }
    public decimal Price { get; set; }
    public decimal SubTotal { get; set; }
    public decimal Total { get; set; }
}
