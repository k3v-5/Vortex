using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class ThirdPartyCarrierService : IThirdPartyCarrierService
{
    private readonly VortexDbContext _context;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly ITenantContext _tenantContext;
    private readonly ILogger<ThirdPartyCarrierService> _logger;

    public ThirdPartyCarrierService(
        VortexDbContext context,
        ITenantPolicyProvider policyProvider,
        ITenantContext tenantContext,
        ILogger<ThirdPartyCarrierService> logger)
    {
        _context = context;
        _policyProvider = policyProvider;
        _tenantContext = tenantContext;
        _logger = logger;
    }

    private int CurrentCompanyId => _tenantContext.CurrentCompanyId != 0 ? _tenantContext.CurrentCompanyId : 1;

    private IThirdPartyCarrierPolicy Policy =>
        _policyProvider.GetPolicy<IThirdPartyCarrierPolicy>(CurrentCompanyId);

    public async Task<Result<PagedResult<ThirdPartyCarrierDto>>> GetCarriersAsync(
        int page, int pageSize, string? searchTerm = null, CancellationToken ct = default)
    {
        try
        {
            var query = _context.ThirdPartyCarriers.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var term = searchTerm.Trim().ToLower();
                query = query.Where(c =>
                    c.Code.ToLower().Contains(term) ||
                    c.BusinessName.ToLower().Contains(term) ||
                    c.CommercialName.ToLower().Contains(term) ||
                    c.TaxIdRfc.ToLower().Contains(term) ||
                    c.City.ToLower().Contains(term));
            }

            int total = await query.CountAsync(ct);
            var items = await query
                .OrderByDescending(c => c.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(c => MapToDto(c))
                .ToListAsync(ct);

            return Result<PagedResult<ThirdPartyCarrierDto>>.Success(
                new PagedResult<ThirdPartyCarrierDto>(items, total, page, pageSize));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar directorio de transportistas permisionarios.");
            return Result<PagedResult<ThirdPartyCarrierDto>>.Failure($"Error al consultar permisionarios: {ex.Message}");
        }
    }

    public async Task<Result<ThirdPartyCarrierDto>> GetCarrierByIdAsync(int id, CancellationToken ct = default)
    {
        try
        {
            var carrier = await _context.ThirdPartyCarriers.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id, ct);
            if (carrier == null)
                return Result<ThirdPartyCarrierDto>.Failure("Transportista permisionario no encontrado.");

            return Result<ThirdPartyCarrierDto>.Success(MapToDto(carrier));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar permisionario {Id}.", id);
            return Result<ThirdPartyCarrierDto>.Failure($"Error interno: {ex.Message}");
        }
    }

    public async Task<Result<ThirdPartyCarrierDto>> CreateCarrierAsync(CreateThirdPartyCarrierDto dto, CancellationToken ct = default)
    {
        try
        {
            var rfcUpper = dto.TaxIdRfc.Trim().ToUpperInvariant();
            var codeUpper = dto.Code.Trim().ToUpperInvariant();

            bool exists = await _context.ThirdPartyCarriers
                .AnyAsync(c => c.TaxIdRfc == rfcUpper || c.Code == codeUpper, ct);

            if (exists)
                return Result<ThirdPartyCarrierDto>.Failure($"Ya existe un transportista registrado con el RFC '{rfcUpper}' o código '{codeUpper}'.");

            var carrier = new ThirdPartyCarrier
            {
                CompanyId = CurrentCompanyId,
                Code = codeUpper,
                BusinessName = dto.BusinessName.Trim(),
                CommercialName = string.IsNullOrWhiteSpace(dto.CommercialName) ? dto.BusinessName.Trim() : dto.CommercialName.Trim(),
                TaxIdRfc = rfcUpper,
                FiscalRegime = dto.FiscalRegime,
                PostalCode = dto.PostalCode.Trim(),
                StreetAddress = dto.StreetAddress.Trim(),
                Neighborhood = dto.Neighborhood.Trim(),
                City = dto.City.Trim(),
                State = dto.State.Trim(),
                ContactPhone = dto.ContactPhone.Trim(),
                ContactEmail = dto.ContactEmail.Trim(),
                CarrierType = dto.CarrierType,
                SctPermitType = dto.SctPermitType,
                SctPermitNumber = dto.SctPermitNumber.Trim(),
                CommissionPercentage = dto.CommissionPercentage,
                RequiresCtpatCertification = dto.RequiresCtpatCertification || Policy.RequiresCtpatCertification(),
                IsForeignCarrier = dto.IsForeignCarrier,
                Status = "Activo",
                Notes = dto.Notes
            };

            _context.ThirdPartyCarriers.Add(carrier);
            await _context.SaveChangesAsync(ct);

            return Result<ThirdPartyCarrierDto>.Success(MapToDto(carrier));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear transportista permisionario.");
            return Result<ThirdPartyCarrierDto>.Failure($"Error al registrar transportista: {ex.Message}");
        }
    }

    public async Task<Result<ThirdPartyCarrierDashboardSummaryDto>> GetDashboardSummaryAsync(CancellationToken ct = default)
    {
        try
        {
            int totalCarriers = await _context.ThirdPartyCarriers.CountAsync(c => c.Status == "Activo", ct);
            int availableEquip = await _context.CarrierAssignedEquipments.CountAsync(e => e.Status == "Disponible", ct);
            int activeTrips = await _context.SubcontractedTripAssignments.CountAsync(a => a.Status == "Asignado" || a.Status == "EnRuta", ct);
            int pendingSettlements = await _context.CarrierFreightSettlements.CountAsync(s => s.Status == "Borrador" || s.Status == "Autorizado", ct);

            decimal totalSettled = await _context.CarrierFreightSettlements
                .Where(s => s.Status == "Pagado" || s.Status == "Autorizado")
                .SumAsync(s => s.NetPayableAmount, ct);

            decimal totalIvaWithheld = await _context.CarrierFreightSettlements
                .Where(s => s.Status == "Pagado" || s.Status == "Autorizado")
                .SumAsync(s => s.IvaWithholdingAmount, ct);

            int reconciledInvoices = await _context.CarrierInvoiceReconciliations.CountAsync(r => r.ReconciliationStatus == "Conciliado", ct);

            return Result<ThirdPartyCarrierDashboardSummaryDto>.Success(new ThirdPartyCarrierDashboardSummaryDto(
                totalCarriers,
                availableEquip,
                activeTrips,
                pendingSettlements,
                totalSettled,
                totalIvaWithheld,
                reconciledInvoices,
                100
            ));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al calcular métricas de dashboard de permisionarios.");
            return Result<ThirdPartyCarrierDashboardSummaryDto>.Failure($"Error interno: {ex.Message}");
        }
    }

    private static ThirdPartyCarrierDto MapToDto(ThirdPartyCarrier c) => new(
        c.Id,
        c.CompanyId,
        c.Code,
        c.BusinessName,
        c.CommercialName,
        c.TaxIdRfc,
        c.FiscalRegime,
        c.PostalCode,
        c.StreetAddress,
        c.Neighborhood,
        c.City,
        c.State,
        c.ContactPhone,
        c.ContactEmail,
        c.CarrierType,
        c.SctPermitType,
        c.SctPermitNumber,
        c.CommissionPercentage,
        c.RequiresCtpatCertification,
        c.IsForeignCarrier,
        c.Status,
        c.Notes,
        c.CreatedAtUtc
    );
}
