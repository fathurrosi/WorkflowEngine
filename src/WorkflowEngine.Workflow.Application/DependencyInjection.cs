using Microsoft.Extensions.DependencyInjection;
using WorkflowEngine.Workflow.Application.UseCases.Definitions;
using WorkflowEngine.Workflow.Application.UseCases.Instances;

namespace WorkflowEngine.Workflow.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddWorkflowApplication(this IServiceCollection services)
    {
        services.AddScoped<CreateWorkflowProfileHandler>();
        services.AddScoped<UpdateWorkflowProfileHandler>();
        services.AddScoped<PublishWorkflowProfileHandler>();
        services.AddScoped<DeleteWorkflowProfileHandler>();
        services.AddScoped<GetWorkflowProfilesHandler>();
        services.AddScoped<GetWorkflowProfileByIdHandler>();

        services.AddScoped<StartWorkflowInstanceHandler>();
        services.AddScoped<CompleteWorkflowTaskHandler>();
        services.AddScoped<UpdateWorkflowInstanceHandler>();
        services.AddScoped<DeleteWorkflowInstanceHandler>();
        services.AddScoped<GetWorkflowInstancesHandler>();
        services.AddScoped<GetWorkflowInstanceByIdHandler>();

        return services;
    }
}
