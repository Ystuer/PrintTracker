using PrintTracker.Domain.Entities;

namespace PrintTracker.Application.PrintJobs.Commands;

public interface IPrintJobCommand
{
    string Name { get; }
    void Execute(PrintJob job);
    string? Describe();
}
