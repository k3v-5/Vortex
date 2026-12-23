using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Treasury.Services;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class TreasuryService : ITreasuryService
{
    // =========================================================================
    // L663: brwAutorizaReposicion.aspx
    // =========================================================================

    public async Task<Result<List<PettyCashReplenishmentItemDto>>> GetPettyCashReplenishmentsAsync(
        PettyCashReplenishmentFilterDto filter,
        CancellationToken ct = default)
    {
        try
        {
            var query = _context.PettyCashReplenishmentAuthorizationRecords
                .AsNoTracking()
                .Where(x => !x.IsDeleted && x.CompanyId == filter.CompanyId);

            if (filter.Id.HasValue && filter.Id.Value > 0)
            {
                query = query.Where(x => x.Id == filter.Id.Value);
            }

            if (!string.IsNullOrWhiteSpace(filter.UserName))
            {
                query = query.Where(x => x.RequestedBy.Contains(filter.UserName) || (x.AuthorizerUser != null && x.AuthorizerUser.Contains(filter.UserName)));
            }

            if (!string.IsNullOrWhiteSpace(filter.Status))
            {
                query = query.Where(x => x.Status == filter.Status);
            }

            var items = await query
                .OrderByDescending(x => x.Id)
                .Select(x => new PettyCashReplenishmentItemDto(
                    x.Id,
                    x.CompanyId,
                    x.PettyCashBoxName,
                    x.BranchName,
                    x.ReplenishmentAmount,
                    x.Status,
                    x.RequestedBy,
                    x.RequestDate,
                    x.AuthorizerUser,
                    x.AuthorizationDate,
                    x.RejectionReason
                ))
                .ToListAsync(ct);

            return Result<List<PettyCashReplenishmentItemDto>>.Success(items);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching petty cash replenishments for company {CompanyId}", filter.CompanyId);
            return Result<List<PettyCashReplenishmentItemDto>>.Failure("Ocurrió un error al consultar las reposiciones de caja chica.");
        }
    }

    public async Task<Result<AuthorizePettyCashReplenishmentResponse>> AuthorizePettyCashReplenishmentAsync(
        AuthorizePettyCashReplenishmentRequest request,
        CancellationToken ct = default)
    {
        try
        {
            var record = await _context.PettyCashReplenishmentAuthorizationRecords
                .FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == request.Id && x.CompanyId == request.CompanyId, ct);

            if (record == null)
            {
                return Result<AuthorizePettyCashReplenishmentResponse>.Failure($"No se encontró la reposición con ID {request.Id}.");
            }

            if (record.Status == "AUTORIZADA")
            {
                return Result<AuthorizePettyCashReplenishmentResponse>.Failure("La reposición ya fue autorizada.");
            }

            if (record.Status == "CANCELADA" || record.Status == "ELIMINADO")
            {
                return Result<AuthorizePettyCashReplenishmentResponse>.Failure($"La reposición se encuentra en estatus {record.Status} y no puede ser modificada.");
            }

            if (request.Authorize == 1)
            {
                record.Status = "AUTORIZADA";
                record.AuthorizerUser = request.UserName;
                record.AuthorizationDate = DateTime.UtcNow;
                record.UpdatedAtUtc = DateTime.UtcNow;
                record.UpdatedBy = request.UserName;
            }
            else
            {
                record.Status = "CANCELADA";
                record.AuthorizerUser = request.UserName;
                record.AuthorizationDate = DateTime.UtcNow;
                record.RejectionReason = request.RejectionReason ?? "Rechazada por el usuario.";
                record.UpdatedAtUtc = DateTime.UtcNow;
                record.UpdatedBy = request.UserName;
            }

            await _context.SaveChangesAsync(ct);

            string msg = request.Authorize == 1 ? "Su respuesta fue enviada: reposición autorizada." : "Su respuesta fue enviada: reposición rechazada.";
            return Result<AuthorizePettyCashReplenishmentResponse>.Success(new AuthorizePettyCashReplenishmentResponse(
                record.Id,
                record.Status,
                msg
            ));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing petty cash replenishment ID {Id}", request.Id);
            return Result<AuthorizePettyCashReplenishmentResponse>.Failure("El registro no fue actualizado. Intente más tarde o llame a soporte por favor.");
        }
    }

    // =========================================================================
    // L665: brwAutorizarGastoExtraordinario.aspx
    // =========================================================================

    public async Task<Result<List<ExtraordinaryExpenseItemDto>>> GetExtraordinaryExpensesForApprovalAsync(
        ExtraordinaryExpenseFilterDto filter,
        CancellationToken ct = default)
    {
        try
        {
            var query = _context.ExtraordinaryExpenseApprovalRecords
                .AsNoTracking()
                .Where(x => !x.IsDeleted && x.CompanyId == filter.CompanyId);

            if (!string.IsNullOrWhiteSpace(filter.OperatorName))
            {
                query = query.Where(x => x.OperatorName.Contains(filter.OperatorName) || x.OperatorNumber.Contains(filter.OperatorName));
            }

            if (!string.IsNullOrWhiteSpace(filter.UserName))
            {
                query = query.Where(x => x.CreatedBy.Contains(filter.UserName) || (x.AuthorizedBy != null && x.AuthorizedBy.Contains(filter.UserName)));
            }

            if (filter.StartDate.HasValue)
            {
                query = query.Where(x => x.ExpenseDate >= filter.StartDate.Value);
            }

            if (filter.EndDate.HasValue)
            {
                query = query.Where(x => x.ExpenseDate <= filter.EndDate.Value);
            }

            if (!string.IsNullOrWhiteSpace(filter.Status))
            {
                query = query.Where(x => x.Status == filter.Status);
            }

            var items = await query
                .OrderByDescending(x => x.ExpenseDate)
                .Select(x => new ExtraordinaryExpenseItemDto(
                    x.Id,
                    x.CompanyId,
                    x.Folio,
                    x.OperatorName,
                    x.OperatorNumber,
                    x.UnitCode,
                    x.ExpenseConcept,
                    x.ExpenseAmount,
                    x.ExpenseDate,
                    x.Status,
                    x.HasAccountingVoucher,
                    x.AccountingVoucherNumber,
                    x.AuthorizedBy,
                    x.AuthorizedAtUtc
                ))
                .ToListAsync(ct);

            return Result<List<ExtraordinaryExpenseItemDto>>.Success(items);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving extraordinary expenses for company {CompanyId}", filter.CompanyId);
            return Result<List<ExtraordinaryExpenseItemDto>>.Failure("Ocurrió un error al consultar los gastos extraordinarios.");
        }
    }

    public async Task<Result<AuthorizeExtraordinaryExpenseBatchResponse>> AuthorizeExtraordinaryExpenseBatchAsync(
        AuthorizeExtraordinaryExpenseBatchRequest request,
        CancellationToken ct = default)
    {
        try
        {
            var records = await _context.ExtraordinaryExpenseApprovalRecords
                .Where(x => !x.IsDeleted && x.CompanyId == request.CompanyId && request.ExpenseIds.Contains(x.Id))
                .ToListAsync(ct);

            if (records.Count == 0)
            {
                return Result<AuthorizeExtraordinaryExpenseBatchResponse>.Failure("No se encontraron registros de gastos para autorizar.");
            }

            int authorizedCount = 0;
            int policyCount = 0;

            foreach (var rec in records)
            {
                rec.Status = "AUTORIZADO";
                rec.AuthorizedBy = request.UserName;
                rec.AuthorizedAtUtc = DateTime.UtcNow;
                rec.UpdatedAtUtc = DateTime.UtcNow;
                rec.UpdatedBy = request.UserName;

                // Simulate accounting policy generation
                rec.HasAccountingVoucher = true;
                rec.AccountingVoucherNumber = $"POL-GEX-{rec.Id}-{DateTime.UtcNow:yyyyMMdd}";
                policyCount++;
                authorizedCount++;
            }

            await _context.SaveChangesAsync(ct);

            return Result<AuthorizeExtraordinaryExpenseBatchResponse>.Success(new AuthorizeExtraordinaryExpenseBatchResponse(
                authorizedCount,
                policyCount,
                $"Se autorizaron {authorizedCount} gastos extraordinarios y se generaron sus pólizas correspondientes."
            ));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error authorizing extraordinary expenses batch for company {CompanyId}", request.CompanyId);
            return Result<AuthorizeExtraordinaryExpenseBatchResponse>.Failure("Ocurrió un error al autorizar los gastos extraordinarios.");
        }
    }

    public async Task<Result<RevertExtraordinaryExpenseResponse>> RevertExtraordinaryExpenseToPendingAsync(
        RevertExtraordinaryExpenseRequest request,
        CancellationToken ct = default)
    {
        try
        {
            var record = await _context.ExtraordinaryExpenseApprovalRecords
                .FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == request.ExpenseId && x.CompanyId == request.CompanyId, ct);

            if (record == null)
            {
                return Result<RevertExtraordinaryExpenseResponse>.Failure($"No se encontró el gasto extraordinario con ID {request.ExpenseId}.");
            }

            // Legacy guard: if voucher is active, user must cancel policy first
            if (record.HasAccountingVoucher && !string.IsNullOrEmpty(record.AccountingVoucherNumber))
            {
                return Result<RevertExtraordinaryExpenseResponse>.Failure("No se pudo regresar al estatus anterior, favor cancelar la póliza para poder continuar.");
            }

            record.Status = "PENDIENTE";
            record.AuthorizedBy = null;
            record.AuthorizedAtUtc = null;
            record.UpdatedAtUtc = DateTime.UtcNow;
            record.UpdatedBy = request.UserName;

            await _context.SaveChangesAsync(ct);

            return Result<RevertExtraordinaryExpenseResponse>.Success(new RevertExtraordinaryExpenseResponse(
                record.Id,
                true,
                "Registro actualizado correctamente."
            ));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error reverting extraordinary expense ID {ExpenseId}", request.ExpenseId);
            return Result<RevertExtraordinaryExpenseResponse>.Failure("Ocurrió un error al regresar el estatus del gasto extraordinario.");
        }
    }
}
