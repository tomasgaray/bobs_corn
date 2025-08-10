using BobCorn.Domain.Entities;
using MediatR;

namespace BobCorn.Handles.Commands;

public class SignUpCommand : IRequest<Client> {
    public string Email { get; }
    public SignUpCommand(string email)
    {
        Email = email;
    }

}
