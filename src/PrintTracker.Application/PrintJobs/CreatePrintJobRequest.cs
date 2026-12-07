namespace PrintTracker.Application.PrintJobs;

public record CreatePrintJobRequest
(
    string ModelName,
    int PrinterId,
    int FilamentId,
    double? EstimatedGrams,
    TimeSpan? EstimatedPrintTime = null
);

public record CompletePrintJobRequest(
    double ActualGrams
);

public record FailPrintJobRequest(
    string Reason,
    double? GramsUsed = null
);
