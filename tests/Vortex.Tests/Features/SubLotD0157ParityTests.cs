using System;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Application.Validators;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD0157ParityTests
{
    private const int TenantAlpha = 1;

    private static VortexDbContext CreateDb() =>
        new(new DbContextOptionsBuilder<VortexDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);

    private static OccupationalHealthService CreateOccupationalService(VortexDbContext db)
    {
        var policyMock = new Mock<ITenantPolicyProvider>();
        return new OccupationalHealthService(
            db,
            policyMock.Object,
            new CreateDriverMedicalExamDtoValidator(),
            new AddMedicalExamCriterionDtoValidator(),
            new CreateDrugAlcoholTestDtoValidator(),
            new CreateOccupationalDisabilityDtoValidator(),
            new AuthorizeDisabilityDtoValidator(),
            new CreateFatigueAssessmentDtoValidator(),
            new CreateConsultationPrescriptionDtoValidator());
    }

    private static WorkforceAttendanceService CreateWorkforceService(VortexDbContext db) =>
        new(db, new Mock<ITenantPolicyProvider>().Object);

    private static AccountingService CreateAccountingService(VortexDbContext db) =>
        new(
            db,
            new Mock<ITenantPolicyProvider>().Object,
            new CreateChartOfAccountValidator(),
            new GenerateTrialBalanceValidator(),
            new CreateAccountingVoucherValidator(),
            new ClosePeriodValidator(),
            new ReopenPeriodValidator());

    [Fact]
    public async Task AbcHistorialMedicoTipoAndSubTipo_ShouldValidateHierarchyUppercaseAndExactMessages()
    {
        await using var db = CreateDb();
        var service = CreateOccupationalService(db);

        var missingTypeName = await service.SaveMedicalHistoryTypeLegacyAsync(
            new SaveEmployeeMedicalHistoryTypeRequest(null, TenantAlpha, string.Empty, "desc", "medico"));
        missingTypeName.IsSuccess.Should().BeFalse();
        missingTypeName.Error.Should().Be("Tipo es requerido");

        var savedType = await service.SaveMedicalHistoryTypeLegacyAsync(
            new SaveEmployeeMedicalHistoryTypeRequest(null, TenantAlpha, "Heredofamiliares", "Antecedentes genéticos", "medico"));
        savedType.IsSuccess.Should().BeTrue();
        savedType.Value!.Name.Should().Be("HEREDOFAMILIARES");
        savedType.Value.Description.Should().Be("ANTECEDENTES GENÉTICOS");
        savedType.Value.Message.Should().Be($"El registro <b> {savedType.Value.Id} </b> fue actualizado!.");

        var missingParent = await service.SaveMedicalHistorySubTypeLegacyAsync(
            new SaveEmployeeMedicalHistorySubTypeRequest(null, TenantAlpha, 0, "Diabetes", true, "medico"));
        missingParent.IsSuccess.Should().BeFalse();
        missingParent.Error.Should().Be("El Tipo es requerido");

        var savedSub = await service.SaveMedicalHistorySubTypeLegacyAsync(
            new SaveEmployeeMedicalHistorySubTypeRequest(null, TenantAlpha, savedType.Value.Id, "Diabetes", true, "medico"));
        savedSub.IsSuccess.Should().BeTrue();
        savedSub.Value!.IsRevision.Should().BeTrue();
        savedSub.Value.Message.Should().Be($"El registro <b> {savedSub.Value.Id} </b> fue actualizado!.");

        var blockedTypeDelete = await service.DeleteMedicalHistoryTypeLegacyAsync(savedType.Value.Id, TenantAlpha, "medico");
        blockedTypeDelete.IsSuccess.Should().BeFalse();

        var deletedSub = await service.DeleteMedicalHistorySubTypeLegacyAsync(savedSub.Value.Id, TenantAlpha, "medico");
        deletedSub.IsSuccess.Should().BeTrue();
        deletedSub.Value.Should().Be($"El registro <b>{savedSub.Value.Id}</b> fue Eliminado!.");

        var deletedType = await service.DeleteMedicalHistoryTypeLegacyAsync(savedType.Value.Id, TenantAlpha, "medico");
        deletedType.IsSuccess.Should().BeTrue();
        deletedType.Value.Should().Be($"El registro <b>{savedType.Value.Id}</b> fue Eliminado!.");
    }

    [Fact]
    public async Task AbcHomeOffice_ShouldValidateHourWindowBlockSameDayDuplicateAndTrackAuthEmail()
    {
        await using var db = CreateDb();
        var service = CreateWorkforceService(db);
        var workDate = new DateTime(2026, 5, 15, 0, 0, 0, DateTimeKind.Utc);

        var invalidHours = await service.SaveHomeOfficeLegacyAsync(
            TenantAlpha,
            new SaveHomeOfficeLegacyRequest(
                null, TenantAlpha, 44, "EMP-044", "Laura Gómez", "Analista", "TI",
                workDate, 18, 9, "Soporte remoto", "Monitoreo", "8110002222", "laura@vortex.mx",
                "LAP-44", 3, "jefe@vortex.mx", "rh@vortex.mx", "laura"));
        invalidHours.IsSuccess.Should().BeFalse();
        invalidHours.Error.Should().Be("La hora de fin debe ser mayor a la hora de inicio.");

        var over23 = await service.SaveHomeOfficeLegacyAsync(
            TenantAlpha,
            new SaveHomeOfficeLegacyRequest(
                null, TenantAlpha, 44, "EMP-044", "Laura Gómez", "Analista", "TI",
                workDate, 9, 25, "Soporte", "Monitoreo", "8110002222", "laura@vortex.mx",
                "LAP-44", 3, "jefe@vortex.mx", null, "laura"));
        over23.IsSuccess.Should().BeFalse();
        over23.Error.Should().Be("El valor ingresado no debe ser mayor a 23.");

        var saved = await service.SaveHomeOfficeLegacyAsync(
            TenantAlpha,
            new SaveHomeOfficeLegacyRequest(
                null, TenantAlpha, 44, "EMP-044", "Laura Gómez", "Analista", "TI",
                workDate, 9, 17, "Soporte remoto", "Migración BD", "8110002222", "laura@vortex.mx",
                "LAP-44", 3, "jefe@vortex.mx", "rh@vortex.mx", "laura"));
        saved.IsSuccess.Should().BeTrue();
        saved.Value!.TotalHours.Should().Be(8);

        var sameDayDup = await service.SaveHomeOfficeLegacyAsync(
            TenantAlpha,
            new SaveHomeOfficeLegacyRequest(
                null, TenantAlpha, 44, "EMP-044", "Laura Gómez", "Analista", "TI",
                workDate, 18, 20, "Segundo turno", "Guardia", "8110002222", "laura@vortex.mx",
                "LAP-44", 3, "jefe@vortex.mx", null, "laura"));
        sameDayDup.IsSuccess.Should().BeFalse();
        sameDayDup.Error.Should().Be("No puedes dar de alta otro permiso de Home Office hoy");

        var sent = await service.SendHomeOfficeAuthorizationEmailLegacyAsync(TenantAlpha, saved.Value.Id, "laura");
        sent.IsSuccess.Should().BeTrue();
        sent.Value!.SentCount.Should().Be(1);
        sent.Value.Subject.Should().Be("Autorización de Home Office");
        sent.Value.Message.Should().Be("Correo Enviado");

        var deleted = await service.DeauthorizeOrDeleteHomeOfficeLegacyAsync(TenantAlpha, saved.Value.Id, "jefe");
        deleted.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task AbcHorasExtras_ShouldRejectOverlapWithApprovedLeaveAndComputeOvertimeTotal()
    {
        await using var db = CreateDb();
        var service = CreateWorkforceService(db);
        var vacationDay = new DateTime(2026, 6, 20, 0, 0, 0, DateTimeKind.Utc);
        db.TimeOffRequestRecords.Add(new TimeOffRequestRecord
        {
            CompanyId = TenantAlpha,
            Folio = "VAC-2026-01",
            EmployeeId = 71,
            EmployeeNumber = "EMP-071",
            EmployeeFullName = "Carlos Ruiz",
            LeaveType = "VACATION",
            StartDate = vacationDay.AddDays(-1),
            EndDate = vacationDay.AddDays(1),
            TotalDays = 3,
            ApprovalStatus = "APPROVED"
        });
        await db.SaveChangesAsync();

        var overlapped = await service.SaveOvertimeLegacyAsync(
            TenantAlpha,
            new SaveOvertimeLegacyRequest(
                null, TenantAlpha, 71, "EMP-071", "Carlos Ruiz", new DateTime(2020, 1, 10, 0, 0, 0, DateTimeKind.Utc),
                "Mecánico", "Taller", "HR2", "DOUBLE", vacationDay, 18, 21, 150m, "Cierre orden", 2, "taller@vortex.mx", null, "carlos"));
        overlapped.IsSuccess.Should().BeFalse();
        overlapped.Error.Should().Contain("se empalman");

        var validDay = new DateTime(2026, 6, 25, 0, 0, 0, DateTimeKind.Utc);
        var saved = await service.SaveOvertimeLegacyAsync(
            TenantAlpha,
            new SaveOvertimeLegacyRequest(
                null, TenantAlpha, 71, "EMP-071", "Carlos Ruiz", new DateTime(2020, 1, 10, 0, 0, 0, DateTimeKind.Utc),
                "Mecánico", "Taller", "HR2", "DOUBLE", validDay, 18, 22, 150m, "Mantenimiento preventivo", 2, "taller@vortex.mx", "rh@vortex.mx", "carlos"));
        saved.IsSuccess.Should().BeTrue();
        saved.Value!.TotalHours.Should().Be(4);
        saved.Value.TotalAmountMxn.Should().Be(600m);

        var mail = await service.SendOvertimeAuthorizationEmailLegacyAsync(TenantAlpha, saved.Value.Id, "carlos");
        mail.IsSuccess.Should().BeTrue();
        mail.Value!.Subject.Should().Be("Autorización de Horas Extras");
        mail.Value.Message.Should().Be("Correo Enviado");
    }

    [Fact]
    public async Task AbcImpuestos_ShouldComputeCfdiTasaOCuotaHandleExentoAndLookupAccounts()
    {
        await using var db = CreateDb();
        db.ChartOfAccounts.Add(new ChartOfAccount
        {
            CompanyId = TenantAlpha,
            AccountNumber = "216-01-001",
            AccountName = "IVA TRASLADADO PENDIENTE",
            SatGroupingCode = "216.01",
            Nature = "ACREEDORA"
        });
        await db.SaveChangesAsync();

        var service = CreateAccountingService(db);

        var missingPct = await service.SaveTaxLegacyAsync(
            new SaveTaxCatalogLegacyRequest(null, TenantAlpha, "IVA16", "IVA 16%", 1, "Tasa", "002", null, 1, "FEDERALES", false, null, null, null, null, null, null, null, null, "conta"));
        missingPct.IsSuccess.Should().BeFalse();
        missingPct.Error.Should().Contain("TasaOCuota");

        var iva16 = await service.SaveTaxLegacyAsync(
            new SaveTaxCatalogLegacyRequest(null, TenantAlpha, "IVA16", "IVA 16% Traslado", 1, "Tasa", "002", 16m, 1, "FEDERALES", true, 1, "216-01-001", null, null, null, null, null, null, "conta"));
        iva16.IsSuccess.Should().BeTrue();
        iva16.Value!.RateOrFee.Should().Be("0.160000");
        iva16.Value.TaxDirectionLabel.Should().Be("Traslado");
        iva16.Value.DoNotCancelOnPayment.Should().BeTrue();
        iva16.Value.PaymentAccountNumber.Should().Be("0-0-00-00-0000");
        iva16.Value.Message.Should().Be("Registro guardado correctamente!.");

        var exento = await service.SaveTaxLegacyAsync(
            new SaveTaxCatalogLegacyRequest(null, TenantAlpha, "IVAEX", "IVA Exento", 1, "Exento", "002", 16m, 1, "FEDERALES", false, null, null, null, null, null, null, null, null, "conta"));
        exento.IsSuccess.Should().BeTrue();
        exento.Value!.Percentage.Should().Be(0m);
        exento.Value.RateOrFee.Should().BeEmpty();

        var foundAccount = await service.LookupTaxAccountLegacyAsync(TenantAlpha, "216-01");
        foundAccount.IsSuccess.Should().BeTrue();
        foundAccount.Value!.AccountName.Should().Be("IVA TRASLADADO PENDIENTE");

        var missingAccount = await service.LookupTaxAccountLegacyAsync(TenantAlpha, "999-99");
        missingAccount.IsSuccess.Should().BeFalse();
        missingAccount.Error.Should().Contain("Cuenta no Existe!.");

        var del = await service.DeleteTaxLegacyAsync(iva16.Value.Id, TenantAlpha, "conta");
        del.IsSuccess.Should().BeTrue();
    }
}
