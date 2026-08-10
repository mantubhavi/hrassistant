using Application.Common.Interfaces;
using Application.Common.Models;
using Application.Features.Departments.Interfaces;

namespace Application.Features.Departments.Update;

public class UpdateDepartmentHandler
{
    private readonly IDepartmentRepository _departmentRepository;
    private readonly IValidator<UpdateDepartmentCommand> _validator;

    public UpdateDepartmentHandler(
        IDepartmentRepository departmentRepository,
        IValidator<UpdateDepartmentCommand> validator)
    {
        _departmentRepository = departmentRepository;
        _validator = validator;
    }

    public async Task<ApiResponse<DepartmentResponse>> UpdateDepartment(Guid id,
        UpdateDepartmentCommand request,
        CancellationToken cancellationToken = default)
    {

        var errors = _validator.Validate(request);
        if (errors.Any())
        {
            return ApiResponse<DepartmentResponse>.FailureResponse(
                "Validation failed.",
                errors);
        }

        var department = await _departmentRepository
            .GetDepartmentById(id, cancellationToken);

        if (department is null)
        {
            return ApiResponse<DepartmentResponse>
                .FailureResponse("Department not found.");
        }

        department.Update(request.Code, request.Name);

        var updated = await _departmentRepository
                .Update(department, cancellationToken);

        if (!updated)
        {
            return ApiResponse<DepartmentResponse>
                .FailureResponse("Failed to update department.");
        }

        return ApiResponse<DepartmentResponse>
            .SuccessResponse(department.ToResponse(), "Department updated successfully.");
    }
}