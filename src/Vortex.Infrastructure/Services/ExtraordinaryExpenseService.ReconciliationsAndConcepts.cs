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
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class ExtraordinaryExpenseService
{
    public async Task<Result<List<ManeuverInvoiceReconciliationDto>>> GetReconciliationsAsync(int companyId, int? invoiceId = null, CancellationToken ct = default)
    {
        try
        {
            var query = _dbContext.ManeuverInvoiceReconciliations
                .Where(r => r.CompanyId == companyId && !r.IsDeleted);

            if (invoiceId.HasValue && invoiceId.Value > 0)
                query = query.Where(r => r.VendorInvoiceId == invoiceId.Value);

            var list = await query
                .OrderByDescending(r => r.ReconciliationDateUtc)
                .Select(r => MapReconciliationToDto(r))
                .ToListAsync(ct);

            return Result<List<ManeuverInvoiceReconciliationDto>>.Success(list);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al listar conciliaciones para empresa {CompanyId}", companyId);
            return Result<List<ManeuverInvoiceReconciliationDto>>.Failure($"Error al listar conciliaciones: {ex.Message}");
        }
    }

    public async Task<Result<ManeuverInvoiceReconciliationDto>> ReconcileManeuverWithInvoiceAsync(CreateManeuverReconciliationDto dto, CancellationToken ct = default)
    {
        try
        {
            var policy = _policyProvider.GetPolicy<IExtraordinaryExpensePolicy>(dto.CompanyId);

            var voucher = await _dbContext.ManeuverVouchers
                .FirstOrDefaultAsync(v => v.Id == dto.ManeuverVoucherId && !v.IsDeleted, ct);

            if (voucher == null)
                return Result<ManeuverInvoiceReconciliationDto>.Failure("Vale de maniobra no encontrado.");

            if (!policy.IsReconciliationAcceptable(dto.VoucherAmount, dto.InvoiceTotalAmount, out var validationError))
            {
                return Result<ManeuverInvoiceReconciliationDto>.Failure(validationError);
            }

            var variance = Math.Abs(dto.VoucherAmount - dto.InvoiceTotalAmount);
            var hash = ComputeSha256($"{dto.CompanyId}|{dto.VendorInvoiceId}|{dto.ManeuverVoucherId}|{dto.ReconciledAmount}|{DateTime.UtcNow:O}");

            var reconciliation = new ManeuverInvoiceReconciliation
            {
                CompanyId = dto.CompanyId,
                VendorInvoiceId = dto.VendorInvoiceId,
                InvoiceFolio = dto.InvoiceFolio,
                InvoiceFiscalUuid = dto.InvoiceFiscalUuid,
                VendorId = dto.VendorId,
                VendorName = dto.VendorName,
                ManeuverVoucherId = dto.ManeuverVoucherId,
                ManeuverVoucherFolio = dto.ManeuverVoucherFolio,
                InvoiceTotalAmount = dto.InvoiceTotalAmount,
                VoucherAmount = dto.VoucherAmount,
                ReconciledAmount = dto.ReconciledAmount,
                VarianceAmount = variance,
                ReconciliationDateUtc = DateTime.UtcNow,
                Status = ManeuverReconciliationStatus.ConciliadoConFactura,
                ReconciledByUser = dto.ReconciledByUser,
                Notes = dto.Notes,
                ReconciliationHashSha256 = hash,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = dto.ReconciledByUser
            };

            voucher.Status = ExtraordinaryManeuverVoucherStatus.ConciliadoCXP;
            voucher.UpdatedAtUtc = DateTime.UtcNow;
            voucher.UpdatedBy = dto.ReconciledByUser;

            _dbContext.ManeuverInvoiceReconciliations.Add(reconciliation);
            await _dbContext.SaveChangesAsync(ct);

            return Result<ManeuverInvoiceReconciliationDto>.Success(MapReconciliationToDto(reconciliation));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al conciliar vale de maniobra con factura");
            return Result<ManeuverInvoiceReconciliationDto>.Failure($"Error en conciliación: {ex.Message}");
        }
    }

    public async Task<Result<List<ExpenseConceptCatalogDto>>> GetExpenseConceptsAsync(int companyId, CancellationToken ct = default)
    {
        try
        {
            var list = await _dbContext.ExpenseConceptCatalogs
                .Where(c => c.CompanyId == companyId && !c.IsDeleted)
                .OrderBy(c => c.Category).ThenBy(c => c.Name)
                .Select(c => new ExpenseConceptCatalogDto(
                    c.Id,
                    c.CompanyId,
                    c.Code,
                    c.Name,
                    c.Category,
                    c.RequiresProofFile,
                    c.DefaultMaxLimit,
                    c.IsActive,
                    c.CreatedAtUtc
                ))
                .ToListAsync(ct);

            return Result<List<ExpenseConceptCatalogDto>>.Success(list);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al listar conceptos de gasto");
            return Result<List<ExpenseConceptCatalogDto>>.Failure($"Error al listar conceptos: {ex.Message}");
        }
    }

    public async Task<Result<ExpenseConceptCatalogDto>> UpdateExpenseConceptAsync(SaveExpenseConceptCatalogDto dto, CancellationToken ct = default)
    {
        try
        {
            var entity = await _dbContext.ExpenseConceptCatalogs
                .FirstOrDefaultAsync(c => c.CompanyId == dto.CompanyId && c.Code == dto.Code && !c.IsDeleted, ct);

            if (entity == null)
            {
                entity = new ExpenseConceptCatalog
                {
                    CompanyId = dto.CompanyId,
                    Code = dto.Code,
                    Name = dto.Name,
                    Category = dto.Category,
                    RequiresProofFile = dto.RequiresProofFile,
                    DefaultMaxLimit = dto.DefaultMaxLimit,
                    IsActive = dto.IsActive,
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = "ADMIN_CONCEPTOS"
                };
                _dbContext.ExpenseConceptCatalogs.Add(entity);
            }
            else
            {
                entity.Name = dto.Name;
                entity.Category = dto.Category;
                entity.RequiresProofFile = dto.RequiresProofFile;
                entity.DefaultMaxLimit = dto.DefaultMaxLimit;
                entity.IsActive = dto.IsActive;
                entity.UpdatedAtUtc = DateTime.UtcNow;
                entity.UpdatedBy = "ADMIN_CONCEPTOS";
            }

            await _dbContext.SaveChangesAsync(ct);

            var result = new ExpenseConceptCatalogDto(
                entity.Id,
                entity.CompanyId,
                entity.Code,
                entity.Name,
                entity.Category,
                entity.RequiresProofFile,
                entity.DefaultMaxLimit,
                entity.IsActive,
                entity.CreatedAtUtc
            );

            return Result<ExpenseConceptCatalogDto>.Success(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al guardar concepto de gasto");
            return Result<ExpenseConceptCatalogDto>.Failure($"Error al guardar concepto: {ex.Message}");
        }
    }
}
