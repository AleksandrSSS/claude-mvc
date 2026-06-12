using ServiceOrderingSystem.Data.Entities;

namespace ServiceOrderingSystem.Services.Interfaces;

/// <summary>
/// Интерфейс сервиса для расчета стоимости заказа
/// </summary>
public interface ICalculationService
{
    /// <summary>
    /// Рассчитать итоговую стоимость заказа
    /// </summary>
    Task<decimal> CalculateOrderTotalAsync(Order order);

    /// <summary>
    /// Рассчитать стоимость услуги с опциями
    /// </summary>
    Task<decimal> CalculateServiceCostAsync(int serviceId, List<int> selectedOptionIds);

    /// <summary>
    /// Применить скидку к сумме
    /// </summary>
    decimal ApplyDiscount(decimal basePrice, decimal discountPercent);

    /// <summary>
    /// Рассчитать налоги
    /// </summary>
    decimal CalculateTaxes(decimal subtotal);

    /// <summary>
    /// Получить детальный расчет заказа
    /// </summary>
    Task<PriceBreakdownDto> GetPriceBreakdownAsync(Order order);
}

/// <summary>
/// DTO для детального расчета цены
/// </summary>
public class PriceBreakdownDto
{
    public decimal Subtotal { get; set; }
    public decimal Discount { get; set; }
    public decimal Tax { get; set; }
    public decimal Total { get; set; }
}
