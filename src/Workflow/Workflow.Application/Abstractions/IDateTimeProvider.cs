using System;
using System.Collections.Generic;
using System.Text;

namespace Workflow.Application.Abstractions
{
    public interface IDateTimeProvider
    {
        DateTime UtcNow { get; }
    }
}
