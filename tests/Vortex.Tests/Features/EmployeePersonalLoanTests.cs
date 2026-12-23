using System;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;
using Xunit;

namespace Vortex.Tests.Features;

public class EmployeePersonalLoanTests : EmployeePersonalLoanTestBase
{
    [Fact]
    public async Task CreateLoanAgreementTypeAsync_ShouldSucceed_AndPreventDuplicates()
    {
        var dto = new CreateLoanAgreementTypeDto(
            CompanyId: 1,
            Code: "PREST-ORD",
            ConceptName: "Préstamo Personal Ordinario",
            Description: "Apoyo financiero",
            MaxAmount: 30000.00m,
            MaxInstallments: 24,
            DefaultAnnualInterestRatePercentage: 0.0m,
            DeductionFrequency: LoanDeductionFrequency.Quincenal,
            RequiresGuarantor: false,
            IsFiscalDeductible: true,
            AccountingExpenseAccountId: "1105-01-001"
        );

        var result = await _service.CreateLoanAgreementTypeAsync(dto);
        result.IsSuccess.Should().BeTrue();
        result.Value.Code.Should().Be("PREST-ORD");

        var duplicateResult = await _service.CreateLoanAgreementTypeAsync(dto);
        duplicateResult.IsSuccess.Should().BeFalse();
        duplicateResult.Error.Should().Contain("Ya existe un convenio");
    }

    [Fact]
    public async Task SimulateLoanScheduleAsync_ShouldCalculateInstallments_AndCheckDebtCapacity()
    {
        var simDto = new SimulateLoanScheduleDto(
            CompanyId: 1,
            EmployeeId: 101,
            PrincipalAmount: 12000.00m,
            TotalInstallments: 12,
            DeductionFrequency: LoanDeductionFrequency.Quincenal,
            LoanAgreementTypeId: null,
            StartDateUtc: DateTime.UtcNow
        );

        var result = await _service.CalculateLoanScheduleAsync(simDto);
        result.IsSuccess.Should().BeTrue();
        result.Value.PrincipalAmount.Should().Be(12000.00m);
        result.Value.TotalInstallments.Should().Be(12);
        result.Value.InstallmentAmount.Should().Be(1000.00m);
        result.Value.Installments.Should().HaveCount(12);
        result.Value.EmployeeDebtCapacityPercentage.Should().Be(30.0m);
    }

    [Fact]
    public async Task CreateLoanRequestAsync_ShouldGenerateFolio_AndInstallments()
    {
        var conv = await _service.CreateLoanAgreementTypeAsync(new CreateLoanAgreementTypeDto(
            CompanyId: 1,
            Code: "PREST-MED",
            ConceptName: "Auxilio Médico de Emergencia",
            Description: "Gastos médicos",
            MaxAmount: 25000.00m,
            MaxInstallments: 16,
            DefaultAnnualInterestRatePercentage: 0.0m,
            DeductionFrequency: LoanDeductionFrequency.Quincenal,
            RequiresGuarantor: false,
            IsFiscalDeductible: true,
            AccountingExpenseAccountId: "1105-01-002"
        ));

        var reqDto = new CreatePersonalLoanRequestDto(
            CompanyId: 1,
            EmployeeId: 101,
            EmployeeFullName: "Juan Pérez García",
            EmployeeRfc: "PEGJ850412H89",
            EmployeePosition: "Operador de Tractocamión Full",
            EmployeeDailySalary: 650.00m,
            LoanAgreementTypeId: conv.Value.Id,
            PrincipalAmount: 10000.00m,
            TotalInstallments: 10,
            DeductionFrequency: LoanDeductionFrequency.Quincenal,
            StartDateUtc: DateTime.UtcNow.AddDays(5),
            PurposeNotes: "Tratamiento médico familiar",
            CreatedBy: "TEST_USER"
        );

        var result = await _service.CreateLoanRequestAsync(reqDto);
        result.IsSuccess.Should().BeTrue();
        result.Value.Folio.Should().StartWith("PREST-");
        result.Value.PromissoryNoteNumber.Should().StartWith("PAG-");
        result.Value.Status.Should().Be(PersonalLoanStatus.Solicitado);
        result.Value.PrincipalAmount.Should().Be(10000.00m);
        result.Value.TotalAmountPayable.Should().Be(10000.00m);
        result.Value.Installments.Should().HaveCount(10);
        result.Value.Installments!.All(i => i.Status == InstallmentStatus.Pendiente).Should().BeTrue();
    }

