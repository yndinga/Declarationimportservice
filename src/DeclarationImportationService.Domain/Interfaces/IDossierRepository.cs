using DeclarationImportationService.Domain.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DeclarationImportationService.Domain.Interfaces
{
    public interface IDossierRepository
    {
        Task<Dossier?> GetByIdAsync(Guid id, bool includeDetails = false);
        Task<Dossier> GetByNoAsync(string noDossier, bool includeDetails = false);
        Task<IEnumerable<Dossier>> GetAllAsync(bool includeDetails = false);
        Task<Dossier> AddAsync(Dossier dossier);
        Task UpdateAsync(Dossier dossier);
        Task DeleteAsync(Guid id);
        Task<Dossier> GetLastDossierAsync();
        Task LoadTransportsAsync(Commande commande);
    }
}
