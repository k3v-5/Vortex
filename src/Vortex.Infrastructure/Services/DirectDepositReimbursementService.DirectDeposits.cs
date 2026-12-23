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
    public async Task<Result<DirectDepositRequestDto>> CreateDirectDepositRequestAsync(
        CreateDirectDepositRequestDto request,
        int companyId,
        string createdBy,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var policy = _policyProvider.GetPolicy<IDirectDepositReimbursementPolicy>(companyId);

            var hasUnreconciledExpenses = false;
            if (policy.BlockNewDepositsIfUnreconciledExpensesExist && request.BeneficiaryCategory == "OPERADOR")
            {
                hasUnreconciledExpenses = await _dbContext.RouteExpenseReimbursements
                    .AsNoTracking()
                    .AnyAsync(r => r.CompanyId == companyId &&
                                   r.OperatorId == request.BeneficiaryId &&
                                   (r.Status == "SOLICITADO" || r.Status == "EN_REVISION") &&
                                   !r.IsDeleted,
                              cancellationToken);
            }

            var entity = new DirectDepositRequest
            {
                CompanyId = companyId,
                Folio = $"DEP-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpper()}",
                RequestDateUtc = DateTime.UtcNow,
                ApplicantUserId = request.ApplicantUserId,
                ApplicantName = request.ApplicantName,
                BeneficiaryId = request.BeneficiaryId,
                BeneficiaryName = request.BeneficiaryName,
                BeneficiaryCategory = request.BeneficiaryCategory,
                BeneficiaryBankName = request.BeneficiaryBankName,
                BeneficiaryAccountNumber = request.BeneficiaryAccountNumber,
                BeneficiaryClabe = request.BeneficiaryClabe,
                BeneficiaryRfc = request.BeneficiaryRfc,
                BeneficiaryAccountingAccount = request.BeneficiaryAccountingAccount,
                Amount = request.Amount,
                Currency = string.IsNullOrWhiteSpace(request.Currency) ? "MXN" : request.Currency,
                Concept = request.Concept,
                PaymentType = request.PaymentType,
                ExpenseConceptId = request.ExpenseConceptId,
                DirectPaymentConceptId = request.DirectPaymentConceptId,
                TripAssignmentId = request.TripAssignmentId,
                TractorUnitCode = request.TractorUnitCode,
                BankAgreementId = request.BankAgreementId,
                Status = "SOLICITADO",
                RequiresPriorAudit = request.Amount > policy.MaxDirectDepositWithoutExecutiveApproval,
                CreatedBy = createdBy,
                CreatedAtUtc = DateTime.UtcNow
            };

            var validation = policy.ValidateDirectDeposit(entity, hasUnreconciledExpenses);
            if (!validation.IsAllowed)
            {
                return Result<DirectDepositRequestDto>.Failure(validation.Message);
            }

            entity.SecurityHash = validation.DigitalSealSha256;

            _dbContext.DirectDepositRequests.Add(entity);
            await _dbContext.SaveChangesAsync(cancellationToken);

            var auditLog = new DirectDepositAuditLog
            {
                CompanyId = companyId,
                EntityType = "DIRECT_DEPOSIT",
                EntityId = entity.Id,
                Folio = entity.Folio,
                ActionType = "CREADO",
                PerformedByUser = createdBy,
                EventTimestampUtc = DateTime.UtcNow,
                DetailsJson = JsonSerializer.Serialize(new { entity.Amount, entity.BeneficiaryName, entity.Concept }),
                SecurityVerificationDigest = entity.SecurityHash,
                CreatedBy = createdBy,
                CreatedAtUtc = DateTime.UtcNow
            };
            _dbContext.DirectDepositAuditLogs.Add(auditLog);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return Result<DirectDepositRequestDto>.Success(MapToDto(entity));
        }
        catch (Exception ex)
        {
            return Result<DirectDepositRequestDto>.Failure($"Error al crear solicitud de depósito directo: {ex.Message}");
        }
    }

    public async Task<Result<DirectDepositRequestDto>> AuthorizeDirectDepositRequestAsync(
        AuthorizeDirectDepositRequestDto request,
        int companyId,
        string authorizedBy,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var entity = await _dbContext.DirectDepositRequests
                .FirstOrDefaultAsync(d => d.Id == request.Id && d.CompanyId == companyId && !d.IsDeleted, cancellationToken);

            if (entity == null)
            {
                return Result<DirectDepositRequestDto>.Failure($"No se encontró la solicitud de depósito con ID {request.Id}.");
            }

            if (entity.Status != "SOLICITADO")
            {
                return Result<DirectDepositRequestDto>.Failure($"La solicitud no puede autorizarse en su estado actual ({entity.Status}).");
            }

            entity.IsAuthorized = request.Approved;
            entity.AuthorizedBy = authorizedBy;
            entity.AuthorizedAtUtc = DateTime.UtcNow;
            entity.Status = request.Approved ? "AUTORIZADO" : "RECHAZADO";
            if (!request.Approved)
            {
                entity.CancellationReason = request.Comments ?? "Rechazado por Tesorería";
            }
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = authorizedBy;

            var auditLog = new DirectDepositAuditLog
            {
                CompanyId = companyId,
                EntityType = "DIRECT_DEPOSIT",
                EntityId = entity.Id,
                Folio = entity.Folio,
                ActionType = request.Approved ? "AUTORIZADO" : "RECHAZADO",
                PerformedByUser = authorizedBy,
                EventTimestampUtc = DateTime.UtcNow,
                DetailsJson = JsonSerializer.Serialize(new { request.Approved, request.Comments, request.DigitalSignature }),
                SecurityVerificationDigest = entity.SecurityHash,
                CreatedBy = authorizedBy,
                CreatedAtUtc = DateTime.UtcNow
            };
            _dbContext.DirectDepositAuditLogs.Add(auditLog);

            await _dbContext.SaveChangesAsync(cancellationToken);
            return Result<DirectDepositRequestDto>.Success(MapToDto(entity));
        }
        catch (Exception ex)
        {
            return Result<DirectDepositRequestDto>.Failure($"Error al autorizar solicitud de depósito directo: {ex.Message}");
        }
    }

    public async Task<Result<DirectDepositRequestDto>> DisperseDirectDepositRequestAsync(
        DisperseDirectDepositRequestDto request,
        int companyId,
        string dispersedBy,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var entity = await _dbContext.DirectDepositRequests
                .FirstOrDefaultAsync(d => d.Id == request.Id && d.CompanyId == companyId && !d.IsDeleted, cancellationToken);

            if (entity == null)
            {
                return Result<DirectDepositRequestDto>.Failure($"No se encontró la solicitud de depósito con ID {request.Id}.");
            }

            if (entity.Status != "AUTORIZADO")
            {
                return Result<DirectDepositRequestDto>.Failure("Solo solicitudes autorizadas pueden ser dispersadas bancariamente.");
            }

            entity.Status = "DISPERSADO";
            entity.BankReference = request.BankReference;
            entity.DispersalDateUtc = DateTime.UtcNow;
            entity.DispersedByUser = dispersedBy;
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = dispersedBy;

            var auditLog = new DirectDepositAuditLog
            {
                CompanyId = companyId,
                EntityType = "DIRECT_DEPOSIT",
                EntityId = entity.Id,
                Folio = entity.Folio,
                ActionType = "DISPERSADO",
                PerformedByUser = dispersedBy,
                EventTimestampUtc = DateTime.UtcNow,
                DetailsJson = JsonSerializer.Serialize(new { request.BankReference, request.DispersalAccount, request.Token }),
                SecurityVerificationDigest = entity.SecurityHash,
                CreatedBy = dispersedBy,
                CreatedAtUtc = DateTime.UtcNow
            };
            _dbContext.DirectDepositAuditLogs.Add(auditLog);

            await _dbContext.SaveChangesAsync(cancellationToken);
            return Result<DirectDepositRequestDto>.Success(MapToDto(entity));
        }
        catch (Exception ex)
        {
            return Result<DirectDepositRequestDto>.Failure($"Error al dispersar depósito directo: {ex.Message}");
        }
    }

    public async Task<Result<DirectDepositRequestDto>> GetDirectDepositByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await _dbContext.DirectDepositRequests
            .AsNoTracking()
            .FirstOrDefaultAsync(d => d.Id == id && !d.IsDeleted, cancellationToken);

        if (entity == null)
        {
            return Result<DirectDepositRequestDto>.Failure($"No se encontró el depósito directo con ID {id}.");
        }

        return Result<DirectDepositRequestDto>.Success(MapToDto(entity));
    }

    public async Task<Result<List<DirectDepositRequestDto>>> GetDirectDepositsAsync(
        int companyId,
        string? status = null,
        int? beneficiaryId = null,
        string? search = null,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.DirectDepositRequests
            .AsNoTracking()
            .Where(d => d.CompanyId == companyId && !d.IsDeleted);

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(d => d.Status == status);
        }

        if (beneficiaryId.HasValue && beneficiaryId.Value > 0)
        {
            query = query.Where(d => d.BeneficiaryId == beneficiaryId.Value);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim().ToLower();
            query = query.Where(d => d.Folio.ToLower().Contains(s) ||
                                     d.BeneficiaryName.ToLower().Contains(s) ||
                                     d.Concept.ToLower().Contains(s));
        }

        var list = await query
            .OrderByDescending(d => d.RequestDateUtc)
            .Select(d => MapToDto(d))
            .ToListAsync(cancellationToken);

        return Result<List<DirectDepositRequestDto>>.Success(list);
    }
}
