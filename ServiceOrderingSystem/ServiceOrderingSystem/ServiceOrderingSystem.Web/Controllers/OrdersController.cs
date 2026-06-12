using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using ServiceOrderingSystem.Common.Exceptions;
using ServiceOrderingSystem.Data.Entities;
using ServiceOrderingSystem.Services.Cart;
using ServiceOrderingSystem.Services.DTOs;
using ServiceOrderingSystem.Services.Interfaces;
using ServiceOrderingSystem.Web.Models;

namespace ServiceOrderingSystem.Web.Controllers;

[Authorize]
public class OrdersController : Controller
{
    private readonly IOrderService _orderService;
    private readonly ICustomerService _customerService;
    private readonly ICartService _cartService;
    private readonly UserManager<ApplicationUser> _userManager;

    public OrdersController(
        IOrderService orderService,
        ICustomerService customerService,
        ICartService cartService,
        UserManager<ApplicationUser> userManager)
    {
        _orderService = orderService;
        _customerService = customerService;
        _cartService = cartService;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var user = await _userManager.GetUserAsync(User);
        var customer = await _customerService.GetByUserIdAsync(user!.Id);
        if (customer == null)
            return RedirectToAction("Create", "Profile");

        var orders = await _orderService.GetCustomerOrdersAsync(customer.Id);
        return View(orders);
    }

    public async Task<IActionResult> Details(int id)
    {
        var order = await _orderService.GetOrderAsync(id);
        if (order == null)
            return NotFound();

        var user = await _userManager.GetUserAsync(User);
        var customer = await _customerService.GetByUserIdAsync(user!.Id);
        if (customer == null || order.CustomerId != customer.Id)
            return Forbid();

        return View(order);
    }

    public async Task<IActionResult> Create()
    {
        var user = await _userManager.GetUserAsync(User);
        var customer = await _customerService.GetByUserIdAsync(user!.Id);

        var model = new CreateOrderViewModel();
        if (customer != null)
        {
            model.FirstName = customer.FirstName;
            model.LastName = customer.LastName;
            model.Phone = customer.Phone;
            model.Address = customer.Address;
            model.City = customer.City;
        }

        var cart = _cartService.GetCart();
        if (!cart.Items.Any())
            return RedirectToAction("Index", "Catalog");

        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateOrderViewModel model)
    {
        var cart = _cartService.GetCart();
        if (!cart.Items.Any())
            return RedirectToAction("Index", "Catalog");

        if (!ModelState.IsValid)
            return View(model);

        try
        {
            var user = await _userManager.GetUserAsync(User);
            var customer = await _customerService.GetByUserIdAsync(user!.Id);

            // Если профиля нет - создаём
            if (customer == null)
            {
                var custDto = new CreateCustomerDto
                {
                    FirstName = model.FirstName,
                    LastName = model.LastName,
                    Email = user.Email!,
                    Phone = model.Phone,
                    Address = model.Address,
                    City = model.City,
                    PostalCode = ""
                };
                var custId = await _customerService.CreateAsync(user.Id, custDto);
                customer = await _customerService.GetByIdAsync(custId);
            }

            // Создаём заказ
            var dto = new CreateOrderDto
            {
                CustomerId = customer!.Id,
                RequestedDate = model.RequestedDate,
                RequestedTime = model.RequestedTime,
                Notes = model.Notes,
                Items = cart.Items.Select(i => new CreateOrderItemDto
                {
                    ServiceId = i.ServiceId,
                    Quantity = i.Quantity,
                    SelectedOptionIds = i.SelectedOptionIds
                }).ToList()
            };

            var orderId = await _orderService.CreateOrderAsync(dto);
            _cartService.Clear();

            return RedirectToAction(nameof(Details), new { id = orderId });
        }
        catch (Common.Exceptions.ApplicationException ex)
        {
            ModelState.AddModelError("", ex.Message);
            return View(model);
        }
    }

    [HttpPost]
    public async Task<IActionResult> Cancel(int id)
    {
        var order = await _orderService.GetOrderAsync(id);
        if (order == null)
            return NotFound();

        var user = await _userManager.GetUserAsync(User);
        var customer = await _customerService.GetByUserIdAsync(user!.Id);
        if (customer == null || order.CustomerId != customer.Id)
            return Forbid();

        try
        {
            await _orderService.CancelOrderAsync(id);
            TempData["Success"] = "Заказ отменён";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Details), new { id });
    }
}
