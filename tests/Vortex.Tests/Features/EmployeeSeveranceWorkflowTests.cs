using System;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Xunit;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;

namespace Vortex.Tests.Features;

public class EmployeeSeveranceWorkflowTests : EmployeeSeveranceTestBase
{
    [Fact]
    public async Task AddDeduction_ShouldIncreaseTotalDeductionsAndReduceNetPay()
    {
        var dto = new CalculateSeveranceSettlementDto(
            CompanyId: 1,
            EmployeeId: 104,
            EmployeeNumber: "EMP-104",
            EmployeeFullName: "José Luis Morales",
            Department: "Almacén",
            JobPosition: "Montacarguista",
            HireDateUtc: new DateTime(2023, 1, 1),
            TerminationDateUtc: new DateTime(2025, 1, 1),
            TerminationType: (int)TerminationType.RenunciaVoluntaria,
            DailyBaseSalary: 450.00m,
            IntegratedDailySalarySdi: 480.00m,
            WorkedDaysPendingAmount: 4500.00m,
            Notes: "Baja voluntaria"
        );
        var created = await _service.CalculateSeveranceSettlementAsync(dto);
        var initialNet = created.Value.NetSeveranceAmountToPay;

        var deductionDto = new AddSeveranceDeductionDto(
            SettlementId: created.Value.Id,
            DeductionConceptCode: "D-004",
            ConceptDescription: "Préstamo Caja de Ahorro",
            SatDeductionCode: "004",
            Amount: 1200.00m,
            ReferenceDocumentNumber: "PREST-991",
            IsInfonavitOrLoan: true,
            Notes: "Cobro de adeudo pendiente"
        );
        var updated = await _service.CreateDeductionItemAsync(deductionDto, companyId: 1);

        updated.IsSuccess.Should().BeTrue();
        updated.Value.TotalDeductionsAmount.Should().Be(1200.00m);
        updated.Value.NetSeveranceAmountToPay.Should().Be(initialNet - 1200.00m);
        updated.Value.Deductions.Should().HaveCount(1);
    }

    [Fact]
    public async Task RemoveDeduction_ShouldRecalculateNetPayCorrectly()
    {
        var dto = new CalculateSeveranceSettlementDto(
            CompanyId: 1,
            EmployeeId: 105,
            EmployeeNumber: "EMP-105",
            EmployeeFullName: "Martín Sandoval",
            Department: "Tráfico",
            JobPosition: "Despachador",
            HireDateUtc: new DateTime(2024, 1, 1),
            TerminationDateUtc: new DateTime(2025, 1, 1),
            TerminationType: (int)TerminationType.RenunciaVoluntaria,
            DailyBaseSalary: 400.00m,
            IntegratedDailySalarySdi: 430.00m,
            WorkedDaysPendingAmount: 2000.00m,
            Notes: "Finiquito"
        );
        var created = await _service.CalculateSeveranceSettlementAsync(dto);
        var deductionDto = new AddSeveranceDeductionDto(created.Value.Id, "D-005", "Anticipo de viaje", "005", 500m, "ANT-1", false, null);
        var withDeduction = await _service.CreateDeductionItemAsync(deductionDto, 1);
        var deductionId = withDeduction.Value.Deductions.First().Id;

        var removed = await _service.DeleteDeductionItemAsync(created.Value.Id, deductionId, 1);

        removed.IsSuccess.Should().BeTrue();
        removed.Value.TotalDeductionsAmount.Should().Be(0m);
        removed.Value.Deductions.Should().BeEmpty();
    }

    [Fact]
    public async Task ApproveSeverance_Company1_HRApprovalShouldSetStatusToAutorizadoLegal()
    {
        var dto = new CalculateSeveranceSettlementDto(
            CompanyId: 1,
            EmployeeId: 106,
            EmployeeNumber: "EMP-106",
            EmployeeFullName: "Héctor Villarreal",
            Department: "Seguridad",
            JobPosition: "Monitorista GPS",
            HireDateUtc: new DateTime(2023, 1, 1),
            TerminationDateUtc: new DateTime(2025, 1, 1),
            TerminationType: (int)TerminationType.RenunciaVoluntaria,
            DailyBaseSalary: 420.00m,
            IntegratedDailySalarySdi: 450.00m,
            WorkedDaysPendingAmount: 1000.00m,
            Notes: "Baja"
        );
        var created = await _service.CalculateSeveranceSettlementAsync(dto);

        var approveDto = new ApproveSeveranceSettlementDto(created.Value.Id, "Lic. Claudia Morales", false, "Revisión conforme");
        var approved = await _service.ApproveSeveranceSettlementAsync(approveDto, 1);

        approved.IsSuccess.Should().BeTrue();
        approved.Value.Status.Should().Be("AutorizadoLegal");
        approved.Value.ApprovedByHR.Should().Be("Lic. Claudia Morales");
    }

