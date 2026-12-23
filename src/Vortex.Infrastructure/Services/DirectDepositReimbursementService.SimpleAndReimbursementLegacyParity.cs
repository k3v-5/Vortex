using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class DirectDepositReimbursementService
{
    private static readonly string[] LockedReimbursementStatuses = ["AUTORIZADA", "REVISADO", "LIBERADO"];

    public async Task<Result<SimpleDirectDepositLegacyDto>> SaveSimpleDirectDepositLegacyAsync(
        SaveSimpleDirectDepositLegacyRequest request,
        int companyId,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<SimpleDirectDepositLegacyDto>.Failure("CompanyId inválido.");

        if (request.Amount <= 0 || string.IsNullOrWhiteSpace(request.BeneficiaryName) || string.IsNullOrWhiteSpace(request.RequesterName))
            return Result<SimpleDirectDepositLegacyDto>.Failure("Solicitante, beneficiario y monto mayor a cero son obligatorios.");

        var normalizedUser = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        DirectDepositRequest? entity;

        if (request.Id > 0)
        {
            entity = await _dbContext.DirectDepositRequests
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == companyId && !x.IsDeleted, ct);
            if (entity is null)
                return Result<SimpleDirectDepositLegacyDto>.Failure("Solicitud de depósito directo no encontrada.");

            var profile = await _dbContext.DirectDepositCompleteProfiles
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.DirectDepositRequestId == entity.Id && p.CompanyId == companyId && !p.IsDeleted, ct);

            if (HasAppliedTreasuryDeposit(entity, profile))
                return Result<SimpleDirectDepositLegacyDto>.Failure("No se puede modificar una solicitud de depósito directo que ya cuenta con depósito aplicado.");

            entity.ApplicantUserId = request.RequesterId;
            entity.ApplicantName = request.RequesterName.Trim();
            entity.BeneficiaryId = request.BeneficiaryId;
            entity.BeneficiaryCategory = string.IsNullOrWhiteSpace(request.BeneficiaryTable) ? "OPERADOR" : request.BeneficiaryTable.Trim();
            entity.BeneficiaryName = request.BeneficiaryName.Trim();
            entity.BeneficiaryAccountNumber = request.BeneficiaryBankAccount.Trim();
            entity.BeneficiaryBankName = request.BeneficiaryBankName.Trim();
            entity.BeneficiaryAccountingAccount = request.BeneficiaryAccountingAccount?.Trim() ?? string.Empty;
            entity.BeneficiaryRfc = request.BeneficiaryRfc?.Trim() ?? string.Empty;
            entity.Amount = request.Amount;
            entity.Concept = request.Concept?.Trim() ?? string.Empty;
            entity.DirectPaymentConceptId = request.DirectPaymentConceptId;
            entity.PaymentType = string.IsNullOrWhiteSpace(request.PaymentType) ? "TRANSFERENCIA" : request.PaymentType.Trim();
            entity.BankAgreementId = request.OperatorAgreementId;
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = normalizedUser;
            entity.SecurityHash = ComputeSimpleDepositHash(entity);
        }
        else
        {
            entity = new DirectDepositRequest
            {
                CompanyId = companyId,
                Folio = $"DD-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}",
                RequestDateUtc = DateTime.UtcNow,
                ApplicantUserId = request.RequesterId,
                ApplicantName = request.RequesterName.Trim(),
                BeneficiaryId = request.BeneficiaryId,
                BeneficiaryCategory = string.IsNullOrWhiteSpace(request.BeneficiaryTable) ? "OPERADOR" : request.BeneficiaryTable.Trim(),
                BeneficiaryName = request.BeneficiaryName.Trim(),
                BeneficiaryAccountNumber = request.BeneficiaryBankAccount.Trim(),
                BeneficiaryBankName = request.BeneficiaryBankName.Trim(),
                BeneficiaryAccountingAccount = request.BeneficiaryAccountingAccount?.Trim() ?? string.Empty,
                BeneficiaryRfc = request.BeneficiaryRfc?.Trim() ?? string.Empty,
                Amount = request.Amount,
                Currency = "MXN",
                Concept = request.Concept?.Trim() ?? string.Empty,
                DirectPaymentConceptId = request.DirectPaymentConceptId,
                PaymentType = string.IsNullOrWhiteSpace(request.PaymentType) ? "TRANSFERENCIA" : request.PaymentType.Trim(),
                BankAgreementId = request.OperatorAgreementId,
                Status = "SOLICITADO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = normalizedUser
            };
            entity.SecurityHash = ComputeSimpleDepositHash(entity);
            _dbContext.DirectDepositRequests.Add(entity);
        }

        await _dbContext.SaveChangesAsync(ct);

        _dbContext.DirectDepositAuditLogs.Add(new DirectDepositAuditLog
        {
            CompanyId = companyId,
            EntityType = "DirectDepositSimpleLegacy",
            EntityId = entity.Id,
            Folio = entity.Folio,
            ActionType = request.Id > 0 ? "UPDATE" : "CREATE",
            EventTimestampUtc = DateTime.UtcNow,
            PerformedByUser = normalizedUser,
            DetailsJson = System.Text.Json.JsonSerializer.Serialize(new
            {
                entity.Amount,
                entity.Currency,
                Description = $"Guardado de depósito directo simple {entity.Folio}."
            }),
            SecurityVerificationDigest = entity.SecurityHash,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = normalizedUser
        });
        await _dbContext.SaveChangesAsync(ct);

        return Result<SimpleDirectDepositLegacyDto>.Success(MapSimpleDto(entity, null));
    }

    public async Task<Result<SimpleDirectDepositLegacyDto>> GetSimpleDirectDepositByIdLegacyAsync(
        int id,
        int companyId,
        CancellationToken ct = default)
    {
        var entity = await _dbContext.DirectDepositRequests
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);
        if (entity is null)
            return Result<SimpleDirectDepositLegacyDto>.Failure("Solicitud de depósito directo no encontrada.");

        var treasuryDepositId = await _dbContext.DirectDepositCompleteProfiles
            .AsNoTracking()
            .Where(p => p.DirectDepositRequestId == entity.Id && p.CompanyId == companyId && !p.IsDeleted)
            .Select(p => p.TreasuryDepositId)
            .FirstOrDefaultAsync(ct);

        return Result<SimpleDirectDepositLegacyDto>.Success(MapSimpleDto(entity, treasuryDepositId));
    }

    public async Task<Result<string>> DeleteSimpleDirectDepositLegacyAsync(
        int id,
        int companyId,
        string user,
        CancellationToken ct = default)
    {
        var entity = await _dbContext.DirectDepositRequests
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);
        if (entity is null)
            return Result<string>.Failure("Solicitud de depósito directo no encontrada.");

        var profile = await _dbContext.DirectDepositCompleteProfiles
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.DirectDepositRequestId == entity.Id && p.CompanyId == companyId && !p.IsDeleted, ct);

        if (HasAppliedTreasuryDeposit(entity, profile))
            return Result<string>.Failure("No se puede eliminar porque ya existe un depósito en tesorería.");

        var normalizedUser = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        entity.Status = "CANCELADO";
        entity.CancellationReason = "Eliminado desde módulo simple de depósitos directos";
        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = normalizedUser;
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = normalizedUser;

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success("Registro eliminado correctamente.");
    }

    public async Task<Result<DirectDepositReimbursementRequestDto>> SaveReimbursementDepositRequestLegacyAsync(
        SaveReimbursementDepositRequestLegacy request,
        int companyId,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<DirectDepositReimbursementRequestDto>.Failure("CompanyId inválido.");

        if (request.EmployeeId <= 0 || request.Amount <= 0 || string.IsNullOrWhiteSpace(request.ExpenseConceptName))
            return Result<DirectDepositReimbursementRequestDto>.Failure("Empleado, concepto de gasto e importe mayor a cero son obligatorios.");

        var normalizedUser = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        DirectDepositReimbursementRequest? entity;

        if (request.Id > 0)
        {
            entity = await _dbContext.DirectDepositReimbursementRequests
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == companyId && !x.IsDeleted, ct);
            if (entity is null)
                return Result<DirectDepositReimbursementRequestDto>.Failure("Solicitud de reembolso no encontrada.");

            if (LockedReimbursementStatuses.Contains(entity.WorkflowStatus, StringComparer.OrdinalIgnoreCase))
                return Result<DirectDepositReimbursementRequestDto>.Failure($"La solicitud se encuentra en estatus {entity.WorkflowStatus} y está bloqueada para edición.");

            entity.EmployeeId = request.EmployeeId;
            entity.EmployeeName = request.EmployeeName.Trim();
            entity.CostCenterOrArea = request.CostCenterOrArea?.Trim() ?? string.Empty;
            entity.ExpenseConceptName = request.ExpenseConceptName.Trim();
            entity.ReimbursementCategory = string.IsNullOrWhiteSpace(request.ReimbursementCategory) ? "GASTOS_RUTA" : request.ReimbursementCategory.Trim();
            entity.PeriodLabel = request.PeriodLabel?.Trim() ?? string.Empty;
            entity.Amount = request.Amount;
            entity.Currency = string.IsNullOrWhiteSpace(request.Currency) ? "MXN" : request.Currency.Trim().ToUpperInvariant();
            entity.Observations = request.Observations?.Trim() ?? string.Empty;
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = normalizedUser;
            entity.AuditDigestSha256 = ComputeReimbursementHash(entity);
        }
        else
        {
            entity = new DirectDepositReimbursementRequest
            {
                CompanyId = companyId,
                Folio = $"REE-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}",
                EmployeeId = request.EmployeeId,
                EmployeeName = request.EmployeeName.Trim(),
                CostCenterOrArea = request.CostCenterOrArea?.Trim() ?? string.Empty,
                ExpenseConceptName = request.ExpenseConceptName.Trim(),
                ReimbursementCategory = string.IsNullOrWhiteSpace(request.ReimbursementCategory) ? "GASTOS_RUTA" : request.ReimbursementCategory.Trim(),
                PeriodLabel = request.PeriodLabel?.Trim() ?? string.Empty,
                Amount = request.Amount,
                Currency = string.IsNullOrWhiteSpace(request.Currency) ? "MXN" : request.Currency.Trim().ToUpperInvariant(),
                WorkflowStatus = "CAPTURADA",
                Observations = request.Observations?.Trim() ?? string.Empty,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = normalizedUser
            };
            entity.AuditDigestSha256 = ComputeReimbursementHash(entity);
            _dbContext.DirectDepositReimbursementRequests.Add(entity);
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<DirectDepositReimbursementRequestDto>.Success(MapReimbursementDto(entity));
    }

    public async Task<Result<DirectDepositReimbursementRequestDto>> GetReimbursementDepositRequestByIdLegacyAsync(
        int id,
        int companyId,
        CancellationToken ct = default)
    {
        var entity = await _dbContext.DirectDepositReimbursementRequests
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);
        return entity is null
            ? Result<DirectDepositReimbursementRequestDto>.Failure("Solicitud de depósito de reembolso no encontrada.")
            : Result<DirectDepositReimbursementRequestDto>.Success(MapReimbursementDto(entity));
    }

    public async Task<Result<DirectDepositReimbursementRequestDto>> SubmitReimbursementDepositRequestLegacyAsync(
        int id,
        int companyId,
        string user,
        CancellationToken ct = default)
    {
        var entity = await _dbContext.DirectDepositReimbursementRequests
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);
        if (entity is null)
            return Result<DirectDepositReimbursementRequestDto>.Failure("Solicitud de depósito de reembolso no encontrada.");

        if (LockedReimbursementStatuses.Contains(entity.WorkflowStatus, StringComparer.OrdinalIgnoreCase) || entity.WorkflowStatus == "CANCELADO")
            return Result<DirectDepositReimbursementRequestDto>.Failure($"No se puede solicitar un registro con estatus {entity.WorkflowStatus}.");

        var normalizedUser = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        entity.WorkflowStatus = "SOLICITADO";
        entity.RequestedAtUtc = DateTime.UtcNow;
        entity.RequestedBy = normalizedUser;
        entity.NotificationDispatched = true;
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = normalizedUser;
        entity.AuditDigestSha256 = ComputeReimbursementHash(entity);

        await _dbContext.SaveChangesAsync(ct);
        return Result<DirectDepositReimbursementRequestDto>.Success(MapReimbursementDto(entity));
    }

    public async Task<Result<IReadOnlyList<DirectDepositReimbursementRequestDto>>> PickReimbursementDepositRequestsLegacyAsync(
        int companyId,
        string? filter = null,
        string? user = null,
        bool showAll = false,
        CancellationToken ct = default)
    {
        var query = _dbContext.DirectDepositReimbursementRequests
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted);

        if (!showAll && !string.IsNullOrWhiteSpace(user))
        {
            var userNorm = user.Trim();
            query = query.Where(x => x.CreatedBy == userNorm || x.RequestedBy == userNorm);
        }

        if (!string.IsNullOrWhiteSpace(filter))
        {
            var term = filter.Trim().ToLowerInvariant();
            query = query.Where(x =>
                x.Folio.ToLower().Contains(term) ||
                x.EmployeeName.ToLower().Contains(term) ||
                x.ExpenseConceptName.ToLower().Contains(term) ||
                x.PeriodLabel.ToLower().Contains(term));
        }

        var rows = await query
            .OrderByDescending(x => x.Id)
            .Take(200)
            .ToListAsync(ct);

        return Result<IReadOnlyList<DirectDepositReimbursementRequestDto>>.Success(
            rows.Select(MapReimbursementDto).ToList());
    }

    private static bool HasAppliedTreasuryDeposit(DirectDepositRequest entity, DirectDepositCompleteProfile? profile) =>
        entity.Status == "DISPERSADO" ||
        entity.DispersalDateUtc.HasValue ||
        !string.IsNullOrWhiteSpace(entity.BankReference) ||
        profile?.TreasuryDepositId is > 0;

    private static SimpleDirectDepositLegacyDto MapSimpleDto(DirectDepositRequest entity, int? treasuryDepositId) =>
        new(
            entity.Id,
            entity.CompanyId,
            entity.Folio,
            entity.ApplicantUserId,
            entity.ApplicantName,
            entity.BeneficiaryId,
            entity.BeneficiaryCategory,
            entity.BeneficiaryName,
            entity.BeneficiaryAccountNumber,
            entity.BeneficiaryBankName,
            entity.BeneficiaryAccountingAccount,
            entity.Amount,
            entity.Concept,
            entity.DirectPaymentConceptId,
            entity.PaymentType,
            entity.BeneficiaryRfc,
            entity.BankAgreementId,
            treasuryDepositId ?? (entity.DispersalDateUtc.HasValue ? entity.Id : null),
            entity.Status);

    private static DirectDepositReimbursementRequestDto MapReimbursementDto(DirectDepositReimbursementRequest e) =>
        new(
            e.Id,
            e.CompanyId,
            e.Folio,
            e.EmployeeId,
            e.EmployeeName,
            e.CostCenterOrArea,
            e.ExpenseConceptName,
            e.ReimbursementCategory,
            e.PeriodLabel,
            e.Amount,
            e.Currency,
            e.WorkflowStatus,
            e.RequestedAtUtc,
            e.RequestedBy,
            e.NotificationDispatched,
            e.LinkedDirectDepositRequestId,
            e.Observations,
            e.AuditDigestSha256);

    private static string ComputeSimpleDepositHash(DirectDepositRequest e)
    {
        var raw = $"{e.CompanyId}|{e.Folio}|{e.BeneficiaryId}|{e.Amount:0.00}|{e.PaymentType}|{e.Status}";
        return Vortex.Common.Security.AuditDigestHelper.ComputeHexUpper(raw);
    }

    private static string ComputeReimbursementHash(DirectDepositReimbursementRequest e)
    {
        var raw = $"{e.CompanyId}|{e.Folio}|{e.EmployeeId}|{e.Amount:0.00}|{e.WorkflowStatus}|{e.RequestedBy}";
        return Vortex.Common.Security.AuditDigestHelper.ComputeHexUpper(raw);
    }
}
