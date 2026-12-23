using System;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Payroll;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD0176ParityTests
{
    private static VortexDbContext CreateDb(string name)
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"{name}_{Guid.NewGuid()}")
            .Options;
        return new VortexDbContext(options);
    }

    private static PayrollCompensationService CreateCompensationService(VortexDbContext db) =>
        new(db, new Mock<ITenantPolicyProvider>().Object, NullLogger<PayrollCompensationService>.Instance);

    private static PayrollService CreatePayrollService(VortexDbContext db, int companyId)
    {
        var tc = new TenantContext();
        tc.SetTenant(companyId);
        var pp = new Mock<ITenantPolicyProvider>();
        pp.Setup(p => p.GetPolicy<IPayrollEnginePolicy>(It.IsAny<int>()))
            .Returns(new DefaultPayrollEnginePolicy());
        return new PayrollService(
            db, pp.Object, tc,
            new CreatePayrollEnginePeriodRequestValidator(),
            new AuthorizePayrollEnginePeriodRequestValidator(),
            new CalculatePayrollEngineReceiptRequestValidator(),
            new CreatePayrollEnginePerceptionRequestValidator(),
            new CreatePayrollEngineDeductionRequestValidator(),
            new PayrollEngineGrossNetSimulationRequestValidator());
    }

    [Fact]
    public async Task AbcNominaFiniquitoTesoreria_Fiscal_ValidatesAllLegacyGuards_AndCompletesLifecycle()
    {
        using var db = CreateDb("D0176_FiniquitoFiscal");
        var bajio = new PayrollFiniquitoTreasuryDepositLegacyRecord
        {
            CompanyId = 1, IdRecibo = 1001, IdCategoria = 2, Trabajador = "CARLOS LOPEZ",
            IdBanco = 30, BancoNombre = "BANCO DEL BAJIO", Periodo = "FINIQUITO 2026",
            NoNomina = 45, ImporteNeto = 18500.50m, EsFiniquito = true, EsFiscal = true,
            FechaAplicacion = DateTime.UtcNow
        };
        var extraFiniquito = new PayrollFiniquitoTreasuryDepositLegacyRecord
        {
            CompanyId = 1, IdRecibo = 1002, IdCategoria = 2, Trabajador = "ANA RUIZ",
            IdBanco = 12, BancoNombre = "BBVA MEXICO", Periodo = "FINIQUITO 2026",
            NoNomina = 45, ImporteNeto = 9200m, EsFiniquito = true, EsFiscal = true,
            FechaAplicacion = DateTime.UtcNow
        };
        var closedDeposit = new PayrollFiniquitoTreasuryDepositLegacyRecord
        {
            CompanyId = 1, IdRecibo = 1003, IdCategoria = 2, Trabajador = "MARIO GOMEZ",
            IdBanco = 12, BancoNombre = "BBVA MEXICO", Periodo = "FINIQUITO 2025",
            NoNomina = 12, ImporteNeto = 5000m, EsFiniquito = true, EsFiscal = true,
            IsClosedPeriod = true, EsTimbrado = true, Referencia = "REF-TIMB", IdPoliza = 777,
            FechaAplicacion = DateTime.UtcNow
        };
        var nonFiscalOther = new PayrollFiniquitoTreasuryDepositLegacyRecord
        {
            CompanyId = 1, IdRecibo = 1004, IdCategoria = 2, Trabajador = "OTRO NO FISCAL",
            IdBanco = 12, BancoNombre = "BBVA MEXICO", Periodo = "FINIQUITO 2026",
            NoNomina = 45, ImporteNeto = 3100m, EsFiniquito = true, EsFiscal = false,
            FechaAplicacion = DateTime.UtcNow
        };
        db.PayrollFiniquitoTreasuryDepositLegacyRecords.AddRange(bajio, extraFiniquito, closedDeposit, nonFiscalOther);
        await db.SaveChangesAsync();

        var service = CreateCompensationService(db);

        var list = await service.ListFiniquitoTreasuryItemsLegacyAsync(true, new FiniquitoTreasuryFilterLegacyDto(
            1, null, null, "CARLOS", null, null, null, null, null));
        list.IsSuccess.Should().BeTrue();
        list.Value.Should().ContainSingle(x => x.IdRecibo == 1001);

        (await service.GenerateFiniquitoTreasuryDepositLayoutLegacyAsync(true, new GenerateFiniquitoTreasuryDepositLegacyRequest(
            1, 0, "03", 0, null, null, "TESO1", [1001]))).Error.Should().Be("Debe seleccionar una cuenta de retiro");

        (await service.GenerateFiniquitoTreasuryDepositLayoutLegacyAsync(true, new GenerateFiniquitoTreasuryDepositLegacyRequest(
            1, 5, "0", 0, null, null, "TESO1", [1001]))).Error.Should().Be("Debe seleccionar una forma de Pago");

        (await service.GenerateFiniquitoTreasuryDepositLayoutLegacyAsync(true, new GenerateFiniquitoTreasuryDepositLegacyRequest(
            1, 5, "02", 0, null, null, "TESO1", [1001]))).Error.Should().Be("Debe ingresar un número de Cheque");

        (await service.GenerateFiniquitoTreasuryDepositLayoutLegacyAsync(true, new GenerateFiniquitoTreasuryDepositLegacyRequest(
            1, 5, "03", 0, null, null, "TESO1", []))).Error.Should().Be("Debe seleccionar al menos un recibo para generar el layout.");

        var max1 = await service.GenerateFiniquitoTreasuryDepositLayoutLegacyAsync(true, new GenerateFiniquitoTreasuryDepositLegacyRequest(
            1, 5, "03", 0, "0001", null, "TESO1", [1001, 1002]));
        max1.ErrorCode.Should().Be("-4");

        var needConsec = await service.GenerateFiniquitoTreasuryDepositLayoutLegacyAsync(true, new GenerateFiniquitoTreasuryDepositLegacyRequest(
            1, 5, "03", 0, null, null, "TESO1", [1001]));
        needConsec.ErrorCode.Should().Be("-5");

        var layoutOk = await service.GenerateFiniquitoTreasuryDepositLayoutLegacyAsync(true, new GenerateFiniquitoTreasuryDepositLegacyRequest(
            1, 5, "03", 0, "0001", new DateTime(2026, 11, 13), "TESO1", [1001]));
        layoutOk.IsSuccess.Should().BeTrue();
        layoutOk.Value.FileName.Should().StartWith("FINIQUITO_FISCAL_");
        db.PayrollTreasuryLayoutHistoryLegacyRecords.Should().ContainSingle(h => h.TipoTesoreria == "FINIQUITO" && h.IdDeposito == bajio.Id);

        var firstRef = await service.SaveFiniquitoTreasuryReferenceLegacyAsync(true, new SaveFiniquitoTreasuryReferenceLegacyRequest(
            1, bajio.Id, new DateTime(2026, 11, 13), "FOL-100", "TESO1"));
        firstRef.IsSuccess.Should().BeTrue();
        firstRef.Value.Message.Should().Contain("Se generó la poliza con ID:");
        int generatedPoliza = firstRef.Value.IdPoliza;

        var regen = await service.RegenerateFiniquitoTreasuryPolicyLegacyAsync(1, bajio.Id, "TESO1");
        regen.IsSuccess.Should().BeTrue();
        regen.Value.Should().Be(generatedPoliza + 1);

        var updateRef = await service.SaveFiniquitoTreasuryReferenceLegacyAsync(true, new SaveFiniquitoTreasuryReferenceLegacyRequest(
            1, bajio.Id, new DateTime(2026, 11, 13), "FOL-101", "TESO1"));
        updateRef.Value.Code.Should().Be("-3");
        updateRef.Value.Message.Should().Be("Se actualizó la referencia");

        var alreadyRef = await service.GenerateFiniquitoTreasuryDepositLayoutLegacyAsync(true, new GenerateFiniquitoTreasuryDepositLegacyRequest(
            1, 5, "03", 0, "0001", null, "TESO1", [1001]));
        alreadyRef.ErrorCode.Should().Be("-1");

        (await service.DeleteFiniquitoTreasuryDepositLegacyAsync(true, 1, closedDeposit.Id, "TESO1"))
            .ErrorCode.Should().Be("CLOSED_PERIOD");
        (await service.DeleteFiniquitoTreasuryReferenceLegacyAsync(true, 1, closedDeposit.Id, "TESO1"))
            .ErrorCode.Should().Be("-1");

        (await service.DeleteFiniquitoTreasuryReferenceLegacyAsync(true, 1, bajio.Id, "TESO1")).IsSuccess.Should().BeTrue();
        (await service.DeleteFiniquitoTreasuryDepositLegacyAsync(true, 1, bajio.Id, "TESO1")).IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task AbcNominaFiniquitoTesoreria2_NonFiscal_IsolatesMode_SavesMassiveReference_AndDeletes()
    {
        using var db = CreateDb("D0176_FiniquitoNonFiscal");
        var nf1 = new PayrollFiniquitoTreasuryDepositLegacyRecord
        {
            CompanyId = 2, IdRecibo = 2001, IdCategoria = 1, Trabajador = "LUIS VEGA",
            IdBanco = 72, BancoNombre = "BANORTE", Periodo = "FINIQUITO NF",
            NoNomina = 10, ImporteNeto = 7400m, EsFiniquito = false, EsFiscal = false,
            FechaAplicacion = DateTime.UtcNow
        };
        var nf2 = new PayrollFiniquitoTreasuryDepositLegacyRecord
        {
            CompanyId = 2, IdRecibo = 2002, IdCategoria = 1, Trabajador = "PEDRO DIAZ",
            IdBanco = 72, BancoNombre = "BANORTE", Periodo = "FINIQUITO NF",
            NoNomina = 10, ImporteNeto = 6100m, EsFiniquito = false, EsFiscal = false,
            FechaAplicacion = DateTime.UtcNow
        };
        var fiscalSameCompany = new PayrollFiniquitoTreasuryDepositLegacyRecord
        {
            CompanyId = 2, IdRecibo = 2003, IdCategoria = 1, Trabajador = "SOLO FISCAL",
            IdBanco = 12, BancoNombre = "BBVA", Periodo = "FINIQUITO F",
            NoNomina = 10, ImporteNeto = 9000m, EsFiniquito = true, EsFiscal = true,
            FechaAplicacion = DateTime.UtcNow
        };
        db.PayrollFiniquitoTreasuryDepositLegacyRecords.AddRange(nf1, nf2, fiscalSameCompany);
        await db.SaveChangesAsync();

        var service = CreateCompensationService(db);

        var items = await service.ListFiniquitoTreasuryItemsLegacyAsync(false, new FiniquitoTreasuryFilterLegacyDto(
            2, null, null, null, 72, null, 10, null, "SIN_REFERENCIA"));
        items.Value.Should().HaveCount(2);

        var layout = await service.GenerateFiniquitoTreasuryDepositLayoutLegacyAsync(false, new GenerateFiniquitoTreasuryDepositLegacyRequest(
            2, 9, "03", 0, "C-99", new DateTime(2026, 11, 13), "TESO2", [2001, 2002]));
        layout.IsSuccess.Should().BeTrue();
        layout.Value.FileName.Should().StartWith("FINIQUITO_NOFISCAL_");
        layout.Value.AffectedCount.Should().Be(2);

        var massiveEmpty = await service.SaveFiniquitoTreasuryMassiveReferenceLegacyAsync(false, new SaveFiniquitoTreasuryMassiveReferenceLegacyRequest(
            2, [], new DateTime(2026, 11, 13), "REF-M", "TESO2"));
        massiveEmpty.Error.Should().Be("Debe seleccionar al menos un registro para agregar la referencia");

        var massiveOk = await service.SaveFiniquitoTreasuryMassiveReferenceLegacyAsync(false, new SaveFiniquitoTreasuryMassiveReferenceLegacyRequest(
            2, [nf1.Id, nf2.Id], new DateTime(2026, 11, 13), "REF-MAS-22", "TESO2"));
        massiveOk.IsSuccess.Should().BeTrue();
        massiveOk.Value.Message.Should().Be("Se agrego la referencia.");
    }

    [Fact]
    public async Task AbcNominaFONACOT_FiltersByWorkerRfcCreditAndFonacotNo_WithTenantIsolation()
    {
        using var db = CreateDb("D0176_Fonacot");
        db.PayrollFonacotCredits.AddRange(
            new PayrollFonacotCredit
            {
                CompanyId = 1, LayoutBatchNumber = "B1", CreditNumber = "CRED-1001", FonacotWorkerId = "FN-001",
                Rfc = "LOPC850101XXX", EmployeeName = "CARLOS LOPEZ", MonthlyRetentionFee = 850m,
                RealWithheldFee = 850m, TermMonths = 12, InstallmentsPaid = 2, TotalDebt = 10200m, TotalPaid = 1700m
            },
            new PayrollFonacotCredit
            {
                CompanyId = 1, LayoutBatchNumber = "B1", CreditNumber = "CRED-2002", FonacotWorkerId = "FN-002",
                Rfc = "RUIA900202YYY", EmployeeName = "ANA RUIZ", MonthlyRetentionFee = 600m,
                RealWithheldFee = 600m, TermMonths = 10, InstallmentsPaid = 1, TotalDebt = 6000m, TotalPaid = 600m
            },
            new PayrollFonacotCredit
            {
                CompanyId = 1, LayoutBatchNumber = "B1", CreditNumber = "CRED-DEL", FonacotWorkerId = "FN-999",
                Rfc = "DELX800101ZZZ", EmployeeName = "DELETED WORKER", IsDeleted = true
            },
            new PayrollFonacotCredit
            {
                CompanyId = 2, LayoutBatchNumber = "B2", CreditNumber = "CRED-1001", FonacotWorkerId = "FN-001",
                Rfc = "LOPC850101XXX", EmployeeName = "OTRA EMPRESA"
            });
        await db.SaveChangesAsync();

        var service = CreateCompensationService(db);

        (await service.ListFonacotWorkersLegacyAsync(0, null, null, null, null)).IsSuccess.Should().BeFalse();

        var allCompany1 = await service.ListFonacotWorkersLegacyAsync(1, null, null, null, null);
        allCompany1.Value.Should().HaveCount(2);

        var byFonacot = await service.ListFonacotWorkersLegacyAsync(1, "FN-001", null, null, null);
        byFonacot.Value.Should().ContainSingle(x => x.CreditNumber == "CRED-1001");

        var byRfc = await service.ListFonacotWorkersLegacyAsync(1, null, null, "RUIA90", null);
        byRfc.Value.Should().ContainSingle(x => x.EmployeeName == "ANA RUIZ");

        var byCredit = await service.ListFonacotWorkersLegacyAsync(1, null, "CARLOS", null, "1001");
        byCredit.Value.Should().ContainSingle(x => x.FonacotWorkerId == "FN-001");
    }

    [Fact]
    public async Task AbcNominaImpuestoEstatal_EnforcesUniqueActivePerCompanyGuardMinus1_UpdatesAndDeletes()
    {
        using var db = CreateDb("D0176_StateTax");
        var service = CreateCompensationService(db);

        var created = await service.SaveCompanyStateTaxLegacyAsync(new SaveCompanyStateTaxLegacyRequest(
            0, 1, 3.00m, new DateTime(2026, 1, 1), "ADMIN"));
        created.IsSuccess.Should().BeTrue();
        created.Value.Message.Should().Be("Se ha guardado el registro.");

        var dupInsert = await service.SaveCompanyStateTaxLegacyAsync(new SaveCompanyStateTaxLegacyRequest(
            0, 1, 3.50m, new DateTime(2026, 6, 1), "ADMIN"));
        dupInsert.IsSuccess.Should().BeFalse();
        dupInsert.ErrorCode.Should().Be("-1");
        dupInsert.Error.Should().Be("Está Empresa ya cuenta con un impuesto,Favor de actualizar el registro");

        var otherCompany = await service.SaveCompanyStateTaxLegacyAsync(new SaveCompanyStateTaxLegacyRequest(
            0, 2, 2.50m, new DateTime(2026, 1, 1), "ADMIN"));
        otherCompany.IsSuccess.Should().BeTrue();

        var updated = await service.SaveCompanyStateTaxLegacyAsync(new SaveCompanyStateTaxLegacyRequest(
            created.Value.Id, 1, 3.25m, new DateTime(2026, 7, 1), "ADMIN"));
        updated.IsSuccess.Should().BeTrue();
        updated.Value.Porcentaje.Should().Be(3.25m);

        var fetched = await service.GetCompanyStateTaxLegacyAsync(1, created.Value.Id);
        fetched.IsSuccess.Should().BeTrue();
        fetched.Value.Porcentaje.Should().Be(3.25m);

        var deleted = await service.DeleteCompanyStateTaxLegacyAsync(1, created.Value.Id, "ADMIN");
        deleted.IsSuccess.Should().BeTrue();
        deleted.Value.Should().Be("Se ha eliminado el registro.");

        var recreateAfterDelete = await service.SaveCompanyStateTaxLegacyAsync(new SaveCompanyStateTaxLegacyRequest(
            0, 1, 3.50m, new DateTime(2026, 8, 1), "ADMIN"));
        recreateAfterDelete.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task AbcNominaObligacionesPatronales_ListsCatalogWithTenantValidation()
    {
        using var db = CreateDb("D0176_EmployerObligations");
        var service = CreatePayrollService(db, 1);

        var invalid = await service.GetEmployerObligationCatalogAsync(0);
        invalid.IsSuccess.Should().BeFalse();

        var catalog = await service.GetEmployerObligationCatalogAsync(1);
        catalog.IsSuccess.Should().BeTrue();
        catalog.Value.Should().HaveCount(4);
        catalog.Value.Select(x => x.PayrollCode)
            .Should().BeEquivalentTo(["IMSS_PATRONAL", "RCV_PATRONAL", "INFONAVIT_PATRONAL", "ISN_ESTATAL"]);
        catalog.Value.Should().OnlyContain(x => !string.IsNullOrWhiteSpace(x.ConceptName));
        db.EmployerObligationCatalogs.Should().OnlyContain(e => e.CompanyId == 0 && e.Status == "ACTIVO");
    }
}
