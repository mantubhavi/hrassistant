using Domain.Entities;
using Application.Common.Models;
using Application.Features.Departments.Interfaces;
using Application.Common.Interfaces;

namespace Application.Features.Departments.Create;

public class CreateDepartmentHandler
{
    private readonly IDepartmentRepository _repository;
    private readonly IValidator<CreateDepartmentCommand> _validator;

    public CreateDepartmentHandler(
        IDepartmentRepository repository,
        IValidator<CreateDepartmentCommand> validator)
    {
        _repository = repository;
        _validator = validator;
    }

    public async Task<ApiResponse<DepartmentResponse>> Handle(
        CreateDepartmentCommand command,
        CancellationToken cancellationToken
        )
    {
        var errors = _validator.Validate(command);
        if (errors.Any())
        {
            return ApiResponse<DepartmentResponse>.FailureResponse(
                "Validation failed.",
                errors);
        }

        if (await _repository
            .DepartmentCodeExists(command.Code.ToUpper(), cancellationToken))
        {
            return ApiResponse<DepartmentResponse>.FailureResponse(
                $"Department code {command.Code.ToUpper()} already exists", errors);
        }

        var department = command.ToEntity();
        var result = await _repository.Create(department, cancellationToken);
        if (!result)
        {
            return ApiResponse<DepartmentResponse>.FailureResponse("Failed to create the department.");
        }

        return ApiResponse<DepartmentResponse>
            .SuccessResponse
            (
                department.ToResponse(),
                "Department created successfully."
            );
    }
}