namespace DeclarationImportationService.Application.Interfaces; 
using DeclarationImportationService.Application.DTOs;
using DeclarationImportationService.Domain.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public interface ICommandeService
{
    Task<IEnumerable<CommandeDetailDto>> GetAllCommandesAsync();
    Task<CommandeDetailDto> GetCommandeByIdAsync(Guid id);
    Task<CommandeDetailDto> CreateCommandeAsync(CreateCommandeDto commandeDto);
    Task<CommandeDetailDto> UpdateCommandeAsync(CommandeDetailDto commandeDto);
    Task DeleteCommandeAsync(Guid id);
    Task<CommandeDetailDto> GetCommandeByDossierAsync(Guid dossierId);
    Task<CommandeDetailDto> GetByNoCommandeAsync(string noCommande);
}
