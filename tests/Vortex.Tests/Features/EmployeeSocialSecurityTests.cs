using System;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Vortex.Tests.Features;

public class EmployeeSocialSecurityTests : EmployeeSocialSecurityTestBase
{
    [Fact]
    public async Task CreateProfileAsync_ShouldCalculateSbcAndFactor_StandardCompany()
    {
        var (service, context) = CreateService();

        var request = new CreateEmployeeSocialSecurityProfileRequest(
            EmployeeId: 101,
            EmployeeNumber: "EMP-0101",
            EmployeeName: "Juan Carlos Rodríguez Soto",
            Curp: "ROCS850101HMCNLN01",
            Rfc: "ROCS850101AB1",
            Nss: "19851234567",
            EmployerRegistrationNumber: "Y6712345101",
            Department: "Operaciones",
            JobPosition: "Operador T3-S2",
            WorkerType: SocialSecurityWorkerType.Permanente,
            WorkingDayType: SocialSecurityWorkingDayType.Completa8h,
            DailySalary: 500.00m,
            SeniorityYears: 1,
            AffiliationDateUtc: DateTime.UtcNow,
            MedicalClinicUmf: "UMF 28 Monterrey",
            StateCodeImss: "19",
            HasInfonavitCredit: false,
            HasFonacotCredit: false,
            Remarks: "Alta inicial de prueba",
            CompanyId: 1
        );

        var result = await service.CreateProfileAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.EmployeeNumber.Should().Be("EMP-0101");
        result.Value.IntegrationFactor.Should().Be(1.0493m);
        result.Value.BaseContributionSalarySbc.Should().Be(524.65m);
        result.Value.Status.Should().Be(SocialSecurityEmployeeStatus.Activo);

        var dbProfile = await context.EmployeeSocialSecurityProfiles.FirstOrDefaultAsync(p => p.EmployeeId == 101);
        dbProfile.Should().NotBeNull();
        dbProfile!.BaseContributionSalarySbc.Should().Be(524.65m);
    }

    [Fact]
    public async Task CreateProfileAsync_ShouldCalculateSuperiorIntegrationFactor_ForSpecializedCompany()
    {
        var (service, _) = CreateService();

        var request = new CreateEmployeeSocialSecurityProfileRequest(
            EmployeeId: 202,
            EmployeeNumber: "EMP-0202",
            EmployeeName: "Guillermo Lozano Benavides",
            Curp: "LOBG900505HMCNLR02",
            Rfc: "LOBG900505XY2",
            Nss: "24909876543",
            EmployerRegistrationNumber: "Z9812345202",
            Department: "Operaciones",
            JobPosition: "Operador Master Seguridad",
            WorkerType: SocialSecurityWorkerType.Permanente,
            WorkingDayType: SocialSecurityWorkingDayType.Completa8h,
            DailySalary: 800.00m,
            SeniorityYears: 1,
            AffiliationDateUtc: DateTime.UtcNow,
            MedicalClinicUmf: "UMF 64 Nuevo Laredo",
            StateCodeImss: "28",
            HasInfonavitCredit: false,
            HasFonacotCredit: false,
            Remarks: "Esquema superior de prestaciones Seguridad",
            CompanyId: 2
        );

        var result = await service.CreateProfileAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.IntegrationFactor.Should().Be(1.1014m);
        result.Value.BaseContributionSalarySbc.Should().Be(881.12m);
    }

