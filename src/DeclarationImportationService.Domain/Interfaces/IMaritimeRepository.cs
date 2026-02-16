namespace DeclarationImportationService.Domain.Interfaces;
using DeclarationImportationService.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
public interface IMaritimeRepository
{
    Task<Maritime> GetByIdAsync(Guid id);
    Task<IEnumerable<Maritime>> GetAllAsync();
    Task<Maritime> AddAsync(Maritime maritime);
    Task UpdateAsync(Maritime maritime);
    Task DeleteAsync(Guid id);
    Task<Maritime> GetLastTransportAsync();
}
