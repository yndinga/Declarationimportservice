namespace DeclarationImportationService.Infrastructure.Services;

using DeclarationImportationService.Application.Common.Exceptions;
using DeclarationImportationService.Application.Interfaces;
using DeclarationImportationService.Domain.Models;
using DeclarationImportationService.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

public sealed class CommandeCurrencyCalculationService(DossierDbContext db) : ICommandeCurrencyCalculationService
{
    private static readonly string[] FcfaCodes = ["FCFA", "XAF", "XOF", "CFA"];

    public async Task<decimal?> CalculateAmountAsync(string? deviseCode, decimal? amount, CancellationToken cancellationToken = default)
    {
        if (!amount.HasValue)
        {
            return null;
        }

        var devise = deviseCode?.Trim().ToUpperInvariant();
        if (string.IsNullOrWhiteSpace(devise))
        {
            throw new ValidationException("La devise est obligatoire pour calculer les montants FCFA.");
        }

        var taux = FcfaCodes.Contains(devise)
            ? 1m
            : await GetLatestActiveRateAsync(devise, cancellationToken);

        return CalculateNullable(amount, taux);
    }

    public async Task ApplyAsync(Commande commande, CancellationToken cancellationToken = default)
    {
        var devise = commande.Devise?.Trim().ToUpperInvariant();
        if (string.IsNullOrWhiteSpace(devise))
        {
            throw new ValidationException("La devise est obligatoire pour calculer les montants FCFA.");
        }

        var hasAmountToConvert =
            HasPositiveAmount(commande.FretDevise) ||
            HasPositiveAmount(commande.AssuranceDevise) ||
            HasPositiveAmount(commande.AutresChargesDevise);

        if (!hasAmountToConvert)
        {
            commande.FretFCFA = CalculateNullable(commande.FretDevise, null);
            commande.AssuranceFCFA = CalculateNullable(commande.AssuranceDevise, null);
            commande.AutresChargesFCFA = CalculateNullable(commande.AutresChargesDevise, null);
            return;
        }

        var taux = FcfaCodes.Contains(devise)
            ? 1m
            : await GetLatestActiveRateAsync(devise, cancellationToken);

        commande.FretFCFA = CalculateNullable(commande.FretDevise, taux);
        commande.AssuranceFCFA = CalculateNullable(commande.AssuranceDevise, taux);
        commande.AutresChargesFCFA = CalculateNullable(commande.AutresChargesDevise, taux);
    }

    private async Task<decimal> GetLatestActiveRateAsync(string deviseCode, CancellationToken cancellationToken)
    {
        var devise = await db.Sets.Devises
            .AsNoTracking()
            .FirstOrDefaultAsync(d => d.Actif && d.Code == deviseCode, cancellationToken);

        if (devise is null)
        {
            throw new ValidationException($"La devise '{deviseCode}' n'existe pas dans le referentiel.");
        }

        var rates = await db.Sets.TauxDeChanges
            .AsNoTracking()
            .Where(t => t.Actif && t.DeviseId == devise.Id)
            .ToListAsync(cancellationToken);

        var latestRate = rates
            .OrderByDescending(t => ParseDate(t.ValideDe))
            .ThenByDescending(t => t.CreerLe)
            .FirstOrDefault();

        if (latestRate is null || latestRate.Taux <= 0)
        {
            throw new ValidationException($"Aucun taux actif n'est disponible pour la devise '{deviseCode}'.");
        }

        return latestRate.Taux;
    }

    private static decimal? CalculateNullable(decimal? amount, decimal? rate)
    {
        if (!amount.HasValue)
        {
            return null;
        }

        if (!rate.HasValue)
        {
            return amount.Value == 0 ? 0 : null;
        }

        return Math.Round(amount.Value * rate.Value, 5, MidpointRounding.AwayFromZero);
    }

    private static bool HasPositiveAmount(decimal? amount) => amount.GetValueOrDefault() > 0;

    private static DateTime ParseDate(string? value)
    {
        return DateTime.TryParse(value, out var parsed) ? parsed : DateTime.MinValue;
    }
}
