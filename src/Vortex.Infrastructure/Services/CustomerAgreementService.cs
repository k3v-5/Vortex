using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Common.Results;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class CustomerAgreementService : ICustomerAgreementService
{
    private readonly VortexDbContext _context;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly ITenantContext _tenantContext;
    private readonly ILogger<CustomerAgreementService> _logger;

    private readonly IValidator<CreateCustomerCommercialAgreementDto> _createAgreementValidator;
    private readonly IValidator<AuthorizeCustomerCommercialAgreementDto> _authorizeAgreementValidator;
    private readonly IValidator<CreateAgreementRouteTariffDto> _createRouteTariffValidator;
    private readonly IValidator<CreatePartnerCarrierAgreementDto> _createPartnerValidator;
    private readonly IValidator<CreateDifferentialRateTariffDto> _createDifferentialValidator;
    private readonly IValidator<CreateB1FreightSettlementDto> _createSettlementValidator;
    private readonly IValidator<AuthorizeB1SettlementDto> _authorizeSettlementValidator;

    public CustomerAgreementService(
        VortexDbContext context,
        ITenantPolicyProvider policyProvider,
        ITenantContext tenantContext,
        ILogger<CustomerAgreementService> logger,
        IValidator<CreateCustomerCommercialAgreementDto> createAgreementValidator,
        IValidator<AuthorizeCustomerCommercialAgreementDto> authorizeAgreementValidator,
        IValidator<CreateAgreementRouteTariffDto> createRouteTariffValidator,
        IValidator<CreatePartnerCarrierAgreementDto> createPartnerValidator,
        IValidator<CreateDifferentialRateTariffDto> createDifferentialValidator,
        IValidator<CreateB1FreightSettlementDto> createSettlementValidator,
        IValidator<AuthorizeB1SettlementDto> authorizeSettlementValidator)
    {
        _context = context;
        _policyProvider = policyProvider;
        _tenantContext = tenantContext;
        _logger = logger;
        _createAgreementValidator = createAgreementValidator;
        _authorizeAgreementValidator = authorizeAgreementValidator;
        _createRouteTariffValidator = createRouteTariffValidator;
        _createPartnerValidator = createPartnerValidator;
        _createDifferentialValidator = createDifferentialValidator;
        _createSettlementValidator = createSettlementValidator;
        _authorizeSettlementValidator = authorizeSettlementValidator;
    }

    private int CurrentCompanyId => _tenantContext.CurrentCompanyId != 0 ? _tenantContext.CurrentCompanyId : 1;
    private ICustomerAgreementPolicy Policy => _policyProvider.GetPolicy<ICustomerAgreementPolicy>(CurrentCompanyId);

    public async Task<Result<CustomerAgreementDashboardSummaryDto>> GetDashboardSummaryAsync(CancellationToken ct = default)
    {
        try
        {
            var agreements = await _context.CustomerCommercialAgreements
                .Where(a => a.CompanyId == CurrentCompanyId && !a.IsDeleted)
                .ToListAsync(ct);

            var totalAgreements = agreements.Count;
            var activeAgreements = agreements.Count(a => a.Status == "VIGENTE" || a.Status == "AUTORIZADO");
            var pendingApproval = agreements.Count(a => a.Status == "BORRADOR" || a.Status == "EN_REVISION");

            var totalRouteTariffs = await _context.AgreementRouteTariffs
                .Where(t => t.CompanyId == CurrentCompanyId && !t.IsDeleted && t.Status == "VIGENTE")
                .CountAsync(ct);

            var activePartners = await _context.PartnerCarrierAgreements
                .Where(p => p.CompanyId == CurrentCompanyId && !p.IsDeleted && p.Status == "ACTIVO")
                .CountAsync(ct);

            var settlements = await _context.B1FreightSettlements
                .Where(s => s.CompanyId == CurrentCompanyId && !s.IsDeleted && (s.PaymentStatus == "AUTORIZADO" || s.PaymentStatus == "PAGADO" || s.PaymentStatus == "CONCILIADO_CXP"))
                .ToListAsync(ct);

            var totalB1Settled = settlements.Sum(s => s.NetPayableMxn);

            var routes = await _context.AgreementRouteTariffs
                .Where(t => t.CompanyId == CurrentCompanyId && !t.IsDeleted && t.BaseFreightRate > 0)
                .ToListAsync(ct);

            decimal avgMargin = 0m;
            if (routes.Any())
            {
                var totalRev = routes.Sum(r => r.BaseFreightRate);
                var totalCost = routes.Sum(r => r.DirectOperatingCostMxn);
                if (totalRev > 0)
                {
                    avgMargin = Math.Round(((totalRev - totalCost) / totalRev) * 100m, 2);
                }
            }

            var summary = new CustomerAgreementDashboardSummaryDto(
                TotalAgreements: totalAgreements,
                ActiveAgreementsCount: activeAgreements,
                PendingApprovalCount: pendingApproval,
                TotalRouteTariffsCount: totalRouteTariffs,
                ActivePartnersB1Count: activePartners,
                TotalB1SettledMxn: totalB1Settled,
                AverageMarginPercent: avgMargin
            );

            return Result<CustomerAgreementDashboardSummaryDto>.Success(summary);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al calcular métricas de dashboard comercial para compañía {CompanyId}", CurrentCompanyId);
            return Result<CustomerAgreementDashboardSummaryDto>.Failure($"Error al obtener métricas de dashboard: {ex.Message}");
        }
    }

    public async Task<Result<List<CustomerCommercialAgreementDto>>> GetAgreementsAsync(string? status = null, string? search = null, CancellationToken ct = default)
    {
        try
        {
            var query = _context.CustomerCommercialAgreements
                .Where(a => a.CompanyId == CurrentCompanyId && !a.IsDeleted);

            if (!string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(a => a.Status == status);
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.Trim().ToLower();
                query = query.Where(a => a.AgreementFolio.ToLower().Contains(s) || a.CustomerName.ToLower().Contains(s) || a.CustomerRfc.ToLower().Contains(s));
            }

            var list = await query.OrderByDescending(a => a.CreatedAtUtc).ToListAsync(ct);
            var dtos = new List<CustomerCommercialAgreementDto>();

            foreach (var a in list)
            {
                var tariffsCount = await _context.AgreementRouteTariffs
                    .CountAsync(t => t.CompanyId == CurrentCompanyId && t.AgreementId == a.Id && !t.IsDeleted, ct);

                dtos.Add(new CustomerCommercialAgreementDto(
                    Id: a.Id,
                    CompanyId: a.CompanyId,
                    AgreementFolio: a.AgreementFolio,
                    CustomerId: a.CustomerId,
                    CustomerName: a.CustomerName,
                    CustomerRfc: a.CustomerRfc,
                    EffectiveStartDate: a.EffectiveStartDate,
                    ExpirationDate: a.ExpirationDate,
                    Currency: a.Currency,
                    BillingCycleDays: a.BillingCycleDays,
                    CreditLimitMxn: a.CreditLimitMxn,
                    Status: a.Status,
                    AuthorizedBy: a.AuthorizedBy,
                    AuthorizedAtUtc: a.AuthorizedAtUtc,
                    ApprovalSealSha256: a.ApprovalSealSha256,
                    HasHazmatCargo: a.HasHazmatCargo,
                    RequiresRefrigeration: a.RequiresRefrigeration,
                    IsFullTruckload: a.IsFullTruckload,
                    Notes: a.Notes,
                    RouteTariffsCount: tariffsCount,
                    CreatedAtUtc: a.CreatedAtUtc
                ));
            }

            return Result<List<CustomerCommercialAgreementDto>>.Success(dtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar convenios comerciales");
            return Result<List<CustomerCommercialAgreementDto>>.Failure($"Error al listar convenios: {ex.Message}");
        }
    }

    public async Task<Result<CustomerCommercialAgreementDto>> GetAgreementByIdAsync(int id, CancellationToken ct = default)
    {
        try
        {
            var a = await _context.CustomerCommercialAgreements
                .FirstOrDefaultAsync(x => x.CompanyId == CurrentCompanyId && x.Id == id && !x.IsDeleted, ct);

            if (a == null)
                return Result<CustomerCommercialAgreementDto>.Failure($"Convenio comercial con ID {id} no encontrado.");

            var tariffsCount = await _context.AgreementRouteTariffs
                .CountAsync(t => t.CompanyId == CurrentCompanyId && t.AgreementId == a.Id && !t.IsDeleted, ct);

            var dto = new CustomerCommercialAgreementDto(
                Id: a.Id,
                CompanyId: a.CompanyId,
                AgreementFolio: a.AgreementFolio,
                CustomerId: a.CustomerId,
                CustomerName: a.CustomerName,
                CustomerRfc: a.CustomerRfc,
                EffectiveStartDate: a.EffectiveStartDate,
                ExpirationDate: a.ExpirationDate,
                Currency: a.Currency,
                BillingCycleDays: a.BillingCycleDays,
                CreditLimitMxn: a.CreditLimitMxn,
                Status: a.Status,
                AuthorizedBy: a.AuthorizedBy,
                AuthorizedAtUtc: a.AuthorizedAtUtc,
                ApprovalSealSha256: a.ApprovalSealSha256,
                HasHazmatCargo: a.HasHazmatCargo,
                RequiresRefrigeration: a.RequiresRefrigeration,
                IsFullTruckload: a.IsFullTruckload,
                Notes: a.Notes,
                RouteTariffsCount: tariffsCount,
                CreatedAtUtc: a.CreatedAtUtc
            );

            return Result<CustomerCommercialAgreementDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar convenio comercial por ID {Id}", id);
            return Result<CustomerCommercialAgreementDto>.Failure($"Error al consultar convenio: {ex.Message}");
        }
    }

    public async Task<Result<CustomerCommercialAgreementDto>> CreateAgreementAsync(CreateCustomerCommercialAgreementDto dto, string username, CancellationToken ct = default)
    {
        var valResult = await _createAgreementValidator.ValidateAsync(dto, ct);
        if (!valResult.IsValid)
        {
            return Result<CustomerCommercialAgreementDto>.Failure(string.Join("; ", valResult.Errors.Select(e => e.ErrorMessage)));
        }

        try
        {
            var count = await _context.CustomerCommercialAgreements.CountAsync(a => a.CompanyId == CurrentCompanyId, ct);
            var folio = $"CONV-VTA-{DateTime.UtcNow:yyyy}-{(count + 1):D4}";

            var entity = new CustomerCommercialAgreement
            {
                CompanyId = CurrentCompanyId,
                AgreementFolio = folio,
                CustomerId = dto.CustomerId,
                CustomerName = dto.CustomerName.Trim(),
                CustomerRfc = dto.CustomerRfc.Trim().ToUpperInvariant(),
                EffectiveStartDate = dto.EffectiveStartDate,
                ExpirationDate = dto.ExpirationDate,
                Currency = dto.Currency,
                BillingCycleDays = dto.BillingCycleDays,
                CreditLimitMxn = dto.CreditLimitMxn,
                Status = "BORRADOR",
                HasHazmatCargo = dto.HasHazmatCargo,
                RequiresRefrigeration = dto.RequiresRefrigeration,
                IsFullTruckload = dto.IsFullTruckload,
                Notes = dto.Notes?.Trim() ?? string.Empty,
                CreatedBy = username,
                CreatedAtUtc = DateTime.UtcNow
            };

            _context.CustomerCommercialAgreements.Add(entity);
            await _context.SaveChangesAsync(ct);

            _context.AgreementAuditEntries.Add(new AgreementAuditEntry
            {
                CompanyId = CurrentCompanyId,
                AgreementId = entity.Id,
                ActionType = "CREACION",
                PreviousStatus = "N/A",
                NewStatus = entity.Status,
                PerformedBy = username,
                TimestampUtc = DateTime.UtcNow,
                Comments = $"Alta de convenio {folio} para cliente {entity.CustomerName}."
            });
            await _context.SaveChangesAsync(ct);

            return await GetAgreementByIdAsync(entity.Id, ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear convenio comercial para compañía {CompanyId}", CurrentCompanyId);
            return Result<CustomerCommercialAgreementDto>.Failure($"Error al crear convenio comercial: {ex.Message}");
        }
    }

    public async Task<Result<CustomerCommercialAgreementDto>> AuthorizeAgreementAsync(AuthorizeCustomerCommercialAgreementDto dto, CancellationToken ct = default)
    {
        var valResult = await _authorizeAgreementValidator.ValidateAsync(dto, ct);
        if (!valResult.IsValid)
        {
            return Result<CustomerCommercialAgreementDto>.Failure(string.Join("; ", valResult.Errors.Select(e => e.ErrorMessage)));
        }

        try
        {
            var agreement = await _context.CustomerCommercialAgreements
                .FirstOrDefaultAsync(a => a.CompanyId == CurrentCompanyId && a.Id == dto.AgreementId && !a.IsDeleted, ct);

            if (agreement == null)
                return Result<CustomerCommercialAgreementDto>.Failure($"Convenio comercial {dto.AgreementId} no encontrado.");

            if (agreement.Status == "VIGENTE" || agreement.Status == "AUTORIZADO")
                return Result<CustomerCommercialAgreementDto>.Failure($"El convenio ya se encuentra en estatus {agreement.Status}.");

            var tariffs = await _context.AgreementRouteTariffs
                .Where(t => t.CompanyId == CurrentCompanyId && t.AgreementId == agreement.Id && !t.IsDeleted)
                .ToListAsync(ct);

            if (!tariffs.Any())
            {
                return Result<CustomerCommercialAgreementDto>.Failure("No se puede autorizar un convenio sin al menos una tarifa de ruta registrada.");
            }

            foreach (var t in tariffs)
            {
                var (isValid, margin, msg) = Policy.ValidateTariffMargin(t.BaseFreightRate, t.DirectOperatingCostMxn);
                if (!isValid)
                {
                    return Result<CustomerCommercialAgreementDto>.Failure($"No se puede autorizar: Ruta {t.RouteCode} viola política tenant: {msg}");
                }
            }

            var seal = Policy.GenerateApprovalSeal(CurrentCompanyId, agreement.AgreementFolio, tariffs.Sum(x => x.BaseFreightRate), dto.AuthorizerUsername);
            var prevStatus = agreement.Status;

            agreement.Status = "VIGENTE";
            agreement.AuthorizedBy = dto.AuthorizerUsername;
            agreement.AuthorizedAtUtc = DateTime.UtcNow;
            agreement.ApprovalSealSha256 = seal;
            agreement.UpdatedBy = dto.AuthorizerUsername;
            agreement.UpdatedAtUtc = DateTime.UtcNow;

            _context.AgreementAuditEntries.Add(new AgreementAuditEntry
            {
                CompanyId = CurrentCompanyId,
                AgreementId = agreement.Id,
                ActionType = "AUTORIZACION_CONVENIO",
                PreviousStatus = prevStatus,
                NewStatus = "VIGENTE",
                PerformedBy = dto.AuthorizerUsername,
                TimestampUtc = DateTime.UtcNow,
                DigitalSealSha256 = seal,
                Comments = $"Convenio autorizado. Notas: {dto.ApprovalNotes}. Folio: {seal}."
            });

            await _context.SaveChangesAsync(ct);
            return await GetAgreementByIdAsync(agreement.Id, ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al autorizar convenio {AgreementId}", dto.AgreementId);
            return Result<CustomerCommercialAgreementDto>.Failure($"Error al autorizar convenio: {ex.Message}");
        }
    }
}