    [Fact]
    public async Task ApproveSeverance_Company2_HRApprovalShouldSetStatusToAprobadoRRHH_RequiringLegal()
    {
        var dto = new CalculateSeveranceSettlementDto(
            CompanyId: 2,
            EmployeeId: 107,
            EmployeeNumber: "EMP-107",
            EmployeeFullName: "Raúl Mendoza Peña",
            Department: "Operaciones",
            JobPosition: "Operador Internacional",
            HireDateUtc: new DateTime(2022, 1, 1),
            TerminationDateUtc: new DateTime(2026, 1, 1),
            TerminationType: (int)TerminationType.MutuoConsentimiento,
            DailyBaseSalary: 700.00m,
            IntegratedDailySalarySdi: 760.00m,
            WorkedDaysPendingAmount: 0m,
            Notes: "Acuerdo amistoso"
        );
        var created = await _service.CalculateSeveranceSettlementAsync(dto);

        var approveHrDto = new ApproveSeveranceSettlementDto(created.Value.Id, "Lic. Daniela Vega", false, "Aprobado por RRHH");
        var hrApproved = await _service.ApproveSeveranceSettlementAsync(approveHrDto, 2);

        hrApproved.IsSuccess.Should().BeTrue();
        hrApproved.Value.Status.Should().Be("AprobadoRRHH");

        var approveLegalDto = new ApproveSeveranceSettlementDto(created.Value.Id, "Lic. Mauricio Cantú (Jurídico)", true, "Visto bueno jurídico emitido");
        var legalApproved = await _service.ApproveSeveranceSettlementAsync(approveLegalDto, 2);

        legalApproved.IsSuccess.Should().BeTrue();
        legalApproved.Value.Status.Should().Be("AutorizadoLegal");
        legalApproved.Value.AuthorizedByLegal.Should().Be("Lic. Mauricio Cantú (Jurídico)");
    }

    [Fact]
    public async Task DisburseSeverance_WhenAuthorized_ShouldTransitionToDispersadoTesoreria()
    {
        var dto = new CalculateSeveranceSettlementDto(
            CompanyId: 1,
            EmployeeId: 108,
            EmployeeNumber: "EMP-108",
            EmployeeFullName: "Sergio Benítez",
            Department: "Tráfico",
            JobPosition: "Operador",
            HireDateUtc: new DateTime(2024, 1, 1),
            TerminationDateUtc: new DateTime(2025, 1, 1),
            TerminationType: (int)TerminationType.RenunciaVoluntaria,
            DailyBaseSalary: 450.00m,
            IntegratedDailySalarySdi: 480.00m,
            WorkedDaysPendingAmount: 2000.00m,
            Notes: "Dispersión"
        );
        var created = await _service.CalculateSeveranceSettlementAsync(dto);
        await _service.ApproveSeveranceSettlementAsync(new ApproveSeveranceSettlementDto(created.Value.Id, "Claudia Morales", false, null), 1);

        var disburseDto = new DisburseSeveranceSettlementDto(created.Value.Id, "CP. Roberto Elizondo", "SPEI-BBVA-2026-99901", "Pago vía transferencia bancaria");
        var disbursed = await _service.DisburseSeveranceSettlementAsync(disburseDto, 1);

        disbursed.IsSuccess.Should().BeTrue();
        disbursed.Value.Status.Should().Be("DispersadoTesoreria");
        disbursed.Value.BankDisbursementReference.Should().Be("SPEI-BBVA-2026-99901");
        disbursed.Value.DisbursedByTreasury.Should().Be("CP. Roberto Elizondo");
    }

    [Fact]
    public async Task ScheduleCfcrlAgreement_ShouldGenerateFolioAndScheduleAudiencia()
    {
        var dto = new CalculateSeveranceSettlementDto(
            CompanyId: 1,
            EmployeeId: 109,
            EmployeeNumber: "EMP-109",
            EmployeeFullName: "Ernesto Dávila",
            Department: "Operaciones",
            JobPosition: "Operador",
            HireDateUtc: new DateTime(2021, 1, 1),
            TerminationDateUtc: new DateTime(2025, 1, 1),
            TerminationType: (int)TerminationType.DespidoInjustificadoArt48,
            DailyBaseSalary: 600.00m,
            IntegratedDailySalarySdi: 650.00m,
            WorkedDaysPendingAmount: 0m,
            Notes: "Programar cita CFCRL"
        );
        var created = await _service.CalculateSeveranceSettlementAsync(dto);

        var scheduleDto = new ScheduleCfcrlAgreementDto(
            SettlementId: created.Value.Id,
            CfcrlBranchOffice: "Sede Centro Monterrey",
            ConciliatorOfficialName: "Lic. Andrea Lozano",
            ScheduledAudienciaUtc: DateTime.UtcNow.AddDays(3),
            Notes: "Audiencia de ratificación y firma de convenio"
        );
        var agreement = await _service.ScheduleCfcrlAgreementAsync(scheduleDto, 1);

        agreement.IsSuccess.Should().BeTrue();
        agreement.Value.AgreementFolio.Should().StartWith("CFCRL-");
        agreement.Value.RatificationStatus.Should().Be("PendienteAudiencia");
        agreement.Value.ConciliatorOfficialName.Should().Be("Lic. Andrea Lozano");
    }

