using PrintTracker.Domain.Entities;

namespace PrintTracker.Tests.Domain.Builders;

public class PrintJobBuilder
{
    private string _modelName = "Benchy";
    private int _printerId = 1;
    private int _filamentId = 1;
    private double? _estimatedGrams = 15;

    private bool _start;
    private double? _completedGrams;
    private string? _failReason;

    public PrintJobBuilder WithModelName(string modelName) { _modelName = modelName; return this; }
    public PrintJobBuilder WithEstimatedGrams(double grams) { _estimatedGrams = grams; return this; }

    public PrintJobBuilder Started()
    {
        _start = true;
        return this;
    }

    public PrintJobBuilder Completed(double actualGrams = 15)
    {
        _start = true;
        _completedGrams = actualGrams;
        _failReason = null;
        return this;
    }

    public PrintJobBuilder Failed(string reason = "Test failure")
    {
        _start = true;
        _failReason = reason;
        _completedGrams = null;
        return this;
    }

    public PrintJob Build()
    {
        var job = new PrintJob(_modelName, _printerId, _filamentId, _estimatedGrams);

        if (_start)
            job.Start();

        if (_completedGrams is double grams)
            job.Complete(grams);
        else if (_failReason is not null)
            job.Fail(_failReason);

        return job;
    }
}
