namespace PrintTracker.Api.Contracts
{
    public class ImportGcodeRequest
    {
        public IFormFile File { get; set; } = null!;
        public int PrinterId { get; set; }
        public int FilamentId { get; set; }
        public string? ModelName { get; set; }
    }
}
