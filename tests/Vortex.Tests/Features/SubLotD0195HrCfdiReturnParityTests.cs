using System;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD0195HrCfdiReturnParityTests
{
    private static VortexDbContext CreateDb(string name)
    {
        var opts = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"{name}_{Guid.NewGuid()}")
            .Options;
        return new VortexDbContext(opts);
    }

    [Fact]
    public async Task AbcRequisicionPersonal_Should_LoadCatalogs_UppercaseFields_PersistFlags_AndDelete()
    {
        using var db = CreateDb("D0195_ReqPers");
        var dept = new CorporateDepartment { CompanyId = 41, Code = "OP", Name = "Operaciones" };
        var pos = new CorporateJobPosition { CompanyId = 41, DepartmentId = 1, Code = "OP-TR", Title = "Operador Tracto" };
        var opBase = new OperatingBase { CompanyId = 41, Code = "GDL", Name = "Base Guadalajara" };
        var boss = new Employee(101, "EMP-101", "Carlos Mendez", "MECC800101AAA", "MECC800101HDFNNN01", "JEFE_TRAFICO", null, 41);
        db.CorporateDepartments.Add(dept);
        db.CorporateJobPositions.Add(pos);
        db.OperatingBases.Add(opBase);
        db.Employees.Add(boss);
        await db.SaveChangesAsync();

        var tenant = new Mock<ITenantContext>();
        tenant.Setup(t => t.CurrentCompanyId).Returns(41);
        var service = new CorporateGovernanceService(db, Mock.Of<ITenantPolicyProvider>(), tenant.Object, NullLogger<CorporateGovernanceService>.Instance);

        var catalogs = await service.GetPersonnelRequisitionCatalogsLegacyAsync(41);
        catalogs.Value!.Departments.Should().ContainSingle(d => d.Label == "Operaciones");
        catalogs.Value.DirectBosses.Should().ContainSingle(b => b.Label == "Carlos Mendez");
        catalogs.Value.JobPositions.Should().ContainSingle(p => p.Label == "Operador Tracto");

        var saved = await service.SavePersonnelRequisitionLegacyAsync(41,
            new SavePersonnelRequisitionLegacyRequest(
                null, dept.Id, pos.Id, 1, boss.Id, "carlos mendez", opBase.Id, 2, 6,
                "expansion ruta", "candidato interno", "turno nocturno", "ana lopez", "rh maria", "dir juan",
                18000m, 24000m, true, false, false, false, true, false, true, false, false),
            "HR_USR");
        saved.IsSuccess.Should().BeTrue();
        saved.Value!.Observations.Should().Be("TURNO NOCTURNO");
        saved.Value.CandidateReason.Should().Be("CANDIDATO INTERNO");
        saved.Value.IsTemporary.Should().BeTrue();
        saved.Value.DurationMonths.Should().Be(6);

        var updated = await service.SavePersonnelRequisitionLegacyAsync(41,
            new SavePersonnelRequisitionLegacyRequest(
                saved.Value.Id, dept.Id, pos.Id, 1, boss.Id, "carlos mendez", opBase.Id, 2, 6,
                "expansion ruta", "candidato interno", "urgente", "ana lopez", "rh maria", "dir juan",
                19000m, 25000m, true, false, false, false, true, false, true, true, false),
            "HR_USR");
        updated.Value!.Message.Should().Be($"Requisición Actualizada {saved.Value.Id}");
        updated.Value.Status.Should().Be("CUBIERTA");

        var crossTenant = await service.GetPersonnelRequisitionLegacyByIdAsync(42, saved.Value.Id);
        crossTenant.IsSuccess.Should().BeFalse();

        var del = await service.DeletePersonnelRequisitionLegacyAsync(41, saved.Value.Id, "HR_USR");
        del.Value.Should().Be($"Se elimino la requisición {saved.Value.Id}");
    }

    [Fact]
    public async Task AbcRetencionInformacionPagos_Should_RequireShareholder_RecalcTotals_LockWhenStamped()
    {
        using var db = CreateDb("D0195_Retenciones");
        var shareholder = new CorporateShareholder
        {
            CompanyId = 51, FullName = "Socio Inversionista SA", Rfc = "SINV850101AAA", PostalCode = "64000", Nationality = "Nacional"
        };
        db.CorporateShareholders.Add(shareholder);
        await db.SaveChangesAsync();

        var service = new BillingAndCfdiService(db, NullLogger<BillingAndCfdiService>.Instance);
        var catalogs = await service.GetRetentionLegacyCatalogsAsync(51);
        catalogs.Value!.Shareholders.Should().ContainSingle(s => s.Label.Contains("SINV850101AAA"));

        var noHolder = await service.SaveRetentionHeaderLegacyAsync(51,
            new SaveRetentionHeaderLegacyRequest(null, null, 0, DateTime.UtcNow, "14", "Dividendos", 1, 12, 2026, null), "CFDI_USR");
        noHolder.IsSuccess.Should().BeFalse();
        noHolder.Error.Should().Be("Favor de Seleccionar un Accionista.");

        var header = await service.SaveRetentionHeaderLegacyAsync(51,
            new SaveRetentionHeaderLegacyRequest(null, null, shareholder.Id, DateTime.UtcNow, "14", "Dividendos", 1, 12, 2026, null), "CFDI_USR");
        header.IsSuccess.Should().BeTrue();
        header.Value!.Message.Should().Be("Retención Guardada Correctamente.");
        header.Value.RfcReceptor.Should().Be("SINV850101AAA");

        var missingBase = await service.SaveRetentionDetailLineLegacyAsync(51, new AddRetentionDetailLineRequest(header.Value.Id, null, 0m, "01", 100m, "01"), "CFDI_USR");
        missingBase.Error.Should().Be("Importe Base de la Retención Requerido");

        var line1 = await service.SaveRetentionDetailLineLegacyAsync(51, new AddRetentionDetailLineRequest(header.Value.Id, null, 10000m, "01", 1000m, "01"), "CFDI_USR");
        var line2 = await service.SaveRetentionDetailLineLegacyAsync(51, new AddRetentionDetailLineRequest(header.Value.Id, null, 5000m, "01", 500m, "01"), "CFDI_USR");
        line1.IsSuccess.Should().BeTrue();
        line2.IsSuccess.Should().BeTrue();

        var loaded = await service.GetRetentionLegacyByIdAsync(51, header.Value.Id);
        loaded.Value!.MontoTotGrav.Should().Be(15000m);
        loaded.Value.MontoTotRet.Should().Be(1500m);

        var delLine = await service.DeleteRetentionDetailLineLegacyAsync(51, line2.Value!.Id, "CFDI_USR");
        delLine.Value.Should().Be("Detalle Eliminado.");

        var comp = await service.SaveRetentionDividendComplementLegacyAsync(51,
            new SaveRetentionDividendComplementRequest(header.Value.Id, "01", 1000m, 0m, true, "Sociedad Nacional", 4285m, 14285m), "CFDI_USR");
        comp.IsSuccess.Should().BeTrue();
        comp.Value!.FromCufin.Should().BeTrue();

        var stamped = await service.StampOrRebuildRetentionPdfLegacyAsync(51, header.Value.Id, false, "CFDI_USR");
        stamped.IsSuccess.Should().BeTrue();
        stamped.Value!.IsStamped.Should().BeTrue();
        stamped.Value.UuidSat.Should().HaveLength(36);
        stamped.Value.PdfSha256.Should().NotBeNullOrEmpty();

        var lockedEdit = await service.SaveRetentionHeaderLegacyAsync(51,
            new SaveRetentionHeaderLegacyRequest(header.Value.Id, null, shareholder.Id, DateTime.UtcNow, "14", "Edit", 1, 12, 2026, "64000"), "CFDI_USR");
        lockedEdit.IsSuccess.Should().BeFalse();

        var rebuilt = await service.StampOrRebuildRetentionPdfLegacyAsync(51, header.Value.Id, true, "CFDI_USR");
        rebuilt.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task AbcRetorno_Should_ValidateItemTarimasAgreementImputable_GenerateOrderAndLock()
    {
        using var db = CreateDb("D0195_Retorno");
        var agreement = new CommercialAgreement
        {
            CompanyId = 61, AgreementFolio = "CONV-TR-01", CustomerId = 10, CustomerName = "Cliente Alfa", AgreementType = "TRASLADO_DEDICADO"
        };
        db.CommercialAgreements.Add(agreement);
        await db.SaveChangesAsync();

        var service = new SpecializedDispatchService(db, Mock.Of<ITenantPolicyProvider>(), NullLogger<SpecializedDispatchService>.Instance);

        var noItem = await service.SaveReturnDestinationLegacyAsync(61,
            new SaveReturnOrderLegacyRequest(null, 500, "OS-500", 10, "Cliente Alfa", null, 10, "Calle 1", "Planta A", "Monterrey", "Queretaro", 2, "TARIMAS", 3, "0", false, 0m, agreement.Id, 2500m, "Luis", "Ana", "Dir", "retorno"), "OPS_USR");
        noItem.Error.Should().Be("Seleccione un Item ");

        var saved = await service.SaveReturnDestinationLegacyAsync(61,
            new SaveReturnOrderLegacyRequest(null, 500, "OS-500", 10, "Cliente Alfa", null, 10, "Calle 1", "Planta A", "Monterrey", "Queretaro", 2, "TARIMAS", 3, "2", false, 20m, agreement.Id, 2500m, "Luis", "Ana", "Dir", "tarimas"), "OPS_USR");
        saved.IsSuccess.Should().BeTrue();
        saved.Value!.InvertedLegs[0].OriginName.Should().Be("Queretaro");
        saved.Value.InvertedLegs[0].DestinationName.Should().Be("Monterrey");

        var missingTarimasQty = await service.GenerateReturnOrderLegacyAsync(61, new GenerateReturnOrderLegacyRequest(saved.Value.ReturnTripOrderId, "2", true, 0m, agreement.Id, "gen"), "OPS_USR");
        missingTarimasQty.Error.Should().Be("Ingrese una cantidad para el Item Tarimas");

        var badImputable = await service.GenerateReturnOrderLegacyAsync(61, new GenerateReturnOrderLegacyRequest(saved.Value.ReturnTripOrderId, "2", false, 20m, agreement.Id, "gen"), "OPS_USR");
        badImputable.Error.Should().Be("Revise el pedido, para traslados debe seleccionar Imputable y para Ingresos no debe estar seleccionado.");

        var generated = await service.GenerateReturnOrderLegacyAsync(61, new GenerateReturnOrderLegacyRequest(saved.Value.ReturnTripOrderId, "2", true, 20m, agreement.Id, "gen"), "OPS_USR");
        generated.IsSuccess.Should().BeTrue();
        generated.Value!.IsLocked.Should().BeTrue();
        generated.Value.ReturnOrderId.Should().NotBeNull();

        var lockedEdit = await service.SaveReturnDestinationLegacyAsync(61,
            new SaveReturnOrderLegacyRequest(saved.Value.ReturnTripOrderId, 500, "OS-500", 10, "Cliente Alfa", null, 10, "Calle 1", "Planta A", "Monterrey", "Queretaro", 2, "TARIMAS", 3, "2", true, 25m, agreement.Id, 2500m, "Luis", "Ana", "Dir", "edit"), "OPS_USR");
        lockedEdit.IsSuccess.Should().BeFalse();
    }
}
