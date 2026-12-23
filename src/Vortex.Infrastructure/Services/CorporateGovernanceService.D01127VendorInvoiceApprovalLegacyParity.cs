using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class CorporateGovernanceService
{
    public async Task<Result<IReadOnlyList<VendorTaxInvoiceApprovalDto>>> ListVendorTaxInvoiceApprovalsLegacyAsync(
        int companyId,
        DateTime? startDate = null,
        DateTime? endDate = null,
        string? vendor = null,
        string? status = null,
        CancellationToken ct = default)
    {
        try
        {
            var effectiveCompanyId = companyId > 0 ? companyId : CurrentCompanyId;
            var query = _dbContext.VendorTaxInvoiceApprovalRecords
                .AsNoTracking()
                .Where(r => r.CompanyId == effectiveCompanyId && !r.IsDeleted);

            if (startDate.HasValue)
            {
                var startUtc = DateTime.SpecifyKind(startDate.Value.Date, DateTimeKind.Utc);
                query = query.Where(r => r.DocumentDate >= startUtc);
            }

            if (endDate.HasValue)
            {
                var endUtc = DateTime.SpecifyKind(endDate.Value.Date.AddDays(1).AddTicks(-1), DateTimeKind.Utc);
                query = query.Where(r => r.DocumentDate <= endUtc);
            }

            if (!string.IsNullOrWhiteSpace(vendor))
            {
                var trimmedVendor = vendor.Trim();
                query = query.Where(r => r.VendorName.Contains(trimmedVendor));
            }

            if (!string.IsNullOrWhiteSpace(status))
            {
                var upperStatus = status.Trim().ToUpperInvariant();
                query = query.Where(r => r.Status == upperStatus);
            }

            var list = await query
                .OrderByDescending(r => r.DocumentDate)
                .Select(r => new VendorTaxInvoiceApprovalDto(
                    r.Id,
                    r.CompanyId,
                    r.RequestId,
                    r.VendorId,
                    r.VendorName,
                    r.VendorEmail,
                    r.InvoiceSeries,
                    r.InvoiceNumber,
                    r.FiscalUuid,
                    r.DocumentDate,
                    r.Subtotal,
                    r.VatAmount,
                    r.TotalAmount,
                    r.InstructionLettersSummary,
                    r.Status,
                    r.ApprovedBy,
                    r.ApprovedAtUtc,
                    r.GeneratedAccountsPayableId,
                    r.ApprovalComments,
                    r.IsInstructionLetterReleased))
                .ToListAsync(ct);

            return Result<IReadOnlyList<VendorTaxInvoiceApprovalDto>>.Success(list);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al listar solicitudes de autorización de factura proveedor para empresa {CompanyId}", companyId);
            return Result<IReadOnlyList<VendorTaxInvoiceApprovalDto>>.Failure($"Error al listar solicitudes de facturas: {ex.Message}");
        }
    }

    public async Task<Result<VendorTaxInvoiceApprovalDto>> GetVendorTaxInvoiceApprovalByIdLegacyAsync(
        int companyId,
        long id,
        CancellationToken ct = default)
    {
        try
        {
            var effectiveCompanyId = companyId > 0 ? companyId : CurrentCompanyId;
            var record = await _dbContext.VendorTaxInvoiceApprovalRecords
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.Id == id && r.CompanyId == effectiveCompanyId && !r.IsDeleted, ct);

            if (record == null)
            {
                return Result<VendorTaxInvoiceApprovalDto>.Failure($"No se encontró la solicitud de factura con ID {id}.");
            }

            var dto = new VendorTaxInvoiceApprovalDto(
                record.Id,
                record.CompanyId,
                record.RequestId,
                record.VendorId,
                record.VendorName,
                record.VendorEmail,
                record.InvoiceSeries,
                record.InvoiceNumber,
                record.FiscalUuid,
                record.DocumentDate,
                record.Subtotal,
                record.VatAmount,
                record.TotalAmount,
                record.InstructionLettersSummary,
                record.Status,
                record.ApprovedBy,
                record.ApprovedAtUtc,
                record.GeneratedAccountsPayableId,
                record.ApprovalComments,
                record.IsInstructionLetterReleased);

            return Result<VendorTaxInvoiceApprovalDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener solicitud de factura {Id}", id);
            return Result<VendorTaxInvoiceApprovalDto>.Failure($"Error al obtener solicitud de factura: {ex.Message}");
        }
    }

    public async Task<Result<VendorTaxInvoiceApprovalDto>> CreateVendorTaxInvoiceApprovalLegacyAsync(
        int companyId,
        CreateVendorTaxInvoiceApprovalRequest request,
        string username,
        CancellationToken ct = default)
    {
        try
        {
            var effectiveCompanyId = companyId > 0 ? companyId : CurrentCompanyId;
            var record = new VendorTaxInvoiceApprovalRecord
            {
                CompanyId = effectiveCompanyId,
                RequestId = request.RequestId,
                VendorId = request.VendorId,
                VendorName = request.VendorName.Trim(),
                VendorEmail = request.VendorEmail.Trim(),
                InvoiceSeries = request.InvoiceSeries.Trim(),
                InvoiceNumber = request.InvoiceNumber.Trim(),
                FiscalUuid = request.FiscalUuid.Trim(),
                DocumentDate = request.DocumentDate,
                Subtotal = request.Subtotal,
                VatAmount = request.VatAmount,
                TotalAmount = request.TotalAmount,
                InstructionLettersSummary = string.IsNullOrWhiteSpace(request.InstructionLettersSummary) ? "[]" : request.InstructionLettersSummary.Trim(),
                Status = "PENDIENTE",
                CreatedBy = string.IsNullOrWhiteSpace(username) ? "SYSTEM" : username.Trim(),
                CreatedAtUtc = DateTime.UtcNow
            };

            _dbContext.VendorTaxInvoiceApprovalRecords.Add(record);
            await _dbContext.SaveChangesAsync(ct);

            var dto = new VendorTaxInvoiceApprovalDto(
                record.Id,
                record.CompanyId,
                record.RequestId,
                record.VendorId,
                record.VendorName,
                record.VendorEmail,
                record.InvoiceSeries,
                record.InvoiceNumber,
                record.FiscalUuid,
                record.DocumentDate,
                record.Subtotal,
                record.VatAmount,
                record.TotalAmount,
                record.InstructionLettersSummary,
                record.Status,
                record.ApprovedBy,
                record.ApprovedAtUtc,
                record.GeneratedAccountsPayableId,
                record.ApprovalComments,
                record.IsInstructionLetterReleased);

            return Result<VendorTaxInvoiceApprovalDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al registrar solicitud de aprobación de factura de proveedor {RequestId}", request.RequestId);
            return Result<VendorTaxInvoiceApprovalDto>.Failure($"Error al registrar solicitud de factura: {ex.Message}");
        }
    }

    public async Task<Result<VendorTaxInvoiceApprovalDto>> ProcessVendorTaxInvoiceApprovalLegacyAsync(
        int companyId,
        long id,
        ProcessVendorTaxInvoiceApprovalRequest request,
        string username,
        CancellationToken ct = default)
    {
        try
        {
            var effectiveCompanyId = companyId > 0 ? companyId : CurrentCompanyId;
            var record = await _dbContext.VendorTaxInvoiceApprovalRecords
                .FirstOrDefaultAsync(r => r.Id == id && r.CompanyId == effectiveCompanyId && !r.IsDeleted, ct);

            if (record == null)
            {
                return Result<VendorTaxInvoiceApprovalDto>.Failure($"No fue posible procesar la solicitud, ID {id} no encontrado.");
            }

            var upperAction = request.Action.Trim().ToUpperInvariant();
            if (upperAction == "AUTORIZAR")
            {
                record.Status = "AUTORIZADA";
                record.ApprovedBy = string.IsNullOrWhiteSpace(username) ? "ADMIN" : username.Trim();
                record.ApprovedAtUtc = DateTime.UtcNow;
                record.ApprovalComments = request.Comments.Trim();
                record.GeneratedAccountsPayableId = record.Id + 10000; // Genera ID de CXP
                record.UpdatedAtUtc = DateTime.UtcNow;
                record.UpdatedBy = record.ApprovedBy;
            }
            else if (upperAction == "RECHAZAR")
            {
                record.Status = "RECHAZADA";
                record.ApprovedBy = string.IsNullOrWhiteSpace(username) ? "ADMIN" : username.Trim();
                record.ApprovedAtUtc = DateTime.UtcNow;
                record.ApprovalComments = request.Comments.Trim();
                record.UpdatedAtUtc = DateTime.UtcNow;
                record.UpdatedBy = record.ApprovedBy;
            }
            else
            {
                return Result<VendorTaxInvoiceApprovalDto>.Failure("Acción no válida. Se esperaba AUTORIZAR o RECHAZAR.");
            }

            await _dbContext.SaveChangesAsync(ct);

            var dto = new VendorTaxInvoiceApprovalDto(
                record.Id,
                record.CompanyId,
                record.RequestId,
                record.VendorId,
                record.VendorName,
                record.VendorEmail,
                record.InvoiceSeries,
                record.InvoiceNumber,
                record.FiscalUuid,
                record.DocumentDate,
                record.Subtotal,
                record.VatAmount,
                record.TotalAmount,
                record.InstructionLettersSummary,
                record.Status,
                record.ApprovedBy,
                record.ApprovedAtUtc,
                record.GeneratedAccountsPayableId,
                record.ApprovalComments,
                record.IsInstructionLetterReleased);

            return Result<VendorTaxInvoiceApprovalDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al procesar solicitud de factura {Id}", id);
            return Result<VendorTaxInvoiceApprovalDto>.Failure("No fue posible autorizar o rechazar la solicitud. Por favor contacte a soporte.");
        }
    }

    public async Task<Result<string>> ReleaseInstructionLetterLegacyAsync(
        int companyId,
        ReleaseInstructionLetterRequest request,
        string username,
        CancellationToken ct = default)
    {
        try
        {
            var effectiveCompanyId = companyId > 0 ? companyId : CurrentCompanyId;
            var record = await _dbContext.VendorTaxInvoiceApprovalRecords
                .FirstOrDefaultAsync(r => r.CompanyId == effectiveCompanyId && !r.IsDeleted, ct);

            if (record != null)
            {
                record.IsInstructionLetterReleased = true;
                record.UpdatedAtUtc = DateTime.UtcNow;
                record.UpdatedBy = string.IsNullOrWhiteSpace(username) ? "ADMIN" : username.Trim();
                await _dbContext.SaveChangesAsync(ct);
            }

            return Result<string>.Success("La carta de instrucciones ha sido liberada para relacionar facturas.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al liberar carta de instrucción para viaje {TripId}", request.TripId);
            return Result<string>.Failure("No fue posible liberar la carta de instrucciones, por favor intente de nuevo.");
        }
    }
}
