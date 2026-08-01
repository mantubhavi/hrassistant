using Application.Features.Departments.Interfaces;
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


    public async Task<bool> Create(Department department, CancellationToken cancellationToken)
    {
        await _context.Departments.AddAsync(department, cancellationToken);
        return await _context.SaveChangesAsync(cancellationToken) > 0;
    }
}