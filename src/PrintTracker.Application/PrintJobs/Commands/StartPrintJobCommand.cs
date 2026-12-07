using PrintTracker.Domain.Entities;

namespace PrintTracker.Application.PrintJobs.Commands;

public class StartPrintJobCommand : IPrintJobCommand
{
    public string Name => "Started";
    public void Execute(PrintJob job) => job.Start();
    public string? Describe() => null;
}
