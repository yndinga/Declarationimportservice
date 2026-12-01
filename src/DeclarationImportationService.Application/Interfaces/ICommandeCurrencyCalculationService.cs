namespace DeclarationImportationService.Application.Interfaces;

using DeclarationImportationService.Domain.Models;

public interface ICommandeCurrencyCalculationService
{
    Task ApplyAsync(Commande commande, CancellationToken cancellationToken = default);
    Task<decimal?> CalculateAmountAsync(string? deviseCode, decimal? amount, CancellationToken cancellationToken = default);
}
