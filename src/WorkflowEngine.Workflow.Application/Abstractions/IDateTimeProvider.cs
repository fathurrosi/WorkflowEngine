using System;
using System.Collections.Generic;
using System.Text;

namespace WorkflowEngine.Workflow.Application.Abstractions
{
    public interface IDateTimeProvider
    {
        DateTime UtcNow { get; }
    }
}
