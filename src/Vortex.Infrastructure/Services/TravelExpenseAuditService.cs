using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Common.Results;
using Vortex.Application.Features.TravelExpenseAudit.DTOs;
using Vortex.Application.Features.TravelExpenseAudit.Services;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Tenancy;
using Vortex.Application.Tenancy;

namespace Vortex.Infrastructure.Services;

public partial class TravelExpenseAuditService : ITravelExpenseAuditService
{
    private readonly VortexDbContext _context;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly ITenantContext _tenantContext;
    private readonly ILogger<TravelExpenseAuditService> _logger;

    public TravelExpenseAuditService(
        VortexDbContext context,
        ITenantPolicyProvider policyProvider,
        ITenantContext tenantContext,
        ILogger<TravelExpenseAuditService> logger)
    {
        _context = context;
        _policyProvider = policyProvider;
        _tenantContext = tenantContext;
        _logger = logger;
    }

    private int CurrentCompanyId => _tenantContext.CurrentCompanyId == 0 ? 1 : _tenantContext.CurrentCompanyId;

    public async Task<ExpenseVoucherSummaryKpisDto> GetSummaryKpisAsync(CancellationToken cancellationToken = default)
    {
        var headers = await _context.ExpenseVoucherAuditHeaders
            .Where(h => h.CompanyId == CurrentCompanyId && !h.IsDeleted)
            .ToListAsync(cancellationToken);

        var extraordinary = await _context.ExtraordinaryExpenseAuthorizations
            .Where(e => e.CompanyId == CurrentCompanyId && !e.IsDeleted)
            .ToListAsync(cancellationToken);

        var totalActive = headers.Count(h => h.Status != "LIBERADA" && h.Status != "CANCELADA");
        var pendingVerification = headers.Count(h => h.Status == "AUTORIZADA" || h.Status == "DISPERSADA");
        var pendingAudit = headers.Count(h => h.Status == "EN_REVISION");
        var totalDisbursed = headers.Sum(h => h.DisbursedAmount);
        var totalVerified = headers.Sum(h => h.VerifiedAmount);
        var totalRefund = headers.Sum(h => h.BalanceRefundAmount);
        var extraordinaryPending = extraordinary.Count(e => e.ApprovalStatus == "PENDIENTE");

        return new ExpenseVoucherSummaryKpisDto(
            TotalActiveRequests: totalActive,
            PendingVerificationCount: pendingVerification,
            PendingAccountingAuditCount: pendingAudit,
            TotalDisbursedMonth: totalDisbursed,
            TotalVerifiedMonth: totalVerified,
            TotalRefundBalance: totalRefund,
            ExtraordinaryPendingCount: extraordinaryPending
        );
    }

    public async Task<List<ExpenseVoucherAuditHeaderDto>> GetExpenseHeadersAsync(
        string? status = null,
        int? employeeId = null,
        CancellationToken cancellationToken = default)
    {
        var query = _context.ExpenseVoucherAuditHeaders
            .Include(h => h.VoucherDetails)
            .Include(h => h.Attachments)
            .Where(h => h.CompanyId == CurrentCompanyId && !h.IsDeleted);

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(h => h.Status == status);

        if (employeeId.HasValue && employeeId.Value > 0)
            query = query.Where(h => h.EmployeeId == employeeId.Value);

        var list = await query
            .OrderByDescending(h => h.Id)
            .ToListAsync(cancellationToken);

        return list.Select(MapHeaderToDto).ToList();
    }

    public async Task<ExpenseVoucherAuditHeaderDto?> GetExpenseHeaderByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var header = await _context.ExpenseVoucherAuditHeaders
            .Include(h => h.VoucherDetails)
            .Include(h => h.Attachments)
            .FirstOrDefaultAsync(h => h.Id == id && h.CompanyId == CurrentCompanyId && !h.IsDeleted, cancellationToken);

