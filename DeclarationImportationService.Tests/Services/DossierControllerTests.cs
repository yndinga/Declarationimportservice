using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using DeclarationImportationService.API.Controllers;
using DeclarationImportationService.Application.DTOs;
using DeclarationImportationService.Application.Interfaces;
using DeclarationImportationService.Utilities;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace DeclarationImportationService.Tests.Services
{
    public class DossierControllerTests
    {
        private readonly Mock<IDossierService> _mockService;
        private readonly Mock<DossierNumberGenerator> _mockNumberGenerator;
        private readonly DossierController _controller;

        public DossierControllerTests()
        {
            _mockService = new Mock<IDossierService>();
            _mockNumberGenerator = new Mock<DossierNumberGenerator>(_mockService.Object);
            _controller = new DossierController(_mockService.Object, _mockNumberGenerator.Object);
        }

        [Fact]
        public async Task GetAllDossiers_ReturnsOkResult()
        {
            _mockService.Setup(s => s.GetAllDossiersAsync()).ReturnsAsync(new List<DossierDto>());
            var result = await _controller.GetAllDossiers();
            Assert.IsType<OkObjectResult>(result.Result);
        }

        [Fact]
        public async Task CreateDossier_ReturnsCreatedAtActionResult()
        {
            var dto = new CreateDossierDto();
            var created = new DossierDto { ID = Guid.NewGuid() };
            _mockService.Setup(s => s.CreateDossierAsync(dto)).ReturnsAsync(created);
            var result = await _controller.CreateDossier(dto);
            Assert.IsType<CreatedAtActionResult>(result.Result);
        }

        [Fact]
        public async Task GetDossier_ReturnsOkResult()
        {
            var id = Guid.NewGuid();
            _mockService.Setup(s => s.GetDossierByIdAsync(id)).ReturnsAsync(new DossierDto { ID = id });
            var result = await _controller.GetDossier(id);
            Assert.IsType<OkObjectResult>(result.Result);
        }

        [Fact]
        public async Task GetDossierByNumero_ReturnsDossierDtoOrNotFound()
        {
            _mockService.Setup(s => s.GetDossierByNumeroAsync("123")).ReturnsAsync((DossierDto)null);
            var notFound = await _controller.GetDossierByNumero("123");
            Assert.IsType<NotFoundResult>(notFound.Result);
        }

        [Fact]
        public async Task UpdateDossier_ReturnsNoContent()
        {
            var id = Guid.NewGuid();
            var dto = new DossierDto { ID = id };
            _mockService.Setup(s => s.UpdateDossierAsync(dto)).ReturnsAsync(dto);
            var result = await _controller.UpdateDossier(id, dto);
            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task DeleteDossier_ReturnsNoContent()
        {
            var id = Guid.NewGuid();
            _mockService.Setup(s => s.DeleteDossierAsync(id)).Returns(Task.CompletedTask);
            var result = await _controller.DeleteDossier(id);
            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task SoumettreDossier_ReturnsOkResult()
        {
            var id = Guid.NewGuid();
            _mockService.Setup(s => s.GenerateDossierNumberAsync(id)).ReturnsAsync("DI-000001-IM");
            var result = await _controller.SoumettreDossier(id);
            Assert.IsType<OkObjectResult>(result.Result);
        }

        [Fact]
        public async Task GetDossiersList_ReturnsOkResult()
        {
            _mockService.Setup(s => s.GetAllDossiersAsync()).ReturnsAsync(new List<DossierDto>());
            var result = await _controller.GetDossiersList();
            Assert.IsType<OkObjectResult>(result.Result);
        }
    }
} 