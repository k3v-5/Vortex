using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Features.FiscalAudit.DTOs;
using Vortex.Application.Features.FiscalAudit.Validators;
using Vortex.Application.Features.Procurement.DTOs;
using Vortex.Application.Features.Procurement.Validators;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD0124ParityTests
{
    private VortexDbContext CreateDbContext(string name)
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"{name}_{Guid.NewGuid()}")
            .Options;
        return new VortexDbContext(options);
    }

    private ImssFiscalConfrontaService CreateFiscalService(VortexDbContext db)
    {
        var pp = new Mock<ITenantPolicyProvider>();
        pp.Setup(p => p.GetPolicy<IImssFiscalAuditPolicy>(It.IsAny<int>()))
            .Returns(new DefaultImssFiscalAuditPolicy());
        return new ImssFiscalConfrontaService(db, pp.Object);
    }

    private ProcurementSupplierService CreateProcurementService(VortexDbContext db)
    {
        var pp = new Mock<ITenantPolicyProvider>();
        pp.Setup(p => p.GetPolicy<ISupplierProcurementPolicy>(It.IsAny<int>()))
            .Returns(new DefaultSupplierProcurementPolicy());
        return new ProcurementSupplierService(db, pp.Object, NullLogger<ProcurementSupplierService>.Instance);
    }

    [Fact]
    public async Task AbcCargaExcelConfronta_StagesWorkersBlocksErrorsOnConfirm_AndDeletesByToken()
    {
        using var db = CreateDbContext(nameof(AbcCargaExcelConfronta_StagesWorkersBlocksErrorsOnConfirm_AndDeletesByToken));
        var service = CreateFiscalService(db);

        // 1. Batch containing an invalid worker row (missing NSS) must block confirm (-2)
        var badStage = await service.StageImssConfrontaExcelAsync(new StageImssConfrontaExcelRequest(
            Token: "TKN-BAD-01",
            FiscalYear: 2026,
            PeriodNumber: 2,
            PeriodKind: "BIMESTRE",
            LayoutType: 4,
            SourceFileName: "sua_bim2.xlsx",
            Rows: new List<StageImssConfrontaWorkerRowDto>
            {
                new("E-100", "12345678901", "Luis Pérez", "PELU900101XXX", 650m, 650m, false, null),
                new("E-101", "", "Sin Seguro", "SINS900101XXX", 500m, 0m, true, "NSS vacío")
            },
            UploadedBy: "nomina.user"), companyId: 1);

        badStage.IsSuccess.Should().BeTrue();
        badStage.Value.ValidRowsCount.Should().Be(1);
        badStage.Value.ErroneousRowsCount.Should().Be(1);

        var confirmBlocked = await service.ConfirmStagedImssConfrontaAsync("TKN-BAD-01", 1, "nomina.user");
        confirmBlocked.IsSuccess.Should().BeFalse();
        confirmBlocked.Error.Should().Be("No puedes guardar la informacion porque tienes trabajadores con información erronea en NSS o Nombre.");

        var delBad = await service.DeleteStagedImssConfrontaAsync("TKN-BAD-01", 1, "nomina.user");
        delBad.IsSuccess.Should().BeTrue();
        delBad.Value.Should().Be("Se eliminó la carga de excel");

        // 2. Clean staged batch confirms cleanly
        var cleanStage = await service.StageImssConfrontaExcelAsync(new StageImssConfrontaExcelRequest(
            Token: "TKN-OK-02",
            FiscalYear: 2026,
            PeriodNumber: 2,
            PeriodKind: "BIMESTRE",
            LayoutType: 1,
            SourceFileName: "imss_bim2.xlsx",
            Rows: new List<StageImssConfrontaWorkerRowDto>
            {
                new("E-200", "98765432101", "Ana López", "LOAN920101XXX", 700m, 700m, false, null)
            },
            UploadedBy: "nomina.user"), companyId: 1);
        cleanStage.IsSuccess.Should().BeTrue();

        var confirmOk = await service.ConfirmStagedImssConfrontaAsync("TKN-OK-02", 1, "nomina.user");
        confirmOk.IsSuccess.Should().BeTrue();
        confirmOk.Value.Message.Should().Be("Se guardaron 1 registros para la confronta.");
    }

    [Fact]
    public async Task AbcCargaGenericaLayoutVariants_ValidateNamesColumnsAndTypedCells()
    {
        using var db = CreateDbContext(nameof(AbcCargaGenericaLayoutVariants_ValidateNamesColumnsAndTypedCells));
        var layout = new GenericLayoutMaster
        {
            CompanyId = 1,
            LayoutCode = "LAY-ING-01",
            Name = "Gastos Comprobados Ingresos",
            Category = "GASTOSCOMPROBADOS",
            TargetEntity = "OperationalExpenses",
            FileFormat = "XLSX",
            IsActive = true
        };
        db.GenericLayoutMasters.Add(layout);
        await db.SaveChangesAsync();

        db.GenericLayoutFieldMappings.AddRange(
            new GenericLayoutFieldMapping { CompanyId = 1, LayoutMasterId = layout.Id, ColumnIndex = 0, FieldName = "Fecha", DataType = "FECHA", IsRequired = true },
            new GenericLayoutFieldMapping { CompanyId = 1, LayoutMasterId = layout.Id, ColumnIndex = 1, FieldName = "Importe", DataType = "POSITIVO", IsRequired = true },
            new GenericLayoutFieldMapping { CompanyId = 1, LayoutMasterId = layout.Id, ColumnIndex = 2, FieldName = "Tipo", DataType = "TEXTO ENUM(DIESEL,CASETAS)", IsRequired = true });
        await db.SaveChangesAsync();

        var service = CreateFiscalService(db);
        var validator = new ExecuteGenericLayoutUploadRequestValidator();

        var emptyName = await service.ExecuteGenericLayoutUploadAsync(
            new ExecuteGenericLayoutUploadRequest(null, "", null, -1, new List<List<string?>> { new() { "a" } }, "u"), 1);
        emptyName.IsSuccess.Should().BeFalse();
        emptyName.Error.Should().Be("Nombre de Layout es requerido");
        (await validator.ValidateAsync(new ExecuteGenericLayoutUploadRequest(null, "", null, -1, new List<List<string?>>(), "u")))
            .Errors.Should().Contain(e => e.ErrorMessage == "Nombre de Layout es requerido");

        var missingLayout = await service.ExecuteGenericLayoutUploadAsync(
            new ExecuteGenericLayoutUploadRequest(null, "NO_EXISTE", null, -1, new List<List<string?>> { new() { "a" } }, "u"), 1);
        missingLayout.IsSuccess.Should().BeFalse();
        missingLayout.Error.Should().Be("El Layout mencionado no existe.");

        var colMismatch = await service.ExecuteGenericLayoutUploadAsync(
            new ExecuteGenericLayoutUploadRequest(null, null, "GASTOSCOMPROBADOS", -1, new List<List<string?>> { new() { "2026-11-10", "100" } }, "u"), 1);
        colMismatch.IsSuccess.Should().BeFalse();
        colMismatch.Error.Should().Contain("El archivo contiene 2 columnas, y deben ser solo 3");

        var badCells = await service.ExecuteGenericLayoutUploadAsync(
            new ExecuteGenericLayoutUploadRequest(null, null, "GASTOSCOMPROBADOS", -1, new List<List<string?>> { new() { "not-a-date", "-50", "INVALIDO" } }, "u"), 1);
        badCells.IsSuccess.Should().BeFalse();
        badCells.Error.Should().Contain("no es un tipo de dato fecha");
        badCells.Error.Should().Contain("no es un tipo de dato numerico positivo");
        badCells.Error.Should().Contain("no contiene un texto de la lista (DIESEL,CASETAS)");

        var okUpload = await service.ExecuteGenericLayoutUploadAsync(
            new ExecuteGenericLayoutUploadRequest(layout.Id, layout.Name, null, 1, new List<List<string?>> { new() { "2026-11-10", "1450.50", "CASETAS" } }, "u"), 1);
        okUpload.IsSuccess.Should().BeTrue();
        okUpload.Value.AcceptedRowsCount.Should().Be(1);
    }

    [Fact]
    public async Task AbcCargaListaPreciosProveedor_BulkImportsValidatedPriceListItems()
    {
        using var db = CreateDbContext(nameof(AbcCargaListaPreciosProveedor_BulkImportsValidatedPriceListItems));
        var service = CreateProcurementService(db);
        var validator = new BulkImportSupplierPriceListRequestValidator();

        var emptyItemsRes = await service.BulkImportSupplierPriceListAsync(new BulkImportSupplierPriceListRequest(
            null, 22, "Refacciones del Norte", "RDN950101ABC", DateTime.UtcNow, DateTime.UtcNow.AddMonths(6),
            "MXN", 5m, "Excel 2026", new List<BulkImportPriceListItemInputDto>(), "compras.u"), 1, "compras.u");
        emptyItemsRes.IsSuccess.Should().BeFalse();
        emptyItemsRes.Error.Should().Be("Ocurrio un error al cargar archivo, intente nuevamente por favor!");
        (await validator.ValidateAsync(new BulkImportSupplierPriceListRequest(
            null, 22, "Refacciones", "RDN950101ABC", null, DateTime.UtcNow.AddMonths(1), "MXN", 0m, null, new List<BulkImportPriceListItemInputDto>(), "u")))
            .IsValid.Should().BeFalse();

        var importOk = await service.BulkImportSupplierPriceListAsync(new BulkImportSupplierPriceListRequest(
            null, 22, "Refacciones del Norte", "RDN950101ABC", DateTime.UtcNow.Date, DateTime.UtcNow.Date.AddMonths(12),
            "MXN", 10m, "Convenio anual filtros",
            new List<BulkImportPriceListItemInputDto>
            {
                new(101, "FIL-101", "Filtro Aceite Fleetguard", "LF9009", 1000m, 10m),
                new(102, "BAL-202", "Juego Balatas Meritor", "KIT-88", 2500m, 5m)
            },
            "compras.u"), 1, "compras.u");

        importOk.IsSuccess.Should().BeTrue();
        importOk.Value.Message.Should().Be("¡Lista de Precios registrada correctamente!");
        importOk.Value.ItemsImportedCount.Should().Be(2);

        var itemsRes = await service.GetPriceListItemsAsync(1, importOk.Value.PriceListId);
        itemsRes.IsSuccess.Should().BeTrue();
        itemsRes.Value.Should().HaveCount(2);
        itemsRes.Value[0].AgreedNetPrice.Should().Be(900m); // 1000 - 10%
    }
}
