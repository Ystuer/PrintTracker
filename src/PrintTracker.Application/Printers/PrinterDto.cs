namespace PrintTracker.Application.Printers;

public record PrinterDto
(
    int Id,
    string Name,
    string Model,
    double NozzleDiameterMm
);
