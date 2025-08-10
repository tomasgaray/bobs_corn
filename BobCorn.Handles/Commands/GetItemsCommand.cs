using BobCorn.Domain.Entities;
using MediatR;

namespace BobCorn.Handles.Commands;

public class GetItemsCommand : IRequest<List<Item>> { }