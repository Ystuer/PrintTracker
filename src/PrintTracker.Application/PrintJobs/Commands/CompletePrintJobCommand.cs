using PrintTracker.Domain.Entities;

namespace PrintTracker.Application.PrintJobs.Commands;

public sealed record CompletePrintJobCommand(double ActualGrams): IPrintJobCommand
{
    public string Name => "Completed";
    public void Execute(PrintJob job)
    {
        job.Complete(ActualGrams);
        job.Filament.Consume(ActualGrams);
    }
    public string? Describe() => $"{ActualGrams} g used";
}

