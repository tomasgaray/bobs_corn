using BobCorn.Domain.Entities;
using BobCorn.Domain.Interfaces;
using BobCorn.Handles.Commands;
using MediatR;
namespace BobCorn.Handles.Hanlders;

public class GetItemsHandler : IRequestHandler<GetItemsCommand, List<Item>>
{
    private readonly IRepository<Item> _repository;

    public GetItemsHandler(IRepository<Item> repository)
    {
        _repository = repository;
    }

    public async Task<List<Item>> Handle(GetItemsCommand request, CancellationToken cancellationToken)
    {
        var items = await _repository.GetAll(cancellationToken);
        return items ?? new List<Item>();
    }
}