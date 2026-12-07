using PrintTracker.Domain.Entities;

namespace PrintTracker.Application.PrintJobs.Commands;

public sealed record FailPrintJobCommand(string Reason, double? GramsUsed):IPrintJobCommand
{
    public string Name => "Failed";
    public void Execute(PrintJob job)
    {
        job.Fail(Reason);
        if (GramsUsed is > 0)
            job.Filament.Consume(GramsUsed.Value);
    }
    public string? Describe() =>
        GramsUsed is > 0 ? $"{Reason} ({GramsUsed} g used)" : Reason;
}
