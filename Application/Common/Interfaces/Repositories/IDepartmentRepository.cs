using Domain.Entities;

namespace Application.Common.Interfaces.Repositories;

public interface IDepartmentRepository
{
    public Task<Department> Create(Department request);
}