    [Fact]
    public async Task ApproveLoanAsync_E1_Under20k_ShouldTransitionToActivoEnCobro_WithHash()
    {
        var conv = await _service.CreateLoanAgreementTypeAsync(new CreateLoanAgreementTypeDto(
            CompanyId: 1,
            Code: "PREST-ESC",
            ConceptName: "Apoyo Escolar",
            Description: "Útiles",
            MaxAmount: 20000.00m,
            MaxInstallments: 12,
            DefaultAnnualInterestRatePercentage: 0.0m,
            DeductionFrequency: LoanDeductionFrequency.Quincenal,
            RequiresGuarantor: false,
            IsFiscalDeductible: true,
            AccountingExpenseAccountId: "1105-01-003"
        ));

        var loan = await _service.CreateLoanRequestAsync(new CreatePersonalLoanRequestDto(
            CompanyId: 1,
            EmployeeId: 102,
            EmployeeFullName: "Carlos Rodríguez López",
            EmployeeRfc: "ROLC900822TR4",
            EmployeePosition: "Mecánico",
            EmployeeDailySalary: 700.00m,
            LoanAgreementTypeId: conv.Value.Id,
            PrincipalAmount: 8000.00m,
            TotalInstallments: 8,
            DeductionFrequency: LoanDeductionFrequency.Quincenal,
            StartDateUtc: DateTime.UtcNow.AddDays(3),
            PurposeNotes: "Inscripciones escolares",
            CreatedBy: "TEST_USER"
        ));

        var approveDto = new ApprovePersonalLoanDto(
            LoanId: loan.Value.Id,
            ApprovalStage: "Supervisor",
            ApproverUserId: "SUPERVISOR_E1",
            ApproverRole: "Jefe Directo",
            Notes: "Aprobado sin observaciones"
        );

        var approved = await _service.ApproveLoanAsync(approveDto);
        approved.IsSuccess.Should().BeTrue();
        approved.Value.Status.Should().Be(PersonalLoanStatus.ActivoEnCobro);
        approved.Value.SupervisorApprovalUserId.Should().Be("SUPERVISOR_E1");
        approved.Value.PromissoryNoteSignedHash.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task ApproveLoanAsync_E2_ShouldRequire_SupervisorAndFinance_DualApproval()
    {
        var conv = await _service.CreateLoanAgreementTypeAsync(new CreateLoanAgreementTypeDto(
            CompanyId: 2,
            Code: "PREST-CORP",
            ConceptName: "Crédito Corporativo Seguridad",
            Description: "Crédito preferencial",
            MaxAmount: 50000.00m,
            MaxInstallments: 16,
            DefaultAnnualInterestRatePercentage: 12.0m,
            DeductionFrequency: LoanDeductionFrequency.Quincenal,
            RequiresGuarantor: true,
            IsFiscalDeductible: true,
            AccountingExpenseAccountId: "1105-02-001"
        ));

        var loan = await _service.CreateLoanRequestAsync(new CreatePersonalLoanRequestDto(
            CompanyId: 2,
            EmployeeId: 201,
            EmployeeFullName: "Roberto Sánchez Mendoza",
            EmployeeRfc: "SAMR8305101A2",
            EmployeePosition: "Operador B1",
            EmployeeDailySalary: 950.00m,
            LoanAgreementTypeId: conv.Value.Id,
            PrincipalAmount: 20000.00m,
            TotalInstallments: 10,
            DeductionFrequency: LoanDeductionFrequency.Quincenal,
            StartDateUtc: DateTime.UtcNow.AddDays(5),
            PurposeNotes: "Remodelación",
            CreatedBy: "TEST_USER"
        ));

        var stage1 = await _service.ApproveLoanAsync(new ApprovePersonalLoanDto(
            LoanId: loan.Value.Id,
            ApprovalStage: "Supervisor",
            ApproverUserId: "SUPERVISOR_E2",
            ApproverRole: "Jefe de Tráfico",
            Notes: "Etapa 1 aprobada"
        ));

        stage1.IsSuccess.Should().BeTrue();
        stage1.Value.Status.Should().Be(PersonalLoanStatus.AprobadoJefe);
        stage1.Value.SupervisorApprovalUserId.Should().Be("SUPERVISOR_E2");
        stage1.Value.FinanceApprovalUserId.Should().BeNull();

        var stage2 = await _service.ApproveLoanAsync(new ApprovePersonalLoanDto(
            LoanId: loan.Value.Id,
            ApprovalStage: "Finance",
            ApproverUserId: "DIR_FINANZAS_E2",
            ApproverRole: "Dirección Financiera",
            Notes: "Etapa 2 autorizada y firmado pagaré"
        ));

        stage2.IsSuccess.Should().BeTrue();
        stage2.Value.Status.Should().Be(PersonalLoanStatus.ActivoEnCobro);
        stage2.Value.FinanceApprovalUserId.Should().Be("DIR_FINANZAS_E2");
        stage2.Value.PromissoryNoteSignedHash.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task RejectLoanAsync_ShouldCancelPendingInstallments_AndSetReason()
    {
        var conv = await _service.CreateLoanAgreementTypeAsync(new CreateLoanAgreementTypeDto(
            CompanyId: 1,
            Code: "PREST-ORD2",
            ConceptName: "Préstamo Rechazable",
            Description: "Prueba rechazo",
            MaxAmount: 30000.00m,
            MaxInstallments: 12,
            DefaultAnnualInterestRatePercentage: 0.0m,
            DeductionFrequency: LoanDeductionFrequency.Quincenal,
            RequiresGuarantor: false,
            IsFiscalDeductible: true,
            AccountingExpenseAccountId: "1105-01-004"
        ));

        var loan = await _service.CreateLoanRequestAsync(new CreatePersonalLoanRequestDto(
            CompanyId: 1,
            EmployeeId: 103,
            EmployeeFullName: "Fernando Garza Santos",
            EmployeeRfc: "GASF880115H33",
            EmployeePosition: "Operador",
            EmployeeDailySalary: 600.00m,
            LoanAgreementTypeId: conv.Value.Id,
            PrincipalAmount: 15000.00m,
            TotalInstallments: 6,
            DeductionFrequency: LoanDeductionFrequency.Quincenal,
            StartDateUtc: DateTime.UtcNow.AddDays(5),
            PurposeNotes: "Gastos",
            CreatedBy: "TEST_USER"
        ));

        var rejectResult = await _service.RejectLoanAsync(new RejectPersonalLoanDto(
            LoanId: loan.Value.Id,
            RejectorUserId: "AUDITOR_RRHH",
            RejectionReason: "Sobreendeudamiento detectado en historial crediticio"
        ));

        rejectResult.IsSuccess.Should().BeTrue();
        rejectResult.Value.Status.Should().Be(PersonalLoanStatus.Rechazado);
        rejectResult.Value.RejectionReason.Should().Contain("Sobreendeudamiento");
    }
}
