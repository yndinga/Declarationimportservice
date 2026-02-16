using DeclarationImportationService.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DeclarationImportationService.Application.Interfaces
{
    public interface ILigneService
    {
        Task<IEnumerable<LignesCommandeDto>> GetAllLigneCommandesAsync();
        Task<LignesCommandeDto> GetLigneCommandeByIdAsync(Guid id);
        Task<LignesCommandeDto> CreateLigneCommandeAsync(CreateLignesCommandeDto ligneDto);
        Task<LignesCommandeDto> UpdateLigneCommandeAsync(LignesCommandeDto ligneDto);
        Task DeleteLigneCommandeAsync(Guid id);
    }
}
