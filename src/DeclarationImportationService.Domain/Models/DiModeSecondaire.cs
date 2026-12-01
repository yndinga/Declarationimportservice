namespace DeclarationImportationService.Domain.Models;

public class DiModeSecondaire
{
    public Guid DossierId { get; set; }
    public required string CodeModeTransport { get; set; }
}