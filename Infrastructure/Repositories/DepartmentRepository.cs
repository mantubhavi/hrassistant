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

    public async Task<Department?> GetDepartmentById(Guid id, CancellationToken cancellationToken)
    {
        return await _context.Departments.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task<bool> Update(Department department, CancellationToken cancellationToken = default)
    {
        _context.Departments.Update(department);
        return await _context.SaveChangesAsync(cancellationToken) > 0;
    }

    public async Task<bool> UpdateDepartmentStatus(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.SaveChangesAsync(cancellationToken) > 0;
    }
}