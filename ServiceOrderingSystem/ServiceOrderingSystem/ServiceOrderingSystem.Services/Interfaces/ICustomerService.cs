using ServiceOrderingSystem.Services.DTOs;

namespace ServiceOrderingSystem.Services.Interfaces;

public interface ICustomerService
{
    Task<CustomerDto?> GetByUserIdAsync(string userId);
    Task<CustomerDto?> GetByIdAsync(int id);
    Task<int> CreateAsync(string userId, CreateCustomerDto dto);
    Task UpdateAsync(int id, CreateCustomerDto dto);
    Task<bool> ExistsByUserIdAsync(string userId);
}