    [Fact]
    public async Task UpdateCfcrlAgreementStatus_Ratificado_ShouldUpdateSettlementStatusToRatificadoCFCRL()
    {
        var dto = new CalculateSeveranceSettlementDto(
            CompanyId: 1,
            EmployeeId: 110,
            EmployeeNumber: "EMP-110",
            EmployeeFullName: "Francisco Luna",
            Department: "Operaciones",
            JobPosition: "Operador",
            HireDateUtc: new DateTime(2020, 1, 1),
            TerminationDateUtc: new DateTime(2025, 1, 1),
            TerminationType: (int)TerminationType.DespidoInjustificadoArt48,
            DailyBaseSalary: 600.00m,
            IntegratedDailySalarySdi: 650.00m,
            WorkedDaysPendingAmount: 0m,
            Notes: "CFC"
        );
        var created = await _service.CalculateSeveranceSettlementAsync(dto);
        var scheduleDto = new ScheduleCfcrlAgreementDto(created.Value.Id, "Sede Escobedo", "Lic. Gabriel Santos", DateTime.UtcNow.AddDays(1), null);
        var agreement = await _service.ScheduleCfcrlAgreementAsync(scheduleDto, 1);

        var updateDto = new UpdateCfcrlAgreementStatusDto(
            AgreementId: agreement.Value.Id,
            RatificationStatus: (int)RatificationStatus.Ratificado,
            DigitalSignatureToken: "SHA256-TOKEN-CFCRL-VALIDATED",
            SignedSettlementLetterPdfToken: "DOC-2026-CONV.pdf",
            Notes: "Ratificación completada con éxito"
        );
        var updated = await _service.UpdateCfcrlAgreementStatusAsync(updateDto, 1);

        updated.IsSuccess.Should().BeTrue();
        updated.Value.RatificationStatus.Should().Be("Ratificado");

        var settlement = await _service.GetSettlementByIdAsync(created.Value.Id, 1);
        settlement.Value.Status.Should().Be("RatificadoCFCRL");
        settlement.Value.CfcrlRatificationDateUtc.Should().NotBeNull();
    }

    [Fact]
    public async Task DashboardSummary_ShouldAggregateTotalsAccurately()
    {
        var dto1 = new CalculateSeveranceSettlementDto(
            CompanyId: 1,
            EmployeeId: 113,
            EmployeeNumber: "EMP-113",
            EmployeeFullName: "Colaborador 1",
            Department: "Tráfico",
            JobPosition: "Operador",
            HireDateUtc: new DateTime(2023, 1, 1),
            TerminationDateUtc: new DateTime(2025, 1, 1),
            TerminationType: (int)TerminationType.RenunciaVoluntaria,
            DailyBaseSalary: 500m,
            IntegratedDailySalarySdi: 540m,
            WorkedDaysPendingAmount: 1000m,
            Notes: null
        );
        var set1 = await _service.CalculateSeveranceSettlementAsync(dto1);

        var dto2 = new CalculateSeveranceSettlementDto(
            CompanyId: 1,
            EmployeeId: 114,
            EmployeeNumber: "EMP-114",
            EmployeeFullName: "Colaborador 2",
            Department: "Taller",
            JobPosition: "Mecánico",
            HireDateUtc: new DateTime(2022, 1, 1),
            TerminationDateUtc: new DateTime(2025, 1, 1),
            TerminationType: (int)TerminationType.RenunciaVoluntaria,
            DailyBaseSalary: 600m,
            IntegratedDailySalarySdi: 650m,
            WorkedDaysPendingAmount: 2000m,
            Notes: null
        );
        var set2 = await _service.CalculateSeveranceSettlementAsync(dto2);
        await _service.ApproveSeveranceSettlementAsync(new ApproveSeveranceSettlementDto(set2.Value.Id, "Claudia Morales", false, null), 1);
        await _service.DisburseSeveranceSettlementAsync(new DisburseSeveranceSettlementDto(set2.Value.Id, "Roberto Elizondo", "SPEI-12345", null), 1);

        var summary = await _service.GetDashboardSummaryAsync(companyId: 1);

        summary.IsSuccess.Should().BeTrue();
        summary.Value.TotalSettlements.Should().BeGreaterOrEqualTo(2);
        summary.Value.PendingApprovalCount.Should().BeGreaterOrEqualTo(1);
        summary.Value.TotalNetDisbursedAmount.Should().BeGreaterThan(0m);
    }
}
