using AutoMapper;
using ENEMP1.Models;
using ENEMP1.Models.Dto;

namespace ENEMP1.Mapper;

public class EmpDtoToEmpMapper : Profile
{
	public EmpDtoToEmpMapper()
	{
		CreateMap<Employee, EmployeeDto>()
			.ForSourceMember(src => src.Id , opt => opt.DoNotValidate());
		CreateMap<EmployeeDto, Employee>()
			.ForMember(src => src.Id, opt => opt.Ignore());
    }
}
