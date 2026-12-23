using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services
{
    public partial class CarHaulerService
    {
        public async Task<Result<VehicleVinMasterDto>> CreateVinMasterAsync(CreateVehicleVinMasterRequest request, CancellationToken ct = default)
        {
            var valResult = await _createVinValidator.ValidateAsync(request, ct);
            if (!valResult.IsValid)
            {
                return Result<VehicleVinMasterDto>.Failure(string.Join(" | ", valResult.Errors.Select(e => e.ErrorMessage)));
            }

            string cleanVin = request.Vin.Trim().ToUpperInvariant();
            bool exists = await _context.VehicleVinMasters
                .AnyAsync(v => v.CompanyId == request.CompanyId && v.Vin == cleanVin, ct);
            if (exists)
            {
                return Result<VehicleVinMasterDto>.Failure($"El VIN '{cleanVin}' ya se encuentra registrado en el sistema.");
            }

            decimal totalBilling = Math.Round(request.UnitTariffMxn * 1.16m, 2);

            var vinEntity = new VehicleVinMaster
            {
                CompanyId = request.CompanyId,
                Vin = cleanVin,
                OemManufacturer = request.OemManufacturer,
                VehicleModel = request.VehicleModel,
                ModelYear = request.ModelYear,
                ColorCode = request.ColorCode,
                ColorDescription = request.ColorDescription,
                BodyType = request.BodyType,
                WeightKg = request.WeightKg,
                HeightMeters = request.HeightMeters,
                LengthMeters = request.LengthMeters,
                WidthMeters = request.WidthMeters,
                CurrentStatus = "EnPatioOrigen",
                OriginYardId = request.OriginYardId,
                OriginYardName = request.OriginYardName,
                DestinationDealershipId = request.DestinationDealershipId,
                DestinationDealershipCode = request.DestinationDealershipCode,
                DestinationDealershipName = request.DestinationDealershipName,
                DestinationAddress = request.DestinationAddress,
                DestinationCity = request.DestinationCity,
                DestinationState = request.DestinationState,
                CustomerId = request.CustomerId,
                CustomerName = request.CustomerName,
                UnitTariffMxn = request.UnitTariffMxn,
                TotalBillingAmountMxn = totalBilling,
                IsBilled = false,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "VIN_DISPATCH_OPERATOR"
            };

            _context.VehicleVinMasters.Add(vinEntity);
            await _context.SaveChangesAsync(ct);

            return Result<VehicleVinMasterDto>.Success(MapVinToDto(vinEntity));
        }

        public async Task<Result<VehicleVinMasterDto>> GetVinMasterByIdAsync(int vinMasterId, CancellationToken ct = default)
        {
            var vin = await _context.VehicleVinMasters.FindAsync(new object[] { vinMasterId }, ct);
            if (vin == null)
            {
                return Result<VehicleVinMasterDto>.Failure($"No se encontró la unidad VIN con ID {vinMasterId}.");
            }

            return Result<VehicleVinMasterDto>.Success(MapVinToDto(vin));
        }

        public async Task<Result<VehicleVinMasterDto>> GetVinMasterByVinAsync(string vin, CancellationToken ct = default)
        {
            string cleanVin = vin.Trim().ToUpperInvariant();
            var item = await _context.VehicleVinMasters
                .FirstOrDefaultAsync(v => v.Vin == cleanVin, ct);
            if (item == null)
            {
                return Result<VehicleVinMasterDto>.Failure($"No se encontró ningún vehículo con el VIN '{cleanVin}'.");
            }

            return Result<VehicleVinMasterDto>.Success(MapVinToDto(item));
        }

        public async Task<PagedResult<VehicleVinMasterDto>> GetVinsPagedAsync(int pageNumber, int pageSize, string? searchTerm = null, string? status = null, int? dealershipId = null, bool? pendingInvoice = null, CancellationToken ct = default)
        {
            var query = _context.VehicleVinMasters.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                string term = searchTerm.Trim().ToLower();
                query = query.Where(v => v.Vin.ToLower().Contains(term) ||
                                         v.VehicleModel.ToLower().Contains(term) ||
                                         v.OemManufacturer.ToLower().Contains(term) ||
                                         v.DestinationDealershipName.ToLower().Contains(term));
            }

            if (!string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(v => v.CurrentStatus == status);
            }

            if (dealershipId.HasValue && dealershipId.Value > 0)
            {
                query = query.Where(v => v.DestinationDealershipId == dealershipId.Value);
            }

            if (pendingInvoice.HasValue)
            {
                if (pendingInvoice.Value)
                    query = query.Where(v => !v.IsBilled && (v.CurrentStatus == "EntregadoConcesionario" || v.CurrentStatus == "EnTransito"));
                else
                    query = query.Where(v => v.IsBilled);
            }

            int total = await query.CountAsync(ct);
            var items = await query
                .OrderByDescending(v => v.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            var dtos = items.Select(MapVinToDto).ToList();
            return new PagedResult<VehicleVinMasterDto>(dtos, total, pageNumber, pageSize);
        }

        public async Task<Result<VehicleVinMasterDto>> UpdateVinDealershipDestinationAsync(UpdateVinDealershipDestinationRequest request, CancellationToken ct = default)
        {
            var valResult = await _updateVinDestinationValidator.ValidateAsync(request, ct);
            if (!valResult.IsValid)
            {
                return Result<VehicleVinMasterDto>.Failure(string.Join(" | ", valResult.Errors.Select(e => e.ErrorMessage)));
            }

            var vin = await _context.VehicleVinMasters.FindAsync(new object[] { request.VinMasterId }, ct);
            if (vin == null)
            {
                return Result<VehicleVinMasterDto>.Failure($"No se encontró el VIN con ID {request.VinMasterId}.");
            }

            if (vin.IsBilled)
            {
                return Result<VehicleVinMasterDto>.Failure("No se puede modificar el concesionario destino de una unidad ya facturada comercialmente.");
            }

            vin.DestinationDealershipId = request.DestinationDealershipId;
            vin.DestinationDealershipCode = request.DestinationDealershipCode;
            vin.DestinationDealershipName = request.DestinationDealershipName;
            vin.DestinationAddress = request.DestinationAddress;
            vin.DestinationCity = request.DestinationCity;
            vin.DestinationState = request.DestinationState;
            vin.UpdatedAtUtc = DateTime.UtcNow;
            vin.UpdatedBy = "DESTINATION_CHANGE_SUPERVISOR";

            await _context.SaveChangesAsync(ct);
            return Result<VehicleVinMasterDto>.Success(MapVinToDto(vin));
        }

        public async Task<Result<int>> ProcessUpdateVinDealershipAsync(BatchUpdateVinDealershipRequest request, CancellationToken ct = default)
        {
            var valResult = await _batchUpdateVinValidator.ValidateAsync(request, ct);
            if (!valResult.IsValid)
            {
                return Result<int>.Failure(string.Join(" | ", valResult.Errors.Select(e => e.ErrorMessage)));
            }

            var vins = await _context.VehicleVinMasters
                .Where(v => request.VinMasterIds.Contains(v.Id) && !v.IsBilled)
                .ToListAsync(ct);

            if (!vins.Any())
            {
                return Result<int>.Failure("No se encontraron unidades elegibles o no facturadas para reasignar.");
            }

            foreach (var vin in vins)
            {
                vin.DestinationDealershipId = request.DestinationDealershipId;
                vin.DestinationDealershipCode = request.DestinationDealershipCode;
                vin.DestinationDealershipName = request.DestinationDealershipName;
                vin.DestinationAddress = request.DestinationAddress;
                vin.DestinationCity = request.DestinationCity;
                vin.DestinationState = request.DestinationState;
                vin.UpdatedAtUtc = DateTime.UtcNow;
                vin.UpdatedBy = "BATCH_DESTINATION_CHANGE";
            }

            await _context.SaveChangesAsync(ct);
            return Result<int>.Success(vins.Count);
        }
    }
}
