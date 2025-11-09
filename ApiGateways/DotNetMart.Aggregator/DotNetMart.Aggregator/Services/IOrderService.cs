using DotNetMart.Aggregator.DTOs;

namespace DotNetMart.Aggregator.Services;

public interface IOrderService
{
    Task<IEnumerable<OrderResponseDTO>> GetOrderByUserName(string userName);
}
