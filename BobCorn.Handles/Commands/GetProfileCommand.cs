using BobCorn.Shared.Dto;
using MediatR;

namespace BobCorn.Handles.Commands;

public class GetProfileCommand : IRequest<ProfileDto>
{
    public string Email { get; set; }
    public GetProfileCommand(string email)
    {
        Email = email;
    }
}