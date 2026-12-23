using Vortex.Application.Features.AreaTrabajo.DTOs;
using Vortex.Application.Features.AreaTrabajo.Validators;
using FluentAssertions;
using Xunit;

namespace Vortex.Tests.Application;

public class AreaTrabajoValidatorTests
{
    private readonly CreateAreaTrabajoValidator _createValidator = new();
    private readonly UpdateAreaTrabajoValidator _updateValidator = new();

    [Fact]
    public void CreateValidator_ValidRequest_ShouldPass()
    {
        var request = new CreateAreaTrabajoRequest
        {
            Nombre = "Taller Mecánico Principal",
            Descripcion = "Área de mantenimiento mayor",
            Orden = 1,
            Estatus = "ACTIVO",
            EsParaVentas = false,
            IdEmpresa = 10
        };

        var result = _createValidator.Validate(request);

        result.IsValid.Should().BeTrue();
    }

    [Theory]
    [InlineData("")]
    [InlineData(null)]
    public void CreateValidator_EmptyName_ShouldFail(string? nombre)
    {
        var request = new CreateAreaTrabajoRequest
        {
            Nombre = nombre!,
            Orden = 1,
            Estatus = "ACTIVO",
            IdEmpresa = 10
        };

        var result = _createValidator.Validate(request);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(request.Nombre));
    }

    [Fact]
    public void CreateValidator_InvalidStatus_ShouldFail()
    {
        var request = new CreateAreaTrabajoRequest
        {
            Nombre = "Área Valida",
            Orden = 1,
            Estatus = "PENDIENTE", 
            IdEmpresa = 10
        };

        var result = _createValidator.Validate(request);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(request.Estatus));
    }

    [Fact]
    public void UpdateValidator_ZeroId_ShouldFail()
    {
        var request = new UpdateAreaTrabajoRequest
        {
            Id = 0,
            Nombre = "Área Actualizada",
            Orden = 1,
            Estatus = "ACTIVO",
            IdEmpresa = 10
        };

        var result = _updateValidator.Validate(request);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(request.Id));
    }
}
