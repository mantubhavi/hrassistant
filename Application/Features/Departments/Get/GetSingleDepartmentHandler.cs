using Application.Common.Models;
using Application.Features.Departments.Interfaces;

namespace Application.Features.Departments.Get;

public class GetSingleDepartmentHandler
{
    private readonly IDepartmentRepository _departmentRepository;

    public GetSingleDepartmentHandler(IDepartmentRepository departmentRepository)
    {
        _departmentRepository = departmentRepository;
    }

    public async Task<ApiResponse<DepartmentResponse>> GetDepartmentById(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var result = await _departmentRepository.GetDepartmentById(id, cancellationToken);
        if (result is null)
        {
            return ApiResponse<DepartmentResponse>.FailureResponse("Department not found");
        }

        return ApiResponse<DepartmentResponse>.SuccessResponse(result.ToResponse(), "Department found");
    }
}