namespace DeclarationImportationService.Domain.Interfaces;

using DeclarationImportationService.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
public interface IFluvialRepository
{
    Task<Fluvial> GetByIdAsync(Guid id);
    Task<IEnumerable<Fluvial>> GetAllAsync();
    Task<Fluvial> AddAsync(Fluvial fluvial);
    Task UpdateAsync(Fluvial fluvial);
    Task DeleteAsync(Guid id);
    Task<Fluvial> GetLastTransportAsync();
}
