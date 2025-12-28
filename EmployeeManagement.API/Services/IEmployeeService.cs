using EmployeeManagement.API.DTOs;
using EmployeeManagement.API.Helpers;
using EmployeeManagement.API.Models;

namespace EmployeeManagement.API.Services
{
    public interface IEmployeeService
    {
        //Task<PagedResponse<EmployeeResponseDto>> GetAllAsync(PaginationParams pagination);
        Task<PagedResponse<EmployeeResponseDto>> GetAllAsync(
            PaginationParams pagination,
            SortingParams sorting,
            EmployeeFilterParams filters
        );
        Task<EmployeeResponseDto?> GetByIdAsync(int id);
        Task<EmployeeResponseDto> CreateAsync(CreateEmployeeDto dto);
        Task<EmployeeResponseDto?> UpdateAsync(int id, UpdateEmployeeDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
