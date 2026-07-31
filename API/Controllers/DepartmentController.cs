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
    public async Task<ActionResult<DepartmentResponse>> CreateDepartment([
        FromBody] CreateDepartmentCommand request)
    {
        var response = await _createDepartmentHandler.Handle(request);
        if (response is null)
        {
            return BadRequest();
        }
        return response;
    }
}