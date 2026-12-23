using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Common.Results;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class EmployeePersonalLoanService : IEmployeePersonalLoanService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly ILogger<EmployeePersonalLoanService> _logger;

    public EmployeePersonalLoanService(
        VortexDbContext dbContext,
        ITenantPolicyProvider policyProvider,
        ILogger<EmployeePersonalLoanService> logger)
    {
        _dbContext = dbContext;
        _policyProvider = policyProvider;
        _logger = logger;
    }

    #region Convenios y Tipos de Préstamo

    public async Task<Result<List<LoanAgreementTypeDto>>> GetLoanAgreementTypesAsync(int companyId, CancellationToken ct = default)
    {
        try
        {
            var items = await _dbContext.LoanAgreementTypes
                .Where(t => t.CompanyId == companyId)
                .OrderBy(t => t.ConceptName)
                .Select(t => new LoanAgreementTypeDto(
                    t.Id,
                    t.CompanyId,
                    t.Code,
                    t.ConceptName,
                    t.Description,
                    t.MaxAmount,
                    t.MaxInstallments,
                    t.DefaultAnnualInterestRatePercentage,
                    t.DeductionFrequency,
                    t.RequiresGuarantor,
                    t.IsFiscalDeductible,
                    t.AccountingExpenseAccountId,
                    t.IsActive
                ))
                .ToListAsync(ct);

            return Result<List<LoanAgreementTypeDto>>.Success(items);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar convenios de préstamo para la empresa {CompanyId}", companyId);
            return Result<List<LoanAgreementTypeDto>>.Failure($"Error al consultar convenios: {ex.Message}");
        }
    }

    public async Task<Result<LoanAgreementTypeDto>> CreateLoanAgreementTypeAsync(CreateLoanAgreementTypeDto dto, CancellationToken ct = default)
    {
        try
        {
            bool exists = await _dbContext.LoanAgreementTypes
                .AnyAsync(t => t.CompanyId == dto.CompanyId && t.Code == dto.Code, ct);

            if (exists)
                return Result<LoanAgreementTypeDto>.Failure($"Ya existe un convenio con el código '{dto.Code}' para esta empresa.");

            var entity = new LoanAgreementType
            {
                CompanyId = dto.CompanyId,
                Code = dto.Code.Trim().ToUpperInvariant(),
                ConceptName = dto.ConceptName.Trim(),
                Description = dto.Description?.Trim() ?? string.Empty,
                MaxAmount = dto.MaxAmount,
                MaxInstallments = dto.MaxInstallments,
                DefaultAnnualInterestRatePercentage = dto.DefaultAnnualInterestRatePercentage,
                DeductionFrequency = dto.DeductionFrequency,
                RequiresGuarantor = dto.RequiresGuarantor,
                IsFiscalDeductible = dto.IsFiscalDeductible,
                AccountingExpenseAccountId = dto.AccountingExpenseAccountId?.Trim(),
                IsActive = true,
                CreatedBy = "RH_ADMIN"
            };

            _dbContext.LoanAgreementTypes.Add(entity);
            await _dbContext.SaveChangesAsync(ct);

            return Result<LoanAgreementTypeDto>.Success(new LoanAgreementTypeDto(
                entity.Id,
                entity.CompanyId,
                entity.Code,
                entity.ConceptName,
                entity.Description,
                entity.MaxAmount,
                entity.MaxInstallments,
                entity.DefaultAnnualInterestRatePercentage,
                entity.DeductionFrequency,
                entity.RequiresGuarantor,
                entity.IsFiscalDeductible,
                entity.AccountingExpenseAccountId,
                entity.IsActive
            ));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al registrar tipo de convenio de crédito con código {Code}", dto.Code);
            return Result<LoanAgreementTypeDto>.Failure($"Error al registrar convenio: {ex.Message}");
        }
    }

    public async Task<Result<LoanAgreementTypeDto>> UpdateLoanAgreementTypeAsync(int id, UpdateLoanAgreementTypeDto dto, CancellationToken ct = default)
    {
        try
        {
            var entity = await _dbContext.LoanAgreementTypes.FindAsync(new object[] { id }, ct);
            if (entity == null)
                return Result<LoanAgreementTypeDto>.Failure($"No se encontró el tipo de convenio con ID {id}.");

            entity.ConceptName = dto.ConceptName.Trim();
            entity.Description = dto.Description?.Trim() ?? string.Empty;
            entity.MaxAmount = dto.MaxAmount;
            entity.MaxInstallments = dto.MaxInstallments;
            entity.DefaultAnnualInterestRatePercentage = dto.DefaultAnnualInterestRatePercentage;
            entity.DeductionFrequency = dto.DeductionFrequency;
            entity.RequiresGuarantor = dto.RequiresGuarantor;
            entity.IsFiscalDeductible = dto.IsFiscalDeductible;
            entity.AccountingExpenseAccountId = dto.AccountingExpenseAccountId?.Trim();
            entity.IsActive = dto.IsActive;
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = "RH_ADMIN";

            await _dbContext.SaveChangesAsync(ct);

            return Result<LoanAgreementTypeDto>.Success(new LoanAgreementTypeDto(
                entity.Id,
                entity.CompanyId,
                entity.Code,
                entity.ConceptName,
                entity.Description,
                entity.MaxAmount,
                entity.MaxInstallments,
                entity.DefaultAnnualInterestRatePercentage,
                entity.DeductionFrequency,
                entity.RequiresGuarantor,
                entity.IsFiscalDeductible,
                entity.AccountingExpenseAccountId,
                entity.IsActive
            ));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al actualizar tipo de convenio {Id}", id);
            return Result<LoanAgreementTypeDto>.Failure($"Error al actualizar convenio: {ex.Message}");
        }
    }

    #endregion

    #region Préstamos al Personal - Consultas

    public async Task<Result<List<EmployeePersonalLoanDto>>> GetLoansAsync(int companyId, string? status = null, int? employeeId = null, CancellationToken ct = default)
    {
        try
        {
            var query = _dbContext.EmployeePersonalLoans.Where(l => l.CompanyId == companyId);

            if (!string.IsNullOrEmpty(status) && Enum.TryParse<PersonalLoanStatus>(status, true, out var parsedStatus))
            {
                query = query.Where(l => l.Status == parsedStatus);
            }

            if (employeeId.HasValue && employeeId.Value > 0)
            {
                query = query.Where(l => l.EmployeeId == employeeId.Value);
            }

            var items = await query
                .OrderByDescending(l => l.RequestDateUtc)
                .Select(l => new EmployeePersonalLoanDto(
                    l.Id,
                    l.CompanyId,
                    l.Folio,
                    l.EmployeeId,
                    l.EmployeeFullName,
                    l.EmployeeRfc,
                    l.EmployeePosition,
                    l.EmployeeDailySalary,
                    l.LoanAgreementTypeId,
                    l.LoanAgreementTypeName,
                    l.RequestDateUtc,
                    l.StartDateUtc,
                    l.PrincipalAmount,
                    l.AnnualInterestRatePercentage,
                    l.TotalInterestAmount,
                    l.TotalAmountPayable,
                    l.TotalInstallments,
                    l.InstallmentAmount,
                    l.DeductionFrequency,
                    l.TotalAmountRepaid,
                    l.OutstandingBalance,
                    l.Status,
                    l.PurposeNotes,
                    l.PromissoryNoteNumber,
                    l.PromissoryNoteSignedHash,
                    l.SupervisorApprovalUserId,
                    l.SupervisorApprovalDateUtc,
                    l.FinanceApprovalUserId,
                    l.FinanceApprovalDateUtc,
                    l.RejectionReason,
                    new List<PersonalLoanInstallmentDto>()
                ))
                .ToListAsync(ct);

            return Result<List<EmployeePersonalLoanDto>>.Success(items);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar préstamos del personal para la empresa {CompanyId}", companyId);
            return Result<List<EmployeePersonalLoanDto>>.Failure($"Error al consultar préstamos: {ex.Message}");
        }
    }

    public async Task<Result<EmployeePersonalLoanDto>> GetLoanByIdAsync(int id, CancellationToken ct = default)
    {
        try
        {
            var loan = await _dbContext.EmployeePersonalLoans.FindAsync(new object[] { id }, ct);
            if (loan == null)
                return Result<EmployeePersonalLoanDto>.Failure($"No se encontró el préstamo con ID {id}.");

            var installments = await _dbContext.PersonalLoanInstallments
                .Where(i => i.EmployeePersonalLoanId == id)
                .OrderBy(i => i.InstallmentNumber)
                .Select(i => new PersonalLoanInstallmentDto(
                    i.Id,
                    i.CompanyId,
                    i.EmployeePersonalLoanId,
                    i.InstallmentNumber,
                    i.DueDateUtc,
                    i.PrincipalAmount,
                    i.InterestAmount,
                    i.TotalInstallmentAmount,
                    i.AmountPaid,
                    i.RemainingBalance,
                    i.PaymentDateUtc,
                    i.PayrollFolio,
                    i.Status,
                    i.Notes
                ))
                .ToListAsync(ct);

            return Result<EmployeePersonalLoanDto>.Success(new EmployeePersonalLoanDto(
                loan.Id,
                loan.CompanyId,
                loan.Folio,
                loan.EmployeeId,
                loan.EmployeeFullName,
                loan.EmployeeRfc,
                loan.EmployeePosition,
                loan.EmployeeDailySalary,
                loan.LoanAgreementTypeId,
                loan.LoanAgreementTypeName,
                loan.RequestDateUtc,
                loan.StartDateUtc,
                loan.PrincipalAmount,
                loan.AnnualInterestRatePercentage,
                loan.TotalInterestAmount,
                loan.TotalAmountPayable,
                loan.TotalInstallments,
                loan.InstallmentAmount,
                loan.DeductionFrequency,
                loan.TotalAmountRepaid,
                loan.OutstandingBalance,
                loan.Status,
                loan.PurposeNotes,
                loan.PromissoryNoteNumber,
                loan.PromissoryNoteSignedHash,
                loan.SupervisorApprovalUserId,
                loan.SupervisorApprovalDateUtc,
                loan.FinanceApprovalUserId,
                loan.FinanceApprovalDateUtc,
                loan.RejectionReason,
                installments
            ));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar detalle del préstamo con ID {Id}", id);
            return Result<EmployeePersonalLoanDto>.Failure($"Error al consultar préstamo: {ex.Message}");
        }
    }

    #endregion
}