        return header == null ? null : MapHeaderToDto(header);
    }

    public async Task<Result<ExpenseVoucherAuditHeaderDto>> CreateExpenseVoucherAsync(
        CreateExpenseVoucherRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.RequestedAmount <= 0)
            return Result<ExpenseVoucherAuditHeaderDto>.Failure("El importe solicitado para viáticos debe ser mayor a cero.");

        var count = await _context.ExpenseVoucherAuditHeaders.CountAsync(cancellationToken);
        var folio = $"VIAT-{DateTime.UtcNow.Year}-{(count + 1):D5}";

        var header = new ExpenseVoucherAuditHeader
        {
            CompanyId = CurrentCompanyId,
            Folio = folio,
            EmployeeId = request.EmployeeId,
            EmployeeCode = request.EmployeeCode,
            EmployeeFullName = request.EmployeeFullName,
            Purpose = request.Purpose,
            Destination = request.Destination,
            VehicleCode = request.VehicleCode,
            TripFolio = request.TripFolio,
            RequestedAmount = request.RequestedAmount,
            DisbursedAmount = 0,
            VerifiedAmount = 0,
            BalanceRefundAmount = 0,
            ReturnDate = request.ReturnDate,
            Status = "REGISTRADA",
            Comments = request.Comments,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "Vortex Expense Engine"
        };

        _context.ExpenseVoucherAuditHeaders.Add(header);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Solicitud de viáticos {Folio} creada para {Employee}", folio, request.EmployeeFullName);
        return Result<ExpenseVoucherAuditHeaderDto>.Success(MapHeaderToDto(header));
    }

    public async Task<Result<ExpenseVoucherAuditHeaderDto>> AuthorizeExpenseVoucherAsync(
        int id,
        int authorizedById,
        string authorizedByName,
        decimal disbursedAmount,
        CancellationToken cancellationToken = default)
    {
        var header = await _context.ExpenseVoucherAuditHeaders
            .FirstOrDefaultAsync(h => h.Id == id && h.CompanyId == CurrentCompanyId && !h.IsDeleted, cancellationToken);

        if (header == null)
            return Result<ExpenseVoucherAuditHeaderDto>.Failure($"No se encontró la solicitud de viáticos con ID {id}.");

        header.AuthorizedById = authorizedById;
        header.AuthorizedByName = authorizedByName;
        header.AuthorizationDate = DateTime.UtcNow;
        header.DisbursedAmount = disbursedAmount > 0 ? disbursedAmount : header.RequestedAmount;
        header.Status = "AUTORIZADA";
        header.UpdatedAtUtc = DateTime.UtcNow;
        header.UpdatedBy = authorizedByName;

        await _context.SaveChangesAsync(cancellationToken);
        return Result<ExpenseVoucherAuditHeaderDto>.Success(MapHeaderToDto(header));
    }

    public async Task<Result<ExpenseVoucherAuditHeaderDto>> FinalizeVerificationAsync(
        FinalizeExpenseVerificationRequest request,
        CancellationToken cancellationToken = default)
    {
        var header = await _context.ExpenseVoucherAuditHeaders
            .Include(h => h.VoucherDetails)
            .Include(h => h.Attachments)
            .FirstOrDefaultAsync(h => h.Id == request.ExpenseHeaderId && h.CompanyId == CurrentCompanyId && !h.IsDeleted, cancellationToken);

        if (header == null)
            return Result<ExpenseVoucherAuditHeaderDto>.Failure($"No se encontró la solicitud de viáticos {request.ExpenseHeaderId}.");

        var policy = _policyProvider.GetPolicy<IExpenseVoucherAuditPolicy>(CurrentCompanyId);

        if (!policy.ValidateExpenseOverdraftLimit(header.DisbursedAmount, header.VerifiedAmount, out var allowedOverdraft, out var overdraftError))
        {
            return Result<ExpenseVoucherAuditHeaderDto>.Failure(overdraftError);
        }

        header.VerificationDate = DateTime.UtcNow;
        header.Status = "LIBERADA";
        header.BalanceRefundAmount = header.DisbursedAmount - header.VerifiedAmount;
        header.Comments = $"{header.Comments} | Finiquitado por {request.ClosedBy}: {request.FinalNotes}";
        header.UpdatedAtUtc = DateTime.UtcNow;
        header.UpdatedBy = request.ClosedBy;

        await _context.SaveChangesAsync(cancellationToken);
        return Result<ExpenseVoucherAuditHeaderDto>.Success(MapHeaderToDto(header));
    }
}
