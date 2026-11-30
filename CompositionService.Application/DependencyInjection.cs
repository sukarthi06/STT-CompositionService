using CompositionService.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace CompositionService.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services) =>
        services.AddScoped<IRecordingListComposer, RecordingListComposer>();
}