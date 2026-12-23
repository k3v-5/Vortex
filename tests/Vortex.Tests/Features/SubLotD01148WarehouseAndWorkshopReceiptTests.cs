using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Workshop;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01148WarehouseAndWorkshopReceiptTests
{
    private static VortexDbContext CreateDb(string prefix) =>
        new(new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"{prefix}_{Guid.NewGuid():N}")
            .Options);

    private static CorporateGovernanceService CreateGovernanceService(VortexDbContext db, int companyId = 1)
    {
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.SetupGet(x => x.CurrentCompanyId).Returns(companyId);
        tenantMock.SetupGet(x => x.CurrentUser).Returns("tester");

        return new CorporateGovernanceService(
            db,
            new Mock<ITenantPolicyProvider>().Object,
            tenantMock.Object,
            NullLogger<CorporateGovernanceService>.Instance);
    }

    private static WorkshopService CreateWorkshopService(VortexDbContext db, int companyId = 1)
    {
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.SetupGet(x => x.CurrentCompanyId).Returns(companyId);
        tenantMock.SetupGet(x => x.CurrentUser).Returns("tester");

        return new WorkshopService(
            db,
            new Mock<ITenantPolicyProvider>().Object,
            tenantMock.Object,
            new Mock<IValidator<CreateMaintenanceRoutinePlanRequest>>().Object,
            new Mock<IValidator<CreateWorkshopStandardTaskRequest>>().Object,
            new Mock<IValidator<CreateWorkshopAppointmentRequest>>().Object,
            new Mock<IValidator<CreateExternalWorkshopOrderRequest>>().Object,
            new Mock<IValidator<AuthorizeExternalWorkshopOrderRequest>>().Object,
            new Mock<IValidator<StartWorkshopTaskTimeLogRequest>>().Object);
    }

    [Fact]
    public async Task L770_WarehouseItemReceipts_ShouldAuthorizeValidateCredentialsBatchConfirmAndCancel()
    {
        await using var db = CreateDb("D01148_WhReceipt");
        var service = CreateGovernanceService(db);

        var r1 = await service.UpsertWarehouseItemReceiptLegacyAsync(
            new UpsertWarehouseItemReceiptLegacyRequest(1, "ART-01", "Filtro Aceite", "Almacen Central", 4m, 250m, 160m, "Luis Gomez", "lgomez@vortex.test", "TR-10", "tester"));
        r1.IsSuccess.Should().BeTrue();
        r1.Value!.TotalCost.Should().Be(1160m);
        r1.Value.NotificationSubject.Should().Be("INFORME DE CONFIRMACION DE RECEPCION DE ARTICULOS LUIS GOMEZ");

        var auth = await service.AuthorizeWarehouseItemReceiptLegacyAsync(
            new AuthorizeWarehouseItemReceiptLegacyRequest(1, r1.Value.Id, "jefe_almacen"));
        auth.IsSuccess.Should().BeTrue();
        auth.Value!.Status.Should().Be("AUTORIZADO");

        // Invalid receiver credentials rejected
        var badCreds = await service.ConfirmWarehouseItemReceiptsBatchLegacyAsync(
            new ConfirmWarehouseItemReceiptsBatchLegacyRequest(1, new List<int> { r1.Value.Id }, 0, "TRABAJADOR", "", "tester"));
        badCreds.IsSuccess.Should().BeFalse();
        badCreds.Error.Should().Be("Usuario y/o Password No Valido Favor de Verificarlo.");

        var confirmed = await service.ConfirmWarehouseItemReceiptsBatchLegacyAsync(
            new ConfirmWarehouseItemReceiptsBatchLegacyRequest(1, new List<int> { r1.Value.Id }, 502, "TRABAJADOR", "PIN1234", "tester"));
        confirmed.IsSuccess.Should().BeTrue();
        confirmed.Value.Should().ContainSingle(x => x.Status == "CONFIRMADO" && x.ConfirmedReceiverId == 502);

        var cancelled = await service.CancelWarehouseItemReceiptLegacyAsync(1, r1.Value.Id, "auditor");
        cancelled.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task L771_WorkshopPartReceipts_ShouldApplyDofExchangeRateWhenCompanyRuleIsActive()
    {
        await using var db = CreateDb("D01148_WkReceipt");
        var service = CreateWorkshopService(db);

        var p1 = await service.UpsertWorkshopPartReceiptLegacyAsync(
            new UpsertWorkshopPartReceiptLegacyRequest(1, 9001, 301, 77, "REF-10", "Balata Delantera", "Taller Norte", 2m, 800m, "tester"));
        p1.IsSuccess.Should().BeTrue();

        var worker = await service.GetAssignedWorkerForMaintenanceDetailLegacyAsync(1, 301);
        worker.Value.Should().Be(77);

        // Activate VALIDA_TOMA_TC_DOF_PARA_SALIDAS_DE_ALMACEN rule + DOF_EXCHANGE_RATE parameter
        db.CompanyBusinessRuleConfigRecords.Add(new CompanyBusinessRuleConfigRecord
        {
            CompanyId = 1,
            RuleCode = "VALIDA_TOMA_TC_DOF_PARA_SALIDAS_DE_ALMACEN",
            RuleName = "Aplicar TC DOF en Salidas Almacen",
            DomainCategory = "WAREHOUSE",
            IsActive = true,
            CreatedBy = "seed"
        });
        db.CompanyParameterSettings.Add(new CompanyParameterSetting
        {
            CompanyId = 1,
            ParameterKey = "DOF_EXCHANGE_RATE",
            ParameterValue = "19.8500",
            Category = "FX",
            CreatedBy = "seed"
        });
        await db.SaveChangesAsync();

        var confirmed = await service.ConfirmWorkshopPartReceiptsBatchLegacyAsync(
            new ConfirmWorkshopPartReceiptsBatchLegacyRequest(1, new List<int> { p1.Value!.Id }, 77, "TRABAJADOR", "PASS77", "tester"));
        confirmed.IsSuccess.Should().BeTrue();
        confirmed.Value.Should().ContainSingle(x => x.IsDofRateApplied && x.DofExchangeRateApplied == 19.8500m);
    }

    [Fact]
    public async Task L773_InterWarehouseTransfers_ShouldToggleActionColumnVisibilityByStatusAndConfirm()
    {
        await using var db = CreateDb("D01148_WhTransfer");
        var service = CreateGovernanceService(db);

        var tr = await service.UpsertInterWarehouseTransferLegacyAsync(
            new UpsertInterWarehouseTransferLegacyRequest(1, "TRASP-01", 1, 2, "Almacen Monterrey", "Llanta 22.5", 12m, DateTime.UtcNow, "tester"));
        tr.IsSuccess.Should().BeTrue();

        var pendingQuery = await service.QueryInterWarehouseTransfersLegacyAsync(1, 2, "PENDIENTE");
        pendingQuery.Value!.ShowConfirmActionColumns.Should().BeTrue();
        pendingQuery.Value.Items.Should().ContainSingle();

        var confirmed = await service.ConfirmInterWarehouseTransferLegacyAsync(
            new ConfirmInterWarehouseTransferLegacyRequest(1, tr.Value!.Id, 12m, DateTime.UtcNow, "almacenista"));
        confirmed.IsSuccess.Should().BeTrue();
        confirmed.Value!.Status.Should().Be("CONFIRMADOS");

        var confirmedQuery = await service.QueryInterWarehouseTransfersLegacyAsync(1, 2, "CONFIRMADOS");
        confirmedQuery.Value!.ShowConfirmActionColumns.Should().BeFalse();
        confirmedQuery.Value.Items.Should().ContainSingle(x => x.Id == tr.Value.Id && x.ConfirmedQuantity == 12m);
    }
}
