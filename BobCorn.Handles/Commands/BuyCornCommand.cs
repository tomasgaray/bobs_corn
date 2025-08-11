using MediatR;

namespace BobCorn.Handles.Commands;

public class BuyCornCommand : IRequest<bool>
{
    public Guid ItemId { get; }
    public string Email { get; set; }
    public BuyCornCommand(Guid itemId, string email)
    {
        ItemId = itemId;
        Email = email;
    }
}