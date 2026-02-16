namespace DeclarationImportationService.Domain.Interfaces;

using DeclarationImportationService.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public interface IRoutierRepository
{
    Task<IEnumerable<Routier>> GetAll();
    Task<Routier> GetById(Guid id);
    Task<Routier> Add(Routier routier);
    Task<Routier> Update(Routier routier);
    Task Delete(Guid id);
}
