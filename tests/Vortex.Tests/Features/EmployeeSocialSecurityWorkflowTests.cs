using System;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Vortex.Tests.Features;

public class EmployeeSocialSecurityWorkflowTests : EmployeeSocialSecurityTestBase
{
    [Fact]
    public async Task RegisterDisabilityAsync_ShouldCalculateAbsorbedDays_BasedOnTenantPolicy()
    {
        var (service, _) = CreateService();

        var requestE2 = new CreateImssMedicalDisabilityRequest(
            CertificateFolio: "AU112233",
            EmployeeId: 202,
            EmployeeNumber: "EMP-0202",
            EmployeeName: "Guillermo Lozano Benavides",
            Nss: "24909876543",
            DisabilityBranch: ImssDisabilityBranchType.EnfermedadGeneralEG,
            AuthorizedDaysCount: 5,
            StartDateUtc: DateTime.UtcNow,
            EndDateUtc: DateTime.UtcNow.AddDays(5),
            IsInitialDisability: true,
            StFormatNumber: null,
            AttendingDoctorName: "Dr. Roberto Villalobos",
            MedicalClinicUmf: "UMF 64",
            DiagnosisSummary: "Faringitis aguda severa",
            CompanyId: 2
        );

        var resultE2 = await service.CreateDisabilityAsync(requestE2);

        resultE2.IsSuccess.Should().BeTrue();
        resultE2.Value.CompanySubsidizesFirstThreeDays.Should().BeTrue();
        resultE2.Value.SubsidizedPercentageByImss.Should().Be(60.0m);

        var requestE1 = new CreateImssMedicalDisabilityRequest(
            CertificateFolio: "AU445566",
            EmployeeId: 101,
            EmployeeNumber: "EMP-0101",
            EmployeeName: "Juan Carlos Rodríguez Soto",
            Nss: "19851234567",
            DisabilityBranch: ImssDisabilityBranchType.EnfermedadGeneralEG,
            AuthorizedDaysCount: 4,
            StartDateUtc: DateTime.UtcNow,
            EndDateUtc: DateTime.UtcNow.AddDays(4),
            IsInitialDisability: true,
            StFormatNumber: null,
            AttendingDoctorName: "Dr. Mario Mendoza",
            MedicalClinicUmf: "UMF 28",
            DiagnosisSummary: "Lumbalgia mecánica",
            CompanyId: 1
        );

        var resultE1 = await service.CreateDisabilityAsync(requestE1);

        resultE1.IsSuccess.Should().BeTrue();
        resultE1.Value.CompanySubsidizesFirstThreeDays.Should().BeFalse();
    }

    [Fact]
    public async Task RegisterInfonavitRetentionAsync_ShouldRegisterInfonavitCredit_AndReflectInProfile()
    {
        var (service, context) = CreateService();

        var profile = new EmployeeSocialSecurityProfile
        {
            CompanyId = 1,
            EmployeeId = 101,
            EmployeeNumber = "EMP-0101",
            EmployeeName = "Juan Carlos Rodríguez Soto",
            Curp = "ROCS850101HMCNLN01",
            Rfc = "ROCS850101AB1",
            Nss = "19851234567",
            EmployerRegistrationNumber = "Y6712345101",
            DailySalary = 600m,
            IntegrationFactor = 1.0493m,
            BaseContributionSalarySbc = 629.58m,
            AffiliationDateUtc = DateTime.UtcNow,
            Status = SocialSecurityEmployeeStatus.Activo,
            HasInfonavitCredit = false
        };
        context.EmployeeSocialSecurityProfiles.Add(profile);
        await context.SaveChangesAsync();

        var request = new CreateInfonavitLoanRetentionRequest(
            LoanCreditNumber: "0412345678",
            EmployeeId: 101,
            EmployeeNumber: "EMP-0101",
            EmployeeName: "Juan Carlos Rodríguez Soto",
            Nss: "19851234567",
            NoticeRetentionFolio: "INF-2026-009",
            NoticeDateUtc: DateTime.UtcNow,
            DiscountType: InfonavitDiscountType.FactorDescuentoVsmUma,
            DiscountValue: 28.5000m,
            MonthlyHousingInsuranceDeduction: 15.00m,
            Remarks: "Crédito Infonavit otorgado",
            CompanyId: 1
        );

        var result = await service.CreateInfonavitRetentionAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.LoanCreditNumber.Should().Be("0412345678");
        result.Value.Status.Should().Be(LoanRetentionStatus.Activo);

        var updatedProfile = await context.EmployeeSocialSecurityProfiles.FirstAsync(p => p.EmployeeId == 101);
        updatedProfile.HasInfonavitCredit.Should().BeTrue();
    }

