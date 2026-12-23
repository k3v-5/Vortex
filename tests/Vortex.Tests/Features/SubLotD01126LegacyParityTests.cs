using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Workshop;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01126LegacyParityTests
{
    private readonly DbContextOptions<VortexDbContext> _dbOptions;

    public SubLotD01126LegacyParityTests()
    {
        _dbOptions = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"Vortex_D01126_{Guid.NewGuid()}")
            .Options;
    }

    [Fact]
    public async Task Nom012WeightsDimensions_ShouldCalculateOverloadAndStatusAccurately()
    {
        using var context = new VortexDbContext(_dbOptions);
        var policyProviderMock = new Mock<ITenantPolicyProvider>();
        var service = new ExecutiveBiService(
            context,
            policyProviderMock.Object,
            Mock.Of<FluentValidation.IValidator<CreateKpiTargetRequest>>(),
            Mock.Of<FluentValidation.IValidator<ResolveControlTowerAlertRequest>>(),
            NullLogger<ExecutiveBiService>.Instance);

        // 1. T3S2 limit is 46,500 kg, length 23m.
        // Test within limit:
        var complyReq = new CreateWeightsDimensionsAuditRequest(
            "FOL-001", 101, null, null, null, "T3S2", 45000m, 22.5m, DateTime.UtcNow, "Caseta A", "Insp 1", "Ok");
        var complyRes = await service.CreateWeightsDimensionsAuditLegacyAsync(1, complyReq, "tester");
        complyRes.IsSuccess.Should().BeTrue();
        complyRes.Value!.Status.Should().Be("CUMPLE");
        complyRes.Value.WeightOverloadKg.Should().Be(0m);
        complyRes.Value.FineAmount.Should().Be(0m);

        // 2. Overweight only: 50,000 kg (overload = 3,500 kg)
        var overweightReq = new CreateWeightsDimensionsAuditRequest(
            "FOL-002", 102, null, null, null, "T3S2", 50000m, 22.5m, DateTime.UtcNow, "Caseta B", "Insp 2", "Sobrepeso");
        var overweightRes = await service.CreateWeightsDimensionsAuditLegacyAsync(1, overweightReq, "tester");
        overweightRes.IsSuccess.Should().BeTrue();
        overweightRes.Value!.Status.Should().Be("EXCESO_PESO");
        overweightRes.Value.WeightOverloadKg.Should().Be(3500m);
        overweightRes.Value.FineAmount.Should().Be(3500m * 0.15m);

        // 3. Overlength and overweight: 52,000 kg and 25m length
        var infractionReq = new CreateWeightsDimensionsAuditRequest(
            "FOL-003", 103, null, null, null, "T3S2", 52000m, 25.0m, DateTime.UtcNow, "Caseta C", "Insp 3", "Doble exceso");
        var infractionRes = await service.CreateWeightsDimensionsAuditLegacyAsync(1, infractionReq, "tester");
        infractionRes.IsSuccess.Should().BeTrue();
        infractionRes.Value!.Status.Should().Be("INFRACCION");
        infractionRes.Value.WeightOverloadKg.Should().Be(5500m);
        infractionRes.Value.LengthExcessMeters.Should().Be(2.0m);
        infractionRes.Value.FineAmount.Should().Be((5500m * 0.15m) + (2.0m * 250m));
    }

    [Fact]
    public async Task SupplierFiscalRisk_ShouldApplySatRulesOnDefinitivoAndPresunto()
    {
        using var context = new VortexDbContext(_dbOptions);
        var policyProviderMock = new Mock<ITenantPolicyProvider>();
        var service = new ExecutiveBiService(
            context,
            policyProviderMock.Object,
            Mock.Of<FluentValidation.IValidator<CreateKpiTargetRequest>>(),
            Mock.Of<FluentValidation.IValidator<ResolveControlTowerAlertRequest>>(),
            NullLogger<ExecutiveBiService>.Instance);

        var vendorRisk = new SupplierFiscalRiskAuditRecord
        {
            CompanyId = 1,
            VendorId = 501,
            Rfc = "EDO900101XYZ",
            CompanyName = "Proveedor Simulado S.A.",
            SatBlacklistStatus = "LIMPIO",
            RiskLevel = "BAJO",
            TotalInvoicedAmount = 500000m,
            TotalInvoicesCount = 12,
            AuditDate = DateTime.UtcNow,
            RequiresLegalReview = false,
            Status = "AUDITADO",
            CreatedBy = "seeder"
        };
        context.SupplierFiscalRiskAuditRecords.Add(vendorRisk);
        await context.SaveChangesAsync();

        // 1. Update to DEFINITIVO -> RiskLevel becomes CRITICO, RequiresLegalReview = true, Status = BLOQUEADO
        var updateReq = new UpdateSupplierRiskStatusRequest("DEFINITIVO", "MEDIO", "Detectado en DOF Art. 69-B", false, "ACTIVO");
        var updateRes = await service.UpdateSupplierFiscalRiskStatusLegacyAsync(vendorRisk.Id, 1, updateReq, "auditor");
        updateRes.IsSuccess.Should().BeTrue();
        updateRes.Value!.SatBlacklistStatus.Should().Be("DEFINITIVO");
        updateRes.Value.RiskLevel.Should().Be("CRITICO");
        updateRes.Value.RequiresLegalReview.Should().BeTrue();
        updateRes.Value.Status.Should().Be("BLOQUEADO");

        // 2. Desvirtuado -> RiskLevel returns to BAJO, RequiresLegalReview = false, Status = AUDITADO
        var desvirtuadoReq = new UpdateSupplierRiskStatusRequest("DESVIRTUADO", "CRITICO", "Aclaración validada por SAT", true, "BLOQUEADO");
        var desvirtuadoRes = await service.UpdateSupplierFiscalRiskStatusLegacyAsync(vendorRisk.Id, 1, desvirtuadoReq, "auditor");
        desvirtuadoRes.IsSuccess.Should().BeTrue();
        desvirtuadoRes.Value!.RiskLevel.Should().Be("BAJO");
        desvirtuadoRes.Value.RequiresLegalReview.Should().BeFalse();
        desvirtuadoRes.Value.Status.Should().Be("AUDITADO");
    }

    [Fact]
    public async Task PneumaticSystemAudit_ShouldClassifySemaphoreAndGenerateMetrics()
    {
        using var context = new VortexDbContext(_dbOptions);
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentCompanyId).Returns(1);

        var service = new WorkshopService(
            context,
            Mock.Of<ITenantPolicyProvider>(),
            tenantMock.Object,
            Mock.Of<FluentValidation.IValidator<CreateMaintenanceRoutinePlanRequest>>(),
            Mock.Of<FluentValidation.IValidator<CreateWorkshopStandardTaskRequest>>(),
            Mock.Of<FluentValidation.IValidator<CreateWorkshopAppointmentRequest>>(),
            Mock.Of<FluentValidation.IValidator<CreateExternalWorkshopOrderRequest>>(),
            Mock.Of<FluentValidation.IValidator<AuthorizeExternalWorkshopOrderRequest>>(),
            Mock.Of<FluentValidation.IValidator<StartWorkshopTaskTimeLogRequest>>());

        // 1. Optimal condition -> VERDE
        var reqGreen = new CreatePneumaticSystemAuditRequest(
            201, null, DateTime.UtcNow, 99, 120m, 130m, 100m, 0.5m, "OPTIMO", "OPTIMO", "OPTIMO", 0, "Excelente");
        var resGreen = await service.CreatePneumaticSystemAuditLegacyAsync(1, reqGreen, "mech1");
        resGreen.IsSuccess.Should().BeTrue();
        resGreen.Value!.SemaphoreStatus.Should().Be("VERDE");
        resGreen.Value.PassedAudit.Should().BeTrue();

        // 2. High leak rate -> ROJO
        var reqRed = new CreatePneumaticSystemAuditRequest(
            202, null, DateTime.UtcNow, 99, 110m, 130m, 100m, 4.2m, "FALLA", "OPTIMO", "OPTIMO", 3, "Fuga crítica");
        var resRed = await service.CreatePneumaticSystemAuditLegacyAsync(1, reqRed, "mech2");
        resRed.IsSuccess.Should().BeTrue();
        resRed.Value!.SemaphoreStatus.Should().Be("ROJO");
        resRed.Value.PassedAudit.Should().BeFalse();

        // 3. Metrics
        var metricsRes = await service.GetPneumaticSystemSummaryMetricsLegacyAsync(1);
        metricsRes.IsSuccess.Should().BeTrue();
        metricsRes.Value!.TotalAudits.Should().Be(2);
        metricsRes.Value.GreenCount.Should().Be(1);
        metricsRes.Value.RedCount.Should().Be(1);
        metricsRes.Value.TotalPassed.Should().Be(1);
        metricsRes.Value.TotalFailed.Should().Be(1);
    }

    [Fact]
    public async Task SelfConsumptionYardInventory_ShouldComputeStockMetricsAndAdjustments()
    {
        using var context = new VortexDbContext(_dbOptions);
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentCompanyId).Returns(1);

        var service = new FuelDieselService(
            context,
            tenantMock.Object,
            Mock.Of<ITenantPolicyProvider>());

        // 1. Initial movement
        context.YardFuelSelfConsumptionRecords.Add(new YardFuelSelfConsumptionRecord
        {
            CompanyId = 1,
            WarehouseId = 10,
            FuelType = "DIESEL",
            MovementDate = DateTime.UtcNow.AddHours(-1),
            MovementType = "ENTRADA",
            VolumeLiters = 40000m,
            UnitCost = 24.50m,
            TotalAmount = 40000m * 24.50m,
            StockBalanceLiters = 40000m,
            TankCapacityLiters = 50000m,
            FillPercentage = 80m,
            CreatedBy = "seeder"
        });
        await context.SaveChangesAsync();

        // 2. Metrics check
        var metricsRes = await service.GetYardFuelSummaryMetricsLegacyAsync(1, 10);
        metricsRes.IsSuccess.Should().BeTrue();
        metricsRes.Value!.DieselStockLiters.Should().Be(40000m);
        metricsRes.Value.DieselFillPercentage.Should().Be(80m);
        metricsRes.Value.DieselInventoryValue.Should().Be(40000m * 24.50m);

        // 3. Adjustment: physical inventory has 39,500 Lts (-500 Lts)
        var adjReq = new CreateYardFuelAdjustmentRequest(10, "DIESEL", 40000m, -500m, -500m, "Ajuste por merma", DateTime.UtcNow);
        var adjRes = await service.RegisterYardFuelAdjustmentLegacyAsync(1, adjReq, "supervisor");
        adjRes.IsSuccess.Should().BeTrue();
        adjRes.Value!.StockBalanceLiters.Should().Be(39500m);
        adjRes.Value.FillPercentage.Should().Be(79m);
    }

    [Fact]
    public async Task VendorAdvanceAuthorization_ShouldEnforceDepositedAndStatusRules()
    {
        using var context = new VortexDbContext(_dbOptions);
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentCompanyId).Returns(1);

        var service = new TreasuryService(
            context,
            Mock.Of<ITenantPolicyProvider>(),
            tenantMock.Object,
            Mock.Of<Vortex.PacEmulator.Contracts.IPacTimbradoService>(),
            NullLogger<TreasuryService>.Instance,
            Mock.Of<FluentValidation.IValidator<Vortex.Application.Features.Treasury.DTOs.CreateBankAccountRequest>>(),
            Mock.Of<FluentValidation.IValidator<Vortex.Application.Features.Treasury.DTOs.CreateBankMovementRequest>>(),
            Mock.Of<FluentValidation.IValidator<Vortex.Application.Features.Treasury.DTOs.ReconcileBankMovementRequest>>(),
            Mock.Of<FluentValidation.IValidator<Vortex.Application.Features.Treasury.DTOs.CreatePaymentComplementRequest>>());

        var advance = new VendorCashAdvanceAuthorizationRecord
        {
            CompanyId = 1,
            RequestId = 8801,
            VendorId = 301,
            VendorName = "Transportes Subcontratados S.A.",
            BankAccountNumber = "1234567890",
            BankName = "BBVA",
            Amount = 15000m,
            RequestDate = DateTime.UtcNow,
            Status = "PENDIENTE",
            IsDeposited = false,
            CreatedBy = "user1"
        };
        context.VendorCashAdvanceAuthorizationRecords.Add(advance);
        await context.SaveChangesAsync();

        // 1. Authorize success
        var authRes = await service.AuthorizeVendorAdvanceLegacyAsync(
            advance.Id, 1, new AuthorizeVendorAdvanceLegacyRequest("manager@vortex.com", "Aprobado para viaje"), "manager");
        authRes.IsSuccess.Should().BeTrue();
        authRes.Value!.Status.Should().Be("AUTORIZADA");

        // 2. Re-authorizing should fail
        var reAuthRes = await service.AuthorizeVendorAdvanceLegacyAsync(
            advance.Id, 1, new AuthorizeVendorAdvanceLegacyRequest("manager@vortex.com", "Reintento"), "manager");
        reAuthRes.IsSuccess.Should().BeFalse();
        reAuthRes.Error.Should().Contain("previamente autorizada");

        // 3. Mark as deposited and attempt to reject -> must fail with legacy message
        advance.IsDeposited = true;
        await context.SaveChangesAsync();
        var rejRes = await service.RejectVendorAdvanceLegacyAsync(
            advance.Id, 1, new RejectVendorAdvanceLegacyRequest("canceler@vortex.com", "Cancela"), "canceler");
        rejRes.IsSuccess.Should().BeFalse();
        rejRes.Error.Should().Contain("ya se Deposito");
    }

    [Fact]
    public async Task PettyCashAuthorization_ShouldProcessStateTransitionsFaithfully()
    {
        using var context = new VortexDbContext(_dbOptions);
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentCompanyId).Returns(1);

        var service = new TreasuryService(
            context,
            Mock.Of<ITenantPolicyProvider>(),
            tenantMock.Object,
            Mock.Of<Vortex.PacEmulator.Contracts.IPacTimbradoService>(),
            NullLogger<TreasuryService>.Instance,
            Mock.Of<FluentValidation.IValidator<Vortex.Application.Features.Treasury.DTOs.CreateBankAccountRequest>>(),
            Mock.Of<FluentValidation.IValidator<Vortex.Application.Features.Treasury.DTOs.CreateBankMovementRequest>>(),
            Mock.Of<FluentValidation.IValidator<Vortex.Application.Features.Treasury.DTOs.ReconcileBankMovementRequest>>(),
            Mock.Of<FluentValidation.IValidator<Vortex.Application.Features.Treasury.DTOs.CreatePaymentComplementRequest>>());

        var petty = new PettyCashExpenseAuthorizationRecord
        {
            CompanyId = 1,
            PettyCashMovementId = 4401,
            Concept = "Papelería y sellos de patio",
            NetAmount = 850m,
            RequesterName = "Juan Pérez",
            RequestDate = DateTime.UtcNow,
            Status = "ACTIVO",
            CreatedByUsername = "jperez",
            CreatedBy = "jperez"
        };
        context.PettyCashExpenseAuthorizationRecords.Add(petty);
        await context.SaveChangesAsync();

        // 1. Authorize: AuthorizeFlag = 1 -> AUTORIZADA
        var authRes = await service.ProcessPettyCashAuthorizationLegacyAsync(
            petty.Id, 1, new AuthorizePettyCashExpenseRequest(1, "tesorero", "Aprobado"), "tesorero");
        authRes.IsSuccess.Should().BeTrue();
        authRes.Value!.Status.Should().Be("AUTORIZADA");

        // 2. Authorizing already authorized -> error EL GASTO YA FUE AUTORIZADO
        var authAgain = await service.ProcessPettyCashAuthorizationLegacyAsync(
            petty.Id, 1, new AuthorizePettyCashExpenseRequest(1, "tesorero", "Aprobado"), "tesorero");
        authAgain.IsSuccess.Should().BeFalse();
        authAgain.Error.Should().Be("EL GASTO YA FUE AUTORIZADO.");
    }
}
