using BobCorn.Domain.Entities;

namespace BobCorn.Domain.Interfaces;

public interface IOrderRepository
{
    public Task Add(Order order);
}