    [Fact]
    public async Task RegisterFonacotCreditAsync_ShouldRegisterCredit_AndReflectInProfile()
    {
        var (service, context) = CreateService();

        var profile = new EmployeeSocialSecurityProfile
        {
            CompanyId = 2,
            EmployeeId = 202,
            EmployeeNumber = "EMP-0202",
            EmployeeName = "Guillermo Lozano Benavides",
            Curp = "LOBG900505HMCNLR02",
            Rfc = "LOBG900505XY2",
            Nss = "24909876543",
            EmployerRegistrationNumber = "Z9812345202",
            DailySalary = 800m,
            IntegrationFactor = 1.0950m,
            BaseContributionSalarySbc = 876.00m,
            AffiliationDateUtc = DateTime.UtcNow,
            Status = SocialSecurityEmployeeStatus.Activo,
            HasFonacotCredit = false
        };
        context.EmployeeSocialSecurityProfiles.Add(profile);
        await context.SaveChangesAsync();

        var request = new CreateFonacotRetentionCreditRequest(
            CreditNumber: "FONA-123456",
            EmployeeId: 202,
            EmployeeNumber: "EMP-0202",
            EmployeeName: "Guillermo Lozano Benavides",
            Rfc: "LOBG900505XY2",
            TotalInstallmentsCount: 12,
            CurrentInstallmentNumber: 1,
            MonthlyRetentionAmount: 1200.00m,
            TotalCreditAmount: 14400.00m,
            ConfrontaDiscrepancyNotes: null,
            CompanyId: 2
        );

        var result = await service.CreateFonacotCreditAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.CreditNumber.Should().Be("FONA-123456");
        result.Value.OutstandingBalance.Should().Be(14400.00m);

        var updatedProfile = await context.EmployeeSocialSecurityProfiles.FirstAsync(p => p.EmployeeId == 202);
        updatedProfile.HasFonacotCredit.Should().BeTrue();
    }

    [Fact]
    public async Task GenerateTaxReportAsync_ShouldCalculateQuotas_AndTotalSettlementAmount()
    {
        var (service, context) = CreateService();

        var profile1 = new EmployeeSocialSecurityProfile
        {
            CompanyId = 1,
            EmployeeId = 101,
            EmployeeNumber = "EMP-0101",
            EmployeeName = "Juan Carlos Rodríguez Soto",
            Nss = "19851234567",
            DailySalary = 600m,
            IntegrationFactor = 1.0493m,
            BaseContributionSalarySbc = 629.58m,
            AffiliationDateUtc = DateTime.UtcNow,
            Status = SocialSecurityEmployeeStatus.Activo
        };
        context.EmployeeSocialSecurityProfiles.Add(profile1);
        await context.SaveChangesAsync();

        var request = new GenerateSocialSecurityTaxReportRequest(
            FiscalYear: 2026,
            FiscalMonth: 4,
            EmployerRegistrationNumber: "Y6712345101",
            CompanyId: 1
        );

        var result = await service.GenerateTaxReportAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.ReportFolio.Should().StartWith("EMA-202604-");
        result.Value.ActiveWorkersCount.Should().Be(1);
        result.Value.TotalEmployerImssQuota.Should().BeGreaterThan(0);
        result.Value.GrandTotalSettlementAmount.Should().BeGreaterThan(0);
    }

    [Fact]
    public async Task GetMetricsSummaryAsync_ShouldReturnAggregatedKpis()
    {
        var (service, context) = CreateService();

        var profile = new EmployeeSocialSecurityProfile
        {
            CompanyId = 1,
            EmployeeId = 101,
            EmployeeNumber = "EMP-0101",
            EmployeeName = "Juan Carlos Rodríguez Soto",
            Nss = "19851234567",
            DailySalary = 600m,
            IntegrationFactor = 1.0493m,
            BaseContributionSalarySbc = 629.58m,
            AffiliationDateUtc = DateTime.UtcNow,
            Status = SocialSecurityEmployeeStatus.Activo,
            HasInfonavitCredit = true,
            HasFonacotCredit = false
        };

        var mov = new SocialSecurityMovement
        {
            CompanyId = 1,
            MovementFolio = "MOV-1",
            EmployeeId = 101,
            EmployeeNumber = "EMP-0101",
            TransmissionStatus = SocialSecurityMovementTransmissionStatus.PendienteEnvio
        };

        var disability = new ImssMedicalDisability
        {
            CompanyId = 1,
            CertificateFolio = "AU999",
            EmployeeId = 101,
            EmployeeNumber = "EMP-0101",
            Status = "Vigente",
            AuthorizedDaysCount = 3
        };

        var infonavit = new InfonavitLoanRetention
        {
            CompanyId = 1,
            LoanCreditNumber = "0499999999",
            EmployeeId = 101,
            EmployeeNumber = "EMP-0101",
            Status = LoanRetentionStatus.Activo
        };

        context.EmployeeSocialSecurityProfiles.Add(profile);
        context.SocialSecurityMovements.Add(mov);
        context.ImssMedicalDisabilities.Add(disability);
        context.InfonavitLoanRetentions.Add(infonavit);
        await context.SaveChangesAsync();

        var result = await service.GetMetricsSummaryAsync(companyId: 1);

        result.IsSuccess.Should().BeTrue();
        result.Value.TotalAffiliatedWorkers.Should().Be(1);
        result.Value.PendingIdseMovementsCount.Should().Be(1);
        result.Value.ActiveMedicalDisabilitiesCount.Should().Be(1);
        result.Value.ActiveInfonavitCreditsCount.Should().Be(1);
    }
}
