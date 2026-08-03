using Application.Features.Departments.Create;
using Domain.Entities;

namespace Application.Features.Departments;

public static class DepartmentMappings
{
    public static DepartmentResponse ToResponse(
        this Department department)
    {
        return new DepartmentResponse
        {
            Id = department.Id,
            Code = department.Code,
            Name = department.Name,
            IsActive = department.IsActive
        };
    }

    public static Department ToEntity(
        this CreateDepartmentCommand command)
    {
        return new Department(
            command.Code,
            command.Name);
    }

    public static List<DepartmentResponse> ToResponse(
        this IEnumerable<Department> departments)
    {
        return departments
            .Select(x => x.ToResponse())
            .ToList();
    }
}