using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.VendorAccountsPayableMatching.Dtos;
using Vortex.Application.Features.VendorAccountsPayableMatching.Services;
using Vortex.Application.Tenancy;
using Vortex.Common;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services
{
    public partial class VendorAccountsPayableMatchingService : IVendorAccountsPayableMatchingService
    {
        private readonly VortexDbContext _dbContext;
        private readonly ITenantPolicyProvider _policyProvider;

        public VendorAccountsPayableMatchingService(VortexDbContext dbContext, ITenantPolicyProvider policyProvider)
        {
            _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
            _policyProvider = policyProvider ?? throw new ArgumentNullException(nameof(policyProvider));
            EnsureSeedData();
        }

        public async Task<Result<PagedResult<VendorPayableInvoiceDto>>> GetInvoicesAsync(
            int companyId,
            int page,
            int pageSize,
            string? status,
            string? vendorSearch,
            DateTime? fromDate,
            DateTime? toDate,
            CancellationToken ct = default)
        {
            var query = _dbContext.VendorPayableInvoices
                .Include(i => i.TripAssociations)
                .Include(i => i.PurchaseOrderMatches)
                .AsNoTracking()
                .Where(i => companyId == 0 || i.CompanyId == companyId);

            if (!string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(i => i.Status == status);
            }

            if (!string.IsNullOrWhiteSpace(vendorSearch))
            {
                var search = vendorSearch.Trim().ToLowerInvariant();
                query = query.Where(i => i.VendorName.ToLower().Contains(search) ||
                                         i.VendorRfc.ToLower().Contains(search) ||
                                         i.InvoiceFolio.ToLower().Contains(search));
            }

            if (fromDate.HasValue)
            {
                query = query.Where(i => i.IssueDate >= fromDate.Value);
            }

            if (toDate.HasValue)
            {
                query = query.Where(i => i.IssueDate <= toDate.Value);
            }

            var totalCount = await query.CountAsync(ct);
            var pageIndex = Math.Max(1, page);
            var size = Math.Clamp(pageSize, 1, 100);

            var items = await query
                .OrderByDescending(i => i.IssueDate)
                .Skip((pageIndex - 1) * size)
                .Take(size)
                .Select(i => MapToDto(i))
                .ToListAsync(ct);

            var paged = new PagedResult<VendorPayableInvoiceDto>
            {
                Items = items,
                TotalCount = totalCount,
                PageIndex = pageIndex,
                PageSize = size
            };

            return Result<PagedResult<VendorPayableInvoiceDto>>.Success(paged);
        }

        public async Task<Result<VendorPayableInvoiceDto>> GetInvoiceByIdAsync(int id, int companyId, CancellationToken ct = default)
        {
            var invoice = await _dbContext.VendorPayableInvoices
                .Include(i => i.TripAssociations)
                .Include(i => i.PurchaseOrderMatches)
                .Include(i => i.PaymentApplications)
                .Include(i => i.CustomerNettings)
                .Include(i => i.SplitRecords)
                .AsNoTracking()
                .FirstOrDefaultAsync(i => i.Id == id && (companyId == 0 || i.CompanyId == companyId), ct);

            if (invoice == null)
            {
                return Result<VendorPayableInvoiceDto>.Failure($"No se encontró la factura CXP con ID {id}.");
            }

            return Result<VendorPayableInvoiceDto>.Success(MapToDto(invoice));
        }

        public async Task<Result<VendorPayableInvoiceDto>> CreateInvoiceAsync(
            int companyId,
            CreateVendorPayableInvoiceRequest request,
            string username,
            CancellationToken ct = default)
        {
            var policy = _policyProvider.GetPolicy<IVendorPayableMatchingPolicy>(companyId);

            if (policy.RequiresValidSatUuidForMatching(companyId))
            {
                if (string.IsNullOrWhiteSpace(request.UuidFiscal) || request.UuidFiscal.Trim().Length < 32)
                {
                    return Result<VendorPayableInvoiceDto>.Failure("La política corporativa exige un Folio Fiscal SAT (UUID) válido para registrar la factura de proveedor.");
                }
            }

            if (request.IsWithoutXml && !policy.AllowExpenseWithoutXml(companyId, request.ExpenseConceptName))
            {
                return Result<VendorPayableInvoiceDto>.Failure($"La empresa no autoriza registrar el concepto '{request.ExpenseConceptName}' sin comprobante XML fiscal.");
            }

            var exists = await _dbContext.VendorPayableInvoices
                .AnyAsync(i => i.CompanyId == companyId &&
                               i.VendorRfc == request.VendorRfc &&
                               i.InvoiceFolio == request.InvoiceFolio &&
                               !i.IsDeleted, ct);

            if (exists)
            {
                return Result<VendorPayableInvoiceDto>.Failure($"Ya existe una factura registrada para el proveedor con RFC '{request.VendorRfc}' y folio '{request.InvoiceFolio}'.");
            }

            var invoice = new VendorPayableInvoice
            {
                CompanyId = companyId,
                BeneficiaryId = request.BeneficiaryId,
                VendorRfc = request.VendorRfc.Trim().ToUpperInvariant(),
                VendorName = request.VendorName.Trim(),
                InvoiceSeries = request.InvoiceSeries?.Trim() ?? string.Empty,
                InvoiceFolio = request.InvoiceFolio.Trim(),
                UuidFiscal = request.UuidFiscal?.Trim().ToUpperInvariant(),
                IssueDate = request.IssueDate,
                DueDate = request.DueDate,
                ReceptionDate = DateTime.UtcNow,
                Currency = request.Currency ?? "MXN",
                ExchangeRate = request.ExchangeRate > 0 ? request.ExchangeRate : 1.0m,
                Subtotal = request.Subtotal,
                TaxIva = request.TaxIva,
                TaxRetIva = request.TaxRetIva,
                TaxRetIsr = request.TaxRetIsr,
                TotalAmount = request.TotalAmount,
                CurrentBalance = request.TotalAmount,
                PaidAmount = 0m,
                Status = "REGISTERED",
                ExpenseConceptId = request.ExpenseConceptId,
                ExpenseConceptName = request.ExpenseConceptName,
                HasXml = request.HasXml,
                HasPdf = request.HasPdf,
                IsWithoutXml = request.IsWithoutXml,
                IsConsignment = request.IsConsignment,
                IsLeasing = request.IsLeasing,
                IsExternalMaintenance = request.IsExternalMaintenance,
                PaymentMethodSat = request.PaymentMethodSat,
                PaymentFormSat = request.PaymentFormSat,
                Notes = request.Notes,
                CreatedBy = username,
                CreatedAtUtc = DateTime.UtcNow
            };

            _dbContext.VendorPayableInvoices.Add(invoice);
            await _dbContext.SaveChangesAsync(ct);

            return Result<VendorPayableInvoiceDto>.Success(MapToDto(invoice));
        }

        public async Task<Result<VendorPayableInvoiceDto>> ValidateInvoiceAsync(
            int companyId,
            ValidateVendorInvoiceRequest request,
            string username,
            CancellationToken ct = default)
        {
            var invoice = await _dbContext.VendorPayableInvoices
                .FirstOrDefaultAsync(i => i.Id == request.InvoiceId && (companyId == 0 || i.CompanyId == companyId), ct);

            if (invoice == null)
            {
                return Result<VendorPayableInvoiceDto>.Failure($"Factura con ID {request.InvoiceId} no encontrada.");
            }

            invoice.Status = request.IsApproved ? "AUTHORIZED" : "REJECTED";
            invoice.ApprovalDate = request.IsApproved ? DateTime.UtcNow : null;
            invoice.AuthorizedBy = username;
            invoice.ApprovalNotes = request.ApprovalNotes;
            invoice.UpdatedAtUtc = DateTime.UtcNow;
            invoice.UpdatedBy = username;

            await _dbContext.SaveChangesAsync(ct);
            return Result<VendorPayableInvoiceDto>.Success(MapToDto(invoice));
        }

        private static VendorPayableInvoiceDto MapToDto(VendorPayableInvoice i) =>
            new(
                i.Id,
                i.CompanyId,
                i.BeneficiaryId,
                i.VendorRfc,
                i.VendorName,
                i.InvoiceSeries,
                i.InvoiceFolio,
                i.UuidFiscal,
                i.IssueDate,
                i.DueDate,
                i.ReceptionDate,
                i.ApprovalDate,
                i.PaymentDate,
                i.Currency,
                i.ExchangeRate,
                i.Subtotal,
                i.TaxIva,
                i.TaxRetIva,
                i.TaxRetIsr,
                i.TotalAmount,
                i.CurrentBalance,
                i.PaidAmount,
                i.Status,
                i.ExpenseConceptId,
                i.ExpenseConceptName,
                i.HasXml,
                i.HasPdf,
                i.XmlStoragePath,
                i.PdfStoragePath,
                i.IsWithoutXml,
                i.IsConsignment,
                i.IsLeasing,
                i.IsExternalMaintenance,
                i.PaymentMethodSat,
                i.PaymentFormSat,
                i.Notes,
                i.ApprovalNotes,
                i.AuthorizedBy,
                i.TripAssociations?.Count ?? 0,
                i.PurchaseOrderMatches?.Count ?? 0
            );
    }
}
