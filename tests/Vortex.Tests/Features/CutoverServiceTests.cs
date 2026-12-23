using Vortex.Application.Features.SystemCutover.DTOs;
using Vortex.Application.Features.SystemCutover.Validators;
using Vortex.Application.Tenancy;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;

namespace Vortex.Tests.Features;

public class CutoverServiceTests
{
    private readonly VortexDbContext _dbContext;
    private readonly Mock<ITenantContext> _tenantContextMock;
    private readonly CutoverService _service;

    public CutoverServiceTests()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"VortexCutoverDb_{Guid.NewGuid()}")
            .Options;

        _tenantContextMock = new Mock<ITenantContext>();
        _tenantContextMock.Setup(t => t.CurrentCompanyId).Returns(1);
        _tenantContextMock.Setup(t => t.CurrentUser).Returns("admin@vortex.com");

        _dbContext = new VortexDbContext(options, _tenantContextMock.Object);

        var executeValidator = new ExecuteCutoverValidator();
        var rollbackValidator = new RollbackCutoverValidator();
        var logger = NullLogger<CutoverService>.Instance;

        _service = new CutoverService(
            _dbContext,
            executeValidator,
            rollbackValidator,
            _tenantContextMock.Object,
            logger);
    }

    [Fact]
    public async Task GetCutoverStatusAsync_ShouldReturnStatus_WithFiveCertifiedModules()
    {

        var result = await _service.GetCutoverStatusAsync();

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.Modules.Should().HaveCount(5);
        result.Value.Modules.Select(m => m.DomainKey)
            .Should().Contain(new[] { "fleet", "maintenance", "procurement", "billing", "payroll" });
    }

    [Fact]
    public async Task GetCutoverStatusAsync_ShouldIncludeSixDecomposedGodTables()
    {

        var result = await _service.GetCutoverStatusAsync();

        result.IsSuccess.Should().BeTrue();
        result.Value!.GodTables.Should().HaveCount(6);
        result.Value.TotalColumnsNormalized.Should().Be(1290);
        result.Value.TotalScreensMigrated.Should().Be(36);
        result.Value.GodTables.Select(g => g.LegacyTable)
            .Should().Contain(new[] { "e_ordenAsignacion", "e_OrdenServicio", "e_OrdenDeCompra", "e_Productos", "e_Factura", "e_Trabajadores" });
    }

    [Fact]
    public async Task ExecuteCutoverAsync_WithValidRequest_ShouldDecommissionLegacyAndActivateStandalone()
    {

        var request = new ExecuteCutoverRequest(
            ExecutedBy: "Ing. Director TI",
            Notes: "Corte formal autorizado tras validación exitosa de las 5 fases operativas.",
            ConfirmDecommissioning: true);

        var result = await _service.ProcessCutoverAsync(request, "admin@vortex.com");

        result.IsSuccess.Should().BeTrue();
        result.Value!.Status.Should().Be("STANDALONE_MODERN_ACTIVE");
        result.Value.IsCutoverComplete.Should().BeTrue();
        result.Value.IsYarpDecommissioned.Should().BeTrue();
        result.Value.IsLegacyMonolithShutdown.Should().BeTrue();
        result.Value.CutoverExecutedAtUtc.Should().NotBeNull();
        result.Value.ExecutedBy.Should().Be("Ing. Director TI");

        var shouldIntercept = await _service.ShouldInterceptLegacyRouteAsync();
        shouldIntercept.Should().BeTrue();
    }

    [Fact]
    public async Task ExecuteCutoverAsync_WithoutConfirmation_ShouldFailValidation()
    {

        var request = new ExecuteCutoverRequest(
            ExecutedBy: "Ing. Director TI",
            Notes: "Notas de prueba sin confirmar",
            ConfirmDecommissioning: false);

        var result = await _service.ProcessCutoverAsync(request, "admin@vortex.com");

        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be("VALIDATION_FAILED");
        result.Error.Should().Contain("confirmar expresamente");
    }

    [Fact]
    public async Task ExecuteCutoverAsync_WithEmptyNotes_ShouldFailValidation()
    {

        var request = new ExecuteCutoverRequest(
            ExecutedBy: "Ing. Director TI",
            Notes: "",
            ConfirmDecommissioning: true);

        var result = await _service.ProcessCutoverAsync(request, "admin@vortex.com");

        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be("VALIDATION_FAILED");
    }

    [Fact]
    public async Task RollbackCutoverAsync_WithValidReason_ShouldReactivateDualRun()
    {

        var executeReq = new ExecuteCutoverRequest(
            ExecutedBy: "Ing. Director TI",
            Notes: "Corte para prueba de rollback posterior",
            ConfirmDecommissioning: true);
        await _service.ProcessCutoverAsync(executeReq, "admin@vortex.com");

        var rollbackReq = new RollbackCutoverRequest(
            ExecutedBy: "Ing. Soporte",
            Reason: "Reactivación temporal de dual-run por mantenimiento");
        var result = await _service.RollbackCutoverAsync(rollbackReq, "admin@vortex.com");

        result.IsSuccess.Should().BeTrue();
        result.Value!.Status.Should().Be("ROLLBACK_LEGACY");
        result.Value.IsCutoverComplete.Should().BeFalse();
        result.Value.IsYarpDecommissioned.Should().BeFalse();
        result.Value.IsLegacyMonolithShutdown.Should().BeFalse();

        var shouldIntercept = await _service.ShouldInterceptLegacyRouteAsync();
        shouldIntercept.Should().BeFalse();
    }

    [Fact]
    public async Task RollbackCutoverAsync_WithEmptyReason_ShouldFailValidation()
    {

        var rollbackReq = new RollbackCutoverRequest(
            ExecutedBy: "Ing. Soporte",
            Reason: "");

        var result = await _service.RollbackCutoverAsync(rollbackReq, "admin@vortex.com");

        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be("VALIDATION_FAILED");
    }
}
