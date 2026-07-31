using Domain.Entities;
using Application.Common.Interfaces.Repositories;

namespace Application.Features.Departments.Create;

public class CreateDepartmentHandler
{
    private readonly IDepartmentRepository _repository;

    public CreateDepartmentHandler(IDepartmentRepository repository)
    {
        _repository = repository;
    }

    public async Task<DepartmentResponse> Handle(CreateDepartmentCommand command)
    {
        var department = new Department(
            command.Code,
            command.Name
        );

        var result = await _repository.Create(department);

        return new DepartmentResponse
        {
            Id = result.Id,
            Code = result.Code,
            Name = result.Name,
            IsActive = result.IsActive,
        };
    }
}