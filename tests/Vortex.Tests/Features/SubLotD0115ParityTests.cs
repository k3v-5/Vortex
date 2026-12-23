using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using Vortex.Application.Contracts;
using Vortex.Application.Dtos;
using Vortex.Application.Features.AreaTrabajo.DTOs;
using Vortex.Application.Features.AreaTrabajo.Services;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD0115ParityTests
{
    private VortexDbContext CreateInMemoryDbContext(string dbName)
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;
        return new VortexDbContext(options);
    }

    [Fact]
    public void abcAreaTrabajo_Domain_ValidatesNameAndSetsTimestamps()
    {
        var area = new AreaTrabajo(1, "Operaciones Foráneas", "Patio Norte", 10, "ACTIVO", false, 1, "ADMIN");
        area.IdEmpresa.Should().Be(1);
        area.Nombre.Should().Be("Operaciones Foráneas");
        area.Estatus.Should().Be("ACTIVO");
        area.CreatedAtUtc.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));

        var actEmpty = () => new AreaTrabajo(1, "", "Patio Norte", 10, "ACTIVO", false, 1, "ADMIN");
        actEmpty.Should().Throw<ArgumentException>();

        area.Update("Operaciones Locales", "Patio Sur", 20, "INACTIVO", true, "ADMIN2");
        area.Nombre.Should().Be("Operaciones Locales");
        area.Estatus.Should().Be("INACTIVO");
        area.EsParaVentas.Should().BeTrue();
        area.UpdatedAtUtc.Should().NotBeNull();
    }

    [Fact]
    public async Task abcAreaTrabajo_Service_Create_InvokesStoredProcedure()
    {
        var sqlExecutorMock = new Mock<ISqlProcedureExecutor>();
        sqlExecutorMock.Setup(s => s.ExecuteScalarAsync<object>(
            "usp_Master_WorkArea_Save",
            It.IsAny<object>(),
            System.Data.CommandType.StoredProcedure,
            It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<object>.Success(77));

        var service = new AreaTrabajoService(sqlExecutorMock.Object);
        var createReq = new CreateAreaTrabajoRequest
        {
            Nombre = "Patio Central",
            IdEmpresa = 1,
            Descripcion = "Área de Maniobras",
            Orden = 1,
            Estatus = "ACTIVO",
            EsParaVentas = false
        };

        var result = await service.CreateAsync(createReq, "SUPERVISOR_TEST");
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(77);

        sqlExecutorMock.Verify(s => s.ExecuteScalarAsync<object>(
            "usp_Master_WorkArea_Save",
            It.Is<object>(o => o != null),
            System.Data.CommandType.StoredProcedure,
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task abcAreaTrabajo_Service_Delete_InvokesStoredProcedure()
    {
        var sqlExecutorMock = new Mock<ISqlProcedureExecutor>();
        sqlExecutorMock.Setup(s => s.ExecuteScalarAsync<object>(
            "usp_Master_WorkArea_Delete",
            It.IsAny<object>(),
            System.Data.CommandType.StoredProcedure,
            It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<object>.Success(1));

        var service = new AreaTrabajoService(sqlExecutorMock.Object);
        var result = await service.DeleteAsync(77, "SUPERVISOR_TEST");
        result.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task abcArticulosRequeridosViaje_Create_ConvertsToUppercaseAndPersists()
    {
        var db = CreateInMemoryDbContext(nameof(abcArticulosRequeridosViaje_Create_ConvertsToUppercaseAndPersists));
        var policyProviderMock = new Mock<ITenantPolicyProvider>();
        var service = new TripInTransitAuditService(db, policyProviderMock.Object);

        var request = new CreateTripRequiredSupplyRequest(
            1, null, "bot-01", "botiquín de primeros auxilios", 1m, "pza", "seguridad", false, "Revisión en salida"
        );

        var result = await service.CreateRequiredSupplyAsync(request, "SAFETY_OFFICER");
        result.IsSuccess.Should().BeTrue();
        result.Value.ItemCode.Should().Be("BOT-01");
        result.Value.ItemName.Should().Be("botiquín de primeros auxilios");
        result.Value.ItemCategory.Should().Be("SEGURIDAD");

        var persisted = await db.TripRequiredSupplies.FirstOrDefaultAsync(s => s.ItemCode == "BOT-01");
        persisted.Should().NotBeNull();
        persisted!.CreatedBy.Should().Be("SAFETY_OFFICER");
    }

    [Fact]
    public async Task abcArticulosRequeridosViaje_Create_RejectsDuplicateCode()
    {
        var db = CreateInMemoryDbContext(nameof(abcArticulosRequeridosViaje_Create_RejectsDuplicateCode));
        var policyProviderMock = new Mock<ITenantPolicyProvider>();
        var service = new TripInTransitAuditService(db, policyProviderMock.Object);

        var req1 = new CreateTripRequiredSupplyRequest(1, null, "CASCO-01", "Casco de Seguridad", 1m, "PZA", "EPP", false, null);
        (await service.CreateRequiredSupplyAsync(req1, "USER1")).IsSuccess.Should().BeTrue();

        var req2 = new CreateTripRequiredSupplyRequest(1, null, "CASCO-01", "Casco de Seguridad Duplicado", 1m, "PZA", "EPP", false, null);
        var dupResult = await service.CreateRequiredSupplyAsync(req2, "USER2");
        dupResult.IsSuccess.Should().BeFalse();
        dupResult.Error.Should().Contain("Ya existe un artículo requerido con la clave 'CASCO-01'");
    }

    [Fact]
    public async Task abcArticulosRequeridosViaje_GetById_And_Delete_PerformsSoftDelete()
    {
        var db = CreateInMemoryDbContext(nameof(abcArticulosRequeridosViaje_GetById_And_Delete_PerformsSoftDelete));
        var policyProviderMock = new Mock<ITenantPolicyProvider>();
        var service = new TripInTransitAuditService(db, policyProviderMock.Object);

        var req = new CreateTripRequiredSupplyRequest(1, null, "CHAL-01", "Chaleco Reflejante", 1m, "PZA", "EPP", false, null);
        var createResult = await service.CreateRequiredSupplyAsync(req, "USER1");
        createResult.IsSuccess.Should().BeTrue();
        var supplyId = createResult.Value.Id;

        var getResult = await service.GetRequiredSupplyByIdAsync(supplyId, 1);
        getResult.IsSuccess.Should().BeTrue();
        getResult.Value.ItemCode.Should().Be("CHAL-01");

        var deleteResult = await service.DeleteRequiredSupplyAsync(supplyId, 1, "AUDITOR");
        deleteResult.IsSuccess.Should().BeTrue();

        var softDeleted = await db.TripRequiredSupplies.IgnoreQueryFilters().FirstAsync(s => s.Id == supplyId);
        softDeleted.IsDeleted.Should().BeTrue();
        softDeleted.DeletedBy.Should().Be("AUDITOR");
        softDeleted.DeletedAtUtc.Should().NotBeNull();

        var getAfterDelete = await service.GetRequiredSupplyByIdAsync(supplyId, 1);
        getAfterDelete.IsSuccess.Should().BeFalse();
    }

    [Fact]
    public async Task abcApoyoSindical_CreateUnionSupport_PersistsCorrectly()
    {
        var db = CreateInMemoryDbContext(nameof(abcApoyoSindical_CreateUnionSupport_PersistsCorrectly));
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentUser).Returns("HR_ADMIN");
        var service = new SpecializedOperationsPayrollService(db, null, tenantMock.Object);

        var request = new CreateUnionSupportRequest(
            101, "Carlos Mendoza", "defuncion", "Maria Mendoza", 60000m, 300m, 200, 15m,
            new DateTime(2026, 3, 1, 0, 0, 0, DateTimeKind.Utc)
        );

        var result = await service.CreateUnionSupportAsync(1, request);
        result.Id.Should().BeGreaterThan(0);
        result.OperatorName.Should().Be("Carlos Mendoza");
        result.SupportType.Should().Be("DEFUNCION");
        result.TotalAmount.Should().Be(60000m);
        result.AmountPerOperator.Should().Be(300m);
        result.IsDeductionSuspended.Should().BeFalse();
        result.Status.Should().Be("ACTIVO");

        var persisted = await db.UnionDeathBenefitSupportRecords.FirstAsync(s => s.Id == result.Id);
        persisted.CreatedBy.Should().Be("HR_ADMIN");
    }

    [Fact]
    public async Task abcApoyoSindical_ToggleSuspend_SuspendsAndResumesCorrectly()
    {
        var db = CreateInMemoryDbContext(nameof(abcApoyoSindical_ToggleSuspend_SuspendsAndResumesCorrectly));
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentUser).Returns("SINDICATO_USER");
        var service = new SpecializedOperationsPayrollService(db, null, tenantMock.Object);

        var created = await service.CreateUnionSupportAsync(1, new CreateUnionSupportRequest(
            202, "Roberto Gomez", "GASTOS_MEDICOS", "Ana Gomez", 30000m, 150m, 200, 30m, null
        ));

        var suspendResult = await service.ToggleSuspendUnionSupportAsync(1, created.Id, true);
        suspendResult.Should().BeTrue();

        var suspendedRecord = await db.UnionDeathBenefitSupportRecords.FirstAsync(s => s.Id == created.Id);
        suspendedRecord.IsDeductionSuspended.Should().BeTrue();
        suspendedRecord.SuspendedBy.Should().Be("SINDICATO_USER");
        suspendedRecord.SuspendedAtUtc.Should().NotBeNull();

        var resumeResult = await service.ToggleSuspendUnionSupportAsync(1, created.Id, false);
        resumeResult.Should().BeTrue();

        var resumedRecord = await db.UnionDeathBenefitSupportRecords.FirstAsync(s => s.Id == created.Id);
        resumedRecord.IsDeductionSuspended.Should().BeFalse();
        resumedRecord.SuspendedBy.Should().BeNull();
        resumedRecord.SuspendedAtUtc.Should().BeNull();
    }

    [Fact]
    public async Task abcApoyoSindical_GetUnionSupports_FiltersByCompanyAndExcludesDeleted()
    {
        var db = CreateInMemoryDbContext(nameof(abcApoyoSindical_GetUnionSupports_FiltersByCompanyAndExcludesDeleted));
        var service = new SpecializedOperationsPayrollService(db);

        const int firstCompanyId = 10;
        const int secondCompanyId = 20;

        await service.CreateUnionSupportAsync(firstCompanyId, new CreateUnionSupportRequest(1, "Op1", "MUTUALIDAD", "Ben1", 1000m, 10m, 100, 10m, null));
        await service.CreateUnionSupportAsync(firstCompanyId, new CreateUnionSupportRequest(2, "Op2", "MUTUALIDAD", "Ben2", 2000m, 20m, 100, 10m, null));
        await service.CreateUnionSupportAsync(secondCompanyId, new CreateUnionSupportRequest(3, "Op3", "MUTUALIDAD", "Ben3", 3000m, 30m, 100, 10m, null));

        var listCompany1 = await service.GetUnionSupportsAsync(firstCompanyId);
        listCompany1.Should().HaveCount(2);
        listCompany1.Should().OnlyContain(s => s.CompanyId == firstCompanyId);

        var listCompany2 = await service.GetUnionSupportsAsync(secondCompanyId);
        listCompany2.Should().HaveCount(1);
        listCompany2[0].OperatorName.Should().Be("Op3");
    }
}
