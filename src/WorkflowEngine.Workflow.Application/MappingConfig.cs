using Mapster;
using System.Reflection;
using WorkflowEngine.Workflow.Application.DTOs;
using WorkflowEngine.Workflow.Domain.Entities;

namespace WorkflowEngine.Workflow.Application
{

    public static class MappingConfig
    {
        public static void RegisterMappings(TypeAdapterConfig config)
        {
            ApplyMappingsFromAssembly(config, typeof(MappingConfig).Assembly);
            RegisterCustomMappings(config);
        }

        private static void RegisterCustomMappings(TypeAdapterConfig config)
        {
            config.NewConfig<WorkflowRole, WorkflowRoleResponse>()
                .Map(dest => dest.Id, src => src.RoleId);

            config.NewConfig<WorkflowStepRule, WorkflowStepRuleResponse>()
                .Map(dest => dest.Id, src => src.StepRuleId)
                .Map(dest => dest.Label, src => src.StepRuleLabel)
                .Map(dest => dest.Status, src => src.StepRuleStatus)
                .Map(dest => dest.Wta, src => src.StepRuleWta)
                .Map(dest => dest.ToStepId, src => src.StepRuleToStepId);

            config.NewConfig<WorkflowStep, WorkflowStepResponse>()
                .Map(dest => dest.Id, src => src.StepId)
                .Map(dest => dest.Seq, src => src.StepSeq)
                .Map(dest => dest.Name, src => src.StepName)
                .Map(dest => dest.Type, src => src.StepType)
                .Map(dest => dest.Handler, src => src.StepHandler)
                .Map(dest => dest.Expire, src => src.StepExpire)
                .Map(dest => dest.TaskTitleTmpl, src => src.StepTaskTitleTmpl)
                .Map(dest => dest.TaskDescTmpl, src => src.StepTaskDescTmpl)
                .Map(dest => dest.IsParallel, src => false)
                .Map(dest => dest.ParallelGroupId, src => (int?)null)
                .Map(dest => dest.Roles, src => new List<WorkflowRoleResponse>())
                .Map(dest => dest.Rules, src => src.WorkflowStepRules.Adapt<List<WorkflowStepRuleResponse>>());

            config.NewConfig<WorkflowProfile, WorkflowProfileResponse>()
                .Map(dest => dest.Id, src => src.ProfileId)
                .Map(dest => dest.Steps, src => src.WorkflowSteps.OrderBy(s => s.StepSeq).Adapt<List<WorkflowStepResponse>>());

            config.NewConfig<WorkflowTaskAssignee, WorkflowTaskAssigneeResponse>()
                .Map(dest => dest.Seq, src => src.AssigneeSeq)
                .Map(dest => dest.Type, src => src.TaskAssigneeType)
                .Map(dest => dest.Value, src => src.TaskAssigneeValue);

            config.NewConfig<WorkflowTask, WorkflowTaskResponse>()
                .Map(dest => dest.Id, src => src.TaskId)
                .Map(dest => dest.Title, src => src.TaskTitle)
                .Map(dest => dest.Desc, src => src.TaskDesc)
                .Map(dest => dest.StartDate, src => src.TaskStartDate)
                .Map(dest => dest.DueDate, src => src.TaskDueDate)
                .Map(dest => dest.Status, src => src.TaskStatus)
                .Map(dest => dest.Assignees, src => src.WorkflowTaskAssignees.OrderBy(a => a.AssigneeSeq).Adapt<List<WorkflowTaskAssigneeResponse>>());

            config.NewConfig<WorkflowInstance, WorkflowInstanceResponse>()
                .Map(dest => dest.Id, src => src.InstanceId)
                .Map(dest => dest.RefObject, src => src.InstanceRefObject)
                .Map(dest => dest.RefId, src => src.InstanceRefId)
                .Map(dest => dest.Status, src => src.InstanceStatus)
                .Map(dest => dest.ProfileName, src => (string?)null)
                .Map(dest => dest.Tasks, src => src.WorkflowTasks.OrderBy(t => t.CreatedDate).Adapt<List<WorkflowTaskResponse>>());
        }

        /// <summary>
        /// Auto mapping registration
        /// </summary>
        private static void ApplyMappingsFromAssembly(
            TypeAdapterConfig config,
            Assembly assembly)
        {
            var dtoTypes = assembly.GetTypes()
                .Where(t =>
                    t.IsClass &&
                    !t.IsAbstract &&
                    !t.IsGenericType &&
                    t.BaseType != null &&
                    t.BaseType.IsGenericType &&
                    t.BaseType.GetGenericTypeDefinition() == typeof(BaseDto<>));

            foreach (var dtoType in dtoTypes)
            {
                var entityType = dtoType.BaseType!.GetGenericArguments()[0];

                // Create mapping
                var mapConfig = config.NewConfig(entityType, dtoType);

                // Reverse mapping
                var reverseMapConfig = config.NewConfig(dtoType, entityType);

                var entityPropertyNames = entityType
                    .GetProperties(BindingFlags.Public | BindingFlags.Instance)
                    .Select(p => p.Name)
                    .ToHashSet(StringComparer.OrdinalIgnoreCase);

                foreach (var dtoProperty in dtoType.GetProperties(
                             BindingFlags.Public | BindingFlags.Instance))
                {
                    if (!entityPropertyNames.Contains(dtoProperty.Name))
                        continue;

                    if (dtoProperty
                        .GetCustomAttributes(typeof(IgnoreMappingAttribute), true)
                        .Any())
                    {
                        // Ignore entity -> dto
                        mapConfig.Ignore(dtoProperty.Name);

                        // Ignore dto -> entity
                        reverseMapConfig.Ignore(dtoProperty.Name);
                    }
                }
            }
        }
    }
}
