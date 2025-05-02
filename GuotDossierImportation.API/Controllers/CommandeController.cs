namespace GuotDossierImportation.API.Controllers; 
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using GuotDossierImportation.Application.DTOs;
using GuotDossierImportation.Application.Interfaces;
using GuotDossierImportation.Application.Common.Exceptions;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

[Route("api/commandes")]
[ApiController]
public class CommandeController : ControllerBase
{
    private readonly ICommandeService _commandeService;

    public CommandeController(ICommandeService commandeService)
    {
        _commandeService = commandeService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<CommandeDetailDto>>> GetAllCommandes()
    {
        var commandes = await _commandeService.GetAllCommandesAsync();
        return Ok(commandes);
    }

    [HttpPost]
    public async Task<ActionResult<CommandeDetailDto>> CreateCommande(CreateCommandeDto commandeDto)
    {
        try
        {
            var createdCommande = await _commandeService.CreateCommandeAsync(commandeDto);
            return CreatedAtAction(nameof(GetCommande), new { id = createdCommande.ID }, createdCommande);
        }
        catch (NotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Une erreur est survenue lors de la création de la commande.", details = ex.Message });
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<CommandeDetailDto>> GetCommande(Guid id)
    {
        try
        {
            var commande = await _commandeService.GetCommandeByIdAsync(id);
            if (commande == null)
            {
                return NotFound(new { message = $"Commande non trouvée avec l'ID : {id}" });
            }
            return commande;
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Une erreur est survenue lors de la récupération de la commande.", details = ex.Message });
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateCommande(Guid id, [FromBody] CommandeDetailDto commandeDto)
    {
        try
        {
            if (id != commandeDto.ID)
            {
                return BadRequest(new { message = "L'ID de la commande ne correspond pas." });
            }

            Console.WriteLine($"Mise à jour de la commande {id}");
            Console.WriteLine($"MotifTransaction: {commandeDto.MotifTransaction}");
            Console.WriteLine($"PortEmbarquement: {commandeDto.PortEmbarquement}");
            Console.WriteLine($"PortDebarquement: {commandeDto.PortDebarquement}");
            Console.WriteLine($"AeroportEmbarquement: {commandeDto.AeroportEmbarquement}");
            Console.WriteLine($"AeroportDebarquement: {commandeDto.AeroportDebarquement}");
            Console.WriteLine($"RouteNationale: {commandeDto.RouteNationale}");
            Console.WriteLine($"FleuveEmbarquement: {commandeDto.FleuveEmbarquement}");
            Console.WriteLine($"FleuveDebarquement: {commandeDto.FleuveDebarquement}");

            await _commandeService.UpdateCommandeAsync(commandeDto);
            return NoContent();
        }
        catch (NotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Une erreur est survenue lors de la mise à jour de la commande.", details = ex.Message });
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCommande(Guid id)
    {
        try
        {
            await _commandeService.DeleteCommandeAsync(id);
            return NoContent();
        }
        catch (NotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Une erreur est survenue lors de la suppression de la commande.", details = ex.Message });
        }
    }
}
