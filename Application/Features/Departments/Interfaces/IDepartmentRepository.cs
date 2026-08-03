using Domain.Entities;

namespace Application.Features.Departments.Interfaces;

public interface IDepartmentRepository
{
    public Task<bool> Create(Department request, CancellationToken cancellationToken = default);
    public Task<bool> DepartmentCodeExists(string code, CancellationToken cancellationToken = default);
    public Task<List<Department>> GetAllDepartments(CancellationToken cancellationToken = default);
}