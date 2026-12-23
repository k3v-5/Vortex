using System;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Contracts;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Payroll;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01110WorkforceAndTypesTests
{
    private const int CompanyOne = 1;
    private const int CompanyTwo = 2;

    private static (VortexDbContext db, ITenantContext tenant) CreateDb(string prefix)
    {
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentCompanyId).Returns(CompanyOne);
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"{prefix}_{Guid.NewGuid()}")
            .Options;
        return (new VortexDbContext(options, tenantMock.Object), tenantMock.Object);
    }

    private static PayrollService CreatePayrollService(VortexDbContext db, ITenantContext tenant) => new(
        db,
        Mock.Of<ITenantPolicyProvider>(),
        tenant,
        Mock.Of<IValidator<CreatePayrollEnginePeriodRequest>>(),
        Mock.Of<IValidator<AuthorizePayrollEnginePeriodRequest>>(),
        Mock.Of<IValidator<CalculatePayrollEngineReceiptRequest>>(),
        Mock.Of<IValidator<CreatePayrollEnginePerceptionRequest>>(),
        Mock.Of<IValidator<CreatePayrollEngineDeductionRequest>>(),
        Mock.Of<IValidator<PayrollEngineGrossNetSimulationRequest>>());

    private static WorkforceService CreateWorkforceService(VortexDbContext db) => new(
        db,
        Mock.Of<ITenantPolicyProvider>(),
        NullLogger<WorkforceService>.Instance);

    [Fact]
    public async Task L542_AbcTipoTrabajador_ShouldEnforceSystemRecordLockDuplicatesInUseGuard_AndPdfLinks()
    {
        var (db, tenant) = CreateDb("D01110_EmpTypes");
        await using var _ = db;
        var svc = CreatePayrollService(db, tenant);

        var sysType = await svc.SaveEmployeeTypeLegacyAsync(
            CompanyOne,
            new SaveEmployeeTypeLegacyRequest(0, CompanyOne, " operador quinto ", "ACTIVO", false, 5, "RH"),
            "RH");
        sysType.IsSuccess.Should().BeTrue();
        sysType.Value!.Descripcion.Should().Be("OPERADOR QUINTO");
        sysType.Value.IsSystemRecord.Should().BeTrue();

        var editSys = await svc.SaveEmployeeTypeLegacyAsync(
            CompanyOne,
            new SaveEmployeeTypeLegacyRequest(sysType.Value.Id, CompanyOne, "EDITADO", "ACTIVO", false, 5, "RH"),
            "RH");
        editSys.IsSuccess.Should().BeFalse();
        editSys.ErrorCode.Should().Be("CONFLICT");
        editSys.Error.Should().Contain("No se puede editar");

        var delSys = await svc.DeleteEmployeeTypeLegacyAsync(CompanyOne, sysType.Value.Id, "RH");
        delSys.IsSuccess.Should().BeFalse();
        delSys.ErrorCode.Should().Be("CONFLICT");
        delSys.Error.Should().Contain("No se puede eliminar");

        var custom = await svc.SaveEmployeeTypeLegacyAsync(
            CompanyOne,
            new SaveEmployeeTypeLegacyRequest(0, CompanyOne, " supervisores patio ", "ACTIVO", false, 15, "RH"),
            "RH");
        custom.IsSuccess.Should().BeTrue();
        custom.Value!.IsSystemRecord.Should().BeFalse();

        var dup = await svc.SaveEmployeeTypeLegacyAsync(
            CompanyOne,
            new SaveEmployeeTypeLegacyRequest(0, CompanyOne, "SUPERVISORES PATIO", "ACTIVO", false, 16, "RH"),
            "RH");
        dup.IsSuccess.Should().BeFalse();
        dup.ErrorCode.Should().Be("CONFLICT");

        db.EmployeeMasters.Add(new EmployeeMaster
        {
            CompanyId = CompanyOne,
            EmployeeNumber = "EMP-542",
            FirstName = "Carlos",
            LastName = "Ríos",
            FullName = "Carlos Ríos",
            WorkerType = "SUPERVISORES PATIO",
            EmploymentStatus = "ACTIVE"
        });
        db.PdfTemplateCatalogRecords.AddRange(
            new PdfTemplateCatalogRecord { CompanyId = CompanyOne, TemplateType = "CONTRATO", Name = "Contrato Base", Code = "CTR-01", OriginModule = "TIPO TRABAJADOR", Status = "ACTIVO" },
            new PdfTemplateCatalogRecord { CompanyId = CompanyOne, TemplateType = "EXPEDIENTE", Name = "Gafete", Code = "GAF-01", OriginModule = "TRABAJADORES", Status = "ACTIVO" });
        await db.SaveChangesAsync();

        var inUseDel = await svc.DeleteEmployeeTypeLegacyAsync(CompanyOne, custom.Value.Id, "RH");
        inUseDel.IsSuccess.Should().BeFalse();
        inUseDel.ErrorCode.Should().Be("CONFLICT");

        var templates = await svc.ListPdfTemplateCatalogLegacyAsync(CompanyOne, "TIPO TRABAJADOR");
        templates.IsSuccess.Should().BeTrue();
        templates.Value!.Should().ContainSingle(t => t.Codigo == "CTR-01");

        var attached = await svc.AttachPdfTemplateLinkLegacyAsync(
            new SavePdfTemplateLinkRequest(CompanyOne, templates.Value![0].Id, custom.Value.Id, "TIPO TRABAJADOR", "e_TipoTrabajador", "RH"),
            "RH");
        attached.IsSuccess.Should().BeTrue();
        attached.Value!.Codigo.Should().Be("CTR-01");

        var reloaded = await svc.GetEmployeeTypeLegacyByIdAsync(CompanyOne, custom.Value.Id);
        reloaded.Value!.PlantillasRelacionadas.Should().ContainSingle(l => l.Codigo == "CTR-01");

        var unlink = await svc.DeletePdfTemplateLinkLegacyAsync(CompanyOne, attached.Value.Id, "RH");
        unlink.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task L544_AbcTrabajadoreExterno_ShouldHashAccessKeyPreserveOnEditEnforceUniqueAndTenantScope()
    {
        var (db, _) = CreateDb("D01110_ExtWorker");
        await using var _ = db;
        var svc = CreateWorkforceService(db);

        var created = await svc.SaveExternalWorkerLegacyAsync(
            CompanyOne,
            new SaveExternalWorkerLegacyRequest(0, CompanyOne, "Juan Externo", "Fletes del Norte", "MiClave#2026", true, true, "TALLER"),
            "TALLER");
        created.IsSuccess.Should().BeTrue();
        created.Value!.HasAccessKey.Should().BeTrue();
        created.Value.RecibirMaterial.Should().BeTrue();
        created.Value.AccesoTaller.Should().BeTrue();

        var dbRow = await db.ExternalWorkers.FirstAsync(x => x.Id == created.Value.Id);
        dbRow.AccessKeyHash.Should().NotBeNullOrWhiteSpace();
        dbRow.AccessKeyHash.Should().NotBe("MiClave#2026");
        dbRow.AccessKeyHash.Should().Contain(":");
        var originalHash = dbRow.AccessKeyHash;

        var editedWithoutNewKey = await svc.SaveExternalWorkerLegacyAsync(
            CompanyOne,
            new SaveExternalWorkerLegacyRequest(created.Value.Id, CompanyOne, "Juan Externo", "Fletes del Norte", null, false, true, "TALLER"),
            "TALLER");
        editedWithoutNewKey.IsSuccess.Should().BeTrue();
        editedWithoutNewKey.Value!.HasAccessKey.Should().BeTrue();
        editedWithoutNewKey.Value.RecibirMaterial.Should().BeFalse();

        await db.Entry(dbRow).ReloadAsync();
        dbRow.AccessKeyHash.Should().Be(originalHash);

        var dup = await svc.SaveExternalWorkerLegacyAsync(
            CompanyOne,
            new SaveExternalWorkerLegacyRequest(0, CompanyOne, "JUAN EXTERNO", "FLETES DEL NORTE", null, false, false, "TALLER"),
            "TALLER");
        dup.IsSuccess.Should().BeFalse();
        dup.ErrorCode.Should().Be("CONFLICT");

        var otherTenant = await svc.SaveExternalWorkerLegacyAsync(
            CompanyTwo,
            new SaveExternalWorkerLegacyRequest(0, CompanyTwo, "Juan Externo", "Fletes del Norte", null, false, false, "TALLER"),
            "TALLER");
        otherTenant.IsSuccess.Should().BeTrue();

        var del = await svc.DeleteExternalWorkerLegacyAsync(CompanyOne, created.Value.Id, "TALLER");
        del.IsSuccess.Should().BeTrue();
        del.Value.Should().Be("El registro ha sido Eliminado.");

        var activeList = await svc.ListExternalWorkersLegacyAsync(CompanyOne, null);
        activeList.Value!.Should().BeEmpty();
    }

    [Fact]
    public async Task L545_AbcTrabajadores_ShouldValidateSsnCardSeniorityTripGuardBankInfonavitAndSubTabs()
    {
        var (db, _) = CreateDb("D01110_Employees");
        await using var _ = db;
        var svc = CreateWorkforceService(db);

        var emp = new EmployeeMaster
        {
            CompanyId = CompanyOne,
            EmployeeNumber = "OP-900",
            FirstName = "Luis",
            LastName = "Gómez",
            FullName = "Luis Gómez",
            WorkerType = "OPERADOR",
            EmploymentStatus = "ACTIVE",
            EmploymentRecord = new EmployeeEmploymentRecord
            {
                CompanyId = CompanyOne,
                HireDate = new DateTime(2022, 1, 10, 0, 0, 0, DateTimeKind.Utc),
                IntegratedDailyWage = 500m
            }
        };
        db.EmployeeMasters.Add(emp);
        await db.SaveChangesAsync();

        var missingSsn = await svc.SaveEmployeeExtendedProfileLegacyAsync(
            new SaveEmployeeExtendedLegacyProfileRequest(CompanyOne, emp.Id, ExcludeFromImssIsrSettlement: false),
            "RH");
        missingSsn.IsSuccess.Should().BeFalse();
        missingSsn.ErrorCode.Should().Be("VALIDATION_ERROR");

        var badCard = await svc.SaveEmployeeExtendedProfileLegacyAsync(
            new SaveEmployeeExtendedLegacyProfileRequest(CompanyOne, emp.Id, ExcludeFromImssIsrSettlement: true, CardNumber: "123456"),
            "RH");
        badCard.IsSuccess.Should().BeFalse();
        badCard.Error.Should().Contain("tarjeta");

        var badSeniority = await svc.SaveEmployeeExtendedProfileLegacyAsync(
            new SaveEmployeeExtendedLegacyProfileRequest(
                CompanyOne, emp.Id, ExcludeFromImssIsrSettlement: true,
                UseIndependentSeniorityTable: true, IndependentYearEndBonusDaysText: "15.5", IndependentVacationBonusPercentageText: "25"),
            "RH");
        badSeniority.IsSuccess.Should().BeFalse();

        var savedProfile = await svc.SaveEmployeeExtendedProfileLegacyAsync(
            new SaveEmployeeExtendedLegacyProfileRequest(
                CompanyOne, emp.Id,
                ExcludeFromImssIsrSettlement: true,
                CardNumber: "4555111122229876",
                VacationSeniorityDate: DateTime.UtcNow.Date.AddYears(-3),
                UseIndependentSeniorityTable: true,
                IndependentYearEndBonusDaysText: "30",
                IndependentVacationBonusPercentageText: "25",
                IdentificationPdfName: "../ine_luis.pdf"),
            "RH");
        savedProfile.IsSuccess.Should().BeTrue();
        savedProfile.Value!.CardLast4.Should().Be("9876");
        savedProfile.Value.CardNumberMasked.Should().NotContain("11112222");
        savedProfile.Value.IndependentYearEndBonusDays.Should().Be(30);
        savedProfile.Value.SeniorityYears.Should().BeGreaterOrEqualTo(3);
        savedProfile.Value.HasIdentificationPdf.Should().BeTrue();

        var badBank = await svc.SaveEmployeeBankAccountStrictLegacyAsync(
            new SaveEmployeeBankAccountStrictRequest(CompanyOne, emp.Id, "012", "BBVA", "001", "ABC123", "012180000123456789", true),
            "NOMINA");
        badBank.IsSuccess.Should().BeFalse();

        var goodBank = await svc.SaveEmployeeBankAccountStrictLegacyAsync(
            new SaveEmployeeBankAccountStrictRequest(CompanyOne, emp.Id, "012", "BBVA", "001", "0001234567", "012180000123456789", true),
            "NOMINA");
        goodBank.IsSuccess.Should().BeTrue();
        goodBank.Value!.AccountNumber.Should().Be("0001234567");
        goodBank.Value.IsPrimaryPayrollAccount.Should().BeTrue();

        var start = new DateTime(2026, 3, 1, 0, 0, 0, DateTimeKind.Utc);
        var end = new DateTime(2026, 3, 7, 0, 0, 0, DateTimeKind.Utc); // 7 days, 1 month
        var fixedFee = await svc.CalculateAndAddInfonavitScheduleLegacyAsync(
            new AddEmployeeInfonavitScheduleRequest(CompanyOne, emp.Id, "CUOTA FIJA", 1500m, 108.57m, start, end, "AUTOMATIC", "NOMINA"),
            "NOMINA");
        fixedFee.IsSuccess.Should().BeTrue();
        fixedFee.Value!.ComputedPeriodAmount.Should().Be(1500m);

        var overlap = await svc.CalculateAndAddInfonavitScheduleLegacyAsync(
            new AddEmployeeInfonavitScheduleRequest(CompanyOne, emp.Id, "PORCENTAJE", 15m, 108.57m, start.AddDays(2), end.AddDays(2), "AUTOMATIC", "NOMINA"),
            "NOMINA");
        overlap.IsSuccess.Should().BeFalse();
        overlap.ErrorCode.Should().Be("CONFLICT");

        var pctSchedule = await svc.CalculateAndAddInfonavitScheduleLegacyAsync(
            new AddEmployeeInfonavitScheduleRequest(CompanyOne, emp.Id, "PORCENTAJE", 10m, 108.57m, end.AddDays(1), end.AddDays(10), "AUTOMATIC", "NOMINA"),
            "NOMINA");
        pctSchedule.IsSuccess.Should().BeTrue();
        pctSchedule.Value!.ComputedPeriodAmount.Should().Be(500m); // 500 SBC * 10% * 10 days = 500

        var phone = await svc.AddEmployeePhoneLegacyAsync(
            new SaveEmployeePhoneContactRequest(CompanyOne, emp.Id, 1, "ESPOSA", 2, "CELULAR", "8110002233", 1, "EMERGENCIA", "Contacto"),
            "RH");
        phone.IsSuccess.Should().BeTrue();
        var acctLink = await svc.AddEmployeeAccountingAccountLegacyAsync(
            new SaveEmployeeAccountingAccountLinkRequest(CompanyOne, emp.Id, 44, "2105-001", "Deudores Diversos", "VIATICOS"),
            "CONTABILIDAD");
        acctLink.IsSuccess.Should().BeTrue();
        var attach = await svc.AddEmployeeAttachmentLegacyAsync(
            new SaveEmployeeDocumentAttachmentRequest(CompanyOne, emp.Id, 3, "contrato.pdf", null, null, "RH"),
            "RH");
        attach.IsSuccess.Should().BeTrue();
        (await svc.ClearEmployeeMediaAssetLegacyAsync(CompanyOne, emp.Id, "IDENTIFICATION_PDF", "RH")).IsSuccess.Should().BeTrue();

        var adv = new DriverTravelAdvance
        {
            CompanyId = CompanyOne,
            Folio = "VIA-900",
            OperatorEmployeeId = emp.Id,
            OperatorName = emp.FullName,
            Status = DriverAdvanceStatus.DISPERSADO
        };
        db.DriverTravelAdvances.Add(adv);
        await db.SaveChangesAsync();

        var blockedDel = await svc.DeleteEmployeeWithTripGuardLegacyAsync(CompanyOne, emp.Id, "RH");
        blockedDel.IsSuccess.Should().BeFalse();
        blockedDel.ErrorCode.Should().Be("CONFLICT");
        blockedDel.Error.Should().Be("No se puede eliminar operador, tiene viajes pendientes");

        adv.Status = DriverAdvanceStatus.LIQUIDADO;
        await db.SaveChangesAsync();

        var rehireStatus = await svc.ChangeEmployeeStatusLegacyAsync(
            new EmployeeStatusChangeLegacyRequest(CompanyOne, emp.Id, "REINGRESO", null, DateTime.UtcNow, true, "Retorno"),
            "RH");
        rehireStatus.IsSuccess.Should().BeTrue();

        var allowedDel = await svc.DeleteEmployeeWithTripGuardLegacyAsync(CompanyOne, emp.Id, "RH");
        allowedDel.IsSuccess.Should().BeTrue();
    }
}
