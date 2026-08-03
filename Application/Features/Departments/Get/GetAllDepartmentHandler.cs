using Application.Common.Models;
using Application.Features.Departments;
using Application.Features.Departments.Interfaces;

namespace Application.Departments.Get;

public class GetAllDepartmentHandler
{
    private readonly IDepartmentRepository _departmentRepository;

    public GetAllDepartmentHandler(IDepartmentRepository departmentRepository)
    {
        _departmentRepository = departmentRepository;
    }

    public async Task<ApiResponse<List<DepartmentResponse>>> GetAllDepartments(
        CancellationToken cancellationToken)
    {
        var departments = await _departmentRepository.GetAllDepartments(cancellationToken);
        if (departments is null || departments.Count <= 0)
        {
            return ApiResponse<List<DepartmentResponse>>
                .FailureResponse("Failed to load the departments.");
        }

        return ApiResponse<List<DepartmentResponse>>
            .SuccessResponse(
                departments.ToResponse(),
                "Departments retrieved successfully.");
    }
}