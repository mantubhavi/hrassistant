using Application.Common.Interfaces.Repositories;
using Domain.Entities;
using Infrastructure.Persistence;

namespace Infrastructure.Repositories;

public class DepartmentRepository : IDepartmentRepository
{
    private readonly ApplicationDbContext _context;


    public DepartmentRepository(
        ApplicationDbContext context)
    {
        _context = context;
    }


    public async Task<Department> Create(Department department)
    {
        await _context.Departments.AddAsync(department);

        await _context.SaveChangesAsync();

        return department;
    }
}