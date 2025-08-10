using BobCorn.Domain.Entities;
using BobCorn.Domain.Interfaces;
using BobCorn.Handles.Commands;
using FluentValidation;
using MediatR;

namespace BobCorn.Handles.Handlers;

public class CheckIfClientExistHandler : IRequestHandler<CheckIfClientExistCommand, Client>
{
    private readonly IClientRepository _clientRepository;
    private readonly IValidator<Client> _validator;

    public CheckIfClientExistHandler(IClientRepository clientRepository, IValidator<Client> validator)
    {
        _clientRepository = clientRepository;
        _validator = validator;
    }

    public async Task<Client> Handle(CheckIfClientExistCommand request, CancellationToken cancellationToken)
    {

        var validationResult = await _validator.ValidateAsync(new Client {  Email = request.Email});
        if(!(validationResult?.IsValid ??false))
        {
            throw new ValidationException(validationResult.Errors);
        }

        var result = await _clientRepository.CheckIfClientExist(request.Email, cancellationToken);
        return result;
    }
}