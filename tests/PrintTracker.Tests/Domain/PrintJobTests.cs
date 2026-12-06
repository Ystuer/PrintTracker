using PrintTracker.Domain.Enums;
using PrintTracker.Domain.Exceptions;
using PrintTracker.Tests.Domain.Builders;

namespace PrintTracker.Tests.Domain;

public class PrintJobTests
{
    // ── Create ──

    [Fact]
    public void Constructor_NewJob_IsPlanned()
    {
        var job = new PrintJobBuilder().Build();

        Assert.Equal(PrintJobStatus.Planned, job.JobStatus);
        Assert.Null(job.StartedAt);
        Assert.Null(job.CompletedAt);
    }

    // ── Start ──

    [Fact]
    public void Start_PlannedJob_BecomesInProgress()
    {
        var job = new PrintJobBuilder().Build();

        job.Start();

        Assert.Equal(PrintJobStatus.InProgress, job.JobStatus);
        Assert.NotNull(job.StartedAt);
    }

    [Fact]
    public void Start_AlreadyStarted_Throws()
    {
        var job = new PrintJobBuilder().Started().Build();

        Assert.Throws<DomainRuleException>(() => job.Start());
    }

    [Fact]
    public void Start_CompletedJob_Throws()
    {
        var job = new PrintJobBuilder().Completed().Build();

        Assert.Throws<DomainRuleException>(() => job.Start());
    }

    // ── Complete ──

    [Fact]
    public void Complete_StartedJob_BecomesCompleted()
    {
        var job = new PrintJobBuilder().Started().Build();

        job.Complete(14.5);

        Assert.Equal(PrintJobStatus.Completed, job.JobStatus);
        Assert.Equal(14.5, job.ActualGrams);
        Assert.NotNull(job.CompletedAt);
    }

    [Fact]
    public void Complete_NotStarted_Throws()
    {
        var job = new PrintJobBuilder().Build();

        Assert.Throws<DomainRuleException>(() => job.Complete(14.5));
    }

    [Fact]
    public void Complete_FailedJob_Throws()
    {
        var job = new PrintJobBuilder().Failed().Build();

        Assert.Throws<DomainRuleException>(() => job.Complete(14.5));
    }

    // ── Fail ──

    [Fact]
    public void Fail_StartedJob_BecomesFailedWithReason()
    {
        var job = new PrintJobBuilder().Started().Build();

        job.Fail("spaghetti");

        Assert.Equal(PrintJobStatus.Failed, job.JobStatus);
        Assert.Equal("spaghetti", job.FailureReason);
        Assert.NotNull(job.CompletedAt);
    }

    [Fact]
    public void Fail_NotStarted_Throws()
    {
        var job = new PrintJobBuilder().Build();

        Assert.Throws<DomainRuleException>(() => job.Fail("spaghetti"));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Fail_EmptyReason_Throws(string reason)
    {
        var job = new PrintJobBuilder().Started().Build();

        Assert.ThrowsAny<DomainValidationException>(() => job.Fail(reason));
    }
}