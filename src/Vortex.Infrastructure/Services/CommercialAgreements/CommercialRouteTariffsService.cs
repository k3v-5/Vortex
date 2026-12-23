using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Features.CommercialAgreementsPricing.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services.CommercialAgreements;

public sealed class CommercialRouteTariffsService
{
    private readonly VortexDbContext _dbContext;
    private readonly ILogger _logger;

    public CommercialRouteTariffsService(VortexDbContext dbContext, ILogger logger)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<Result<AgreementRouteTariffItemDto>> CreateAgreementRouteItemAsync(int companyId, CreateAgreementRouteTariffItemRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var agreement = await _dbContext.CommercialFreightAgreements
                .FirstOrDefaultAsync(a => a.CompanyId == companyId && a.Id == request.CommercialFreightAgreementId && !a.IsDeleted, cancellationToken);

            if (agreement == null)
                return Result<AgreementRouteTariffItemDto>.Failure("El convenio comercial especificado no existe.");

            var item = new AgreementRouteTariffItem
            {
                CompanyId = companyId,
                CommercialFreightAgreementId = request.CommercialFreightAgreementId,
                RouteCode = string.IsNullOrWhiteSpace(request.RouteCode) ? $"{request.OriginCity[..Math.Min(3, request.OriginCity.Length)].ToUpper()}-{request.DestinationCity[..Math.Min(3, request.DestinationCity.Length)].ToUpper()}" : request.RouteCode,
                OriginCity = request.OriginCity,
                OriginState = request.OriginState,
                DestinationCity = request.DestinationCity,
                DestinationState = request.DestinationState,
                DistanceKm = request.DistanceKm,
                VehicleType = request.VehicleType,
                AgreedBaseRate = request.AgreedBaseRate,
                RatePerKm = request.RatePerKm > 0 ? request.RatePerKm : (request.DistanceKm > 0 ? Math.Round(request.AgreedBaseRate / request.DistanceKm, 2) : 0m),
                EmptyKmRate = request.EmptyKmRate,
                LoadingHoursFree = request.LoadingHoursFree,
                UnloadingHoursFree = request.UnloadingHoursFree,
                DemurrageRatePerHour = request.DemurrageRatePerHour,
                IsActive = true,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "SYSTEM"
            };

            _dbContext.AgreementRouteTariffItems.Add(item);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return Result<AgreementRouteTariffItemDto>.Success(new AgreementRouteTariffItemDto(
                item.Id, item.CommercialFreightAgreementId, item.RouteCode, item.OriginCity, item.OriginState,
                item.DestinationCity, item.DestinationState, item.DistanceKm, item.VehicleType, item.AgreedBaseRate,
                item.RatePerKm, item.EmptyKmRate, item.LoadingHoursFree, item.UnloadingHoursFree, item.DemurrageRatePerHour, item.IsActive));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al agregar ruta al convenio {AgreementId}", request.CommercialFreightAgreementId);
            return Result<AgreementRouteTariffItemDto>.Failure("Error al agregar ruta.");
        }
    }

    public async Task<Result<bool>> ProcessAgreementApprovalAsync(int companyId, ProcessAgreementApprovalRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var agreement = await _dbContext.CommercialFreightAgreements
                .FirstOrDefaultAsync(a => a.CompanyId == companyId && a.Id == request.CommercialFreightAgreementId && !a.IsDeleted, cancellationToken);

            if (agreement == null)
                return Result<bool>.Failure("Convenio comercial no encontrado.");

            _dbContext.PricingAgreementApprovalLogs.Add(new PricingAgreementApprovalLog
            {
                CompanyId = companyId,
                CommercialFreightAgreementId = request.CommercialFreightAgreementId,
                ApprovalLevel = request.ApprovalLevel,
                ApproverUser = request.ApproverUser,
                Decision = request.Decision,
                DecisionNotes = request.DecisionNotes,
                DecidedAtUtc = DateTime.UtcNow,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = request.ApproverUser
            });

            if (request.Decision == "APROBADO")
            {
                agreement.Status = "AUTORIZADO";
                agreement.ApprovedBy = request.ApproverUser;
                agreement.ApprovedAtUtc = DateTime.UtcNow;
            }
            else if (request.Decision == "RECHAZADO")
            {
                agreement.Status = "SUSPENDIDO";
                agreement.SuspensionReason = request.DecisionNotes;
            }

            await _dbContext.SaveChangesAsync(cancellationToken);
            return Result<bool>.Success(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al procesar aprobación de convenio {AgreementId}", request.CommercialFreightAgreementId);
            return Result<bool>.Failure("Error al procesar aprobación.");
        }
    }
}
