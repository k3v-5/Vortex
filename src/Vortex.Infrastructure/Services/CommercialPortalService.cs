using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.CommercialPortal.DTOs;
using Vortex.Application.Features.CommercialPortal.Services;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Vortex.Infrastructure.Services;

public partial class CommercialPortalService : ICommercialPortalService
{
    private readonly VortexDbContext _context;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly ILogger<CommercialPortalService> _logger;

    public CommercialPortalService(
        VortexDbContext context,
        ITenantPolicyProvider policyProvider,
        ILogger<CommercialPortalService> logger)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _policyProvider = policyProvider ?? throw new ArgumentNullException(nameof(policyProvider));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<Result<CommercialPortalSummaryKpisDto>> GetKpisAsync(int? companyId = null, CancellationToken ct = default)
    {
        try
        {
            var cid = companyId ?? 1;
            var accountsQuery = _context.B2bCommercialAccounts.AsNoTracking().Where(a => a.CompanyId == cid);
            var totalAccounts = await accountsQuery.CountAsync(ct);

            var portalUsersCount = await _context.B2bPortalUserAccesses.AsNoTracking().Where(u => u.CompanyId == cid && u.IsActive).CountAsync(ct);
            var evidencesCount = await _context.B2bDeliveryEvidences.AsNoTracking().Where(e => e.CompanyId == cid).CountAsync(ct);
            var openIncidentsCount = await _context.B2bCommercialIncidents.AsNoTracking().Where(i => i.CompanyId == cid && (i.Status == CommercialIncidentStatus.Open || i.Status == CommercialIncidentStatus.UnderReview)).CountAsync(ct);

            var statementQuery = _context.B2bCommercialStatementItems.AsNoTracking().Where(s => s.CompanyId == cid && s.Status != "PAGADO");
            var totalReceivables = await statementQuery.SumAsync(s => (decimal?)s.OutstandingBalance, ct) ?? 0m;
            var totalOverdue = await statementQuery.Where(s => s.DaysOverdue > 0).SumAsync(s => (decimal?)s.OutstandingBalance, ct) ?? 0m;
            var overdueAccountsCount = await statementQuery.Where(s => s.DaysOverdue > 0).Select(s => s.CommercialAccountId).Distinct().CountAsync(ct);

            var kpis = new CommercialPortalSummaryKpisDto(
                TotalActiveAccountsCount: totalAccounts,
                TotalPortalUsersCount: portalUsersCount,
                TotalEvidencesRegisteredCount: evidencesCount,
                OpenIncidentsCount: openIncidentsCount,
                TotalReceivablesBalance: totalReceivables,
                TotalOverdueBalance: totalOverdue,
                OverdueAccountsCount: overdueAccountsCount
            );

            return Result<CommercialPortalSummaryKpisDto>.Success(kpis);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al calcular KPIs del portal comercial B2B para empresa {CompanyId}", companyId);
            return Result<CommercialPortalSummaryKpisDto>.Failure($"Error al calcular KPIs: {ex.Message}");
        }
    }

    public Task<Result<List<B2bCommercialLookupItem>>> GetLookupsAsync(string category, int? companyId = null, CancellationToken ct = default)
    {
        var list = category.ToLowerInvariant() switch
        {
            "account-types" => new List<B2bCommercialLookupItem>
            {
                new() { Key = "Client", Label = "Cliente Comercial", Category = "account-types" },
                new() { Key = "Vendor", Label = "Proveedor / Tercero", Category = "account-types" },
                new() { Key = "Both", Label = "Cliente y Proveedor Mixto", Category = "account-types" }
            },
            "evidence-types" => new List<B2bCommercialLookupItem>
            {
                new() { Key = "SignedPod", Label = "Prueba de Entrega Firmada (POD)", Category = "evidence-types" },
                new() { Key = "ScaleTicket", Label = "Boleto de Báscula Certificado", Category = "evidence-types" },
                new() { Key = "DeliveryPhoto", Label = "Fotografía de Descarga y Sellos", Category = "evidence-types" },
                new() { Key = "CustomsClearance", Label = "DODA / Desaduanamiento Fiscal", Category = "evidence-types" },
                new() { Key = "VendorInvoiceXml", Label = "Factura XML y PDF de Proveedor", Category = "evidence-types" }
            },
            "incident-categories" => new List<B2bCommercialLookupItem>
            {
                new() { Key = "SERVICIO", Label = "Calidad de Servicio / Retraso", Category = "incident-categories" },
                new() { Key = "FACTURACION", Label = "Aclaración de Factura / Tarifa", Category = "incident-categories" },
                new() { Key = "DANO_MERCANCIA", Label = "Daño o Merma de Mercancía", Category = "incident-categories" },
                new() { Key = "DOCUMENTAL", Label = "Falta de Evidencia o Acuse", Category = "incident-categories" },
                new() { Key = "SEGURIDAD", Label = "Discrepancia en Sellos / Aduana", Category = "incident-categories" }
            },
            "contact-types" => new List<B2bCommercialLookupItem>
            {
                new() { Key = "TRAFICO", Label = "Coordinación de Tráfico y Citas", Category = "contact-types" },
                new() { Key = "COBRANZA", Label = "Tesorería y Pagos (CXP / CXC)", Category = "contact-types" },
                new() { Key = "FACTURACION", Label = "Ejecutivo de Facturación SAT", Category = "contact-types" },
                new() { Key = "COMERCIAL", Label = "Gerente de Cuenta / Ventas", Category = "contact-types" }
            },
            _ => new List<B2bCommercialLookupItem>()
        };

        return Task.FromResult(Result<List<B2bCommercialLookupItem>>.Success(list));
    }

    private static string ComputeSha256(string raw)
    {
        var bytes = Encoding.UTF8.GetBytes(raw);
                return Vortex.Common.Security.AuditDigestHelper.ComputeHexUpper(bytes);
    }
}
