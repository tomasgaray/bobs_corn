using BobCorn.Domain.Entities;
using BobCorn.Domain.Interfaces;
using BobCorn.Handles.Commands;
using FluentValidation;
using MediatR;

namespace BobCorn.Handles.Handlers;

public class SignUpHandler : IRequestHandler<SignUpCommand, Client>
{
    private readonly IClientRepository _clientRepository;
    private readonly IValidator<Client> _validator;

    public SignUpHandler(IClientRepository clientRepository, IValidator<Client> validator)
    {
        _clientRepository = clientRepository;
        _validator = validator;
    }

    public async Task<Client> Handle(SignUpCommand request, CancellationToken cancellationToken)
    {
        var validationResult = await _validator.ValidateAsync(new Client {  Email = request.Email});
        if(validationResult is {  IsValid : false})
        {
            throw new ValidationException(validationResult.Errors);
        }

        var result = await _clientRepository.SignUp(request.Email, cancellationToken);
        return result;
    }
}