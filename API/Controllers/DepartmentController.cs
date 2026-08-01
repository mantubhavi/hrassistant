using Application.Common.Models;
using Application.Features.Departments;
using Application.Features.Departments.Create;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("api/department")]
public class DepartmentController : ControllerBase
{
    private readonly CreateDepartmentHandler _createDepartmentHandler;
    public DepartmentController(CreateDepartmentHandler createDepartmentHandler)
    {
        _createDepartmentHandler = createDepartmentHandler;
    }

    [HttpPost("create-department")]
    public async Task<ApiResponse<DepartmentResponse>> CreateDepartment([
        FromBody] CreateDepartmentCommand request, CancellationToken cancellationToken)
    {
        var response = await _createDepartmentHandler.Handle(request, cancellationToken);
        return response;
    }
}