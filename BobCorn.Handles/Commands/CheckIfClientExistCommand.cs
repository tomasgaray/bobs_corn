using BobCorn.Domain.Entities;
using MediatR;

namespace BobCorn.Handles.Commands;

public class CheckIfClientExistCommand : IRequest<Client> {
    public string Email { get; }
    public CheckIfClientExistCommand(string email)
    {
        Email = email;
    }

}
