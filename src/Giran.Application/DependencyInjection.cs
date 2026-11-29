using FluentValidation;
using Giran.Application.Common;
using Giran.Application.Common.Interfaces;
using Giran.Application.Dtos;
using Giran.Application.Services;
using Giran.Application.Validators;
using Microsoft.Extensions.DependencyInjection;

namespace Giran.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IBuildingAccessService, BuildingAccessService>();

        services.AddScoped<IBuildingService, BuildingService>();
        services.AddScoped<IFinanceService, FinanceService>();
        services.AddScoped<IMaintenanceService, MaintenanceService>();
        services.AddScoped<IAnnouncementService, AnnouncementService>();
        services.AddScoped<IDashboardService, DashboardService>();

        services.AddScoped<IValidator<RegisterRequest>, RegisterRequestValidator>();
        services.AddScoped<IValidator<LoginRequest>, LoginRequestValidator>();
        services.AddScoped<IValidator<CreateBuildingRequest>, CreateBuildingRequestValidator>();
        services.AddScoped<IValidator<UpdateBuildingRequest>, UpdateBuildingRequestValidator>();
        services.AddScoped<IValidator<CreateUnitRequest>, CreateUnitRequestValidator>();
        services.AddScoped<IValidator<AddResidentRequest>, AddResidentRequestValidator>();
        services.AddScoped<IValidator<JoinBuildingRequest>, JoinBuildingRequestValidator>();
        services.AddScoped<IValidator<GenerateDuesRequest>, GenerateDuesRequestValidator>();
        services.AddScoped<IValidator<RecordPaymentRequest>, RecordPaymentRequestValidator>();
        services.AddScoped<IValidator<CreateExpenseRequest>, CreateExpenseRequestValidator>();
        services.AddScoped<IValidator<CreateMaintenanceRequest>, CreateMaintenanceRequestValidator>();
        services.AddScoped<IValidator<CreateAnnouncementRequest>, CreateAnnouncementRequestValidator>();

        return services;
    }
}
