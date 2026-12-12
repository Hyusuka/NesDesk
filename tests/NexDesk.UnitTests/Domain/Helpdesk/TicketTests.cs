using FluentAssertions;
using NexDesk.Domain.Helpdesk.Entities;
using NexDesk.Domain.Helpdesk.Enums;

namespace NexDesk.UnitTests.Domain.Helpdesk;

public class TicketTests
{
    [Theory]
    [InlineData(TicketPriority.Critical, 2)]
    [InlineData(TicketPriority.High, 4)]
    [InlineData(TicketPriority.Medium, 8)]
    [InlineData(TicketPriority.Low, 24)]
    public void CalculateDefaultDueDate_Should_AddExpectedHours(TicketPriority priority, int expectedHours)
    {
        var now = new DateTime(2026, 9, 16, 10, 0, 0, DateTimeKind.Utc);

        var dueDate = Ticket.CalculateDefaultDueDate(priority, now);

        dueDate.Should().Be(now.AddHours(expectedHours));
    }

    [Fact]
    public void Assign_WhenOpen_Should_SetAssignee_TransitionToAssigned_AndRecordHistory()
    {
        var now = new DateTime(2026, 9, 16, 10, 0, 0, DateTimeKind.Utc);
        var assigneeId = Guid.NewGuid();
        var actorId = Guid.NewGuid();
        var ticket = new Ticket
        {
            TicketNumber = "INC-20260916-0001",
            Title = "VPN unreachable",
            Status = TicketStatus.Open
        };

        var result = ticket.Assign(assigneeId, actorId, now);

        result.IsSuccess.Should().BeTrue();
        ticket.AssigneeId.Should().Be(assigneeId);
        ticket.Status.Should().Be(TicketStatus.Assigned);
        ticket.History.Should().HaveCount(2);
        ticket.History.Should().Contain(h => h.FieldName == nameof(Ticket.AssigneeId) && h.NewValue == assigneeId.ToString());
        ticket.History.Should().Contain(h => h.FieldName == nameof(Ticket.Status) && h.OldValue == "Open" && h.NewValue == "Assigned");
    }

    [Fact]
    public void Assign_WhenClosed_Should_Fail()
    {
        var ticket = new Ticket { Status = TicketStatus.Closed };

        var result = ticket.Assign(Guid.NewGuid(), Guid.NewGuid(), DateTime.UtcNow);

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("Ticket.Closed");
    }

    [Fact]
    public void TransitionStatus_ToClosed_WhenNotResolved_Should_Fail()
    {
        var ticket = new Ticket { Status = TicketStatus.InProgress };

        var result = ticket.TransitionStatus(TicketStatus.Closed, Guid.NewGuid(), DateTime.UtcNow);

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("Ticket.MustBeResolvedBeforeClose");
    }

    [Fact]
    public void TransitionStatus_ToAssigned_WithoutAssignee_Should_Fail()
    {
        var ticket = new Ticket { Status = TicketStatus.Open, AssigneeId = null };

        var result = ticket.TransitionStatus(TicketStatus.Assigned, Guid.NewGuid(), DateTime.UtcNow);

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("Ticket.AssigneeRequired");
    }

    [Fact]
    public void TransitionStatus_FromResolvedToClosed_Should_Succeed()
    {
        var actorId = Guid.NewGuid();
        var ticket = new Ticket { Status = TicketStatus.Resolved };

        var result = ticket.TransitionStatus(TicketStatus.Closed, actorId, DateTime.UtcNow);

        result.IsSuccess.Should().BeTrue();
        ticket.Status.Should().Be(TicketStatus.Closed);
        ticket.History.Should().ContainSingle(h =>
            h.FieldName == nameof(Ticket.Status) &&
            h.OldValue == "Resolved" &&
            h.NewValue == "Closed");
    }

    [Fact]
    public void TransitionStatus_FromResolvedToInProgress_Should_AllowReopen()
    {
        var ticket = new Ticket { Status = TicketStatus.Resolved };

        var result = ticket.TransitionStatus(TicketStatus.InProgress, Guid.NewGuid(), DateTime.UtcNow);

        result.IsSuccess.Should().BeTrue();
        ticket.Status.Should().Be(TicketStatus.InProgress);
    }
}
