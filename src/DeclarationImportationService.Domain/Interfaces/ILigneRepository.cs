using DeclarationImportationService.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeclarationImportationService.Domain.Interfaces
{
    public interface ILigneRepository
    {
        Task<LignesCommande> GetByIdAsync(Guid id);
        Task<IEnumerable<LignesCommande>> GetAllAsync();
        Task<LignesCommande> AddAsync(LignesCommande lignesCommande);
        Task UpdateAsync(LignesCommande lignesCommande);
        Task DeleteAsync(Guid id);
    }
}
