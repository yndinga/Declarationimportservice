using GuotDossierImportation.Domain.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GuotDossierImportation.Domain.Interfaces
{
    public interface IDossierRepository
    {
        Task<Dossier?> GetByIdAsync(Guid id);
        Task<Dossier> GetByNoAsync(string noDossier);
        Task<IEnumerable<Dossier>> GetAllAsync();
        Task<Dossier> AddAsync(Dossier dossier);
        Task UpdateAsync(Dossier dossier);
        Task DeleteAsync(Guid id);
        Task<Dossier> GetLastDossierAsync();
        Task LoadTransportsAsync(Commande commande);
    }
}
