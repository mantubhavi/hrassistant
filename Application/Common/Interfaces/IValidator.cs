using Application.Common.Models;

namespace Application.Common.Interfaces;

public interface IValidator<T>
{
    List<ValidationError> Validate(T model);
}