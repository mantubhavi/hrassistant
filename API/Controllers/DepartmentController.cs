using Application.Common.Models;
using Application.Features.Departments;
using Application.Features.Departments.ChangeStatus;
using Application.Features.Departments.Create;
using Application.Features.Departments.Get;
using Application.Features.Departments.Update;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("api/department")]
public class DepartmentController : ControllerBase
{
    private readonly CreateDepartmentHandler _createDepartmentHandler;
    private readonly GetAllDepartmentHandler _getAllDepartmentHandler;
    private readonly GetSingleDepartmentHandler _getSingleDepartmentHandler;
    private readonly UpdateDepartmentHandler _updateDepartmentHandler;
    private readonly DepartmentStatusHandler _departmentStatusHandler;

    public DepartmentController(
        CreateDepartmentHandler createDepartmentHandler,
        GetAllDepartmentHandler getAllDepartmentHandler,
        GetSingleDepartmentHandler getSingleDepartmentHandler,
        UpdateDepartmentHandler updateDepartmentHandler,
        DepartmentStatusHandler departmentStatusHandler)
    {
        _createDepartmentHandler = createDepartmentHandler;
        _getAllDepartmentHandler = getAllDepartmentHandler;
        _getSingleDepartmentHandler = getSingleDepartmentHandler;
        _updateDepartmentHandler = updateDepartmentHandler;
        _departmentStatusHandler = departmentStatusHandler;
    }

    [HttpPost]
    public async Task<ApiResponse<DepartmentResponse>> Create([
        FromBody] CreateDepartmentCommand request, CancellationToken cancellationToken)
    {
        return await _createDepartmentHandler.Handle(request, cancellationToken);
    }

    [HttpGet]
    public async Task<ApiResponse<List<DepartmentResponse>>> GetAll(
        CancellationToken cancellationToken)
    {
        return await _getAllDepartmentHandler.GetAllDepartments(cancellationToken);
    }

    [HttpGet("get-single-department")]
    public async Task<ApiResponse<DepartmentResponse>> GetById(
        [FromQuery] string id,
        CancellationToken cancellationToken)
    {
        if (!Guid.TryParse(id, out var departmentId))
        {
            return ApiResponse<DepartmentResponse>.FailureResponse("Invalid department Id.");
        }

        return await _getSingleDepartmentHandler.GetDepartmentById(departmentId, cancellationToken);
    }

    [HttpPut("{id:guid}")]
    public async Task<ApiResponse<DepartmentResponse>> Update(
        Guid id,
        [FromBody] UpdateDepartmentCommand request,
        CancellationToken cancellationToken)
    {
        return await _updateDepartmentHandler.UpdateDepartment(id, request, cancellationToken);
    }

    [HttpPut("status/{id:guid}")]
    public async Task<ApiResponse<DepartmentResponse>> ChangeStatus(
        Guid id,
        [FromBody] ChangeDepartmentStatusCommand req,
        CancellationToken cancellationToken)
    {
        return await _departmentStatusHandler
            .UpdateDepartmentStatus(id, req.IsActive, cancellationToken);
    }
}