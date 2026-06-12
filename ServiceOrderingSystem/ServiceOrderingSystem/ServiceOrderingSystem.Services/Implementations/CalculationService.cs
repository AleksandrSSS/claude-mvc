using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ServiceOrderingSystem.Common.Constants;
using ServiceOrderingSystem.Data;
using ServiceOrderingSystem.Data.Entities;
using ServiceOrderingSystem.Services.Interfaces;

namespace ServiceOrderingSystem.Services.Implementations;

/// <summary>
/// Сервис для расчета стоимости заказов
/// </summary>
public class CalculationService : ICalculationService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<CalculationService> _logger;

    public CalculationService(ApplicationDbContext context, ILogger<CalculationService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<decimal> CalculateOrderTotalAsync(Order order)
    {
        if (!order.OrderItems.Any())
        {
            return 0;
        }

        decimal subtotal = 0;

        // Рассчитываем подитоговую сумму
        foreach (var item in order.OrderItems)
        {
            subtotal += item.TotalPrice;
        }

        // Рассчитываем налоги
        decimal tax = CalculateTaxes(subtotal);

        // Рассчитываем финальную сумму
        decimal total = subtotal + tax - order.DiscountAmount;

        _logger.LogInformation(
            $"Order calculation: Subtotal={subtotal}, Tax={tax}, Discount={order.DiscountAmount}, Total={total}");

        return Math.Max(0, total); // Не допускаем отрицательную сумму
    }

    public async Task<decimal> CalculateServiceCostAsync(int serviceId, List<int> selectedOptionIds)
    {
        var service = await _context.Services.FindAsync(serviceId);
        if (service == null)
        {
            return 0;
        }

        decimal cost = service.BasePrice;

        if (selectedOptionIds.Any())
        {
            var options = await _context.ServiceOptions
                .Where(o => o.ServiceId == serviceId && selectedOptionIds.Contains(o.Id) && o.IsActive)
                .ToListAsync();

            cost += options.Sum(o => o.AdditionalPrice);
        }

        return cost;
    }

    public decimal ApplyDiscount(decimal basePrice, decimal discountPercent)
    {
        if (discountPercent < 0 || discountPercent > 100)
        {
            _logger.LogWarning($"Invalid discount percent: {discountPercent}");
            return 0;
        }

        return basePrice * (discountPercent / 100);
    }

    public decimal CalculateTaxes(decimal subtotal)
    {
        return subtotal * PricingConstants.DefaultTaxRate;
    }

    public async Task<PriceBreakdownDto> GetPriceBreakdownAsync(Order order)
    {
        var subtotal = order.GetSubtotal();
        var tax = CalculateTaxes(subtotal);
        var total = await CalculateOrderTotalAsync(order);

        return new PriceBreakdownDto
        {
            Subtotal = subtotal,
            Discount = order.DiscountAmount,
            Tax = tax,
            Total = total
        };
    }
}
