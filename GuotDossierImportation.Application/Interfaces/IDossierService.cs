namespace GuotDossierImportation.Application.Interfaces; 
using GuotDossierImportation.Application.DTOs;
using GuotDossierImportation.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public interface IDossierService
{
    Task<IEnumerable<DossierDto>> GetAllDossiersAsync();
    Task<DossierDto> GetDossierByIdAsync(Guid id);
    Task<DossierDto> GetDossierByNumeroAsync(string noDossier);
    Task<DossierDto> CreateDossierAsync(CreateDossierDto dossierDto);
    Task<DossierDto> UpdateDossierAsync(DossierDto dossierDto);
    Task DeleteDossierAsync(Guid id);
    Task<Dossier> GetLastDossierAsync();
    Task<string> GenerateDossierNumberAsync(Guid dossierId);
}
