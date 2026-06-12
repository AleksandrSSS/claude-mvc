using Microsoft.EntityFrameworkCore;
using ServiceOrderingSystem.Data;
using ServiceOrderingSystem.Data.Entities;
using ServiceOrderingSystem.Services.DTOs;
using ServiceOrderingSystem.Services.Interfaces;

namespace ServiceOrderingSystem.Services.Implementations;

public class CustomerService : ICustomerService
{
    private readonly ApplicationDbContext _context;

    public CustomerService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<CustomerDto?> GetByUserIdAsync(string userId)
    {
        var c = await _context.Customers.FirstOrDefaultAsync(x => x.UserId == userId);
        return c == null ? null : MapToDto(c);
    }

    public async Task<CustomerDto?> GetByIdAsync(int id)
    {
        var c = await _context.Customers.FindAsync(id);
        return c == null ? null : MapToDto(c);
    }

    public async Task<int> CreateAsync(string userId, CreateCustomerDto dto)
    {
        var customer = new Customer
        {
            UserId = userId,
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Email = dto.Email,
            Phone = dto.Phone,
            Address = dto.Address,
            City = dto.City,
            PostalCode = dto.PostalCode
        };
        _context.Customers.Add(customer);
        await _context.SaveChangesAsync();
        return customer.Id;
    }

    public async Task UpdateAsync(int id, CreateCustomerDto dto)
    {
        var c = await _context.Customers.FindAsync(id);
        if (c == null) return;
        c.FirstName = dto.FirstName;
        c.LastName = dto.LastName;
        c.Email = dto.Email;
        c.Phone = dto.Phone;
        c.Address = dto.Address;
        c.City = dto.City;
        c.PostalCode = dto.PostalCode;
        await _context.SaveChangesAsync();
    }

    public async Task<bool> ExistsByUserIdAsync(string userId)
        => await _context.Customers.AnyAsync(x => x.UserId == userId);

    private static CustomerDto MapToDto(Customer c) => new()
    {
        Id = c.Id,
        FirstName = c.FirstName,
        LastName = c.LastName,
        Email = c.Email,
        Phone = c.Phone,
        Address = c.Address,
        City = c.City,
        PostalCode = c.PostalCode
    };
}
