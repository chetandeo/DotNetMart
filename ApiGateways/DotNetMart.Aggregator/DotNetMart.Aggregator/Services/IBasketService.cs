using DotNetMart.Aggregator.DTOs;

namespace DotNetMart.Aggregator.Services;

public interface IBasketService
{
    Task<BasketDTO> GetBasket(string userName);
}
