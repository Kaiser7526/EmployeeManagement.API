using EmployeeManagement.API.Data;
using EmployeeManagement.API.DTOs;
using EmployeeManagement.API.Helpers;
using EmployeeManagement.API.Exceptions;
using EmployeeManagement.API.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.API.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly AppDbContext _context;

        public EmployeeService(AppDbContext context)
        {
            _context = context;
        }


    public async Task<PagedResponse<EmployeeResponseDto>> GetAllAsync(
        PaginationParams pagination,
        SortingParams sorting,
        EmployeeFilterParams filters)
    {
        var query = _context.Employees.AsQueryable();

        // APPLY FILTERING
        if (!string.IsNullOrWhiteSpace(filters.Department))
        {
            query = query.Where(e => e.Department == filters.Department);
        }

        if (filters.IsActive.HasValue)
        {
            query = query.Where(e => e.IsActive == filters.IsActive.Value);
        }

        if (filters.MinSalary.HasValue)
        {
            query = query.Where(e => e.Salary >= filters.MinSalary.Value);
        }

        if (filters.MaxSalary.HasValue)
        {
            query = query.Where(e => e.Salary <= filters.MaxSalary.Value);
        }

        if (!string.IsNullOrWhiteSpace(filters.Search))
        {
            query = query.Where(e =>
                e.Name.Contains(filters.Search) ||
                e.Email.Contains(filters.Search));
        }

        // APPLY SORTING
        query = sorting.SortBy.ToLower() switch
        {
            "name" => sorting.SortOrder.ToLower() == "desc"
                        ? query.OrderByDescending(e => e.Name)
                        : query.OrderBy(e => e.Name),

            "salary" => sorting.SortOrder.ToLower() == "desc"
                        ? query.OrderByDescending(e => e.Salary)
                        : query.OrderBy(e => e.Salary),

            "department" => sorting.SortOrder.ToLower() == "desc"
                        ? query.OrderByDescending(e => e.Department)
                        : query.OrderBy(e => e.Department),

            _ => sorting.SortOrder.ToLower() == "desc"
                        ? query.OrderByDescending(e => e.CreatedDate)
                        : query.OrderBy(e => e.CreatedDate)
        };
        var totalRecords = await query.CountAsync();

        var employees = await query
            .Skip((pagination.PageNumber - 1) * pagination.PageSize)
            .Take(pagination.PageSize)
            .Select(e => new EmployeeResponseDto
            {
                Id = e.Id,
                Name = e.Name,
                Email = e.Email,
                Department = e.Department,
                Salary = e.Salary,
                IsActive = e.IsActive,
                CreatedDate = e.CreatedDate
            })
            .ToListAsync();

        return new PagedResponse<EmployeeResponseDto>
        {
            PageNumber = pagination.PageNumber,
            PageSize = pagination.PageSize,
            TotalRecords = totalRecords,
            Data = employees
        };
    }


    public async Task<EmployeeResponseDto?> GetByIdAsync(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null)
                throw new NotFoundException("Employee not found");
            return await _context.Employees
                .Where(e => e.Id == id)
                .Select(e => new EmployeeResponseDto
                {
                    Id = e.Id,
                    Name = e.Name,
                    Email = e.Email,
                    Department = e.Department,
                    Salary = e.Salary,
                    IsActive = e.IsActive,
                    CreatedDate = e.CreatedDate
                })
                .FirstOrDefaultAsync();
        }

        public async Task<EmployeeResponseDto> CreateAsync(CreateEmployeeDto dto)
        {
            var employee = new Employee
            {
                Name = dto.Name,
                Email = dto.Email,
                Department = dto.Department,
                Salary = dto.Salary
            };

            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();

            return new EmployeeResponseDto
            {
                Id = employee.Id,
                Name = employee.Name,
                Email = employee.Email,
                Department = employee.Department,
                Salary = employee.Salary,
                IsActive = employee.IsActive,
                CreatedDate = employee.CreatedDate
            };
        }

        public async Task<EmployeeResponseDto?> UpdateAsync(int id, UpdateEmployeeDto dto)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null) return null;

            employee.Name = dto.Name;
            employee.Email = dto.Email;
            employee.Department = dto.Department;
            employee.Salary = dto.Salary;
            employee.IsActive = dto.IsActive;

            await _context.SaveChangesAsync();

            return new EmployeeResponseDto
            {
                Id = employee.Id,
                Name = employee.Name,
                Email = employee.Email,
                Department = employee.Department,
                Salary = employee.Salary,
                IsActive = employee.IsActive,
                CreatedDate = employee.CreatedDate
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null) return false;

            _context.Employees.Remove(employee);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
