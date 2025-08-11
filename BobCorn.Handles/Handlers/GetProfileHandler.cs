using BobCorn.Domain.Interfaces;
using BobCorn.Handles.Commands;
using BobCorn.Shared.Dto;
using FluentValidation;
using MediatR;

public class GetProfileHandler : IRequestHandler<GetProfileCommand, ProfileDto>
{
    private readonly IClientRepository _clientRepository;
    private readonly IValidator<GetProfileCommand> _validator;

    public GetProfileHandler(
        IClientRepository clientRepository,
        IValidator<GetProfileCommand> validator)
    {
        _clientRepository = clientRepository;
        _validator = validator;
    }

    public async Task<ProfileDto> Handle(GetProfileCommand request, CancellationToken cancellationToken)
    {
        var validationResult = _validator.Validate(request);
        if (validationResult is { IsValid: false })
        {
            throw new ValidationException(validationResult.Errors);
        }

        var client = await _clientRepository.GetByEmail(request.Email, cancellationToken);
        if (client == null) throw new Exception("Client not found");

        var profile = await _clientRepository.GetProfile(request.Email, cancellationToken);
        return profile;

    }
}