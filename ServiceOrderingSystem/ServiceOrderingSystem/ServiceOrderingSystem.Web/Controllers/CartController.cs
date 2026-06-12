using Microsoft.AspNetCore.Mvc;
using ServiceOrderingSystem.Services.Cart;
using ServiceOrderingSystem.Services.Interfaces;

namespace ServiceOrderingSystem.Web.Controllers;

public class CartController : Controller
{
    private readonly ICartService _cartService;
    private readonly IServiceService _serviceService;

    public CartController(ICartService cartService, IServiceService serviceService)
    {
        _cartService = cartService;
        _serviceService = serviceService;
    }

    public IActionResult Index()
    {
        var cart = _cartService.GetCart();
        return View(cart);
    }

    [HttpPost]
    public async Task<IActionResult> Add(int serviceId, int quantity, List<int>? optionIds)
    {
        var service = await _serviceService.GetServiceAsync(serviceId);
        if (service == null)
            return NotFound();

        _cartService.AddItem(serviceId, service.Name, service.BasePrice, quantity, optionIds);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public IActionResult UpdateQuantity(int serviceId, int quantity)
    {
        if (quantity > 0)
            _cartService.UpdateQuantity(serviceId, quantity);
        else
            _cartService.RemoveItem(serviceId);

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public IActionResult Remove(int serviceId)
    {
        _cartService.RemoveItem(serviceId);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public IActionResult Clear()
    {
        _cartService.Clear();
        return RedirectToAction(nameof(Index));
    }
}
