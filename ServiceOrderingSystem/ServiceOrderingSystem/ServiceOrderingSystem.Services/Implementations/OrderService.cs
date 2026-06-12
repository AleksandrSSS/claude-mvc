using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ServiceOrderingSystem.Common.Constants;
using ServiceOrderingSystem.Common.Enums;
using ServiceOrderingSystem.Common.Exceptions;
using ServiceOrderingSystem.Data;
using ServiceOrderingSystem.Data.Entities;
using ServiceOrderingSystem.Services.DTOs;
using ServiceOrderingSystem.Services.Interfaces;

namespace ServiceOrderingSystem.Services.Implementations;

/// <summary>
/// Сервис для управления заказами
/// </summary>
public class OrderService : IOrderService
{
    private readonly ApplicationDbContext _context;
    private readonly ICalculationService _calculationService;
    private readonly IMapper _mapper;
    private readonly ILogger<OrderService> _logger;

    public OrderService(
        ApplicationDbContext context,
        ICalculationService calculationService,
        IMapper mapper,
        ILogger<OrderService> logger)
    {
        _context = context;
        _calculationService = calculationService;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<OrderDto?> GetOrderAsync(int orderId)
    {
        var order = await _context.Orders
            .Include(o => o.Customer)
            .Include(o => o.OrderItems)
            .ThenInclude(oi => oi.Service)
            .FirstOrDefaultAsync(o => o.Id == orderId);

        if (order == null)
        {
            _logger.LogWarning($"Order {orderId} not found");
            return null;
        }

        return MapOrderToDto(order);
    }

    public async Task<IEnumerable<OrderDto>> GetCustomerOrdersAsync(int customerId)
    {
        var orders = await _context.Orders
            .Where(o => o.CustomerId == customerId)
            .Include(o => o.Customer)
            .Include(o => o.OrderItems)
            .ThenInclude(oi => oi.Service)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();

        return orders.Select(MapOrderToDto);
    }

    public async Task<IEnumerable<OrderDto>> GetAllOrdersAsync(OrderStatus? status = null)
    {
        var query = _context.Orders
            .Include(o => o.Customer)
            .Include(o => o.OrderItems)
            .ThenInclude(oi => oi.Service) as IQueryable<Order>;

        if (status.HasValue)
        {
            query = query.Where(o => o.Status == status.Value);
        }

        var orders = await query
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();

        return orders.Select(MapOrderToDto);
    }

    public async Task<(IEnumerable<OrderDto> Orders, int TotalCount)> GetOrdersPaginatedAsync(
        int pageNumber, int pageSize, OrderStatus? status = null)
    {
        var query = _context.Orders.AsQueryable();

        if (status.HasValue)
        {
            query = query.Where(o => o.Status == status.Value);
        }

        var totalCount = await query.CountAsync();

        var orders = await query
            .Include(o => o.Customer)
            .Include(o => o.OrderItems)
            .ThenInclude(oi => oi.Service)
            .OrderByDescending(o => o.CreatedAt)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var dtos = orders.Select(MapOrderToDto);
        return (dtos, totalCount);
    }

    public async Task<int> CreateOrderAsync(CreateOrderDto dto)
    {
        // Проверяем что клиент существует
        var customer = await _context.Customers.FindAsync(dto.CustomerId)
            ?? throw new CustomerNotFoundException(dto.CustomerId);

        // Создаем заказ
        var order = new Order
        {
            CustomerId = dto.CustomerId,
            RequestedDate = dto.RequestedDate,
            RequestedTime = dto.RequestedTime,
            Notes = dto.Notes,
            Status = OrderStatus.Pending,
            PaymentStatus = PaymentStatus.Pending,
            CreatedAt = DateTime.UtcNow
        };

        // Добавляем товары в заказ
        foreach (var itemDto in dto.Items)
        {
            var service = await _context.Services.FindAsync(itemDto.ServiceId)
                ?? throw new ServiceNotFoundException(itemDto.ServiceId);

            if (!service.IsActive)
            {
                throw new ServiceUnavailableException(itemDto.ServiceId, dto.RequestedDate);
            }

            var orderItem = new OrderItem
            {
                ServiceId = itemDto.ServiceId,
                Quantity = itemDto.Quantity,
                UnitPrice = service.BasePrice
            };

            // Добавляем стоимость опций
            if (itemDto.SelectedOptionIds.Any())
            {
                var options = await _context.ServiceOptions
                    .Where(o => o.ServiceId == itemDto.ServiceId && itemDto.SelectedOptionIds.Contains(o.Id))
                    .ToListAsync();

                orderItem.UnitPrice += options.Sum(o => o.AdditionalPrice);
                orderItem.SelectedOptions = string.Join(",", itemDto.SelectedOptionIds);
            }

            orderItem.UpdatePrice();
            order.OrderItems.Add(orderItem);
        }

        // Рассчитываем стоимость
        order.TotalPrice = await _calculationService.CalculateOrderTotalAsync(order);
        order.TaxAmount = _calculationService.CalculateTaxes(order.GetSubtotal());

        // Применяем скидку если указана
        if (dto.DiscountPercent.HasValue && dto.DiscountPercent.Value > 0)
        {
            order.DiscountAmount = _calculationService.ApplyDiscount(
                order.TotalPrice, dto.DiscountPercent.Value);
            order.TotalPrice -= order.DiscountAmount;
        }

        _context.Orders.Add(order);
        await _context.SaveChangesAsync();

        _logger.LogInformation($"Order {order.Id} created for customer {dto.CustomerId}");
        return order.Id;
    }

    public async Task UpdateOrderStatusAsync(int orderId, OrderStatus status)
    {
        var order = await _context.Orders.FindAsync(orderId)
            ?? throw new OrderNotFoundException(orderId);

        if (!order.CanChangeStatus(status))
        {
            throw new InvalidOrderStatusException(
                order.Status.ToString(), status.ToString());
        }

        order.Status = status;
        order.UpdatedAt = DateTime.UtcNow;

        if (status == OrderStatus.Completed)
        {
            order.CompletedAt = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync();
        _logger.LogInformation($"Order {orderId} status changed to {status}");
    }

    public async Task AssignOrderToUserAsync(int orderId, string userId)
    {
        var order = await _context.Orders.FindAsync(orderId)
            ?? throw new OrderNotFoundException(orderId);

        order.AssignedToUserId = userId;
        order.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        _logger.LogInformation($"Order {orderId} assigned to user {userId}");
    }

    public async Task CancelOrderAsync(int orderId)
    {
        var order = await _context.Orders.FindAsync(orderId)
            ?? throw new OrderNotFoundException(orderId);

        if (order.Status == OrderStatus.Completed)
        {
            throw new Common.Exceptions.InvalidOperationException("Невозможно отменить завершенный заказ");
        }

        order.Status = OrderStatus.Cancelled;
        order.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        _logger.LogInformation($"Order {orderId} cancelled");
    }

    public async Task<bool> CheckServiceAvailabilityAsync(int serviceId, DateTime requestedDate)
    {
        var service = await _context.Services.FindAsync(serviceId);
        if (service == null || !service.IsActive)
        {
            return false;
        }

        // Проверяем не в прошлом ли дата
        if (requestedDate.Date < DateTime.UtcNow.Date)
        {
            return false;
        }

        // Можно добавить дополнительную логику проверки доступности
        // (например, максимум заказов в день, выходные дни и т.д.)

        return true;
    }

    public async Task<OrderStatisticsDto> GetStatisticsAsync()
    {
        var totalOrders = await _context.Orders.CountAsync();
        var completedOrders = await _context.Orders.CountAsync(o => o.Status == OrderStatus.Completed);
        var pendingOrders = await _context.Orders.CountAsync(o => o.Status == OrderStatus.Pending);
        var totalRevenue = await _context.Orders
            .Where(o => o.Status == OrderStatus.Completed)
            .SumAsync(o => o.TotalPrice);

        var averageOrderValue = totalOrders > 0 ? totalRevenue / totalOrders : 0;

        return new OrderStatisticsDto
        {
            TotalOrders = totalOrders,
            CompletedOrders = completedOrders,
            PendingOrders = pendingOrders,
            TotalRevenue = totalRevenue,
            AverageOrderValue = averageOrderValue
        };
    }

    private OrderDto MapOrderToDto(Order order)
    {
        return new OrderDto
        {
            Id = order.Id,
            CustomerId = order.CustomerId,
            CustomerName = order.Customer?.FullName ?? string.Empty,
            TotalPrice = order.TotalPrice,
            DiscountAmount = order.DiscountAmount,
            TaxAmount = order.TaxAmount,
            Status = order.Status,
            PaymentStatus = order.PaymentStatus,
            RequestedDate = order.RequestedDate,
            RequestedTime = order.RequestedTime,
            Notes = order.Notes,
            AssignedToUserId = order.AssignedToUserId,
            CreatedAt = order.CreatedAt,
            CompletedAt = order.CompletedAt,
            Items = order.OrderItems.Select(oi => new OrderItemDto
            {
                Id = oi.Id,
                ServiceId = oi.ServiceId,
                ServiceName = oi.Service?.Name ?? string.Empty,
                Quantity = oi.Quantity,
                UnitPrice = oi.UnitPrice,
                TotalPrice = oi.TotalPrice,
                SelectedOptions = oi.SelectedOptions
            }).ToList()
        };
    }
}
