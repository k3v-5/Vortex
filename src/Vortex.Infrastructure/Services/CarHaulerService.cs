using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Common.Integrations;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Application.Tenancy;

namespace Vortex.Infrastructure.Services
{
    public partial class CarHaulerService : ICarHaulerService
    {
        private readonly VortexDbContext _context;
        private readonly ITenantPolicyProvider _policyProvider;
        private readonly IValidator<CreateCarHaulerCarrierRequest> _createCarrierValidator;
        private readonly IValidator<CreateVehicleVinMasterRequest> _createVinValidator;
        private readonly IValidator<UpdateVinDealershipDestinationRequest> _updateVinDestinationValidator;
        private readonly IValidator<BatchUpdateVinDealershipRequest> _batchUpdateVinValidator;
        private readonly IValidator<CreateCarHaulerLoadingAssignmentRequest> _createAssignmentValidator;
        private readonly IValidator<StowVinInCarrierRequest> _stowVinValidator;
        private readonly IValidator<UnstowVinFromCarrierRequest> _unstowVinValidator;
        private readonly IValidator<CreateAiagDamageClaimRequest> _createDamageClaimValidator;
        private readonly IValidator<ApproveDamageClaimQualityRequest> _approveQualityValidator;
        private readonly IValidator<AssessDriverDamageLiabilityRequest> _assessLiabilityValidator;
        private readonly IValidator<CreateVinDeliveryPreManifestRequest> _createPreManifestValidator;
        private readonly IValidator<CompleteVinDeliveryRequest> _completeDeliveryValidator;
        private readonly IEdiIntegrationClient? _ediClient;

        private static readonly Dictionary<string, string> AiagPartDescriptions = new()
        {
            { "01", "Defensa Delantera / Front Bumper" },
            { "02", "Cofre / Hood" },
            { "03", "Parrilla / Grille" },
            { "11", "Faro Delantero Izq / Left Headlight" },
            { "12", "Faro Delantero Der / Right Headlight" },
            { "15", "Puerta Delantera Izquierda / Left Front Door" },
            { "16", "Puerta Trasera Izquierda / Left Rear Door" },
            { "17", "Puerta Delantera Derecha / Right Front Door" },
            { "18", "Puerta Trasera Derecha / Right Rear Door" },
            { "21", "Salpicadera Delantera Izq / Left Front Fender" },
            { "22", "Salpicadera Delantera Der / Right Front Fender" },
            { "24", "Facia Delantera / Front Fascia" },
            { "25", "Facia Trasera / Rear Fascia" },
            { "31", "Toldo / Techo / Roof" },
            { "32", "Quemacocos / Sunroof" },
            { "41", "Parabrisas Delantero / Windshield" },
            { "42", "Medallón Trasero / Rear Glass" },
            { "50", "Cajuela / Puerta Trasera / Trunk Lid" },
            { "61", "Rueda / Rin Delantero Izq / Left Front Wheel" },
            { "62", "Rueda / Rin Delantero Der / Right Front Wheel" },
            { "71", "Espejo Lateral Izquierdo / Left Mirror" },
            { "72", "Espejo Lateral Derecho / Right Mirror" }
        };

        private static readonly Dictionary<string, string> AiagDamageTypeDescriptions = new()
        {
            { "01", "Abolladura s/pintura dañada / Dent" },
            { "02", "Abolladura c/pintura dañada / Dent with paint damage" },
            { "03", "Raspadura superficial / Scuff" },
            { "04", "Rayón profundo / Scratch" },
            { "05", "Despostilladura / Chip" },
            { "11", "Cristal roto o estrellado / Broken glass" },
            { "12", "Desalineación de moldura / Misaligned panel" },
            { "13", "Rotura o perforación de plástico / Cracked plastic" },
            { "14", "Raspadura profunda por rampa / Deep gouge" },
            { "21", "Mancha o contaminación química / Chemical stain" },
            { "22", "Impacto / Descuadre estructural / Structural impact" }
        };

        private static readonly Dictionary<string, string> AiagSeverityDescriptions = new()
        {
            { "01", "Severidad 1: Menor a 1 pulgada (< 2.5 cm)" },
            { "02", "Severidad 2: 1 a 3 pulgadas (2.5 - 7.5 cm)" },
            { "03", "Severidad 3: > 3 a 6 pulgadas (7.5 - 15 cm)" },
            { "04", "Severidad 4: Mayor a 6 pulgadas (> 15 cm)" },
            { "05", "Severidad 5: Pieza rota / Pérdida de componente" }
        };

