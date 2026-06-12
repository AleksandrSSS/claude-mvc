using ServiceOrderingSystem.Services.DTOs;

namespace ServiceOrderingSystem.Services.Interfaces;

/// <summary>
/// Интерфейс сервиса для управления услугами
/// </summary>
public interface IServiceService
{
    /// <summary>
    /// Получить все услуги
    /// </summary>
    Task<IEnumerable<ServiceDto>> GetAllServicesAsync(bool includeInactive = false);

    /// <summary>
    /// Получить услугу по ID
    /// </summary>
    Task<ServiceDto?> GetServiceAsync(int id);

    /// <summary>
    /// Получить услуги по категории
    /// </summary>
    Task<IEnumerable<ServiceDto>> GetServicesByCategoryAsync(int categoryId);

    /// <summary>
    /// Получить все категории
    /// </summary>
    Task<IEnumerable<ServiceCategoryDto>> GetCategoriesAsync();

    /// <summary>
    /// Создать новую услугу
    /// </summary>
    Task<int> CreateServiceAsync(CreateServiceDto dto);

    /// <summary>
    /// Обновить услугу
    /// </summary>
    Task UpdateServiceAsync(int id, UpdateServiceDto dto);

    /// <summary>
    /// Удалить услугу
    /// </summary>
    Task DeleteServiceAsync(int id);

    /// <summary>
    /// Получить опции услуги
    /// </summary>
    Task<IEnumerable<ServiceOptionDto>> GetServiceOptionsAsync(int serviceId);

    /// <summary>
    /// Получить услугу с опциями
    /// </summary>
    Task<ServiceWithOptionsDto?> GetServiceWithOptionsAsync(int id);

    /// <summary>
    /// Поиск услуг по названию
    /// </summary>
    Task<IEnumerable<ServiceDto>> SearchServicesAsync(string searchTerm);
}
