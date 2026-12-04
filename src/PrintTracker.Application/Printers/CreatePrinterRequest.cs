namespace PrintTracker.Application.Printers;

public record CreatePrinterRequest
(
    string Name,
    string Model,
    double NozzleDiameterMm
);
