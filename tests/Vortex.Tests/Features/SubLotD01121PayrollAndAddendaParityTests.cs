using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Payroll;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01121PayrollAndAddendaParityTests
{
    private const int CompanyOne = 1;
    private const int CompanyTwo = 2;

    private static VortexDbContext CreateDb(string name)
    {
        var opts = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"{name}_{Guid.NewGuid()}")
            .Options;
        return new VortexDbContext(opts);
    }

    private static async Task SeedCompaniesAsync(VortexDbContext db)
    {
        db.Companies.AddRange(
            new Company(CompanyOne, "Vortex Transportes Uno SA", "Vortex Uno", "VTU010101AAA", "V1"),
            new Company(CompanyTwo, "Vortex Transportes Dos SA", "Vortex Dos", "VTD020202BBB", "V2"));
        await db.SaveChangesAsync();
    }

    private static PayrollService CreatePayrollService(VortexDbContext db, int companyId = CompanyOne)
    {
        var tc = new TenantContext();
        tc.SetTenant(companyId, "qa.parity");
        return new PayrollService(
            db,
            Mock.Of<ITenantPolicyProvider>(),
            tc,
            Mock.Of<IValidator<CreatePayrollEnginePeriodRequest>>(),
            Mock.Of<IValidator<AuthorizePayrollEnginePeriodRequest>>(),
            Mock.Of<IValidator<CalculatePayrollEngineReceiptRequest>>(),
            Mock.Of<IValidator<CreatePayrollEnginePerceptionRequest>>(),
            Mock.Of<IValidator<CreatePayrollEngineDeductionRequest>>(),
            Mock.Of<IValidator<PayrollEngineGrossNetSimulationRequest>>());
    }

    private static CartaPorteAddendaService CreateCartaPorteService(VortexDbContext db) =>
        new(db, Mock.Of<ITenantPolicyProvider>());

    [Fact]
    public async Task ListaRayaCatalogsAndAccumulated_ShouldFilterBy14CriteriaAndSeparateStampedOnly()
    {
        await using var db = CreateDb(nameof(ListaRayaCatalogsAndAccumulated_ShouldFilterBy14CriteriaAndSeparateStampedOnly));
        await SeedCompaniesAsync(db);

        var pType = new PayrollPeriodTypeCatalogLegacyRecord { CompanyId = CompanyOne, Nombre = "SEMANAL", IsActive = true };
        var catalog = new PayrollCatalogLegacyRecord { CompanyId = CompanyOne, CatalogCode = "NOM-OP", Name = "Nómina Operadores", IsActive = true };
        var acctFiscal = new PayrollPaymentAccountLegacyRecord { CompanyId = CompanyOne, AccountCode = "CTA-F01", AccountName = "Cuenta Fiscal BBVA", BankName = "BBVA", AccountNumber = "0101", IsFiscalAccount = true, IsActive = true };
        var acctNoFiscal = new PayrollPaymentAccountLegacyRecord { CompanyId = CompanyOne, AccountCode = "CTA-NF1", AccountName = "Cuenta Sindicato", BankName = "BANORTE", AccountNumber = "0202", IsFiscalAccount = false, IsActive = true };
        db.PayrollPeriodTypeCatalogLegacyRecords.Add(pType);
        db.PayrollCatalogLegacyRecords.Add(catalog);
        db.PayrollPaymentAccountLegacyRecords.AddRange(acctFiscal, acctNoFiscal);
        await db.SaveChangesAsync();

        db.PayrollListaRayaAccumulatedRecords.AddRange(
            new PayrollListaRayaAccumulatedRecord
            {
                CompanyId = CompanyOne,
                PayrollCatalogId = catalog.Id,
                PayrollNumber = "LR-100",
                PeriodNumber = 12,
                PeriodTypeId = pType.Id,
                PeriodDate = new DateTime(2026, 7, 10, 0, 0, 0, DateTimeKind.Utc),
                OperatorName = "Carlos Mendoza",
                Rfc = "MECC850101AA1",
                Status = "TIMBRADO",
                IsFiscal = true,
                FiscalAccountCode = "CTA-F01",
                NonFiscalAccountCode = "CTA-NF1",
                IsStamped = true,
                StampUuid = "11111111-1111-1111-1111-111111111111",
                BaseSalaryAmount = 3200.50m,
                OtherPerceptionsAmount = 450.25m,
                TotalPerceptions = 3650.75m,
                TotalDeductions = 410.10m,
                NetPayAmount = 3240.65m
            },
            new PayrollListaRayaAccumulatedRecord
            {
                CompanyId = CompanyOne,
                PayrollCatalogId = catalog.Id,
                PayrollNumber = "LR-101",
                PeriodNumber = 13,
                PeriodTypeId = pType.Id,
                PeriodDate = new DateTime(2026, 7, 17, 0, 0, 0, DateTimeKind.Utc),
                OperatorName = "Luis Herrera",
                Rfc = "HELU900202BB2",
                Status = "PENDIENTE",
                IsFiscal = true,
                FiscalAccountCode = "CTA-F01",
                NonFiscalAccountCode = "CTA-NF1",
                IsStamped = false,
                StampUuid = null,
                BaseSalaryAmount = 2000m,
                OtherPerceptionsAmount = 100m,
                TotalPerceptions = 2100m,
                TotalDeductions = 200m,
                NetPayAmount = 1900m
            },
            new PayrollListaRayaAccumulatedRecord
            {
                CompanyId = CompanyTwo,
                PayrollNumber = "LR-999",
                PeriodNumber = 12,
                PeriodTypeId = pType.Id,
                OperatorName = "Otro Tenant",
                IsStamped = true,
                StampUuid = "99999999-9999-9999-9999-999999999999",
                NetPayAmount = 9999m
            });
        await db.SaveChangesAsync();

        var svc = CreatePayrollService(db);

        var catalogsRes = await svc.GetListaRayaCatalogsLegacyAsync(CompanyOne);
        catalogsRes.IsSuccess.Should().BeTrue();
        catalogsRes.Value!.Companies.Should().HaveCount(2);
        catalogsRes.Value.PayrollCatalogs.Should().ContainSingle(c => c.Code == "NOM-OP");
        catalogsRes.Value.PaymentAccounts.Should().HaveCount(2);

        var allFilter = new ListaRayaAccumulatedFilterRequest(
            CompanyOne,
            new DateTime(2026, 7, 1),
            new DateTime(2026, 7, 31),
            "LR-10",
            null,
            null,
            null,
            catalog.Id,
            1,
            "CTA-F01",
            "CTA-NF1",
            12,
            13,
            pType.Id);

        var fullReport = await svc.GetListaRayaAccumulatedReportLegacyAsync(allFilter, stampedOnly: false);
        fullReport.IsSuccess.Should().BeTrue();
        fullReport.Value!.TotalRecords.Should().Be(2);
        fullReport.Value.TotalNetPay.Should().Be(5140.65m);

        var stampedReport = await svc.GetListaRayaAccumulatedReportLegacyAsync(allFilter, stampedOnly: true);
        stampedReport.IsSuccess.Should().BeTrue();
        stampedReport.Value!.StampedOnly.Should().BeTrue();
        stampedReport.Value.TotalRecords.Should().Be(1);
        stampedReport.Value.Rows[0].OperatorName.Should().Be("Carlos Mendoza");
        stampedReport.Value.TotalPerceptions.Should().Be(3650.75m);
        stampedReport.Value.TotalNetPayFormatted.Should().Be(3240.65m.ToString("C2", CultureInfo.GetCultureInfo("es-MX")));
    }

    [Fact]
    public async Task MassiveAddendas_ShouldValidateLayoutColumnsCellTypesDuplicatesClientAndInterfactura()
    {
        await using var db = CreateDb(nameof(MassiveAddendas_ShouldValidateLayoutColumnsCellTypesDuplicatesClientAndInterfactura));
        await SeedCompaniesAsync(db);

        var template = new MassiveAddendaTemplateConfig
        {
            CompanyId = CompanyOne,
            AddendaCode = "INTERFACTURA",
            AddendaName = "Interfactura Corporativo",
            TemplateFileName = "LayoutInterfactura",
            IsInterfactura = true,
            IsDefault = true,
            IsActive = true
        };
        db.MassiveAddendaTemplateConfigs.Add(template);
        await db.SaveChangesAsync();

        db.MassiveAddendaColumnRules.AddRange(
            new MassiveAddendaColumnRule { CompanyId = CompanyOne, TemplateConfigId = template.Id, ColumnLetter = "A", ColumnHeader = "MONEDA", DataTypeRule = "TEXTO ENUM(MXN,USD)", IsRequired = true, ColumnOrder = 1 },
            new MassiveAddendaColumnRule { CompanyId = CompanyOne, TemplateConfigId = template.Id, ColumnLetter = "B", ColumnHeader = "PARTIDA", DataTypeRule = "ENTERO POSITIVO", IsRequired = true, ColumnOrder = 2 },
            new MassiveAddendaColumnRule { CompanyId = CompanyOne, TemplateConfigId = template.Id, ColumnLetter = "C", ColumnHeader = "AJUSTE", DataTypeRule = "NEGATIVO", IsRequired = false, ColumnOrder = 3 },
            new MassiveAddendaColumnRule { CompanyId = CompanyOne, TemplateConfigId = template.Id, ColumnLetter = "D", ColumnHeader = "FECHA", DataTypeRule = "FECHA", IsRequired = true, ColumnOrder = 4 });

        var uuid1 = "AAAAAAAA-1111-2222-3333-444444444444";
        var uuidOtherClient = "BBBBBBBB-1111-2222-3333-444444444444";

        var inv1 = new Invoice("F-100", "A", CompanyOne, 55, "CLI550101XX1", "Cliente Uno SA", "601", "64000", "G03");
        inv1.MarkAsStamped(uuid1, DateTime.UtcNow, "000010000005", "sello", "sat", "cad", "qr", "<xml/>");
        var inv2 = new Invoice("F-101", "A", CompanyOne, 88, "CLI880101YY2", "Cliente Dos SA", "601", "64000", "G03");
        inv2.MarkAsStamped(uuidOtherClient, DateTime.UtcNow, "000010000005", "sello", "sat", "cad", "qr", "<xml/>");
        db.Invoices.AddRange(inv1, inv2);
        await db.SaveChangesAsync();

        var svc = CreateCartaPorteService(db);

        var meta = await svc.GetMassiveAddendaTemplateMetadataLegacyAsync(CompanyOne, template.Id);
        meta.IsSuccess.Should().BeTrue();
        meta.Value!.DownloadPath.Should().Be("~/Layouts/LayoutInterfactura.xlsx");
        meta.Value.ShowInterfacturaPendingReport.Should().BeTrue();
        meta.Value.ColumnRules.Should().HaveCount(4);

        var wrongColCount = await svc.ProcessMassiveAddendaUploadLegacyAsync(
            CompanyOne,
            new ProcessMassiveAddendaUploadRequest(CompanyOne, template.Id, 55, 2, "qa.user",
                [new MassiveAddendaUploadRowRequest(uuid1, new Dictionary<string, string?> { ["A"] = "MXN" })]),
            "qa.user");
        wrongColCount.IsSuccess.Should().BeFalse();
        wrongColCount.Error.Should().Contain("contiene 2 columnas, y deben ser solo 4");

        var invalidCell = await svc.ProcessMassiveAddendaUploadLegacyAsync(
            CompanyOne,
            new ProcessMassiveAddendaUploadRequest(CompanyOne, template.Id, 55, 4, "qa.user",
                [new MassiveAddendaUploadRowRequest(uuid1, new Dictionary<string, string?>
                {
                    ["A"] = "EUR",
                    ["B"] = "-5",
                    ["C"] = "12.50",
                    ["D"] = "no-fecha"
                })]),
            "qa.user");
        invalidCell.IsSuccess.Should().BeFalse();
        invalidCell.Error.Should().Contain("El Archivo que intenta cargar contiene datos de formato incorrectos");

        var validCells = new Dictionary<string, string?>
        {
            ["A"] = "MXN",
            ["B"] = "10",
            ["C"] = "-5.25",
            ["D"] = "2026-07-15"
        };

        var dupRes = await svc.ProcessMassiveAddendaUploadLegacyAsync(
            CompanyOne,
            new ProcessMassiveAddendaUploadRequest(CompanyOne, template.Id, 55, 4, "qa.user",
                [new MassiveAddendaUploadRowRequest(uuid1, validCells), new MassiveAddendaUploadRowRequest(uuid1, validCells)]),
            "qa.user");
        dupRes.IsSuccess.Should().BeFalse();
        dupRes.Error.Should().Contain("existe mas de una vez en el documento cargado");

        var wrongClientRes = await svc.ProcessMassiveAddendaUploadLegacyAsync(
            CompanyOne,
            new ProcessMassiveAddendaUploadRequest(CompanyOne, template.Id, 55, 4, "qa.user",
                [new MassiveAddendaUploadRowRequest(uuidOtherClient, validCells)]),
            "qa.user");
        wrongClientRes.IsSuccess.Should().BeFalse();
        wrongClientRes.Error.Should().Contain("no pertenece al cliente seleccionado");

        var okRes = await svc.ProcessMassiveAddendaUploadLegacyAsync(
            CompanyOne,
            new ProcessMassiveAddendaUploadRequest(CompanyOne, template.Id, 55, 4, "qa.user",
                [new MassiveAddendaUploadRowRequest(uuid1, validCells, "10", "UN-NORTE", "CR-501", "OC-9001")]),
            "qa.user");
        okRes.IsSuccess.Should().BeTrue();
        okRes.Value!.Message.Should().Be("Actualizado Correctamente");
        okRes.Value.AppliedRows.Should().Be(1);

        db.MassiveAddendaBatchLineRecords.Add(new MassiveAddendaBatchLineRecord
        {
            CompanyId = CompanyOne,
            ClientId = 55,
            FiscalUuid = "CCCCCCCC-1111-2222-3333-444444444444",
            Series = "B",
            Folio = "999",
            LineItemCode = "20",
            BusinessUnit = "UN-SUR",
            ContraRecibo = "CR-888",
            PurchaseOrder = "OC-777",
            ValidationStatus = "PENDIENTE"
        });
        await db.SaveChangesAsync();

        var pendingRes = await svc.ListInterfacturaPendingInvoicesLegacyAsync(CompanyOne, 55);
        pendingRes.IsSuccess.Should().BeTrue();
        pendingRes.Value.Should().ContainSingle(p => p.Folio == "999" && p.ContraRecibo == "CR-888" && p.OrdenDeCompra == "OC-777");
    }
}
