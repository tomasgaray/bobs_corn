namespace BobCorn.Shared.Dto;

public class ProfileDto
{
    public Guid ClientId { get; set; }
    public string Email { get; set; }
    public List<ProfilePurchasedLineDto> Lines { get; set; }
}
