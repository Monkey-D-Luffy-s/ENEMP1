using AutoMapper;
using AutoMapper.QueryableExtensions;
using ENEMP1.Data;
using ENEMP1.Models;
using ENEMP1.Models.Dto;
using ENEMP1.RepoContracts;
using Microsoft.EntityFrameworkCore;

namespace ENEMP1.Repo;

public class EmpRepo : IEmpRepo
{
    private readonly EmployeeDbContext _dbContext;
    private readonly IMapper _mapper;
    public EmpRepo(EmployeeDbContext contxt, IMapper mapper)
    {
        _dbContext = contxt;
        _mapper = mapper;
    }
    public async Task<EmployeeDto> AddEmployeeAsync(EmployeeDto employeeDto)
    {
        Employee employee = _mapper.Map<Employee>(employeeDto);
        await _dbContext.Employees.AddAsync(employee);
        await  _dbContext.SaveChangesAsync();
        return employeeDto;
    }

    public async Task<bool> DeleteEmployeeAsync(string id)
    {
        int isAffected = await _dbContext.Employees
            .Where(e => e.EmployeeId == id)
            .ExecuteDeleteAsync();
        return true;
    }

    public async Task<List<EmployeeDto>> GetAllEmployeesAsync()
    {
        return await _dbContext.Employees
            .AsNoTracking()
            .ProjectTo<EmployeeDto>(_mapper.ConfigurationProvider)
            .ToListAsync();
    }

    public async Task<EmployeeDto?> GetEmployeeByIdAsync(string id)
    {
        return await _dbContext.Employees
            .AsNoTracking()
            .ProjectTo<EmployeeDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync(e => e.EmployeeId == id);
    }

    public async Task<EmployeeDto?> UpdateEmployeeAsync(EmployeeDto employeeDto)
    {
        int affectedrows = await _dbContext.Employees
            .Where(e => e.EmployeeId == employeeDto.EmployeeId)
            .ExecuteUpdateAsync(e => e
                .SetProperty(p => p.FirstName, employeeDto.FirstName)
                .SetProperty(p => p.LastName, employeeDto.LastName)
                .SetProperty(p => p.Email, employeeDto.Email)
                .SetProperty(p => p.Phone, employeeDto.Phone)
                .SetProperty(p => p.Designation, employeeDto.Designation)
            );
        if (affectedrows == 0) return null;
        return employeeDto;
    }
}
