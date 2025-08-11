namespace BobCorn.Domain.Entities;

public class Item
{
    public Guid ItemId { get; set; }
    public string Name { get; set; }
    public string PhotoUrl { get; set; }
    public decimal Price { get; set; }

}
