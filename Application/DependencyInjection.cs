using Application.Common.Interfaces;
using Application.Departments.Get;
using Application.Features.Departments;
using Application.Features.Departments.Create;
using Microsoft.Extensions.DependencyInjection;

namespace Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection service)
    {
        service.AddScoped<CreateDepartmentHandler>();
        service.AddScoped<IValidator<CreateDepartmentCommand>, CreateDepartmentValidator>();

        service.AddScoped<GetAllDepartmentHandler>();

        return service;
    }
}