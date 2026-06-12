using Microsoft.EntityFrameworkCore;
using Xunit;
using ServiceOrderingSystem.Data;
using ServiceOrderingSystem.Data.Entities;
using ServiceOrderingSystem.Services.Implementations;
using ServiceOrderingSystem.Services.DTOs;
using ServiceOrderingSystem.Common.Enums;
using Microsoft.Extensions.Logging;
using Moq;

namespace ServiceOrderingSystem.Tests;

public class OrderServiceTests
{
    private ApplicationDbContext GetInMemoryContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new ApplicationDbContext(options);
    }

    [Fact]
    public async Task CreateOrderAsync_WithValidData_ShouldReturnOrderId()
    {
        // Arrange
        var context = GetInMemoryContext();
        var mockCalcService = new Mock<ICalculationService>();
        var mockLogger = new Mock<ILogger<OrderService>>();
        
        mockCalcService.Setup(x => x.CalculateOrderTotalAsync(It.IsAny<Order>()))
            .ReturnsAsync(1000m);

        var category = new ServiceCategory { Id = 1, Name = "Test" };
        var service = new Service { Id = 1, Name = "Test Service", BasePrice = 500, CategoryId = 1 };
        var customer = new Customer { Id = 1, UserId = "user1", FirstName = "John", LastName = "Doe", Email = "test@test.com" };

        context.ServiceCategories.Add(category);
        context.Services.Add(service);
        context.Customers.Add(customer);
        await context.SaveChangesAsync();

        var orderService = new OrderService(context, mockCalcService.Object, new Mapper(), mockLogger.Object);

        var dto = new CreateOrderDto
        {
            CustomerId = 1,
            RequestedDate = DateTime.UtcNow.AddDays(1),
            Items = new List<CreateOrderItemDto>
            {
                new() { ServiceId = 1, Quantity = 2 }
            }
        };

        // Act
        var result = await orderService.CreateOrderAsync(dto);

        // Assert
        Assert.True(result > 0);
        var created = await context.Orders.FindAsync(result);
        Assert.NotNull(created);
        Assert.Equal(1, created.CustomerId);
    }

    [Fact]
    public async Task UpdateOrderStatusAsync_WithValidStatus_ShouldUpdateStatus()
    {
        // Arrange
        var context = GetInMemoryContext();
        var order = new Order { Id = 1, Status = OrderStatus.Pending, CustomerId = 1 };
        context.Orders.Add(order);
        await context.SaveChangesAsync();

        var mockCalcService = new Mock<ICalculationService>();
        var mockLogger = new Mock<ILogger<OrderService>>();
        var orderService = new OrderService(context, mockCalcService.Object, new Mapper(), mockLogger.Object);

        // Act
        await orderService.UpdateOrderStatusAsync(1, OrderStatus.InProgress);

        // Assert
        var updated = await context.Orders.FindAsync(1);
        Assert.Equal(OrderStatus.InProgress, updated!.Status);
    }

    [Fact]
    public async Task GetOrderAsync_WithExistingOrder_ShouldReturnOrder()
    {
        // Arrange
        var context = GetInMemoryContext();
        var customer = new Customer { Id = 1, UserId = "user1", FirstName = "John", LastName = "Doe", Email = "test@test.com" };
        var order = new Order { Id = 1, CustomerId = 1, TotalPrice = 1000 };
        context.Customers.Add(customer);
        context.Orders.Add(order);
        await context.SaveChangesAsync();

        var mockCalcService = new Mock<ICalculationService>();
        var mockLogger = new Mock<ILogger<OrderService>>();
        var orderService = new OrderService(context, mockCalcService.Object, new Mapper(), mockLogger.Object);

        // Act
        var result = await orderService.GetOrderAsync(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(1, result.Id);
        Assert.Equal(1000m, result.TotalPrice);
    }
}

// AutoMapper profile
public class Mapper { }
