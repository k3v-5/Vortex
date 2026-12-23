using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class EmployeeSeveranceService
{
    public async Task<Result<SeveranceConciliationAgreementDto>> ScheduleCfcrlAgreementAsync(ScheduleCfcrlAgreementDto dto, int? companyId, CancellationToken cancellationToken = default)
    {
        var validation = await _scheduleAgreementValidator.ValidateAsync(dto, cancellationToken);
        if (!validation.IsValid)
            return Result<SeveranceConciliationAgreementDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));

        var query = _context.EmployeeSeveranceSettlements.AsQueryable();
        if (companyId.HasValue && companyId.Value > 0)
            query = query.Where(s => s.CompanyId == companyId.Value);

        var settlement = await query.FirstOrDefaultAsync(s => s.Id == dto.SettlementId, cancellationToken);
        if (settlement == null)
            return Result<SeveranceConciliationAgreementDto>.Failure($"No se encontró la liquidación {dto.SettlementId}.");

        var agreementCount = await _context.SeveranceConciliationAgreements.CountAsync(a => a.CompanyId == settlement.CompanyId, cancellationToken);
        var agreementFolio = $"CFCRL-{DateTime.UtcNow.Year}-{settlement.CompanyId:D2}-{(agreementCount + 1):D4}";

        var agreement = new SeveranceConciliationAgreement
        {
            CompanyId = settlement.CompanyId,
            SeveranceSettlementId = settlement.Id,
            AgreementFolio = agreementFolio,
            CfcrlBranchOffice = dto.CfcrlBranchOffice,
            ConciliatorOfficialName = dto.ConciliatorOfficialName,
            ScheduledAudienciaUtc = dto.ScheduledAudienciaUtc,
            RatificationStatus = RatificationStatus.PendienteAudiencia,
            Notes = dto.Notes ?? string.Empty
        };

        _context.SeveranceConciliationAgreements.Add(agreement);
        settlement.CfcrlRatificationFolio = agreementFolio;

        await _context.SaveChangesAsync(cancellationToken);
        return Result<SeveranceConciliationAgreementDto>.Success(MapAgreementToDto(agreement));
    }

    public async Task<Result<SeveranceConciliationAgreementDto>> UpdateCfcrlAgreementStatusAsync(UpdateCfcrlAgreementStatusDto dto, int? companyId, CancellationToken cancellationToken = default)
    {
        var validation = await _updateAgreementValidator.ValidateAsync(dto, cancellationToken);
        if (!validation.IsValid)
            return Result<SeveranceConciliationAgreementDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));

        var query = _context.SeveranceConciliationAgreements
            .Include(a => a.SeveranceSettlement)
            .AsQueryable();

        if (companyId.HasValue && companyId.Value > 0)
            query = query.Where(a => a.CompanyId == companyId.Value);

        var agreement = await query.FirstOrDefaultAsync(a => a.Id == dto.AgreementId, cancellationToken);
        if (agreement == null)
            return Result<SeveranceConciliationAgreementDto>.Failure($"No se encontró el convenio con identificador {dto.AgreementId}.");

        agreement.RatificationStatus = (RatificationStatus)dto.RatificationStatus;
        if (!string.IsNullOrWhiteSpace(dto.DigitalSignatureToken))
            agreement.DigitalSignatureToken = dto.DigitalSignatureToken;
        if (!string.IsNullOrWhiteSpace(dto.SignedSettlementLetterPdfToken))
            agreement.SignedSettlementLetterPdfToken = dto.SignedSettlementLetterPdfToken;
        if (!string.IsNullOrWhiteSpace(dto.Notes))
            agreement.Notes = $"{agreement.Notes} [{dto.Notes}]".Trim();

        if (agreement.RatificationStatus == RatificationStatus.Ratificado)
        {
            agreement.SeveranceSettlement.Status = SeveranceSettlementStatus.RatificadoCFCRL;
            agreement.SeveranceSettlement.CfcrlRatificationDateUtc = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync(cancellationToken);
        return Result<SeveranceConciliationAgreementDto>.Success(MapAgreementToDto(agreement));
    }

    private static EmployeeSeveranceSettlementResponseDto MapToResponseDto(EmployeeSeveranceSettlement s)
    {
        return new EmployeeSeveranceSettlementResponseDto(
            s.Id,
            s.CompanyId,
            s.EmployeeId,
            s.EmployeeNumber,
            s.EmployeeFullName,
            s.Department,
            s.JobPosition,
            s.SettlementFolio,
            s.HireDateUtc,
            s.TerminationDateUtc,
            s.SeniorityYears,
            s.SeniorityDaysInLastYear,
            s.TerminationType.ToString(),
            s.Status.ToString(),
            s.DailyBaseSalary,
            s.IntegratedDailySalarySdi,
            s.ProportionalVacationDays,
            s.ProportionalVacationAmount,
            s.ProportionalVacationBonusAmount,
            s.ProportionalAnnualBonusDays,
            s.ProportionalAnnualBonusAmount,
            s.WorkedDaysPendingAmount,
            s.ConstitutionalIndemnityDays,
            s.ConstitutionalIndemnityAmount,
            s.SeniorityIndemnityDaysPerYear,
            s.SeniorityIndemnityAmount,
            s.SeniorityPremiumDays,
            s.SeniorityPremiumAmount,
            s.AdditionalGratificationAmount,
            s.GrossSeveranceAmount,
            s.ExemptSeveranceAmount,
            s.TaxableSeveranceAmount,
            s.IsrWithholdingAmount,
            s.TotalDeductionsAmount,
            s.NetSeveranceAmountToPay,
            s.ApprovedByHR,
            s.ApprovedByHRAtUtc,
            s.AuthorizedByLegal,
            s.AuthorizedByLegalAtUtc,
            s.DisbursedByTreasury,
            s.DisbursedAtUtc,
            s.BankDisbursementReference,
            s.CfcrlRatificationFolio,
            s.CfcrlRatificationDateUtc,
            s.Notes,
            s.CreatedAtUtc,
            s.Perceptions?.Select(p => new EmployeeSeverancePerceptionItemDto(
                p.Id,
                p.SeveranceSettlementId,
                p.PerceptionConceptCode,
                p.ConceptDescription,
                p.SatPerceptionCode,
                p.FactorDays,
                p.GrossAmount,
                p.ExemptAmount,
                p.TaxableAmount,
                p.Notes
            )).ToList() ?? new List<EmployeeSeverancePerceptionItemDto>(),
            s.Deductions?.Select(d => new EmployeeSeveranceDeductionItemDto(
                d.Id,
                d.SeveranceSettlementId,
                d.DeductionConceptCode,
                d.ConceptDescription,
                d.SatDeductionCode,
                d.Amount,
                d.ReferenceDocumentNumber,
                d.IsInfonavitOrLoan,
                d.Notes
            )).ToList() ?? new List<EmployeeSeveranceDeductionItemDto>(),
            s.Agreements?.Select(MapAgreementToDto).ToList() ?? new List<SeveranceConciliationAgreementDto>()
        );
    }

    private static SeveranceConciliationAgreementDto MapAgreementToDto(SeveranceConciliationAgreement a)
    {
        return new SeveranceConciliationAgreementDto(
            a.Id,
            a.SeveranceSettlementId,
            a.AgreementFolio,
            a.CfcrlBranchOffice,
            a.ConciliatorOfficialName,
            a.ScheduledAudienciaUtc,
            a.RatificationStatus.ToString(),
            a.DigitalSignatureToken,
            a.SignedSettlementLetterPdfToken,
            a.Notes,
            a.CreatedAtUtc
        );
    }
}
