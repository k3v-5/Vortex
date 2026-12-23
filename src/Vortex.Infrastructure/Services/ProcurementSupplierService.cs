using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Features.Procurement.DTOs;
using Vortex.Application.Features.Procurement.Services;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class ProcurementSupplierService : IProcurementSupplierService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly ILogger<ProcurementSupplierService> _logger;

    public ProcurementSupplierService(
        VortexDbContext dbContext,
        ITenantPolicyProvider policyProvider,
        ILogger<ProcurementSupplierService> logger)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        _policyProvider = policyProvider ?? throw new ArgumentNullException(nameof(policyProvider));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<Result<ProcurementSummaryDto>> GetSummaryAsync(int companyId, CancellationToken ct = default)
    {
        try
        {
            var activePriceLists = await _dbContext.SupplierPriceLists
                .AsNoTracking()
                .CountAsync(p => p.CompanyId == companyId && p.Status == "ACTIVO" && !p.IsDeleted, ct);

            var totalSupplyItems = await _dbContext.OperationalSupplyItems
                .AsNoTracking()
                .CountAsync(s => s.CompanyId == companyId && !s.IsDeleted, ct);

            var pendingRequisitions = await _dbContext.SupplyRequisitions
                .AsNoTracking()
                .CountAsync(r => r.CompanyId == companyId && r.Status == "SOLICITADA" && !r.IsDeleted, ct);

            var urgentRequisitions = await _dbContext.SupplyRequisitions
                .AsNoTracking()
                .CountAsync(r => r.CompanyId == companyId && (r.Priority == "URGENTE" || r.Priority == "EMERGENCIA_EN_RUTA") && r.Status != "SURTIDA" && !r.IsDeleted, ct);

            var now = DateTime.UtcNow;
            var startOfMonth = new DateTime(now.Year, now.Month, 1);

            var directReceipts = await _dbContext.DirectWarehouseReceipts
                .AsNoTracking()
                .Where(d => d.CompanyId == companyId && d.ReceiptDate >= startOfMonth && !d.IsDeleted)
                .ToListAsync(ct);

            var pendingInvoices = await _dbContext.SupplierInvoiceMatchRecords
                .AsNoTracking()
                .Where(i => i.CompanyId == companyId && i.TreasuryPaymentStatus != "PAGADO" && !i.IsDeleted)
                .ToListAsync(ct);

            var summary = new ProcurementSummaryDto(
                ActivePriceListsCount: activePriceLists,
                TotalSupplyItemsCount: totalSupplyItems,
                PendingRequisitionsCount: pendingRequisitions,
                UrgentRequisitionsCount: urgentRequisitions,
                TotalDirectReceiptsMonth: directReceipts.Sum(d => d.TotalAmount),
                DirectReceiptsCountMonth: directReceipts.Count,
                PendingInvoicesToPayCount: pendingInvoices.Count,
                TotalInvoicesPendingPayment: pendingInvoices.Sum(i => i.Total)
            );

            return Result<ProcurementSummaryDto>.Success(summary);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener resumen de compras y proveedores para empresa {CompanyId}", companyId);
            return Result<ProcurementSummaryDto>.Failure($"Error al calcular resumen de compras: {ex.Message}");
        }
    }
}
