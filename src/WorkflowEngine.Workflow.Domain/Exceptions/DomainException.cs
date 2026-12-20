namespace WorkflowEngine.Workflow.Domain.Exceptions;

public class DomainException : Exception
{
    public DomainException(string message) : base(message) { }
}

public sealed class WorkflowValidationException : DomainException
{
    public WorkflowValidationException(string message) : base(message) { }
}

public sealed class InvalidWorkflowStateException : DomainException
{
    public InvalidWorkflowStateException(string message) : base(message) { }
}

public sealed class EntityNotFoundException : DomainException
{
    public EntityNotFoundException(string entityName, object key)
        : base($"{entityName} with identifier '{key}' was not found.") { }
}