        private static readonly Dictionary<string, string> AiagSideDescriptions = new()
        {
            { "01", "Frontal / Frente" },
            { "02", "Izquierdo / Costado Conductor" },
            { "03", "Derecho / Costado Pasajero" },
            { "04", "Trasero / Posterior" },
            { "05", "Superior / Toldo / Techo" },
            { "06", "Inferior / Chasis" }
        };

        public CarHaulerService(
            VortexDbContext context,
            ITenantPolicyProvider policyProvider,
            IValidator<CreateCarHaulerCarrierRequest> createCarrierValidator,
            IValidator<CreateVehicleVinMasterRequest> createVinValidator,
            IValidator<UpdateVinDealershipDestinationRequest> updateVinDestinationValidator,
            IValidator<BatchUpdateVinDealershipRequest> batchUpdateVinValidator,
            IValidator<CreateCarHaulerLoadingAssignmentRequest> createAssignmentValidator,
            IValidator<StowVinInCarrierRequest> stowVinValidator,
            IValidator<UnstowVinFromCarrierRequest> unstowVinValidator,
            IValidator<CreateAiagDamageClaimRequest> createDamageClaimValidator,
            IValidator<ApproveDamageClaimQualityRequest> approveQualityValidator,
            IValidator<AssessDriverDamageLiabilityRequest> assessLiabilityValidator,
            IValidator<CreateVinDeliveryPreManifestRequest> createPreManifestValidator,
            IValidator<CompleteVinDeliveryRequest> completeDeliveryValidator,
            IEdiIntegrationClient? ediClient = null)
        {
            _context = context;
            _ediClient = ediClient;
            _policyProvider = policyProvider;
            _createCarrierValidator = createCarrierValidator;
            _createVinValidator = createVinValidator;
            _updateVinDestinationValidator = updateVinDestinationValidator;
            _batchUpdateVinValidator = batchUpdateVinValidator;
            _createAssignmentValidator = createAssignmentValidator;
            _stowVinValidator = stowVinValidator;
            _unstowVinValidator = unstowVinValidator;
            _createDamageClaimValidator = createDamageClaimValidator;
            _approveQualityValidator = approveQualityValidator;
            _assessLiabilityValidator = assessLiabilityValidator;
            _createPreManifestValidator = createPreManifestValidator;
            _completeDeliveryValidator = completeDeliveryValidator;
        }

        public async Task<Result<CarHaulerCarrierDto>> CreateCarrierAsync(CreateCarHaulerCarrierRequest request, CancellationToken ct = default)
        {
            var valResult = await _createCarrierValidator.ValidateAsync(request, ct);
            if (!valResult.IsValid)
            {
                return Result<CarHaulerCarrierDto>.Failure(string.Join(" | ", valResult.Errors.Select(e => e.ErrorMessage)));
            }

            var policy = _policyProvider.GetPolicy<ICarHaulerPolicy>(request.CompanyId);

            bool exists = await _context.CarHaulerCarriers
                .AnyAsync(c => c.CompanyId == request.CompanyId && c.EconomicNumber == request.EconomicNumber, ct);
            if (exists)
            {
                return Result<CarHaulerCarrierDto>.Failure($"Ya existe una madrina registrada con el número económico '{request.EconomicNumber}'.");
            }

            var carrier = new CarHaulerCarrier
            {
                CompanyId = request.CompanyId,
                EconomicNumber = request.EconomicNumber,
                PlateNumber = request.PlateNumber,
                SerialNumber = request.SerialNumber,
                CarrierModel = request.CarrierModel,
                Make = request.Make,
                ModelYear = request.ModelYear,
                MaxCapacityUnits = request.MaxCapacityUnits,
                LowerDeckCapacity = request.LowerDeckCapacity,
                UpperDeckCapacity = request.UpperDeckCapacity,
                MaxOverallHeightMeters = request.MaxOverallHeightMeters,
                MaxTotalPayloadWeightTons = request.MaxTotalPayloadWeightTons,
                NumberOfHydraulicRamps = request.NumberOfHydraulicRamps,
                HasOverCabDeck = request.HasOverCabDeck,
                HasNegativeDropBelly = request.HasNegativeDropBelly,
                Status = "Disponible",
                CurrentYardLocation = request.CurrentYardLocation,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "DISPATCH_ADMIN"
            };

            _context.CarHaulerCarriers.Add(carrier);
            await _context.SaveChangesAsync(ct);

            return Result<CarHaulerCarrierDto>.Success(MapCarrierToDto(carrier));
        }

