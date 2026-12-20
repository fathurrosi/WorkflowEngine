using Mapster;
using WorkflowEngine.Workflow.Application;
using WorkflowEngine.Workflow.Application.DTOs;
using WorkflowEngine.Workflow.Domain.Entities;

namespace WorkflowEngine.Workflow.UnitTests;

public class WorkflowDomainTests
{
    private static readonly DateTime Now = new(2026, 12, 18, 8, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void ProfileToDto_MapsStepsAndRolesOrderedBySeq()
    {
        var profile = new WorkflowProfile
        {
            ProfileId = 10,
            ProfileName = "PO Approval",
            ProfileStatus = "ACTIVE",
            CreatedDate = Now,
            WorkflowSteps =
            [
                new WorkflowStep { StepId = 2, ProfileId = 10, StepSeq = 2, StepName = "Finance", StepType = "APPROVAL" },
                new WorkflowStep { StepId = 1, ProfileId = 10, StepSeq = 1, StepName = "Manager", StepType = "APPROVAL" }
            ]
        };

        var roles = new Dictionary<int, List<WorkflowRole>>
        {
            [1] = [new WorkflowRole { RoleId = 100, StepId = 1, RoleType = "ROLE", RoleName = "EngineeringManager" }]
        };

        var dto = profile.ToDto(roles);

        Assert.Equal("PO Approval", dto.ProfileName);
        Assert.Equal(2, dto.Steps.Count);
        Assert.Equal(1, dto.Steps[0].Seq);
        Assert.Equal("Manager", dto.Steps[0].Name);
        Assert.Single(dto.Steps[0].Roles);
        Assert.Equal("EngineeringManager", dto.Steps[0].Roles[0].RoleName);
    }

    [Fact]
    public void InstanceToDto_MapsTasksAndAssignees()
    {
        var instanceId = Guid.NewGuid();
        var taskId = Guid.NewGuid();

        var instance = new WorkflowInstance
        {
            InstanceId = instanceId,
            ProfileId = 10,
            InstanceRefObject = "PURCHASE_ORDER",
            InstanceRefId = "PO-001",
            InstanceStatus = "RUNNING",
            CreatedDate = Now,
            WorkflowTasks =
            [
                new WorkflowTask
                {
                    TaskId = taskId,
                    InstanceId = instanceId,
                    TaskTitle = "Manager Review",
                    TaskStatus = "OPEN",
                    CreatedDate = Now,
                    WorkflowTaskAssignees =
                    [
                        new WorkflowTaskAssignee
                        {
                            TaskId = taskId,
                            AssigneeSeq = 1,
                            TaskAssigneeType = "ROLE",
                            TaskAssigneeValue = "EngineeringManager"
                        }
                    ]
                }
            ]
        };

        var dto = instance.ToDto("PO Approval");

        Assert.Equal(instanceId, dto.Id);
        Assert.Equal("PO Approval", dto.ProfileName);
        Assert.Single(dto.Tasks);
        Assert.Equal("OPEN", dto.Tasks[0].Status);
        Assert.Single(dto.Tasks[0].Assignees);
    }

    [Fact]
    public void Mapster_MapsTableDtosFromEntities()
    {
        MappingConfig.RegisterMappings(TypeAdapterConfig.GlobalSettings);

        var profile = new WorkflowProfile
        {
            ProfileId = 7,
            ProfileName = "Leave Request",
            ProfileStatus = "ACTIVE",
            CreatedDate = Now
        };

        var tableDto = profile.Adapt<WorkflowProfileDto>();

        Assert.Equal(7, tableDto.ProfileId);
        Assert.Equal("Leave Request", tableDto.ProfileName);
        Assert.Equal("ACTIVE", tableDto.ProfileStatus);
    }
}
