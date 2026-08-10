using Application.Common.Interfaces;
using Application.Features.Departments.ChangeStatus;
using Application.Features.Departments.Create;
using Application.Features.Departments.Get;
using Application.Features.Departments.Update;
using Microsoft.Extensions.DependencyInjection;

namespace Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection service)
    {
        service.AddScoped<CreateDepartmentHandler>();
        service.AddScoped<GetAllDepartmentHandler>();
        service.AddScoped<GetSingleDepartmentHandler>();
        service.AddScoped<UpdateDepartmentHandler>();
        service.AddScoped<DepartmentStatusHandler>();

        service.AddScoped<IValidator<CreateDepartmentCommand>, CreateDepartmentValidator>();
        service.AddScoped<IValidator<UpdateDepartmentCommand>, UpdateDepartmentValidator>();

        return service;
    }
}