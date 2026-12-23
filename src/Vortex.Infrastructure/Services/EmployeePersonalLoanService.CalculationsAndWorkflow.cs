using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Common.Results;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class EmployeePersonalLoanService
{
    public async Task<Result<SimulatedLoanScheduleResultDto>> CalculateLoanScheduleAsync(SimulateLoanScheduleDto dto, CancellationToken ct = default)
    {
        try
        {
            var policy = _policyProvider.GetPolicy<IPersonalLoanPolicy>(dto.CompanyId);

            decimal annualRate = 0.0m;
            if (dto.LoanAgreementTypeId.HasValue && dto.LoanAgreementTypeId.Value > 0)
            {
                var agreement = await _dbContext.LoanAgreementTypes.FindAsync(new object[] { dto.LoanAgreementTypeId.Value }, ct);
                if (agreement != null)
                {
                    annualRate = agreement.DefaultAnnualInterestRatePercentage;
                }
            }

            decimal periodicPayment = policy.CalculatePeriodicInstallment(dto.PrincipalAmount, annualRate, dto.TotalInstallments, dto.DeductionFrequency);
            decimal totalPayable = periodicPayment * dto.TotalInstallments;
            decimal totalInterest = Math.Max(0.0m, totalPayable - dto.PrincipalAmount);

            decimal debtCapacityPct = policy.GetMaxDebtCapacityPercentage("OPERADOR");
            decimal estimatedNetSalaryPerPeriod = dto.DeductionFrequency == LoanDeductionFrequency.Semanal ? 3500.00m : 7500.00m;
            decimal maxPeriodicDeduction = estimatedNetSalaryPerPeriod * (debtCapacityPct / 100.0m);
            bool isWithinCapacity = periodicPayment <= maxPeriodicDeduction;

            var installments = new List<SimulatedInstallmentDto>();
            DateTime baseDate = dto.StartDateUtc ?? DateTime.UtcNow;
            decimal runningBalance = totalPayable;
            decimal principalPerInstallment = Math.Round(dto.PrincipalAmount / dto.TotalInstallments, 2);
            decimal interestPerInstallment = Math.Round(totalInterest / dto.TotalInstallments, 2);

            for (int i = 1; i <= dto.TotalInstallments; i++)
            {
                DateTime dueDate = dto.DeductionFrequency switch
                {
                    LoanDeductionFrequency.Semanal => baseDate.AddDays(7 * i),
                    LoanDeductionFrequency.Quincenal => baseDate.AddDays(15 * i),
                    _ => baseDate.AddMonths(i)
                };

                runningBalance = Math.Max(0.0m, runningBalance - periodicPayment);
                installments.Add(new SimulatedInstallmentDto(
                    i,
                    dueDate,
                    principalPerInstallment,
                    interestPerInstallment,
                    periodicPayment,
                    runningBalance
                ));
            }

            return Result<SimulatedLoanScheduleResultDto>.Success(new SimulatedLoanScheduleResultDto(
                dto.PrincipalAmount,
                annualRate,
                totalInterest,
                totalPayable,
                dto.TotalInstallments,
                periodicPayment,
                dto.DeductionFrequency,
                debtCapacityPct,
                maxPeriodicDeduction,
                isWithinCapacity,
                installments
            ));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al simular corrida financiera para empresa {CompanyId}", dto.CompanyId);
            return Result<SimulatedLoanScheduleResultDto>.Failure($"Error al simular corrida: {ex.Message}");
        }
    }

    public async Task<Result<EmployeePersonalLoanDto>> CreateLoanRequestAsync(CreatePersonalLoanRequestDto dto, CancellationToken ct = default)
    {
        try
        {
            var agreement = await _dbContext.LoanAgreementTypes.FindAsync(new object[] { dto.LoanAgreementTypeId }, ct);
            if (agreement == null)
                return Result<EmployeePersonalLoanDto>.Failure($"No existe el convenio o tipo de crédito con ID {dto.LoanAgreementTypeId}.");

            var policy = _policyProvider.GetPolicy<IPersonalLoanPolicy>(dto.CompanyId);

            int maxInstallments = Math.Min(agreement.MaxInstallments, policy.GetMaxInstallmentTermQuincenas(agreement.Code));
            if (dto.TotalInstallments > maxInstallments)
            {
                return Result<EmployeePersonalLoanDto>.Failure(
                    $"El plazo de {dto.TotalInstallments} parcialidades excede el límite máximo de {maxInstallments} configurado para este convenio.");
            }

            if (dto.PrincipalAmount > agreement.MaxAmount)
            {
                return Result<EmployeePersonalLoanDto>.Failure(
                    $"El monto solicitado de ${dto.PrincipalAmount:N2} excede el monto máximo de ${agreement.MaxAmount:N2} del convenio.");
            }

            decimal annualRate = agreement.DefaultAnnualInterestRatePercentage;

            decimal periodicPayment = policy.CalculatePeriodicInstallment(dto.PrincipalAmount, annualRate, dto.TotalInstallments, dto.DeductionFrequency);
            decimal totalPayable = periodicPayment * dto.TotalInstallments;
            decimal totalInterest = Math.Max(0.0m, totalPayable - dto.PrincipalAmount);

            int year = DateTime.UtcNow.Year;
            int nextNumber = await _dbContext.EmployeePersonalLoans
                .CountAsync(l => l.CompanyId == dto.CompanyId && l.RequestDateUtc.Year == year, ct) + 1;
            string folio = $"PREST-{year}-{nextNumber:D5}";
            string promissoryNumber = $"PAG-{year}-{nextNumber:D5}";

            var loan = new EmployeePersonalLoan
            {
                CompanyId = dto.CompanyId,
                Folio = folio,
                EmployeeId = dto.EmployeeId,
                EmployeeFullName = dto.EmployeeFullName.Trim(),
                EmployeeRfc = dto.EmployeeRfc.Trim().ToUpperInvariant(),
                EmployeePosition = dto.EmployeePosition.Trim(),
                EmployeeDailySalary = dto.EmployeeDailySalary,
                LoanAgreementTypeId = dto.LoanAgreementTypeId,
                LoanAgreementTypeName = agreement.ConceptName,
                RequestDateUtc = DateTime.UtcNow,
                StartDateUtc = dto.StartDateUtc,
                PrincipalAmount = dto.PrincipalAmount,
                AnnualInterestRatePercentage = annualRate,
                TotalInterestAmount = totalInterest,
                TotalAmountPayable = totalPayable,
                TotalInstallments = dto.TotalInstallments,
                InstallmentAmount = periodicPayment,
                DeductionFrequency = dto.DeductionFrequency,
                TotalAmountRepaid = 0.0m,
                OutstandingBalance = totalPayable,
                Status = PersonalLoanStatus.Solicitado,
                PurposeNotes = dto.PurposeNotes?.Trim(),
                PromissoryNoteNumber = promissoryNumber,
                CreatedBy = dto.CreatedBy
            };

            _dbContext.EmployeePersonalLoans.Add(loan);
            await _dbContext.SaveChangesAsync(ct);

            var installmentEntities = new List<PersonalLoanInstallment>();
            decimal runningBalance = totalPayable;
            decimal principalPerInstallment = Math.Round(dto.PrincipalAmount / dto.TotalInstallments, 2);
            decimal interestPerInstallment = Math.Round(totalInterest / dto.TotalInstallments, 2);

            for (int i = 1; i <= dto.TotalInstallments; i++)
            {
                DateTime dueDate = dto.DeductionFrequency switch
                {
                    LoanDeductionFrequency.Semanal => dto.StartDateUtc.AddDays(7 * i),
                    LoanDeductionFrequency.Quincenal => dto.StartDateUtc.AddDays(15 * i),
                    _ => dto.StartDateUtc.AddMonths(i)
                };

                runningBalance = Math.Max(0.0m, runningBalance - periodicPayment);
                installmentEntities.Add(new PersonalLoanInstallment
                {
                    CompanyId = dto.CompanyId,
                    EmployeePersonalLoanId = loan.Id,
                    InstallmentNumber = i,
                    DueDateUtc = dueDate,
                    PrincipalAmount = principalPerInstallment,
                    InterestAmount = interestPerInstallment,
                    TotalInstallmentAmount = periodicPayment,
                    AmountPaid = 0.0m,
                    RemainingBalance = periodicPayment,
                    Status = InstallmentStatus.Pendiente,
                    CreatedBy = dto.CreatedBy
                });
            }

            _dbContext.PersonalLoanInstallments.AddRange(installmentEntities);
            await _dbContext.SaveChangesAsync(ct);

            return await GetLoanByIdAsync(loan.Id, ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear solicitud de préstamo para colaborador {EmployeeId}", dto.EmployeeId);
            return Result<EmployeePersonalLoanDto>.Failure($"Error al crear solicitud de préstamo: {ex.Message}");
        }
    }

    public async Task<Result<EmployeePersonalLoanDto>> ApproveLoanAsync(ApprovePersonalLoanDto dto, CancellationToken ct = default)
    {
        try
        {
            var loan = await _dbContext.EmployeePersonalLoans.FindAsync(new object[] { dto.LoanId }, ct);
            if (loan == null)
                return Result<EmployeePersonalLoanDto>.Failure($"No se encontró el préstamo con ID {dto.LoanId}.");

            if (loan.Status == PersonalLoanStatus.Rechazado || loan.Status == PersonalLoanStatus.Cancelado || loan.Status == PersonalLoanStatus.Liquidado)
            {
                return Result<EmployeePersonalLoanDto>.Failure($"El préstamo se encuentra en estado '{loan.Status}' y no puede ser autorizado.");
            }

            var policy = _policyProvider.GetPolicy<IPersonalLoanPolicy>(loan.CompanyId);
            bool requiresDual = policy.RequiresDualApproval(loan.PrincipalAmount);

            if (dto.ApprovalStage.Equals("Supervisor", StringComparison.OrdinalIgnoreCase))
            {
                loan.SupervisorApprovalUserId = dto.ApproverUserId.Trim();
                loan.SupervisorApprovalDateUtc = DateTime.UtcNow;

                if (requiresDual)
                {
                    loan.Status = PersonalLoanStatus.AprobadoJefe;
                }
                else
                {
                    loan.Status = PersonalLoanStatus.ActivoEnCobro;
                    loan.PromissoryNoteSignedHash = GenerateHash(
                        $"{loan.Folio}|{loan.PromissoryNoteNumber}|{loan.EmployeeId}|{loan.PrincipalAmount}|{loan.TotalAmountPayable}|{DateTime.UtcNow:O}|{dto.ApproverUserId}");
                }
            }
            else if (dto.ApprovalStage.Equals("Finance", StringComparison.OrdinalIgnoreCase))
            {
                loan.FinanceApprovalUserId = dto.ApproverUserId.Trim();
                loan.FinanceApprovalDateUtc = DateTime.UtcNow;
                loan.Status = PersonalLoanStatus.ActivoEnCobro;
                loan.PromissoryNoteSignedHash = GenerateHash(
                    $"{loan.Folio}|{loan.PromissoryNoteNumber}|{loan.EmployeeId}|{loan.PrincipalAmount}|{loan.TotalAmountPayable}|{DateTime.UtcNow:O}|{dto.ApproverUserId}");
            }

            loan.UpdatedAtUtc = DateTime.UtcNow;
            loan.UpdatedBy = dto.ApproverUserId;

            await _dbContext.SaveChangesAsync(ct);
            return await GetLoanByIdAsync(loan.Id, ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al autorizar préstamo con ID {LoanId}", dto.LoanId);
            return Result<EmployeePersonalLoanDto>.Failure($"Error al autorizar préstamo: {ex.Message}");
        }
    }

    public async Task<Result<EmployeePersonalLoanDto>> RejectLoanAsync(RejectPersonalLoanDto dto, CancellationToken ct = default)
    {
        try
        {
            var loan = await _dbContext.EmployeePersonalLoans.FindAsync(new object[] { dto.LoanId }, ct);
            if (loan == null)
                return Result<EmployeePersonalLoanDto>.Failure($"No se encontró el préstamo con ID {dto.LoanId}.");

            loan.Status = PersonalLoanStatus.Rechazado;
            loan.RejectionReason = dto.RejectionReason.Trim();
            loan.UpdatedAtUtc = DateTime.UtcNow;
            loan.UpdatedBy = dto.RejectorUserId;

            var installments = await _dbContext.PersonalLoanInstallments
                .Where(i => i.EmployeePersonalLoanId == dto.LoanId && i.Status == InstallmentStatus.Pendiente)
                .ToListAsync(ct);

            foreach (var inst in installments)
            {
                inst.Status = InstallmentStatus.Condonado;
                inst.Notes = $"Cancelado por rechazo del préstamo: {dto.RejectionReason}";
            }

            await _dbContext.SaveChangesAsync(ct);
            return await GetLoanByIdAsync(loan.Id, ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al rechazar préstamo con ID {LoanId}", dto.LoanId);
            return Result<EmployeePersonalLoanDto>.Failure($"Error al rechazar préstamo: {ex.Message}");
        }
    }
}
