using BobCorn.Domain.Entities;
using BobCorn.Domain.Interfaces;
using BobCorn.Handles.Commands;
using FluentValidation;
using MediatR;

namespace BobCorn.Handles.Handlers;

public class BuyCornHandler : IRequestHandler<BuyCornCommand, bool>
{
    private readonly IRepository<Order> _orderRepository;
    private readonly IClientRepository _clientRepository;
    private readonly IRepository<Item> _itemRepository;
    private readonly IValidator<BuyCornCommand> _validator;

    public BuyCornHandler(
        IRepository<Order> orderRepository, 
        IClientRepository clientRepository,
        IRepository<Item> itemRepository,
        IValidator<BuyCornCommand> validator)
    {
        _orderRepository = orderRepository;
        _clientRepository = clientRepository;
        _itemRepository = itemRepository;
        _validator = validator;
    }

    public async Task<Boolean> Handle(BuyCornCommand request, CancellationToken cancellationToken)
    {
        var validationResult= _validator.Validate(request);
        if (validationResult is { IsValid: false })
        {
            throw new ValidationException(validationResult.Errors);
        }

        var client = await _clientRepository.GetByEmail(request.Email, cancellationToken);
        if (client == null) throw new Exception("Client not found");

        var item = await _itemRepository.GetById(request.ItemId, cancellationToken);
        if (client == null) throw new Exception("Item not found");

        var order = new Order
        {
            ClientId = client.ClientId,
            CreatedDate = DateTime.UtcNow,
            Lines = new List<OrderLine>
            {
                new OrderLine
                {
                    ItemId = request.ItemId,
                    Price = item.Price,
                    Quantity = 1,
                    SubTotal = item.Price,
                    Total = item.Price
                }
            }
        };
        await _orderRepository.Add(order,cancellationToken);
        return true;

    }
}