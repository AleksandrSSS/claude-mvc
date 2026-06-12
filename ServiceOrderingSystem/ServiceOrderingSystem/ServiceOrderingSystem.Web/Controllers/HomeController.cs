using Microsoft.AspNetCore.Mvc;
using ServiceOrderingSystem.Services.Interfaces;
using ServiceOrderingSystem.Web.Models;

namespace ServiceOrderingSystem.Web.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly IServiceService _serviceService;

    public HomeController(ILogger<HomeController> logger, IServiceService serviceService)
    {
        _logger = logger;
        _serviceService = serviceService;
    }

    public async Task<IActionResult> Index()
    {
        var services = await _serviceService.GetAllServicesAsync();
        var categories = await _serviceService.GetCategoriesAsync();
        
        return View(new CatalogViewModel
        {
            Services = services.Take(6),
            Categories = categories
        });
    }

    public IActionResult About()
    {
        return View();
    }

    public IActionResult Contact()
    {
        return View();
    }

    [Route("error")]
    public IActionResult Error()
    {
        var viewModel = new ErrorViewModel
        {
            RequestId = HttpContext.TraceIdentifier
        };
        return View(viewModel);
    }
}
