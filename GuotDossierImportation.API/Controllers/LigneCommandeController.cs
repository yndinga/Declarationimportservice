using Microsoft.AspNetCore.Mvc;
using GuotDossierImportation.Application.DTOs;
using GuotDossierImportation.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GuotDossierImportation.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LigneCommandeController : ControllerBase
    {
        private readonly ILigneService _ligneService;

        public LigneCommandeController(ILigneService ligneService)
        {
            _ligneService = ligneService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<LignesCommandeDto>>> GetAllLigneCommandes()
        {
            var lignes = await _ligneService.GetAllLigneCommandesAsync();
            return Ok(lignes);
        }

        [HttpPost]
        public async Task<ActionResult<LignesCommandeDto>> CreateLigneCommande(CreateLignesCommandeDto ligneDto)
        {
            var createdLigne = await _ligneService.CreateLigneCommandeAsync(ligneDto);
            return CreatedAtAction(nameof(GetLigneCommande), new { id = createdLigne.ID }, createdLigne);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<LignesCommandeDto>> GetLigneCommande(Guid id)
        {
            var ligne = await _ligneService.GetLigneCommandeByIdAsync(id);
            if (ligne == null)
            {
                return NotFound();
            }
            return Ok(ligne);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateLigneCommande(Guid id, LignesCommandeDto ligneDto)
        {
            if (id != ligneDto.ID)
            {
                return BadRequest();
            }

            await _ligneService.UpdateLigneCommandeAsync(ligneDto);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteLigneCommande(Guid id)
        {
            await _ligneService.DeleteLigneCommandeAsync(id);
            return NoContent();
        }
    }
}
