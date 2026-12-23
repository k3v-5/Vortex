using System;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.BillingAndSat.DTOs;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD0182ParityTests
{
    private static VortexDbContext CreateDb(string name)
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"{name}_{Guid.NewGuid()}")
            .Options;
        return new VortexDbContext(options);
    }

    private static PayrollCompensationService CreatePayrollService(VortexDbContext db) =>
        new(db, new Mock<ITenantPolicyProvider>().Object, NullLogger<PayrollCompensationService>.Instance);

    [Fact]
    public async Task AbcNominaUMA_ManagesUmaValuesAndValidatesDatesAndAmounts()
    {
        using var db = CreateDb("D0182_UMA");
        db.Companies.Add(new Company(1, "Vortex Logistics", "Vortex", "VLO200101AAA"));
        await db.SaveChangesAsync();

        var svc = CreatePayrollService(db);

        // Validation: invalid amount or date
        var invalidAmount = await svc.SaveUmaLegacyAsync(new SavePayrollUmaLegacyRequest(0, new DateTime(2026, 2, 1), 0m, 1, "admin"));
        invalidAmount.IsSuccess.Should().BeFalse();
        invalidAmount.ErrorCode.Should().Be("INVALID_UMA_DATA");

        var invalidDate = await svc.SaveUmaLegacyAsync(new SavePayrollUmaLegacyRequest(0, default, 108.57m, 1, "admin"));
        invalidDate.IsSuccess.Should().BeFalse();
        invalidDate.ErrorCode.Should().Be("INVALID_UMA_DATA");

        // Insert
        var saved = await svc.SaveUmaLegacyAsync(new SavePayrollUmaLegacyRequest(0, new DateTime(2026, 2, 1), 108.57m, 1, "fiscal.user"));
        saved.IsSuccess.Should().BeTrue();
        saved.Value!.Message.Should().Be("Se ha guardado el registro.");
        saved.Value.Valor.Should().Be(108.57m);

        // List
        var list = await svc.ListUmaLegacyAsync(1);
        list.IsSuccess.Should().BeTrue();
        list.Value.Should().HaveCount(1);
        list.Value[0].Valor.Should().Be(108.57m);

        // Get by ID
        var getRes = await svc.GetUmaByIdLegacyAsync(1, saved.Value.Id);
        getRes.IsSuccess.Should().BeTrue();
        getRes.Value!.Id.Should().Be(saved.Value.Id);

        // Update
        var updated = await svc.SaveUmaLegacyAsync(new SavePayrollUmaLegacyRequest(saved.Value.Id, new DateTime(2026, 2, 1), 113.14m, 1, "fiscal.user2"));
        updated.IsSuccess.Should().BeTrue();
        updated.Value!.Valor.Should().Be(113.14m);

        // Delete
        var delRes = await svc.DeleteUmaLegacyAsync(1, saved.Value.Id, "fiscal.user");
        delRes.IsSuccess.Should().BeTrue();
        delRes.Value.Should().Be("Se ha eliminado el registro.");
    }

    [Fact]
    public async Task AbcNominaUMIInfonavit_ManagesUmiValuesAndValidatesDatesAndAmounts()
    {
        using var db = CreateDb("D0182_UMI");
        db.Companies.Add(new Company(1, "Vortex Logistics", "Vortex", "VLO200101AAA"));
        await db.SaveChangesAsync();

        var svc = CreatePayrollService(db);

        // Validation: invalid amount or date
        var invalidAmount = await svc.SaveUmiInfonavitLegacyAsync(new SavePayrollUmiInfonavitLegacyRequest(0, new DateTime(2026, 1, 1), -1m, 1, "admin"));
        invalidAmount.IsSuccess.Should().BeFalse();
        invalidAmount.ErrorCode.Should().Be("INVALID_UMI_DATA");

        var invalidDate = await svc.SaveUmiInfonavitLegacyAsync(new SavePayrollUmiInfonavitLegacyRequest(0, default, 100.81m, 1, "admin"));
        invalidDate.IsSuccess.Should().BeFalse();
        invalidDate.ErrorCode.Should().Be("INVALID_UMI_DATA");

        // Insert
        var saved = await svc.SaveUmiInfonavitLegacyAsync(new SavePayrollUmiInfonavitLegacyRequest(0, new DateTime(2026, 1, 1), 100.81m, 1, "infonavit.user"));
        saved.IsSuccess.Should().BeTrue();
        saved.Value!.Message.Should().Be("Se ha guardado el registro.");
        saved.Value.Valor.Should().Be(100.81m);

        // List
        var list = await svc.ListUmiInfonavitLegacyAsync(1);
        list.IsSuccess.Should().BeTrue();
        list.Value.Should().HaveCount(1);
        list.Value[0].Valor.Should().Be(100.81m);

        // Get by ID
        var getRes = await svc.GetUmiInfonavitByIdLegacyAsync(1, saved.Value.Id);
        getRes.IsSuccess.Should().BeTrue();
        getRes.Value!.Id.Should().Be(saved.Value.Id);

        // Update
        var updated = await svc.SaveUmiInfonavitLegacyAsync(new SavePayrollUmiInfonavitLegacyRequest(saved.Value.Id, new DateTime(2026, 1, 1), 104.50m, 1, "infonavit.user2"));
        updated.IsSuccess.Should().BeTrue();
        updated.Value!.Valor.Should().Be(104.50m);

        // Delete
        var delRes = await svc.DeleteUmiInfonavitLegacyAsync(1, saved.Value.Id, "infonavit.user");
        delRes.IsSuccess.Should().BeTrue();
        delRes.Value.Should().Be("Se ha eliminado el registro.");
    }

    [Fact]
    public async Task AbcNominaTipoPeriodo_ManagesWorkingPeriodDefinitionsAndValidatesDays()
    {
        using var db = CreateDb("D0182_TipoPeriodo");
        db.Companies.Add(new Company(1, "Vortex Logistics", "Vortex", "VLO200101AAA"));
        await db.SaveChangesAsync();

        var svc = CreatePayrollService(db);

        // Validation: invalid name or days
        var invalidName = await svc.SavePeriodTypeCatalogLegacyAsync(new SavePayrollPeriodTypeCatalogLegacyRequest(
            0, "", new DateTime(2026, 1, 1), 7, 7, 7, 1, 5, 2, 1, "admin"));
        invalidName.IsSuccess.Should().BeFalse();
        invalidName.ErrorCode.Should().Be("INVALID_PERIOD_TYPE_DATA");

        var invalidDays = await svc.SavePeriodTypeCatalogLegacyAsync(new SavePayrollPeriodTypeCatalogLegacyRequest(
            0, "SEMANAL", new DateTime(2026, 1, 1), 0, 7, 7, 1, 5, 2, 1, "admin"));
        invalidDays.IsSuccess.Should().BeFalse();
        invalidDays.ErrorCode.Should().Be("INVALID_PERIOD_TYPE_DATA");

        // Insert
        var saved = await svc.SavePeriodTypeCatalogLegacyAsync(new SavePayrollPeriodTypeCatalogLegacyRequest(
            0, "SEMANAL OPERATIVO", new DateTime(2026, 1, 1), 7, 7, 7, 1, 5, 2, 1, "admin.user"));
        saved.IsSuccess.Should().BeTrue();
        saved.Value!.Message.Should().Be("Se ha guardado el registro.");
        saved.Value.Nombre.Should().Be("SEMANAL OPERATIVO");

        // List
        var list = await svc.ListPeriodTypeCatalogsLegacyAsync(1);
        list.IsSuccess.Should().BeTrue();
        list.Value.Should().HaveCount(1);
        list.Value[0].Diasperiodo.Should().Be(7);

        // Get by ID
        var getRes = await svc.GetPeriodTypeCatalogByIdLegacyAsync(1, saved.Value.Id);
        getRes.IsSuccess.Should().BeTrue();
        getRes.Value!.Id.Should().Be(saved.Value.Id);
        getRes.Value.Diaspago.Should().Be(7);

        // Delete
        var delRes = await svc.DeletePeriodTypeCatalogLegacyAsync(1, saved.Value.Id, "admin.user");
        delRes.IsSuccess.Should().BeTrue();
        delRes.Value.Should().Be("Se ha eliminado el registro.");
    }

    [Fact]
    public async Task AbcNominaTesoreríaPTU_HandlesPtuDispersalLayoutsAndReferences()
    {
        using var db = CreateDb("D0182_PTU");
        db.Companies.Add(new Company(1, "Vortex Logistics", "Vortex", "VLO200101AAA"));
        db.PayrollFiniquitoTreasuryDepositLegacyRecords.Add(new PayrollFiniquitoTreasuryDepositLegacyRecord
        {
            IdRecibo = 601, CompanyId = 1, Trabajador = "MIGUEL HIDALGO", IdBanco = 3, BancoNombre = "SANTANDER",
            ImporteNeto = 25000m, EsFiscal = true, EsFiniquito = true, Estatus = "PENDIENTE", CreatedBy = "test"
        });
        db.PayrollFiniquitoTreasuryDepositLegacyRecords.Add(new PayrollFiniquitoTreasuryDepositLegacyRecord
        {
            IdRecibo = 602, CompanyId = 1, Trabajador = "JOSEFA ORTIZ", IdBanco = 3, BancoNombre = "SANTANDER",
            ImporteNeto = 30000m, EsFiscal = true, EsFiniquito = true, Estatus = "PENDIENTE", CreatedBy = "test"
        });
        await db.SaveChangesAsync();

        var svc = CreatePayrollService(db);

        // Multiple PTU error (-4)
        var multiPtu = await svc.GenerateFiniquitoTreasuryDepositLayoutLegacyAsync(true, new GenerateFiniquitoTreasuryDepositLegacyRequest(
            1, 10, "03", 0, null, null, "admin", new[] { 601, 602 }));
        multiPtu.IsSuccess.Should().BeFalse();
        multiPtu.ErrorCode.Should().Be("-4");

        // Missing account error
        var missingAccount = await svc.GenerateFiniquitoTreasuryDepositLayoutLegacyAsync(true, new GenerateFiniquitoTreasuryDepositLegacyRequest(
            1, 0, "03", 0, null, null, "admin", new[] { 601 }));
        missingAccount.IsSuccess.Should().BeFalse();
        missingAccount.ErrorCode.Should().Be("MISSING_WITHDRAWAL_ACCOUNT");

        // Single PTU dispersal success
        var okGen = await svc.GenerateFiniquitoTreasuryDepositLayoutLegacyAsync(true, new GenerateFiniquitoTreasuryDepositLegacyRequest(
            1, 15, "03", 0, null, null, "admin", new[] { 601 }));
        okGen.IsSuccess.Should().BeTrue();
        okGen.Value!.AffectedCount.Should().Be(1);

        // Save reference
        var addRef = await svc.SaveFiniquitoTreasuryReferenceLegacyAsync(true, new SaveFiniquitoTreasuryReferenceLegacyRequest(
            1, 1, new DateTime(2026, 5, 20), "PTU-2026-REF01", "admin"));
        addRef.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task AbcNotaCargoAndNotaCredito_ManagesCommercialCreditAndDebitNotesWithDualAuth()
    {
        using var db = CreateDb("D0182_Notas");
        var policyMock = new Mock<IBillingAndSatPaymentPolicy>();
        policyMock.Setup(p => p.ComputeDigitalSeal(It.IsAny<string>(), It.IsAny<decimal>(), It.IsAny<string>(), It.IsAny<DateTime>()))
            .Returns("MOCK_SEAL_SHA256_HASH_12345");
        policyMock.Setup(p => p.RequiresDualAuthorizationForCreditNotes(It.IsAny<int>(), It.IsAny<decimal>()))
            .Returns<int, decimal>((cid, amount) => amount > 50000m);
        policyMock.Setup(p => p.DefaultSatRelationTypeForCreditNote(It.IsAny<int>()))
            .Returns("01");

        var tenantMock = new Mock<ITenantPolicyProvider>();
        tenantMock.Setup(t => t.GetPolicy<IBillingAndSatPaymentPolicy>(It.IsAny<int>()))
            .Returns(policyMock.Object);

        var billingSvc = new BillingAndSatPaymentService(db, tenantMock.Object, NullLogger<BillingAndSatPaymentService>.Instance);

        // Nota Cargo (Debit Note) - should receive ND prefix and Borrador status
        var debitCmd = new CreateCreditDebitNoteCommand(
            "NotaCargo", 100, "CLI800101AA1", "CLIENTE PRUEBA SA DE CV",
            "UUID-FAC-001", "FAC-001", "01", "MXN", 1.0m,
            10000m, 1600m, 0m, 11600m, "Ajuste cargo financiero");
        var debitRes = await billingSvc.CreateCreditDebitNoteAsync(1, debitCmd);
        debitRes.IsSuccess.Should().BeTrue();
        debitRes.Value!.Folio.Should().StartWith("ND-");
        debitRes.Value.Status.Should().Be("Borrador");
        debitRes.Value.DigitalSealSha256.Should().Be("MOCK_SEAL_SHA256_HASH_12345");

        // Nota Credito (Credit Note > 50000) - should receive NC prefix and PendienteAprobacionDual status
        var creditCmd = new CreateCreditDebitNoteCommand(
            "NotaCredito", 100, "CLI800101AA1", "CLIENTE PRUEBA SA DE CV",
            "UUID-FAC-002", "FAC-002", "01", "MXN", 1.0m,
            60000m, 9600m, 0m, 69600m, "Bonificacion comercial por volumen");
        var creditRes = await billingSvc.CreateCreditDebitNoteAsync(1, creditCmd);
        creditRes.IsSuccess.Should().BeTrue();
        creditRes.Value!.Folio.Should().StartWith("NC-");
        creditRes.Value.Status.Should().Be("PendienteAprobacionDual");

        // Stamp debit note
        var stampRes = await billingSvc.StampCreditDebitNoteAsync(1, debitRes.Value.Id);
        stampRes.IsSuccess.Should().BeTrue();
        stampRes.Value!.Status.Should().Be("Timbrada");
        stampRes.Value.PacUuid.Should().NotBeNullOrWhiteSpace();

        // Stamping again fails
        var stampAgain = await billingSvc.StampCreditDebitNoteAsync(1, debitRes.Value.Id);
        stampAgain.IsSuccess.Should().BeFalse();
        stampAgain.Error.Should().Contain("ya se encuentra timbrada");
    }
}
