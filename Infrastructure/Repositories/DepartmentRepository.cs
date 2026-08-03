using Application.Features.Departments.Interfaces;
using Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class DepartmentRepository : IDepartmentRepository
{
    private readonly ApplicationDbContext _context;


    public DepartmentRepository(
        ApplicationDbContext context)
    {
        _context = context;
    }


    public async Task<bool> Create(Department department,
        CancellationToken cancellationToken)
    {
        await _context.Departments.AddAsync(department, cancellationToken);
        return await _context.SaveChangesAsync(cancellationToken) > 0;
    }

    public async Task<bool> DepartmentCodeExists(string code,
        CancellationToken cancellationToken)
    {
        return await _context.Departments.AnyAsync(x => x.Code == code, cancellationToken);
    }

    public async Task<List<Department>> GetAllDepartments(
        CancellationToken cancellationToken = default)
    {
        return await _context.Departments.ToListAsync(cancellationToken);
    }
}