namespace BobCorn.Shared.Dto;
public class ProfilePurchasedLineDto
{
    public Guid ItemId { get; set; }
    public int Quantity { get; set; }
    public string Name { get; set; }
    public string PhotoUrl { get; set; }
}
