using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class SpecializedOperationsPayrollService
{
    public async Task<IReadOnlyList<ExtraordinaryReceiptDto>> GetExtraordinaryReceiptsAsync(int companyId, string? status = null, CancellationToken ct = default)
    {

        var query = _context.ExtraordinaryPayrollReceiptRecords.Where(e => e.CompanyId == companyId);
        if (!string.IsNullOrWhiteSpace(status)) query = query.Where(e => e.Status == status);

        var receipts = await query.OrderByDescending(e => e.IssueDate).ToListAsync(ct);
        return receipts.Select(e => new ExtraordinaryReceiptDto(
            e.Id, e.CompanyId, e.ReceiptFolio, e.EmployeeId, e.EmployeeName, e.EmployeeNumber,
            e.ReceiptType, e.LinkedTripLiquidationId, e.LinkedLogbookId, e.IssueDate, e.TotalPerceptions,
            e.TotalDeductions, e.NetAmount, e.ReasonDescription, e.Status, e.CfdiUuid,
            e.AuthorizationToken, e.AuthorizedAtUtc, e.AuthorizedBy
        )).ToList();
    }

    public async Task<ExtraordinaryReceiptDto> CreateExtraordinaryReceiptAsync(int companyId, CreateExtraordinaryReceiptRequest request, CancellationToken ct = default)
    {
        var policy = GetPolicy(companyId);
        var net = request.TotalPerceptions - request.TotalDeductions;

        if (policy.RequiresSoxSecurityToken(net))
        {
            if (!policy.ValidateSecurityToken(request.SoxSecurityToken, request.EmployeeNumber))
            {
                throw new InvalidOperationException($"Gobernanza Control Interno: Token de seguridad HMAC-SHA256 obligatorio para crear recibo extraordinario superior a $10,000 (Neto: ${net:N2}).");
            }
        }

        var folio = $"REC-EXT-{DateTime.UtcNow:yyyyMMdd}-{new Random().Next(1000, 9999)}";
        var receipt = new ExtraordinaryPayrollReceiptRecord
        {
            CompanyId = companyId,
            ReceiptFolio = folio,
            EmployeeId = request.EmployeeId,
            EmployeeName = request.EmployeeName,
            EmployeeNumber = request.EmployeeNumber,
            ReceiptType = request.ReceiptType,
            LinkedTripLiquidationId = request.LinkedTripLiquidationId,
            LinkedLogbookId = request.LinkedLogbookId,
            IssueDate = DateTime.UtcNow,
            TotalPerceptions = request.TotalPerceptions,
            TotalDeductions = request.TotalDeductions,
            NetAmount = net,
            ReasonDescription = request.ReasonDescription,
            Status = "PENDING_AUTHORIZATION",
            AuthorizationToken = request.SoxSecurityToken,
            CreatedBy = "PAYROLL_ANALYST"
        };

        _context.ExtraordinaryPayrollReceiptRecords.Add(receipt);
        await _context.SaveChangesAsync(ct);

        return new ExtraordinaryReceiptDto(
            receipt.Id, receipt.CompanyId, receipt.ReceiptFolio, receipt.EmployeeId, receipt.EmployeeName,
            receipt.EmployeeNumber, receipt.ReceiptType, receipt.LinkedTripLiquidationId, receipt.LinkedLogbookId,
            receipt.IssueDate, receipt.TotalPerceptions, receipt.TotalDeductions, receipt.NetAmount,
            receipt.ReasonDescription, receipt.Status, receipt.CfdiUuid, receipt.AuthorizationToken,
            receipt.AuthorizedAtUtc, receipt.AuthorizedBy
        );
    }

    public async Task<ExtraordinaryReceiptDto> AuthorizeExtraordinaryReceiptAsync(int companyId, int receiptId, string? soxSecurityToken, CancellationToken ct = default)
    {
        var receipt = await _context.ExtraordinaryPayrollReceiptRecords
            .FirstOrDefaultAsync(e => e.Id == receiptId && e.CompanyId == companyId, ct)
            ?? throw new InvalidOperationException($"El recibo extraordinario #{receiptId} no existe.");

        var policy = GetPolicy(companyId);
        if (policy.RequiresSoxSecurityToken(receipt.NetAmount))
        {
            if (!policy.ValidateSecurityToken(soxSecurityToken, receipt.ReceiptFolio))
            {
                throw new InvalidOperationException($"Gobernanza Control Interno: Token de seguridad requerido para autorizar recibo extraordinario {receipt.ReceiptFolio} por ${receipt.NetAmount:N2}.");
            }
        }

        receipt.Status = "AUTHORIZED";
        receipt.AuthorizationToken = soxSecurityToken ?? $"AUTH-EXT-{DateTime.UtcNow:yyyyMMddHHmmss}";
        receipt.AuthorizedAtUtc = DateTime.UtcNow;
        receipt.AuthorizedBy = "PAYROLL_DIRECTOR";
        receipt.CfdiUuid = Guid.NewGuid().ToString().ToUpperInvariant();

        _context.SpecializedOperationsPayrollAuditLogs.Add(new SpecializedOperationsPayrollAuditLog
        {
            CompanyId = companyId,
            OperationType = "AUTHORIZE_EXTRAORDINARY_RECEIPT",
            EntityName = nameof(ExtraordinaryPayrollReceiptRecord),
            EntityId = receipt.Id,
            Description = $"Recibo {receipt.ReceiptFolio} de {receipt.EmployeeName} autorizado por ${receipt.NetAmount:N2}.",
            SecurityTokenUsed = soxSecurityToken,
            PerformedBy = "PAYROLL_DIRECTOR"
        });

        await _context.SaveChangesAsync(ct);

        return new ExtraordinaryReceiptDto(
            receipt.Id, receipt.CompanyId, receipt.ReceiptFolio, receipt.EmployeeId, receipt.EmployeeName,
            receipt.EmployeeNumber, receipt.ReceiptType, receipt.LinkedTripLiquidationId, receipt.LinkedLogbookId,
            receipt.IssueDate, receipt.TotalPerceptions, receipt.TotalDeductions, receipt.NetAmount,
            receipt.ReasonDescription, receipt.Status, receipt.CfdiUuid, receipt.AuthorizationToken,
            receipt.AuthorizedAtUtc, receipt.AuthorizedBy
        );
    }
}
