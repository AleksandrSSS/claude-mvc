using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ServiceOrderingSystem.Common.Exceptions;
using ServiceOrderingSystem.Data;
using ServiceOrderingSystem.Data.Entities;
using ServiceOrderingSystem.Services.DTOs;
using ServiceOrderingSystem.Services.Interfaces;

namespace ServiceOrderingSystem.Services.Implementations;

/// <summary>
/// Сервис для управления услугами
/// </summary>
public class ServiceService : IServiceService
{
    private readonly ApplicationDbContext _context;
    private readonly IMapper _mapper;
    private readonly ILogger<ServiceService> _logger;

    public ServiceService(ApplicationDbContext context, IMapper mapper, ILogger<ServiceService> logger)
    {
        _context = context;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<IEnumerable<ServiceDto>> GetAllServicesAsync(bool includeInactive = false)
    {
        var query = _context.Services
            .Include(s => s.Category)
            .AsQueryable();

        if (!includeInactive)
        {
            query = query.Where(s => s.IsActive);
        }

        var services = await query
            .OrderBy(s => s.Category!.DisplayOrder)
            .ThenBy(s => s.Name)
            .ToListAsync();

        return services.Select(MapServiceToDto);
    }

    public async Task<ServiceDto?> GetServiceAsync(int id)
    {
        var service = await _context.Services
            .Include(s => s.Category)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (service == null)
        {
            _logger.LogWarning($"Service {id} not found");
            return null;
        }

        return MapServiceToDto(service);
    }

    public async Task<IEnumerable<ServiceDto>> GetServicesByCategoryAsync(int categoryId)
    {
        var services = await _context.Services
            .Where(s => s.CategoryId == categoryId && s.IsActive)
            .Include(s => s.Category)
            .OrderBy(s => s.Name)
            .ToListAsync();

        return services.Select(MapServiceToDto);
    }

    public async Task<IEnumerable<ServiceCategoryDto>> GetCategoriesAsync()
    {
        var categories = await _context.ServiceCategories
            .Where(c => c.IsActive)
            .OrderBy(c => c.DisplayOrder)
            .ToListAsync();

        return categories.Select(c => new ServiceCategoryDto
        {
            Id = c.Id,
            Name = c.Name,
            Description = c.Description,
            DisplayOrder = c.DisplayOrder,
            ServiceCount = c.Services.Count(s => s.IsActive)
        });
    }

    public async Task<int> CreateServiceAsync(CreateServiceDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
        {
            throw new ValidationException("Название услуги обязательно");
        }

        if (dto.BasePrice < 0)
        {
            throw new ValidationException("Цена не может быть отрицательной");
        }

        var category = await _context.ServiceCategories.FindAsync(dto.CategoryId)
            ?? throw new EntityNotFoundException(nameof(ServiceCategory), dto.CategoryId);

        var service = new Service
        {
            Name = dto.Name,
            Description = dto.Description,
            BasePrice = dto.BasePrice,
            CategoryId = dto.CategoryId,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        _context.Services.Add(service);
        await _context.SaveChangesAsync();

        _logger.LogInformation($"Service {service.Id} created: {service.Name}");
        return service.Id;
    }

    public async Task UpdateServiceAsync(int id, UpdateServiceDto dto)
    {
        var service = await _context.Services.FindAsync(id)
            ?? throw new ServiceNotFoundException(id);

        if (string.IsNullOrWhiteSpace(dto.Name))
        {
            throw new ValidationException("Название услуги обязательно");
        }

        if (dto.BasePrice < 0)
        {
            throw new ValidationException("Цена не может быть отрицательной");
        }

        var category = await _context.ServiceCategories.FindAsync(dto.CategoryId)
            ?? throw new EntityNotFoundException(nameof(ServiceCategory), dto.CategoryId);

        service.Name = dto.Name;
        service.Description = dto.Description;
        service.BasePrice = dto.BasePrice;
        service.CategoryId = dto.CategoryId;
        service.IsActive = dto.IsActive;
        service.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        _logger.LogInformation($"Service {id} updated: {service.Name}");
    }

    public async Task DeleteServiceAsync(int id)
    {
        var service = await _context.Services.FindAsync(id)
            ?? throw new ServiceNotFoundException(id);

        // Проверяем есть ли заказы с этой услугой
        var hasOrders = await _context.OrderItems.AnyAsync(oi => oi.ServiceId == id);
        if (hasOrders)
        {
            throw new Common.Exceptions.InvalidOperationException("Невозможно удалить услугу, которая уже использована в заказах");
        }

        _context.Services.Remove(service);
        await _context.SaveChangesAsync();

        _logger.LogInformation($"Service {id} deleted: {service.Name}");
    }

    public async Task<IEnumerable<ServiceOptionDto>> GetServiceOptionsAsync(int serviceId)
    {
        var options = await _context.ServiceOptions
            .Where(o => o.ServiceId == serviceId && o.IsActive)
            .OrderBy(o => o.Name)
            .ToListAsync();

        return options.Select(o => new ServiceOptionDto
        {
            Id = o.Id,
            Name = o.Name,
            Description = o.Description,
            AdditionalPrice = o.AdditionalPrice,
            IsActive = o.IsActive
        });
    }

    public async Task<ServiceWithOptionsDto?> GetServiceWithOptionsAsync(int id)
    {
        var service = await _context.Services
            .Include(s => s.Options)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (service == null)
        {
            return null;
        }

        return new ServiceWithOptionsDto
        {
            Id = service.Id,
            Name = service.Name,
            Description = service.Description,
            BasePrice = service.BasePrice,
            CategoryId = service.CategoryId,
            Options = service.Options
                .Where(o => o.IsActive)
                .Select(o => new ServiceOptionDto
                {
                    Id = o.Id,
                    Name = o.Name,
                    Description = o.Description,
                    AdditionalPrice = o.AdditionalPrice,
                    IsActive = o.IsActive
                })
                .ToList()
        };
    }

    public async Task<IEnumerable<ServiceDto>> SearchServicesAsync(string searchTerm)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
        {
            return Enumerable.Empty<ServiceDto>();
        }

        var normalizedTerm = searchTerm.ToLower();

        var services = await _context.Services
            .Where(s => s.IsActive &&
                   (s.Name.ToLower().Contains(normalizedTerm) ||
                    s.Description.ToLower().Contains(normalizedTerm)))
            .Include(s => s.Category)
            .ToListAsync();

        return services.Select(MapServiceToDto);
    }

    private ServiceDto MapServiceToDto(Service service)
    {
        return new ServiceDto
        {
            Id = service.Id,
            Name = service.Name,
            Description = service.Description,
            BasePrice = service.BasePrice,
            CategoryId = service.CategoryId,
            CategoryName = service.Category?.Name ?? string.Empty,
            IsActive = service.IsActive,
            CreatedAt = service.CreatedAt
        };
    }
}
