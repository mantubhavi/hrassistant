using Application.Common.Interfaces;
using Application.Common.Models;

namespace Application.Features.Departments.Update;

public class UpdateDepartmentValidator :
    IValidator<UpdateDepartmentCommand>
{
    public List<ValidationError> Validate(UpdateDepartmentCommand command)
    {
        var errors = new List<ValidationError>();
        if (string.IsNullOrWhiteSpace(command.Code))
        {
            errors.Add(new ValidationError
            {
                Field = nameof(command.Code),
                Message = "Department Code is required."
            });
        }

        if (string.IsNullOrWhiteSpace(command.Name))
        {
            errors.Add(new ValidationError
            {
                Field = nameof(command.Name),
                Message = "Department name is required."
            });
        }

        return errors;
    }
}