namespace GuotDossierImportation.API.Controllers; 
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using GuotDossierImportation.Application.DTOs;
using GuotDossierImportation.Application.Interfaces;
using System;
using GuotDossierImportation.Utilities;
using Microsoft.AspNetCore.Authorization;

[Route("api/dossiers")]
[ApiController]
//[Authorize]
public class DossierController : ControllerBase
{
    private readonly IDossierService _dossierService;
    private readonly DossierNumberGenerator _numberGenerator;

    public DossierController(IDossierService dossierService, DossierNumberGenerator numberGenerator)
    {
        _dossierService = dossierService;
        _numberGenerator = numberGenerator;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<DossierDto>>> GetAllDossiers()
    {
        var dossiers = await _dossierService.GetAllDossiersAsync();
        return Ok(dossiers);
    }

    [HttpPost]
    public async Task<ActionResult<DossierDto>> CreateDossier(CreateDossierDto dossierDto)
    {
        var createdDossier = await _dossierService.CreateDossierAsync(dossierDto);
        return CreatedAtAction(nameof(GetDossier), new { id = createdDossier.ID }, createdDossier);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<DossierDto>> GetDossier(Guid id)
    {
        try
        {
            var dossier = await _dossierService.GetDossierByIdAsync(id);
            return Ok(dossier);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("numero/{noDossier}")]
    public async Task<ActionResult<DossierDto>> GetDossierByNumero(string noDossier)
    {
        var dossier = await _dossierService.GetDossierByNumeroAsync(noDossier);
        if (dossier == null)
        {
            return NotFound();
        }
        return dossier;
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateDossier(Guid id, DossierDto dossierDto)
    {
        if (id != dossierDto.ID)
        {
            return BadRequest();
        }

        await _dossierService.UpdateDossierAsync(dossierDto);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteDossier(Guid id)
    {
        await _dossierService.DeleteDossierAsync(id);
        return NoContent();
    }

    [HttpPost("{id}/soumettre")]
    public async Task<ActionResult<string>> SoumettreDossier(Guid id)
    {
        try
        {
            var numero = await _dossierService.GenerateDossierNumberAsync(id);
            return Ok(new { numero });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("liste")]
    public async Task<ActionResult<IEnumerable<object>>> GetDossiersList()
    {
        var dossiers = await _dossierService.GetAllDossiersAsync();
        var liste = dossiers.Select(d => new { d.ID, d.NoDossier });
        return Ok(liste);
    }
}
