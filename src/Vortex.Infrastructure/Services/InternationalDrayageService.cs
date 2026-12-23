using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Common.Results;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Application.Validators;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Vortex.Infrastructure.Services;

public partial class InternationalDrayageService : IInternationalDrayageService
{
    private readonly VortexDbContext _context;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly ITenantContext _tenantContext;
    private readonly IValidator<CreateDrayageTransferTripDto> _createTripValidator;
    private readonly IValidator<UpdateDrayageTransferTripStatusDto> _updateTripStatusValidator;
    private readonly IValidator<CreateInterchangeContractTirDto> _createTirValidator;
    private readonly IValidator<CreateCustomsPedimentoRegistrationDto> _createPedimentoValidator;
    private readonly IValidator<CreateCrossBorderBridgeTollRecordDto> _createBridgeTollValidator;
    private readonly IValidator<GenerateInternationalInvoiceDto> _generateInvoiceValidator;
    private readonly ILogger<InternationalDrayageService> _logger;

    public InternationalDrayageService(
        VortexDbContext context,
        ITenantPolicyProvider policyProvider,
        ITenantContext tenantContext,
        IValidator<CreateDrayageTransferTripDto> createTripValidator,
        IValidator<UpdateDrayageTransferTripStatusDto> updateTripStatusValidator,
        IValidator<CreateInterchangeContractTirDto> createTirValidator,
        IValidator<CreateCustomsPedimentoRegistrationDto> createPedimentoValidator,
        IValidator<CreateCrossBorderBridgeTollRecordDto> createBridgeTollValidator,
        IValidator<GenerateInternationalInvoiceDto> generateInvoiceValidator,
        ILogger<InternationalDrayageService> logger)
    {
        _context = context;
        _policyProvider = policyProvider;
        _tenantContext = tenantContext;
        _createTripValidator = createTripValidator;
        _updateTripStatusValidator = updateTripStatusValidator;
        _createTirValidator = createTirValidator;
        _createPedimentoValidator = createPedimentoValidator;
        _createBridgeTollValidator = createBridgeTollValidator;
        _generateInvoiceValidator = generateInvoiceValidator;
        _logger = logger;
    }

    private int GetCurrentCompanyId() => _tenantContext.CurrentCompanyId > 0 ? _tenantContext.CurrentCompanyId : 1;

    public async Task<Result<InternationalDrayageDashboardDto>> GetDashboardMetricsAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var companyId = GetCurrentCompanyId();

            var activeTrips = await _context.DrayageTransferTrips
                .CountAsync(t => t.CompanyId == companyId && t.TripStatus != "CRUCE_EXITOSO" && t.TripStatus != "CANCELADO", cancellationToken);

            var inBridgeOrCustoms = await _context.DrayageTransferTrips
                .CountAsync(t => t.CompanyId == companyId && (t.TripStatus == "EN_MODULO_ADUANAL" || t.TripStatus == "RECONOCIMIENTO_ROJO" || t.TripStatus == "DESADUANADO_VERDE"), cancellationToken);

            var todayUtc = DateTime.UtcNow.Date;
            var completedToday = await _context.DrayageTransferTrips
                .CountAsync(t => t.CompanyId == companyId && t.TripStatus == "CRUCE_EXITOSO" && t.TransferDateUtc >= todayUtc, cancellationToken);

            var pendingInterchanges = await _context.InterchangeContractTirs
                .CountAsync(i => i.CompanyId == companyId && i.InterchangeType == "RECEPCION" && i.DemurrageDaysIncurred == 0, cancellationToken);

            var validatedPedimentos = await _context.CustomsPedimentoRegistrations
                .CountAsync(p => p.CompanyId == companyId && p.ValidationStatus == "VALIDADO_SAT", cancellationToken);

            var totalTollsUsd = await _context.CrossBorderBridgeTollRecords
                .Where(b => b.CompanyId == companyId)
                .SumAsync(b => (decimal?)b.TollCostUsd, cancellationToken) ?? 0m;

            var invoicedUsd = await _context.InternationalFreightInvoices
                .Where(i => i.CompanyId == companyId)
                .SumAsync(i => (decimal?)i.TotalUsd, cancellationToken) ?? 0m;

            var demurrageUsd = await _context.InterchangeContractTirs
                .Where(i => i.CompanyId == companyId)
                .SumAsync(i => (decimal?)i.DemurrageTotalChargedUsd, cancellationToken) ?? 0m;

            var dto = new InternationalDrayageDashboardDto(
                activeTrips,
                inBridgeOrCustoms,
                completedToday,
                pendingInterchanges,
                validatedPedimentos,
                totalTollsUsd,
                invoicedUsd,
                demurrageUsd
            );

            return Result<InternationalDrayageDashboardDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error calculando métricas de dashboard transfer drayage");
            return Result<InternationalDrayageDashboardDto>.Failure($"Error al obtener métricas del dashboard: {ex.Message}");
        }
    }

    public async Task<PagedResult<DrayageTransferTripDto>> GetTransferTripsAsync(
        string? filter,
        string? status,
        string? transferType,
        int page = 1,
        int pageSize = 15,
        CancellationToken cancellationToken = default)
    {
        var companyId = GetCurrentCompanyId();
        var query = _context.DrayageTransferTrips
            .AsNoTracking()
            .Where(t => t.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(filter))
        {
            var f = filter.Trim().ToLower();
            query = query.Where(t =>
                t.Folio.ToLower().Contains(f) ||
                t.TrailerEconomicNumber.ToLower().Contains(f) ||
                t.CustomerName.ToLower().Contains(f) ||
                t.DriverFullName.ToLower().Contains(f) ||
                t.CustomsPort.ToLower().Contains(f));
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(t => t.TripStatus == status);
        }

        if (!string.IsNullOrWhiteSpace(transferType))
        {
            query = query.Where(t => t.TransferType == transferType);
        }

        var total = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderByDescending(t => t.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(t => new DrayageTransferTripDto(
                t.Id,
                t.CompanyId,
                t.Folio,
                t.TransferType,
                t.Requestor,
                t.TransferDateUtc,
                t.CargoType,
                t.TrailerId,
                t.TrailerEconomicNumber,
                t.TrailerLine,
                t.TractorId,
                t.TractorEconomicNumber,
                t.DriverId,
                t.DriverFullName,
                t.IsCompanyOwnedUnit,
                t.DrayageCarrierSupplierId,
                t.DrayageCarrierSupplierName,
                t.CustomerId,
                t.CustomerName,
                t.ServiceOrderId,
                t.OriginFacilityId,
                t.OriginFacilityName,
                t.DestinationFacilityId,
                t.DestinationFacilityName,
                t.CustomsBrokerId,
                t.CustomsBrokerName,
                t.CustomsBrokerPatent,
                t.CustomsPort,
                t.InternationalBridgeName,
                t.RateAmount,
                t.Currency,
                t.ExchangeRate,
                t.CrossBorderBridgeTollAmountUsd,
                t.TripStatus,
                t.IsFalseFreight,
                t.FalseFreightReason,
                t.DodaBarcodeSat,
                t.CbpAceManifestNumber,
                t.InBondNumber,
                t.Notes,
                t.CreatedAtUtc
            ))
            .ToListAsync(cancellationToken);

        return new PagedResult<DrayageTransferTripDto>(items, total, page, pageSize);
    }

    public async Task<Result<DrayageTransferTripDto>> GetTransferTripByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var companyId = GetCurrentCompanyId();
        var t = await _context.DrayageTransferTrips
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId, cancellationToken);

        if (t == null)
            return Result<DrayageTransferTripDto>.Failure($"No se encontró el viaje transfer {id}.");

        var dto = new DrayageTransferTripDto(
            t.Id,
            t.CompanyId,
            t.Folio,
            t.TransferType,
            t.Requestor,
            t.TransferDateUtc,
            t.CargoType,
            t.TrailerId,
            t.TrailerEconomicNumber,
            t.TrailerLine,
            t.TractorId,
            t.TractorEconomicNumber,
            t.DriverId,
            t.DriverFullName,
            t.IsCompanyOwnedUnit,
            t.DrayageCarrierSupplierId,
            t.DrayageCarrierSupplierName,
            t.CustomerId,
            t.CustomerName,
            t.ServiceOrderId,
            t.OriginFacilityId,
            t.OriginFacilityName,
            t.DestinationFacilityId,
            t.DestinationFacilityName,
            t.CustomsBrokerId,
            t.CustomsBrokerName,
            t.CustomsBrokerPatent,
            t.CustomsPort,
            t.InternationalBridgeName,
            t.RateAmount,
            t.Currency,
            t.ExchangeRate,
            t.CrossBorderBridgeTollAmountUsd,
            t.TripStatus,
            t.IsFalseFreight,
            t.FalseFreightReason,
            t.DodaBarcodeSat,
            t.CbpAceManifestNumber,
            t.InBondNumber,
            t.Notes,
            t.CreatedAtUtc
        );

        return Result<DrayageTransferTripDto>.Success(dto);
    }

}
