using Application.Common.Models;
using Application.Features.Departments.Interfaces;

namespace Application.Features.Departments.ChangeStatus;

public class DepartmentStatusHandler
{
    private readonly IDepartmentRepository _departmentRepository;

    public DepartmentStatusHandler(IDepartmentRepository departmentRepository)
    {
        _departmentRepository = departmentRepository;
    }

    public async Task<ApiResponse<DepartmentResponse>> UpdateDepartmentStatus(
        Guid id,
        bool isActive,
        CancellationToken cancellationToken)
    {
        var department = await _departmentRepository
           .GetDepartmentById(id, cancellationToken);

        if (department is null)
        {
            return ApiResponse<DepartmentResponse>
                .FailureResponse("Department not found.");
        }

        if (!isActive)
            department.DeActivate();
        else
            department.Activite();

        var result = await _departmentRepository.UpdateDepartmentStatus(
            department.Id,
            cancellationToken);

        if (!result)
        {
            return ApiResponse<DepartmentResponse>
                .FailureResponse("Failed to change the department status");
        }

        return ApiResponse<DepartmentResponse>
            .SuccessResponse(
                department.ToResponse(),
                "Department status changed successfully.");
    }
}