        public async Task<Result<CarHaulerCarrierDto>> GetCarrierByIdAsync(int carrierId, CancellationToken ct = default)
        {
            var carrier = await _context.CarHaulerCarriers.FindAsync(new object[] { carrierId }, ct);
            if (carrier == null)
            {
                return Result<CarHaulerCarrierDto>.Failure($"No se encontró la madrina con ID {carrierId}.");
            }

            return Result<CarHaulerCarrierDto>.Success(MapCarrierToDto(carrier));
        }

        public async Task<PagedResult<CarHaulerCarrierDto>> GetCarriersPagedAsync(int pageNumber, int pageSize, string? searchTerm = null, string? status = null, CancellationToken ct = default)
        {
            var query = _context.CarHaulerCarriers.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                string term = searchTerm.Trim().ToLower();
                query = query.Where(c => c.EconomicNumber.ToLower().Contains(term) ||
                                         c.PlateNumber.ToLower().Contains(term) ||
                                         c.CarrierModel.ToLower().Contains(term) ||
                                         c.CurrentYardLocation.ToLower().Contains(term));
            }

            if (!string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(c => c.Status == status);
            }

            int total = await query.CountAsync(ct);
            var items = await query
                .OrderBy(c => c.EconomicNumber)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            var dtos = items.Select(MapCarrierToDto).ToList();
            return new PagedResult<CarHaulerCarrierDto>(dtos, total, pageNumber, pageSize);
        }

        public async Task<Result<FinishedVehicleKpisDto>> GetFinishedVehicleKpisAsync(int? companyId = null, CancellationToken ct = default)
        {
            var carriersQuery = _context.CarHaulerCarriers.AsNoTracking();
            var vinsQuery = _context.VehicleVinMasters.AsNoTracking();
            var claimsQuery = _context.AutomotiveAiagDamageClaims.AsNoTracking();
            var assignmentsQuery = _context.CarHaulerLoadingAssignments.AsNoTracking();

            if (companyId.HasValue && companyId.Value > 0)
            {
                carriersQuery = carriersQuery.Where(c => c.CompanyId == companyId.Value);
                vinsQuery = vinsQuery.Where(v => v.CompanyId == companyId.Value);
                claimsQuery = claimsQuery.Where(c => c.CompanyId == companyId.Value);
                assignmentsQuery = assignmentsQuery.Where(a => a.CompanyId == companyId.Value);
            }

            int activeCarriers = await carriersQuery.CountAsync(c => c.Status == "Disponible" || c.Status == "EnEstiba" || c.Status == "EnTransito", ct);
            int vinsInTransit = await vinsQuery.CountAsync(v => v.CurrentStatus == "EnTransito" || v.CurrentStatus == "AsignadoMadrina", ct);
            int vinsPendingInvoice = await vinsQuery.CountAsync(v => !v.IsBilled && (v.CurrentStatus == "EntregadoConcesionario" || v.CurrentStatus == "EnTransito"), ct);
            int openClaims = await claimsQuery.CountAsync(c => c.Status != "Indemnizado" && c.Status != "Cancelado" && c.Status != "Rechazado", ct);

            int totalDelivered = await vinsQuery.CountAsync(v => v.CurrentStatus == "EntregadoConcesionario" || v.IsBilled, ct);
            int damagedDelivered = await claimsQuery.CountAsync(ct);

            decimal dfdIndex = totalDelivered > 0
                ? Math.Round(Math.Max(0.0m, (decimal)(totalDelivered - damagedDelivered) / totalDelivered * 100.0m), 2)
                : 99.40m;

            decimal totalPendingBilling = await vinsQuery
                .Where(v => !v.IsBilled && (v.CurrentStatus == "EntregadoConcesionario" || v.CurrentStatus == "EnTransito"))
                .SumAsync(v => v.TotalBillingAmountMxn, ct);

            decimal avgHeight = await assignmentsQuery
                .Where(a => a.MaxMeasuredOverallHeightMeters > 0)
                .Select(a => (decimal?)a.MaxMeasuredOverallHeightMeters)
                .AverageAsync(ct) ?? 4.18m;

            decimal avgUtilization = 88.50m;

            var kpis = new FinishedVehicleKpisDto(
                ActiveCarHaulersCount: activeCarriers,
                VinsInTransitCount: vinsInTransit,
                VinsPendingInvoiceCount: vinsPendingInvoice,
                OpenAiagDamageClaimsCount: openClaims,
                DamageFreeDeliveryIndexPercentage: dfdIndex,
                AverageCarrierCapacityUtilizationPercentage: avgUtilization,
                TotalPendingBillingAmountMxn: Math.Round(totalPendingBilling, 2),
                AverageStowageHeightMeters: Math.Round(avgHeight, 2)
            );

            return Result<FinishedVehicleKpisDto>.Success(kpis);
        }
    }
}
