using Microsoft.AspNetCore.Mvc;
using ServiceOrderingSystem.Services.DTOs;
using ServiceOrderingSystem.Services.Interfaces;
using ServiceOrderingSystem.Web.Models;

namespace ServiceOrderingSystem.Web.Controllers;

public class CatalogController : Controller
{
    private readonly IServiceService _serviceService;

    public CatalogController(IServiceService serviceService)
    {
        _serviceService = serviceService;
    }

    public async Task<IActionResult> Index(int? categoryId, string? search)
    {
        IEnumerable<ServiceDto> services;

        if (!string.IsNullOrWhiteSpace(search))
        {
            services = await _serviceService.SearchServicesAsync(search);
        }
        else if (categoryId.HasValue)
        {
            services = await _serviceService.GetServicesByCategoryAsync(categoryId.Value);
        }
        else
        {
            services = await _serviceService.GetAllServicesAsync();
        }

        var categories = await _serviceService.GetCategoriesAsync();

        return View(new CatalogViewModel
        {
            Services = services,
            Categories = categories,
            SelectedCategoryId = categoryId,
            SearchTerm = search
        });
    }

    public async Task<IActionResult> Details(int id)
    {
        var service = await _serviceService.GetServiceWithOptionsAsync(id);
        if (service == null)
            return NotFound();

        return View(new ServiceDetailsViewModel
        {
            Service = service,
            Quantity = 1
        });
    }
}
