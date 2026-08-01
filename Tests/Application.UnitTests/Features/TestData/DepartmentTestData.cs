using Application.Features.Departments.Create;

public static class DepartmentTestData
{
    public static CreateDepartmentCommand ValidCommand()
    {
        return new CreateDepartmentCommand
        {
            Code = "HR",
            Name = "Human Rights"
        };
    }
}