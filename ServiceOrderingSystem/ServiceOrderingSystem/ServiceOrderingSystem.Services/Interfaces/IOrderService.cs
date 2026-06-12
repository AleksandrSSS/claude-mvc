using ServiceOrderingSystem.Common.Enums;
using ServiceOrderingSystem.Services.DTOs;

namespace ServiceOrderingSystem.Services.Interfaces;

/// <summary>
/// Интерфейс сервиса для управления заказами
/// </summary>
public interface IOrderService
{
    /// <summary>
    /// Получить заказ по ID
    /// </summary>
    Task<OrderDto?> GetOrderAsync(int orderId);

    /// <summary>
    /// Получить все заказы клиента
    /// </summary>
    Task<IEnumerable<OrderDto>> GetCustomerOrdersAsync(int customerId);

    /// <summary>
    /// Получить все заказы (для администратора)
    /// </summary>
    Task<IEnumerable<OrderDto>> GetAllOrdersAsync(OrderStatus? status = null);

    /// <summary>
    /// Получить заказы с пагинацией
    /// </summary>
    Task<(IEnumerable<OrderDto> Orders, int TotalCount)> GetOrdersPaginatedAsync(int pageNumber, int pageSize, OrderStatus? status = null);

    /// <summary>
    /// Создать новый заказ
    /// </summary>
    Task<int> CreateOrderAsync(CreateOrderDto dto);

    /// <summary>
    /// Обновить статус заказа
    /// </summary>
    Task UpdateOrderStatusAsync(int orderId, OrderStatus status);

    /// <summary>
    /// Назначить заказ исполнителю
    /// </summary>
    Task AssignOrderToUserAsync(int orderId, string userId);

    /// <summary>
    /// Отменить заказ
    /// </summary>
    Task CancelOrderAsync(int orderId);

    /// <summary>
    /// Проверить доступность услуги на дату
    /// </summary>
    Task<bool> CheckServiceAvailabilityAsync(int serviceId, DateTime requestedDate);

    /// <summary>
    /// Получить статистику по заказам
    /// </summary>
    Task<OrderStatisticsDto> GetStatisticsAsync();
}
