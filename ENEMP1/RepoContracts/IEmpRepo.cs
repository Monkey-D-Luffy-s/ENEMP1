using ENEMP1.Models.Dto;

namespace ENEMP1.RepoContracts;

public interface IEmpRepo
{
    Task<List<EmployeeDto>> GetAllEmployeesAsync();

    Task<EmployeeDto?> GetEmployeeByIdAsync(string id);

    Task<EmployeeDto> AddEmployeeAsync(EmployeeDto employeeDto);

    Task<EmployeeDto?> UpdateEmployeeAsync(EmployeeDto employeeDto);

    Task<bool> DeleteEmployeeAsync(string id);
}
