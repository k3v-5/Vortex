using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class EmployeeSeveranceService
{
    public async Task<Result<EmployeeSeveranceSettlementResponseDto>> ApproveSeveranceSettlementAsync(ApproveSeveranceSettlementDto dto, int? companyId, CancellationToken cancellationToken = default)
    {
        var validation = await _approveValidator.ValidateAsync(dto, cancellationToken);
        if (!validation.IsValid)
            return Result<EmployeeSeveranceSettlementResponseDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));

        var query = _context.EmployeeSeveranceSettlements
            .Include(s => s.Perceptions)
            .Include(s => s.Deductions)
            .Include(s => s.Agreements)
            .AsQueryable();

        if (companyId.HasValue && companyId.Value > 0)
            query = query.Where(s => s.CompanyId == companyId.Value);

        var settlement = await query.FirstOrDefaultAsync(s => s.Id == dto.SettlementId, cancellationToken);
        if (settlement == null)
            return Result<EmployeeSeveranceSettlementResponseDto>.Failure($"No se encontró la liquidación {dto.SettlementId}.");

        var policy = _policyProvider.GetPolicy<ISeverancePolicy>(settlement.CompanyId);

        if (dto.IsLegalApproval)
        {
            if (settlement.Status != SeveranceSettlementStatus.AprobadoRRHH)
                return Result<EmployeeSeveranceSettlementResponseDto>.Failure("La liquidación debe contar con aprobación previa de Recursos Humanos antes del Vo.Bo. Legal.");

            settlement.AuthorizedByLegal = dto.ApproverUser;
            settlement.AuthorizedByLegalAtUtc = DateTime.UtcNow;
            settlement.Status = SeveranceSettlementStatus.AutorizadoLegal;
        }
        else
        {
            settlement.ApprovedByHR = dto.ApproverUser;
            settlement.ApprovedByHRAtUtc = DateTime.UtcNow;

            if (policy.RequiresLegalDepartmentSignoff())
            {
                settlement.Status = SeveranceSettlementStatus.AprobadoRRHH;
            }
            else
            {
                settlement.Status = SeveranceSettlementStatus.AutorizadoLegal;
            }
        }

        if (!string.IsNullOrWhiteSpace(dto.Notes))
        {
            settlement.Notes = $"{settlement.Notes} [Aprobación: {dto.Notes}]".Trim();
        }

        await _context.SaveChangesAsync(cancellationToken);
        return Result<EmployeeSeveranceSettlementResponseDto>.Success(MapToResponseDto(settlement));
    }

    public async Task<Result<EmployeeSeveranceSettlementResponseDto>> DisburseSeveranceSettlementAsync(DisburseSeveranceSettlementDto dto, int? companyId, CancellationToken cancellationToken = default)
    {
        var validation = await _disburseValidator.ValidateAsync(dto, cancellationToken);
        if (!validation.IsValid)
            return Result<EmployeeSeveranceSettlementResponseDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));

        var query = _context.EmployeeSeveranceSettlements
            .Include(s => s.Perceptions)
            .Include(s => s.Deductions)
            .Include(s => s.Agreements)
            .AsQueryable();

        if (companyId.HasValue && companyId.Value > 0)
            query = query.Where(s => s.CompanyId == companyId.Value);

        var settlement = await query.FirstOrDefaultAsync(s => s.Id == dto.SettlementId, cancellationToken);
        if (settlement == null)
            return Result<EmployeeSeveranceSettlementResponseDto>.Failure($"No se encontró la liquidación {dto.SettlementId}.");

        if (settlement.Status != SeveranceSettlementStatus.AutorizadoLegal)
            return Result<EmployeeSeveranceSettlementResponseDto>.Failure("La liquidación debe estar autorizada legalmente antes de proceder a la dispersión en Tesorería.");

        settlement.DisbursedByTreasury = dto.DisbursedBy;
        settlement.DisbursedAtUtc = DateTime.UtcNow;
        settlement.BankDisbursementReference = dto.BankDisbursementReference;
        settlement.Status = SeveranceSettlementStatus.DispersadoTesoreria;

        if (!string.IsNullOrWhiteSpace(dto.Notes))
        {
            settlement.Notes = $"{settlement.Notes} [Dispersión SPEI: {dto.Notes}]".Trim();
        }

        await _context.SaveChangesAsync(cancellationToken);
        return Result<EmployeeSeveranceSettlementResponseDto>.Success(MapToResponseDto(settlement));
    }

    public async Task<Result<EmployeeSeveranceSettlementResponseDto>> CreateDeductionItemAsync(AddSeveranceDeductionDto dto, int? companyId, CancellationToken cancellationToken = default)
    {
        var validation = await _deductionValidator.ValidateAsync(dto, cancellationToken);
        if (!validation.IsValid)
            return Result<EmployeeSeveranceSettlementResponseDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));

        var query = _context.EmployeeSeveranceSettlements
            .Include(s => s.Perceptions)
            .Include(s => s.Deductions)
            .Include(s => s.Agreements)
            .AsQueryable();

        if (companyId.HasValue && companyId.Value > 0)
            query = query.Where(s => s.CompanyId == companyId.Value);

        var settlement = await query.FirstOrDefaultAsync(s => s.Id == dto.SettlementId, cancellationToken);
        if (settlement == null)
            return Result<EmployeeSeveranceSettlementResponseDto>.Failure($"No se encontró la liquidación {dto.SettlementId}.");

        if (settlement.Status >= SeveranceSettlementStatus.DispersadoTesoreria)
            return Result<EmployeeSeveranceSettlementResponseDto>.Failure("No se pueden agregar deducciones a una liquidación ya dispersada o ratificada.");

        var deduction = new EmployeeSeveranceDeductionItem
        {
            CompanyId = settlement.CompanyId,
            SeveranceSettlementId = settlement.Id,
            DeductionConceptCode = dto.DeductionConceptCode,
            ConceptDescription = dto.ConceptDescription,
            SatDeductionCode = dto.SatDeductionCode,
            Amount = Math.Round(dto.Amount, 2),
            ReferenceDocumentNumber = dto.ReferenceDocumentNumber,
            IsInfonavitOrLoan = dto.IsInfonavitOrLoan,
            Notes = dto.Notes ?? string.Empty
        };

        settlement.Deductions.Add(deduction);
        RecalculateSettlementTotals(settlement);

        await _context.SaveChangesAsync(cancellationToken);
        return Result<EmployeeSeveranceSettlementResponseDto>.Success(MapToResponseDto(settlement));
    }

    public async Task<Result<EmployeeSeveranceSettlementResponseDto>> DeleteDeductionItemAsync(int settlementId, int deductionId, int? companyId, CancellationToken cancellationToken = default)
    {
        var query = _context.EmployeeSeveranceSettlements
            .Include(s => s.Perceptions)
            .Include(s => s.Deductions)
            .Include(s => s.Agreements)
            .AsQueryable();

        if (companyId.HasValue && companyId.Value > 0)
            query = query.Where(s => s.CompanyId == companyId.Value);

        var settlement = await query.FirstOrDefaultAsync(s => s.Id == settlementId, cancellationToken);
        if (settlement == null)
            return Result<EmployeeSeveranceSettlementResponseDto>.Failure($"No se encontró la liquidación {settlementId}.");

        if (settlement.Status >= SeveranceSettlementStatus.DispersadoTesoreria)
            return Result<EmployeeSeveranceSettlementResponseDto>.Failure("No se pueden eliminar deducciones de una liquidación ya dispersada.");

        var deduction = settlement.Deductions.FirstOrDefault(d => d.Id == deductionId);
        if (deduction == null)
            return Result<EmployeeSeveranceSettlementResponseDto>.Failure($"No se encontró la deducción {deductionId}.");

        settlement.Deductions.Remove(deduction);
        _context.EmployeeSeveranceDeductionItems.Remove(deduction);
        RecalculateSettlementTotals(settlement);

        await _context.SaveChangesAsync(cancellationToken);
        return Result<EmployeeSeveranceSettlementResponseDto>.Success(MapToResponseDto(settlement));
    }
}
