using GreenBasket.Api.DTOs;
using GreenBasket.Api.Models;

namespace GreenBasket.Api.Services;

public interface IInventoryService
{
    Task<Purchase> CreatePurchaseAsync(CreatePurchaseRequest request);
    Task<Sale> CreateSaleAsync(CreateSaleRequest request);
}
