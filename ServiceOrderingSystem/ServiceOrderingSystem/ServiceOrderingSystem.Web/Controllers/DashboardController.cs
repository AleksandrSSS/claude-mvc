using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServiceOrderingSystem.Common.Enums;
using ServiceOrderingSystem.Services.DTOs;
using ServiceOrderingSystem.Services.Interfaces;
using ServiceOrderingSystem.Web.Models;

namespace ServiceOrderingSystem.Web.Controllers;

[Authorize(Roles = "Admin")]
public class DashboardController : Controller
{
    private readonly IOrderService _orderService;
    private readonly IServiceService _serviceService;

    public DashboardController(IOrderService orderService, IServiceService serviceService)
    {
        _orderService = orderService;
        _serviceService = serviceService;
    }

    public async Task<IActionResult> Index()
    {
        var stats = await _orderService.GetStatisticsAsync();
        var recentOrders = await _orderService.GetAllOrdersAsync();

        return View(new DashboardViewModel
        {
            TotalOrders = stats.TotalOrders,
            PendingOrders = stats.TotalOrders - stats.CompletedOrders,
            CompletedOrders = stats.CompletedOrders,
            TotalRevenue = stats.TotalRevenue,
            AverageOrderValue = stats.AverageOrderValue,
            RecentOrders = recentOrders.Take(10)
        });
    }

    public async Task<IActionResult> Orders(int pageNumber = 1, int pageSize = 10, OrderStatus? status = null)
    {
        var (orders, totalCount) = await _orderService.GetOrdersPaginatedAsync(pageNumber, pageSize, status);

        return View(new OrderListViewModel
        {
            Orders = orders,
            FilterStatus = status,
            TotalCount = totalCount,
            PageNumber = pageNumber,
            PageSize = pageSize
        });
    }

    public async Task<IActionResult> Services()
    {
        var services = await _serviceService.GetAllServicesAsync(includeInactive: true);
        return View(services);
    }

    public async Task<IActionResult> CreateService()
    {
        var categories = await _serviceService.GetCategoriesAsync();
        return View(new ServiceFormViewModel { Categories = categories });
    }

    [HttpPost]
    public async Task<IActionResult> CreateService(ServiceFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            model.Categories = await _serviceService.GetCategoriesAsync();
            return View(model);
        }

        try
        {
            var dto = new CreateServiceDto
            {
                Name = model.Name,
                Description = model.Description,
                BasePrice = model.BasePrice,
                CategoryId = model.CategoryId
            };
            await _serviceService.CreateServiceAsync(dto);
            TempData["Success"] = "Услуга создана";
            return RedirectToAction(nameof(Services));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", ex.Message);
            model.Categories = await _serviceService.GetCategoriesAsync();
            return View(model);
        }
    }

    [HttpPost]
    public async Task<IActionResult> UpdateOrderStatus(int orderId, OrderStatus status)
    {
        try
        {
            await _orderService.UpdateOrderStatusAsync(orderId, status);
            return Ok();
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
}
