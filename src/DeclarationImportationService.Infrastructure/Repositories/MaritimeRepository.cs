namespace DeclarationImportationService.Infrastructure.Repositories;

using DeclarationImportationService.Domain.Interfaces;
using DeclarationImportationService.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
public class MaritimeRepository: IMaritimeRepository
{
    public Task<Maritime> GetByIdAsync(Guid id)
    {
        throw new NotImplementedException();
    }
    public Task<IEnumerable<Maritime>> GetAllAsync()
    {
        throw new NotImplementedException();
    }
    public Task<Maritime> AddAsync(Maritime maritime)
    {
        throw new NotImplementedException();
    }
    public Task UpdateAsync(Maritime maritime)
    {
        throw new NotImplementedException();
    }
    public Task DeleteAsync(Guid id)
    {
        throw new NotImplementedException();
    }
    public Task<Maritime> GetLastTransportAsync()
    {
        throw new NotImplementedException();
    }

}
