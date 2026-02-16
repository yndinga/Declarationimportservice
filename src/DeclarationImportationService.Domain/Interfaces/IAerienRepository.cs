namespace DeclarationImportationService.Domain.Interfaces;

using DeclarationImportationService.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
public interface IAerienRepository
{
    Task<Aerien> GetByIdAsync(Guid id);
    Task<IEnumerable<Aerien>> GetAllAsync();
    Task<Aerien> AddAsync(Aerien aerien);
    Task UpdateAsync(Aerien aerien);
    Task DeleteAsync(Guid id);
    Task<Aerien> GetLastTransportAsync();
}
