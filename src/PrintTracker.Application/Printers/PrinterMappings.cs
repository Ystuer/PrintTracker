using PrintTracker.Domain.Entities;

namespace PrintTracker.Application.Printers;

public static class PrinterMappings
{
    public static PrinterDto ToDto(this Printer printer)
    {
        return new PrinterDto(
            printer.Id,
            printer.Name,
            printer.Model,
            printer.NozzleDiameterMm
        );
    }
}
