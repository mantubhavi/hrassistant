using Application.Common.Models;
using Application.Departments.Get;
using Application.Features.Departments;
using Application.Features.Departments.Create;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("api/department")]
public class DepartmentController : ControllerBase
{
    private readonly CreateDepartmentHandler _createDepartmentHandler;
    private readonly GetAllDepartmentHandler _getAllDepartmentHandler;

    public DepartmentController(
        CreateDepartmentHandler createDepartmentHandler,
        GetAllDepartmentHandler getAllDepartmentHandler
        )
    {
        _createDepartmentHandler = createDepartmentHandler;
        _getAllDepartmentHandler = getAllDepartmentHandler;
    }

    [HttpPost("create-department")]
    public async Task<ApiResponse<DepartmentResponse>> CreateDepartment([
        FromBody] CreateDepartmentCommand request, CancellationToken cancellationToken)
    {
        var response = await _createDepartmentHandler.Handle(request, cancellationToken);
        return response;
    }

    [HttpGet("get-all-department")]
    public async Task<ApiResponse<List<DepartmentResponse>>> GetAllDepartment(
        CancellationToken cancellationToken)
    {
        return await _getAllDepartmentHandler.GetAllDepartments(cancellationToken);
    }
}