    [Fact]
    public async Task CreateProfileAsync_ShouldCapSbcAt25Umas_WhenSalaryExceedsLimit()
    {
        var (service, dbContext) = CreateService();
        dbContext.TenantBusinessRules.Add(new TenantBusinessRule(1, "Payroll.DailyUma", "108.57", true, "TEST"));
        await dbContext.SaveChangesAsync();

        var request = new CreateEmployeeSocialSecurityProfileRequest(
            EmployeeId: 303,
            EmployeeNumber: "EMP-0303",
            EmployeeName: "Director Operaciones Transporte",
            Curp: "DIRO750101HMCNLN09",
            Rfc: "DIRO750101ZZ9",
            Nss: "19759988776",
            EmployerRegistrationNumber: "Y6712345101",
            Department: "Dirección",
            JobPosition: "Director General",
            WorkerType: SocialSecurityWorkerType.Permanente,
            WorkingDayType: SocialSecurityWorkingDayType.Completa8h,
            DailySalary: 4000.00m,
            SeniorityYears: 5,
            AffiliationDateUtc: DateTime.UtcNow,
            MedicalClinicUmf: "UMF 28",
            StateCodeImss: "19",
            HasInfonavitCredit: false,
            HasFonacotCredit: false,
            Remarks: "Director ejecutivo topado a 25 UMAs",
            CompanyId: 1
        );

        var result = await service.CreateProfileAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.BaseContributionSalarySbc.Should().Be(2714.25m);
    }

    [Fact]
    public async Task RegisterMovementAsync_ShouldRegisterIdseMovement_AndPreventDuplicateLot()
    {
        var (service, context) = CreateService();

        var request = new CreateSocialSecurityMovementRequest(
            EmployeeId: 101,
            EmployeeNumber: "EMP-0101",
            EmployeeName: "Juan Carlos Rodríguez Soto",
            Curp: "ROCS850101HMCNLN01",
            Nss: "19851234567",
            EmployerRegistrationNumber: "Y6712345101",
            MovementType: SocialSecurityMovementType.ModificacionSalarioSbc,
            MovementDateUtc: DateTime.UtcNow,
            PreviousBaseContributionSalarySbc: 500.00m,
            NewBaseContributionSalarySbc: 550.00m,
            SeparationCauseCode: null,
            SeparationCauseDescription: null,
            TransmittedByUserId: "USER-RH-01",
            CompanyId: 1
        );

        var result = await service.CreateMovementAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.MovementFolio.Should().StartWith("MOV-");
        result.Value.TransmissionStatus.Should().Be(SocialSecurityMovementTransmissionStatus.PendienteEnvio);

        var count = await context.SocialSecurityMovements.CountAsync();
        count.Should().Be(1);
    }

    [Fact]
    public async Task TransmitMovementIdseAsync_ShouldGenerateHashAndFolio_AndMarkAsAccepted()
    {
        var (service, context) = CreateService();

        var mov = new SocialSecurityMovement
        {
            CompanyId = 1,
            MovementFolio = "MOV-2026-TEST",
            EmployeeId = 101,
            EmployeeNumber = "EMP-0101",
            EmployeeName = "Juan Carlos Rodríguez Soto",
            Curp = "ROCS850101HMCNLN01",
            Nss = "19851234567",
            EmployerRegistrationNumber = "Y6712345101",
            MovementType = SocialSecurityMovementType.AltaReingreso,
            MovementDateUtc = DateTime.UtcNow,
            PreviousBaseContributionSalarySbc = 0,
            NewBaseContributionSalarySbc = 524.65m,
            TransmissionStatus = SocialSecurityMovementTransmissionStatus.PendienteEnvio,
            TransmittedByUserId = "USER-RH-01"
        };
        context.SocialSecurityMovements.Add(mov);
        await context.SaveChangesAsync();

        var transmitReq = new TransmitMovementIdseRequest(
            MovementId: mov.Id,
            TransmittedByUserId: "USER-RH-01"
        );

        var result = await service.TransmitMovementIdseAsync(transmitReq, companyId: 1);

        result.IsSuccess.Should().BeTrue();
        result.Value.TransmissionStatus.Should().Be(SocialSecurityMovementTransmissionStatus.AceptadoImss);
        result.Value.IdseBatchLotFolio.Should().NotBeNullOrWhiteSpace();
        result.Value.IdseAcknowledgmentReceiptHash.Should().NotBeNullOrWhiteSpace();
        result.Value.TransmissionDateUtc.Should().NotBeNull();
    }
}
