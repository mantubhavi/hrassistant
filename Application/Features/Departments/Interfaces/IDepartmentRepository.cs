using Domain.Entities;

namespace Application.Features.Departments.Interfaces;

public interface IDepartmentRepository
{
    public Task<bool> Create(Department request, CancellationToken cancellationToken);
}