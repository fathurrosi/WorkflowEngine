namespace WorkflowEngine.Workflow.Application;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
public sealed class IgnoreMappingAttribute : Attribute;

public abstract class BaseDto<TEntity> where TEntity : class;

