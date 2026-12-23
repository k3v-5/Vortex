using System;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD0181ParityTests
{
    private static VortexDbContext CreateDb(string name)
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"{name}_{Guid.NewGuid()}")
            .Options;
        return new VortexDbContext(options);
    }

    private static PayrollCompensationService CreateService(VortexDbContext db) =>
        new(db, new Mock<ITenantPolicyProvider>().Object, NullLogger<PayrollCompensationService>.Instance);

    [Fact]
    public async Task AbcNominaTablaISR_ManagesBracketsAndValidatesUserModification()
    {
        using var db = CreateDb("D0181_ISR");
        db.Companies.Add(new Company(1, "Vortex Logistics", "Vortex", "VLO200101AAA"));
        await db.SaveChangesAsync();

        var svc = CreateService(db);

        // Validation: missing periodicity
        var invalid = await svc.SaveIsrBracketLegacyAsync(new SavePayrollTaxIsrBracketLegacyRequest(
            0, new DateTime(2026, 1, 1), "", 1000m, 50m, 10m, 1, "admin"));
        invalid.IsSuccess.Should().BeFalse();
        invalid.ErrorCode.Should().Be("INVALID_ISR_DATA");

        // Insert
        var saved = await svc.SaveIsrBracketLegacyAsync(new SavePayrollTaxIsrBracketLegacyRequest(
            0, new DateTime(2026, 1, 1), "MENSUAL", 10000m, 700m, 16m, 1, "fiscal.user"));
        saved.IsSuccess.Should().BeTrue();
        saved.Value!.Message.Should().Be("Se ha guardado el registro.");
        saved.Value.LimiteInferior.Should().Be(10000m);

        // List & Select
        var list = await svc.ListIsrBracketsLegacyAsync(1, "MENSUAL");
        list.IsSuccess.Should().BeTrue();
        list.Value.Should().HaveCount(1);

        var getRes = await svc.GetIsrBracketByIdLegacyAsync(1, saved.Value.Id);
        getRes.IsSuccess.Should().BeTrue();
        getRes.Value!.CuotaFija.Should().Be(700m);

        // User modify validation (stp_UsuarioModificaISR_Select)
        var canAdmin = await svc.CanUserModifyIsrLegacyAsync(1, "admin.user");
        canAdmin.Value.Should().BeTrue();
        var canRegular = await svc.CanUserModifyIsrLegacyAsync(1, "regular.driver");
        canRegular.Value.Should().BeFalse();

        // Delete
        var del = await svc.DeleteIsrBracketLegacyAsync(1, saved.Value.Id, "admin.user");
        del.IsSuccess.Should().BeTrue();
        del.Value.Should().Be("Se ha eliminado el registro.");
    }

    [Fact]
    public async Task AbcNominaTablaSubsidioEmpleo_ManagesSubsidyTiersAndEnforcesValidation()
    {
        using var db = CreateDb("D0181_SUBSIDY");
        db.Companies.Add(new Company(1, "Vortex Logistics", "Vortex", "VLO200101AAA"));
        await db.SaveChangesAsync();

        var svc = CreateService(db);

        // Validation
        var invalid = await svc.SaveEmploymentSubsidyLegacyAsync(new SavePayrollEmploymentSubsidyBracketLegacyRequest(
            0, default, "MENSUAL", 5000m, 390.12m, 1, "admin"));
        invalid.IsSuccess.Should().BeFalse();
        invalid.ErrorCode.Should().Be("INVALID_SUBSIDY_DATA");

        // Insert
        var saved = await svc.SaveEmploymentSubsidyLegacyAsync(new SavePayrollEmploymentSubsidyBracketLegacyRequest(
            0, new DateTime(2026, 1, 1), "MENSUAL", 5000m, 390.12m, 1, "admin"));
        saved.IsSuccess.Should().BeTrue();
        saved.Value!.Message.Should().Be("Se ha guardado el registro.");
        saved.Value.Subsidio.Should().Be(390.12m);

        // List
        var list = await svc.ListEmploymentSubsidiesLegacyAsync(1, "MENSUAL");
        list.IsSuccess.Should().BeTrue();
        list.Value.Should().HaveCount(1);

        // Get by ID
        var getRes = await svc.GetEmploymentSubsidyByIdLegacyAsync(1, saved.Value.Id);
        getRes.IsSuccess.Should().BeTrue();
        getRes.Value!.Subsidio.Should().Be(390.12m);

        // Delete
        var del = await svc.DeleteEmploymentSubsidyLegacyAsync(1, saved.Value.Id, "admin");
        del.IsSuccess.Should().BeTrue();
        del.Value.Should().Be("Se ha eliminado el registro.");

        var afterDel = await svc.ListEmploymentSubsidiesLegacyAsync(1, "MENSUAL");
        afterDel.Value.Should().BeEmpty();
    }

    [Fact]
    public async Task AbcNominaTesoreriaFiscalAndNoFiscal_ManagesGeneralTreasuryDepositsAndAlerts()
    {
        using var db = CreateDb("D0181_TREASURY_GEN");
        db.Companies.Add(new Company(1, "Vortex Logistics", "Vortex", "VLO200101AAA"));
        db.PayrollFiniquitoTreasuryDepositLegacyRecords.Add(new PayrollFiniquitoTreasuryDepositLegacyRecord
        {
            IdRecibo = 901, CompanyId = 1, Trabajador = "MARIO RUIZ", IdBanco = 5, BancoNombre = "BAJIO",
            ImporteNeto = 4500m, EsFiscal = true, Estatus = "PENDIENTE", CreatedBy = "test"
        });
        db.PayrollFiniquitoTreasuryDepositLegacyRecords.Add(new PayrollFiniquitoTreasuryDepositLegacyRecord
        {
            IdRecibo = 902, CompanyId = 1, Trabajador = "CARLOS VERA", IdBanco = 2, BancoNombre = "BBVA",
            ImporteNeto = 3200m, EsFiscal = false, Estatus = "PENDIENTE", CreatedBy = "test"
        });
        await db.SaveChangesAsync();

        var svc = CreateService(db);

        // Alert
        var alertFiscal = await svc.GetGeneralTreasuryAlertLegacyAsync(true, 1);
        alertFiscal.IsSuccess.Should().BeTrue();
        alertFiscal.Value!.Alerta.Should().Contain("1 pago(s) pendiente(s)");

        // List Fiscal
        var listFiscal = await svc.ListGeneralTreasuryReceiptsLegacyAsync(true, new GeneralTreasuryFilterLegacyDto(1));
        listFiscal.IsSuccess.Should().BeTrue();
        listFiscal.Value.Should().HaveCount(1);
        listFiscal.Value![0].Trabajador.Should().Be("MARIO RUIZ");

        // Bajio consecutive requirement
        var bajioInvalid = await svc.GenerateGeneralTreasuryDepositLegacyAsync(true, new GenerateGeneralTreasuryDepositLegacyRequest(
            1, 10, new[] { 901 }, 0, "admin"));
        bajioInvalid.IsSuccess.Should().BeFalse();
        bajioInvalid.ErrorCode.Should().Be("-5");

        // Valid deposit generation with consecutive
        var gen = await svc.GenerateGeneralTreasuryDepositLegacyAsync(true, new GenerateGeneralTreasuryDepositLegacyRequest(
            1, 10, new[] { 901 }, 1001, "admin"));
        gen.IsSuccess.Should().BeTrue();
        gen.Value.Should().HaveCount(1);
    }

    [Fact]
    public async Task AbcNominaTesoreriaNoFiscalCXP_ValidatesReceiptSelectionAndGeneratesCxp()
    {
        using var db = CreateDb("D0181_CXP");
        db.Companies.Add(new Company(1, "Vortex Logistics", "Vortex", "VLO200101AAA"));
        db.PayrollFiniquitoTreasuryDepositLegacyRecords.Add(new PayrollFiniquitoTreasuryDepositLegacyRecord
        {
            IdRecibo = 801, CompanyId = 1, Trabajador = "JUAN LOPEZ", IdBanco = 2, BancoNombre = "BBVA",
            ImporteNeto = 5000m, EsFiscal = false, Estatus = "PENDIENTE", CreatedBy = "test"
        });
        await db.SaveChangesAsync();

        var svc = CreateService(db);

        // Missing receipts
        var empty = await svc.GenerateNoFiscalCxpLegacyAsync(new GenerateNoFiscalCxpLegacyRequest(
            1, DateTime.Today, 101, 16m, 50m, Array.Empty<int>(), "cxp.admin"));
        empty.IsSuccess.Should().BeFalse();
        empty.ErrorCode.Should().Be("NO_RECEIPTS");

        // Missing header fields
        var missingData = await svc.GenerateNoFiscalCxpLegacyAsync(new GenerateNoFiscalCxpLegacyRequest(
            1, default, 0, 16m, 50m, new[] { 801 }, "cxp.admin"));
        missingData.IsSuccess.Should().BeFalse();
        missingData.ErrorCode.Should().Be("INVALID_CXP_DATA");

        // Success
        var result = await svc.GenerateNoFiscalCxpLegacyAsync(new GenerateNoFiscalCxpLegacyRequest(
            1, new DateTime(2026, 6, 1), 101, 16m, 50m, new[] { 801 }, "cxp.admin"));
        result.IsSuccess.Should().BeTrue();
        result.Value!.Message.Should().Be("Se generó la CXP correctamente");
        result.Value.IdCxp.Should().BeGreaterThan(0);
    }

    [Fact]
    public async Task AbcNominaTesoreríaFiniquito_EnforcesSingleFiniquitoAndWithdrawalAccount()
    {
        using var db = CreateDb("D0181_FINIQUITO");
        db.Companies.Add(new Company(1, "Vortex Logistics", "Vortex", "VLO200101AAA"));
        db.PayrollFiniquitoTreasuryDepositLegacyRecords.Add(new PayrollFiniquitoTreasuryDepositLegacyRecord
        {
            IdRecibo = 501, CompanyId = 1, Trabajador = "JOSE PEREZ", IdBanco = 2, BancoNombre = "BBVA",
            ImporteNeto = 12000m, EsFiscal = true, EsFiniquito = true, Estatus = "PENDIENTE", CreatedBy = "test"
        });
        db.PayrollFiniquitoTreasuryDepositLegacyRecords.Add(new PayrollFiniquitoTreasuryDepositLegacyRecord
        {
            IdRecibo = 502, CompanyId = 1, Trabajador = "PEDRO SANCHEZ", IdBanco = 2, BancoNombre = "BBVA",
            ImporteNeto = 15000m, EsFiscal = true, EsFiniquito = true, Estatus = "PENDIENTE", CreatedBy = "test"
        });
        await db.SaveChangesAsync();

        var svc = CreateService(db);

        // Multiple finiquitos error (-4)
        var multiFin = await svc.GenerateFiniquitoTreasuryDepositLayoutLegacyAsync(true, new GenerateFiniquitoTreasuryDepositLegacyRequest(
            1, 10, "03", 0, null, null, "admin", new[] { 501, 502 }));
        multiFin.IsSuccess.Should().BeFalse();
        multiFin.ErrorCode.Should().Be("-4");

        // Single finiquito with missing withdrawal account
        var missingAccount = await svc.GenerateFiniquitoTreasuryDepositLayoutLegacyAsync(true, new GenerateFiniquitoTreasuryDepositLegacyRequest(
            1, 0, "03", 0, null, null, "admin", new[] { 501 }));
        missingAccount.IsSuccess.Should().BeFalse();
        missingAccount.ErrorCode.Should().Be("MISSING_WITHDRAWAL_ACCOUNT");

        // Success single finiquito layout
        var okGen = await svc.GenerateFiniquitoTreasuryDepositLayoutLegacyAsync(true, new GenerateFiniquitoTreasuryDepositLegacyRequest(
            1, 10, "03", 0, null, null, "admin", new[] { 501 }));
        okGen.IsSuccess.Should().BeTrue();
        okGen.Value!.AffectedCount.Should().Be(1);

        // Add reference
        var addRef = await svc.SaveFiniquitoTreasuryReferenceLegacyAsync(true, new SaveFiniquitoTreasuryReferenceLegacyRequest(
            1, 1, new DateTime(2026, 6, 1), "REF-2026-001", "admin"));
        addRef.IsSuccess.Should().BeTrue();

        // Regenerate policy
        var regen = await svc.RegenerateFiniquitoTreasuryPolicyLegacyAsync(1, 1, "admin");
        regen.IsSuccess.Should().BeTrue();
        regen.Value.Should().BeGreaterThan(0);
    }
}
