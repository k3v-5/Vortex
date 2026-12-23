using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class DirectDepositReimbursementService
{
    public async Task<Result<PettyCashTreasuryDisbursementDto>> CreatePettyCashTreasuryDisbursementAsync(
        CreatePettyCashTreasuryDisbursementDto request,
        int companyId,
        string createdBy,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var policy = _policyProvider.GetPolicy<IDirectDepositReimbursementPolicy>(companyId);
            var dispersal = policy.CalculatePettyCashDispersal(request.DisbursementAmount, request.BankLayoutFormat);

            var entity = new PettyCashTreasuryDisbursement
            {
                CompanyId = companyId,
                Folio = $"CCH-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpper()}",
                PettyCashBoxId = request.PettyCashBoxId,
                PettyCashBoxName = request.PettyCashBoxName,
                CustodianUserId = request.CustodianUserId,
                CustodianName = request.CustodianName,
                DisbursementAmount = dispersal.NetDispersableAmount,
                PaymentMethod = request.PaymentMethod,
                BankId = request.BankId,
                BankName = request.BankName,
                BankAccountNumber = request.BankAccountNumber,
                BankLayoutFormat = dispersal.LayoutFormat,
                Status = "SOLICITADO",
                CreatedBy = createdBy,
                CreatedAtUtc = DateTime.UtcNow
            };

            _dbContext.PettyCashTreasuryDisbursements.Add(entity);
            await _dbContext.SaveChangesAsync(cancellationToken);

            _dbContext.DirectDepositAuditLogs.Add(new DirectDepositAuditLog
            {
                CompanyId = companyId,
                EntityType = "PETTY_CASH",
                EntityId = entity.Id,
                Folio = entity.Folio,
                ActionType = "CREADO",
                PerformedByUser = createdBy,
                EventTimestampUtc = DateTime.UtcNow,
                DetailsJson = JsonSerializer.Serialize(new { entity.DisbursementAmount, entity.PettyCashBoxName, dispersal.RequiresDualToken }),
                SecurityVerificationDigest = "CCH-REQ",
                CreatedBy = createdBy,
                CreatedAtUtc = DateTime.UtcNow
            });
            await _dbContext.SaveChangesAsync(cancellationToken);

            return Result<PettyCashTreasuryDisbursementDto>.Success(MapToDto(entity));
        }
        catch (Exception ex)
        {
            return Result<PettyCashTreasuryDisbursementDto>.Failure($"Error al crear solicitud de caja chica: {ex.Message}");
        }
    }

    public async Task<Result<PettyCashTreasuryDisbursementDto>> GeneratePettyCashLayoutAsync(
        GeneratePettyCashLayoutDto request,
        int companyId,
        string generatedBy,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var entity = await _dbContext.PettyCashTreasuryDisbursements
                .FirstOrDefaultAsync(p => p.Id == request.Id && p.CompanyId == companyId && !p.IsDeleted, cancellationToken);

            if (entity == null)
            {
                return Result<PettyCashTreasuryDisbursementDto>.Failure($"No se encontró la dispersión de caja chica con ID {request.Id}.");
            }

            var policy = _policyProvider.GetPolicy<IDirectDepositReimbursementPolicy>(companyId);

            if (policy.RequireDualTokenAuthorizationForPettyCashLayout && string.IsNullOrWhiteSpace(request.DualTokenSignature))
            {
                return Result<PettyCashTreasuryDisbursementDto>.Failure("La empresa requiere firma de doble token bancario para generar el layout de dispersión.");
            }

            entity.BankLayoutToken = request.SecurityToken ?? Guid.NewGuid().ToString("N");
            entity.LayoutGeneratedAtUtc = DateTime.UtcNow;
            entity.LayoutGeneratedBy = generatedBy;
            entity.Status = "LAYOUT_GENERADO";
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = generatedBy;

            _dbContext.DirectDepositAuditLogs.Add(new DirectDepositAuditLog
            {
                CompanyId = companyId,
                EntityType = "PETTY_CASH",
                EntityId = entity.Id,
                Folio = entity.Folio,
                ActionType = "LAYOUT_GENERADO",
                PerformedByUser = generatedBy,
                EventTimestampUtc = DateTime.UtcNow,
                DetailsJson = JsonSerializer.Serialize(new { entity.BankLayoutFormat, entity.BankLayoutToken }),
                SecurityVerificationDigest = "LAYOUT-OK",
                CreatedBy = generatedBy,
                CreatedAtUtc = DateTime.UtcNow
            });

            await _dbContext.SaveChangesAsync(cancellationToken);
            return Result<PettyCashTreasuryDisbursementDto>.Success(MapToDto(entity));
        }
        catch (Exception ex)
        {
            return Result<PettyCashTreasuryDisbursementDto>.Failure($"Error al generar layout bancario de caja chica: {ex.Message}");
        }
    }

    public async Task<Result<List<PettyCashTreasuryDisbursementDto>>> GetPettyCashDisbursementsAsync(
        int companyId,
        string? status = null,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.PettyCashTreasuryDisbursements
            .AsNoTracking()
            .Where(p => p.CompanyId == companyId && !p.IsDeleted);

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(p => p.Status == status);
        }

        var list = await query
            .OrderByDescending(p => p.CreatedAtUtc)
            .Select(p => MapToDto(p))
            .ToListAsync(cancellationToken);

        return Result<List<PettyCashTreasuryDisbursementDto>>.Success(list);
    }

    public async Task<Result<BankDepositAgreementDto>> CreateBankDepositAgreementAsync(
        CreateBankDepositAgreementDto request,
        int companyId,
        string createdBy,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var entity = new BankDepositAgreement
            {
                CompanyId = companyId,
                AgreementCode = request.AgreementCode,
                BankCode = request.BankCode,
                BankName = request.BankName,
                AgreementNumber = request.AgreementNumber,
                DispersalAccount = request.DispersalAccount,
                DispersalClabe = request.DispersalClabe,
                DailyDispersalLimit = request.DailyDispersalLimit,
                SingleTransactionLimit = request.SingleTransactionLimit,
                RequiresTokenValidation = request.RequiresTokenValidation,
                SupportedServiceType = request.SupportedServiceType,
                IsActive = true,
                CreatedBy = createdBy,
                CreatedAtUtc = DateTime.UtcNow
            };

            _dbContext.BankDepositAgreements.Add(entity);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return Result<BankDepositAgreementDto>.Success(MapToDto(entity));
        }
        catch (Exception ex)
        {
            return Result<BankDepositAgreementDto>.Failure($"Error al crear convenio bancario: {ex.Message}");
        }
    }

    public async Task<Result<List<BankDepositAgreementDto>>> GetBankDepositAgreementsAsync(
        int companyId,
        bool onlyActive = true,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.BankDepositAgreements
            .AsNoTracking()
            .Where(b => b.CompanyId == companyId && !b.IsDeleted);

        if (onlyActive)
        {
            query = query.Where(b => b.IsActive);
        }

        var list = await query
            .OrderBy(b => b.BankName)
            .Select(b => MapToDto(b))
            .ToListAsync(cancellationToken);

        return Result<List<BankDepositAgreementDto>>.Success(list);
    }

    private static DirectDepositRequestDto MapToDto(DirectDepositRequest d) => new(
        d.Id,
        d.CompanyId,
        d.Folio,
        d.RequestDateUtc,
        d.ApplicantUserId,
        d.ApplicantName,
        d.BeneficiaryId,
        d.BeneficiaryName,
        d.BeneficiaryCategory,
        d.BeneficiaryBankName,
        d.BeneficiaryAccountNumber,
        d.BeneficiaryClabe,
        d.BeneficiaryRfc,
        d.BeneficiaryAccountingAccount,
        d.Amount,
        d.Currency,
        d.Concept,
        d.PaymentType,
        d.ExpenseConceptId,
        d.DirectPaymentConceptId,
        d.TripAssignmentId,
        d.TractorUnitCode,
        d.BankAgreementId,
        d.AccountingPolicyId,
        d.Status,
        d.BankReference,
        d.DispersalDateUtc,
        d.DispersedByUser,
        d.RequiresPriorAudit,
        d.IsAuthorized,
        d.AuthorizedBy,
        d.AuthorizedAtUtc,
        d.CancellationReason,
        d.SecurityHash,
        d.CreatedAtUtc
    );

    private static RouteExpenseReimbursementDto MapToDto(RouteExpenseReimbursement r) => new(
        r.Id,
        r.CompanyId,
        r.Folio,
        r.ExpenseDateUtc,
        r.RequestDateUtc,
        r.OperatorId,
        r.OperatorName,
        r.OperatorRfc,
        r.TripAssignmentId,
        r.WaybillFolio,
        r.UnitCode,
        r.ReimbursementCategory,
        r.Description,
        r.ClaimedAmount,
        r.ApprovedAmount,
        r.HasFiscalInvoice,
        r.InvoiceFolioOrReceiptNumber,
        r.FiscalUuid,
        r.SupplierName,
        r.SupplierRfc,
        r.Status,
        r.ReviewComments,
        r.ApprovedBy,
        r.ApprovedAtUtc,
        r.DirectDepositRequestId,
        r.CreatedAtUtc
    );

    private static DepositReturnRecordDto MapToDto(DepositReturnRecord d) => new(
        d.Id,
        d.CompanyId,
        d.Folio,
        d.ReturnDateUtc,
        d.OriginalDepositId,
        d.EntityType,
        d.BeneficiaryId,
        d.BeneficiaryName,
        d.OriginalDepositAmount,
        d.ReturnedAmount,
        d.RemainingBalance,
        d.ReturnReason,
        d.ReturnMethod,
        d.BankReference,
        d.DestinationBankName,
        d.DestinationClabe,
        d.Status,
        d.AuthorizedBy,
        d.AuthorizedAtUtc,
        d.CreatedAtUtc
    );

    private static AdditionalViaticoDepositDto MapToDto(AdditionalViaticoDeposit v) => new(
        v.Id,
        v.CompanyId,
        v.Folio,
        v.RequestDateUtc,
        v.TripAssignmentId,
        v.WaybillNumber,
        v.OperatorId,
        v.OperatorName,
        v.TractorUnitCode,
        v.ContingencyReason,
        v.Justification,
        v.RequestedAmount,
        v.AuthorizedAmount,
        v.Status,
        v.BankReference,
        v.AuthorizedBy,
        v.AuthorizedAtUtc,
        v.DirectDepositRequestId,
        v.CreatedAtUtc
    );

    private static PettyCashTreasuryDisbursementDto MapToDto(PettyCashTreasuryDisbursement p) => new(
        p.Id,
        p.CompanyId,
        p.Folio,
        p.PettyCashBoxId,
        p.PettyCashBoxName,
        p.CustodianUserId,
        p.CustodianName,
        p.DisbursementAmount,
        p.PaymentMethod,
        p.BankId,
        p.BankName,
        p.BankAccountNumber,
        p.BankLayoutFormat,
        p.BankLayoutToken,
        p.RequestToken,
        p.LayoutGeneratedAtUtc,
        p.LayoutGeneratedBy,
        p.AccountingPolicyId,
        p.ReferenceNumber,
        p.Status,
        p.DispersalDateUtc,
        p.DispersedBy,
        p.CreatedAtUtc
    );

    private static BankDepositAgreementDto MapToDto(BankDepositAgreement b) => new(
        b.Id,
        b.CompanyId,
        b.AgreementCode,
        b.BankCode,
        b.BankName,
        b.AgreementNumber,
        b.DispersalAccount,
        b.DispersalClabe,
        b.DailyDispersalLimit,
        b.SingleTransactionLimit,
        b.RequiresTokenValidation,
        b.IsActive,
        b.SupportedServiceType,
        b.CreatedAtUtc
    );
}
