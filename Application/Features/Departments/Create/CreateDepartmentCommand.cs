namespace Application.Features.Departments.Create;

public sealed record CreateDepartmentCommand
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
}