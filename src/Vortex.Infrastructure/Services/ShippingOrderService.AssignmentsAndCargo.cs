using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class ShippingOrderService
{
    public async Task<Result<ShippingOrderDto>> AssignVehicleAsync(int orderId, AssignVehicleRequest request, string username, CancellationToken ct = default)
    {
        try
        {
            var validation = await _assignVehicleValidator.ValidateAsync(request, ct);
            if (!validation.IsValid)
            {
                var errors = string.Join("; ", validation.Errors.Select(e => e.ErrorMessage));
                return Result<ShippingOrderDto>.Failure(errors);
            }

            var order = await _context.CustomerShippingOrders
                .Include(o => o.CargoItems.Where(c => !c.IsDeleted))
                .Include(o => o.VehicleAssignments.Where(v => !v.IsDeleted))
                .Include(o => o.DocumentAttachments.Where(d => !d.IsDeleted))
                .Include(o => o.EdiTransactions.Where(t => !t.IsDeleted))
                .Include(o => o.MachinerySpec)
                .FirstOrDefaultAsync(o => o.Id == orderId && o.CompanyId == CurrentCompanyId && !o.IsDeleted, ct);

            if (order == null)
                return Result<ShippingOrderDto>.Failure($"Pedido con ID {orderId} no encontrado.");

            var assignment = new ShippingOrderVehicleAssignment
            {
                ShippingOrderId = orderId,
                AssignmentFolio = $"ASG-{order.Folio}-{DateTime.UtcNow:yyyyMMddHHmm}",
                TractorUnitId = request.TractorUnitId,
                TractorEconomicNumber = request.TractorEconomicNumber,
                TractorPlateNumber = request.TractorPlateNumber,
                TractorHasActiveGps = request.TractorHasActiveGps,
                TractorIsCtpatCertified = request.TractorIsCtpatCertified,
                TrailerUnitId = request.TrailerUnitId,
                TrailerEconomicNumber = request.TrailerEconomicNumber,
                TrailerPlateNumber = request.TrailerPlateNumber,
                TrailerType = request.TrailerType,
                TrailerIsCtpatCertified = request.TrailerIsCtpatCertified,
                SecondaryTrailerUnitId = request.SecondaryTrailerUnitId,
                SecondaryTrailerEconomicNumber = request.SecondaryTrailerEconomicNumber ?? string.Empty,
                DollyUnitId = request.DollyUnitId,
                DollyEconomicNumber = request.DollyEconomicNumber ?? string.Empty,
                DriverEmployeeId = request.DriverEmployeeId,
                DriverFullName = request.DriverFullName,
                DriverLicenseNumber = request.DriverLicenseNumber,
                DriverIsCtpatCertified = request.DriverIsCtpatCertified,
                AssignmentDateUtc = DateTime.UtcNow,
                AssignedBy = username,
                Status = "Assigned",
                ReleaseNotes = request.ReleaseNotes,
                CompanyId = CurrentCompanyId,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = username
            };

            var policyValidation = Policy.ValidateVehicleAssignment(order, assignment);
            if (!policyValidation.IsValid)
            {
                return Result<ShippingOrderDto>.Failure(policyValidation.Message);
            }

            foreach (var prev in order.VehicleAssignments.Where(v => v.Status == "Assigned"))
            {
                prev.Status = "Completed";
                prev.UpdatedAtUtc = DateTime.UtcNow;
                prev.UpdatedBy = username;
            }

            order.VehicleAssignments.Add(assignment);
            order.Status = "Assigned";
            order.UpdatedAtUtc = DateTime.UtcNow;
            order.UpdatedBy = username;
            order.DispatchDigitalSealSha256 = Policy.GenerateDispatchDigitalSeal(order, assignment);

            await _context.SaveChangesAsync(ct);
            _logger.LogInformation("Vehículo asignado exitosamente al pedido {Folio} en Empresa {CompanyId}", order.Folio, CurrentCompanyId);

            return Result<ShippingOrderDto>.Success(MapToDto(order));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al asignar vehículo al pedido {OrderId}", orderId);
            return Result<ShippingOrderDto>.Failure($"Error al asignar vehículo: {ex.Message}");
        }
    }

    public async Task<Result<ShippingOrderDto>> ReleaseVehicleAssignmentAsync(int orderId, string username, CancellationToken ct = default)
    {
        try
        {
            var order = await _context.CustomerShippingOrders
                .Include(o => o.CargoItems.Where(c => !c.IsDeleted))
                .Include(o => o.VehicleAssignments.Where(v => !v.IsDeleted))
                .Include(o => o.DocumentAttachments.Where(d => !d.IsDeleted))
                .Include(o => o.EdiTransactions.Where(t => !t.IsDeleted))
                .Include(o => o.MachinerySpec)
                .FirstOrDefaultAsync(o => o.Id == orderId && o.CompanyId == CurrentCompanyId && !o.IsDeleted, ct);

            if (order == null)
                return Result<ShippingOrderDto>.Failure($"Pedido {orderId} no encontrado.");

            foreach (var asg in order.VehicleAssignments.Where(v => v.Status == "Assigned"))
            {
                asg.Status = "Cancelled";
                asg.UpdatedAtUtc = DateTime.UtcNow;
                asg.UpdatedBy = username;
            }

            order.Status = "PendingAssignment";
            order.UpdatedAtUtc = DateTime.UtcNow;
            order.UpdatedBy = username;
            order.DispatchDigitalSealSha256 = Policy.GenerateDispatchDigitalSeal(order, null);

            await _context.SaveChangesAsync(ct);
            return Result<ShippingOrderDto>.Success(MapToDto(order));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al liberar asignación del pedido {OrderId}", orderId);
            return Result<ShippingOrderDto>.Failure($"Error al liberar asignación: {ex.Message}");
        }
    }

    public async Task<Result<ShippingOrderDto>> CreateCargoItemAsync(int orderId, CreateCargoItemRequest request, string username, CancellationToken ct = default)
    {
        try
        {
            var validation = await _createCargoValidator.ValidateAsync(request, ct);
            if (!validation.IsValid)
            {
                var errors = string.Join("; ", validation.Errors.Select(e => e.ErrorMessage));
                return Result<ShippingOrderDto>.Failure(errors);
            }

            var order = await _context.CustomerShippingOrders
                .Include(o => o.CargoItems.Where(c => !c.IsDeleted))
                .Include(o => o.VehicleAssignments.Where(v => !v.IsDeleted))
                .Include(o => o.DocumentAttachments.Where(d => !d.IsDeleted))
                .Include(o => o.EdiTransactions.Where(t => !t.IsDeleted))
                .Include(o => o.MachinerySpec)
                .FirstOrDefaultAsync(o => o.Id == orderId && o.CompanyId == CurrentCompanyId && !o.IsDeleted, ct);

            if (order == null)
                return Result<ShippingOrderDto>.Failure($"Pedido {orderId} no encontrado.");

            var item = new ShippingOrderCargoItem
            {
                ShippingOrderId = orderId,
                ProductName = request.ProductName,
                Quantity = request.Quantity,
                UnitOfMeasure = request.UnitOfMeasure,
                WeightKg = request.WeightKg,
                DeclaredValue = request.DeclaredValue,
                SatProductServiceCode = request.SatProductServiceCode,
                SatPackagingCode = request.SatPackagingCode,
                SatUnitCode = request.SatUnitCode,
                PackagingDescription = request.PackagingDescription,
                IsHazardousMaterial = request.IsHazardousMaterial,
                HazardousMaterialCode = request.HazardousMaterialCode,
                TariffFraction = request.TariffFraction,
                CustomsPedimento = request.CustomsPedimento,
                IsCofeprisRegulated = request.IsCofeprisRegulated,
                CofeprisSector = request.CofeprisSector,
                ActiveIngredientName = request.ActiveIngredientName,
                SanitaryRegistrationNumber = request.SanitaryRegistrationNumber,
                CompanyId = CurrentCompanyId,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = username
            };

            order.CargoItems.Add(item);
            order.TotalWeightKg += request.WeightKg;
            order.UpdatedAtUtc = DateTime.UtcNow;
            order.UpdatedBy = username;

            var activeAsg = order.VehicleAssignments.FirstOrDefault(v => v.Status == "Assigned");
            order.DispatchDigitalSealSha256 = Policy.GenerateDispatchDigitalSeal(order, activeAsg);

            await _context.SaveChangesAsync(ct);
            return Result<ShippingOrderDto>.Success(MapToDto(order));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al agregar partida al pedido {OrderId}", orderId);
            return Result<ShippingOrderDto>.Failure($"Error al agregar partida: {ex.Message}");
        }
    }

    public async Task<Result<ShippingOrderDto>> DeleteCargoItemAsync(int orderId, int cargoItemId, string username, CancellationToken ct = default)
    {
        try
        {
            var order = await _context.CustomerShippingOrders
                .Include(o => o.CargoItems.Where(c => !c.IsDeleted))
                .Include(o => o.VehicleAssignments.Where(v => !v.IsDeleted))
                .Include(o => o.DocumentAttachments.Where(d => !d.IsDeleted))
                .Include(o => o.EdiTransactions.Where(t => !t.IsDeleted))
                .Include(o => o.MachinerySpec)
                .FirstOrDefaultAsync(o => o.Id == orderId && o.CompanyId == CurrentCompanyId && !o.IsDeleted, ct);

            if (order == null)
                return Result<ShippingOrderDto>.Failure($"Pedido {orderId} no encontrado.");

            var item = order.CargoItems.FirstOrDefault(c => c.Id == cargoItemId);
            if (item == null)
                return Result<ShippingOrderDto>.Failure($"Partida de carga con ID {cargoItemId} no existe.");

            item.IsDeleted = true;
            item.DeletedAtUtc = DateTime.UtcNow;
            item.DeletedBy = username;

            order.TotalWeightKg = Math.Max(0, order.TotalWeightKg - item.WeightKg);
            order.UpdatedAtUtc = DateTime.UtcNow;
            order.UpdatedBy = username;

            var activeAsg = order.VehicleAssignments.FirstOrDefault(v => v.Status == "Assigned");
            order.DispatchDigitalSealSha256 = Policy.GenerateDispatchDigitalSeal(order, activeAsg);

            await _context.SaveChangesAsync(ct);
            return Result<ShippingOrderDto>.Success(MapToDto(order));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al remover partida {ItemId} del pedido {OrderId}", cargoItemId, orderId);
            return Result<ShippingOrderDto>.Failure($"Error al remover partida: {ex.Message}");
        }
    }

    public async Task<Result<ShippingOrderDto>> UpdateMachinerySpecAsync(int orderId, UpsertMachinerySpecRequest request, string username, CancellationToken ct = default)
    {
        try
        {
            var validation = await _machineryValidator.ValidateAsync(request, ct);
            if (!validation.IsValid)
            {
                var errors = string.Join("; ", validation.Errors.Select(e => e.ErrorMessage));
                return Result<ShippingOrderDto>.Failure(errors);
            }

            var order = await _context.CustomerShippingOrders
                .Include(o => o.CargoItems.Where(c => !c.IsDeleted))
                .Include(o => o.VehicleAssignments.Where(v => !v.IsDeleted))
                .Include(o => o.DocumentAttachments.Where(d => !d.IsDeleted))
                .Include(o => o.EdiTransactions.Where(t => !t.IsDeleted))
                .Include(o => o.MachinerySpec)
                .FirstOrDefaultAsync(o => o.Id == orderId && o.CompanyId == CurrentCompanyId && !o.IsDeleted, ct);

            if (order == null)
                return Result<ShippingOrderDto>.Failure($"Pedido {orderId} no encontrado.");

            if (order.MachinerySpec == null)
            {
                order.MachinerySpec = new ShippingOrderMachinerySpec
                {
                    ShippingOrderId = orderId,
                    MachineryType = request.MachineryType,
                    Brand = request.Brand,
                    Model = request.Model,
                    SerialNumber = request.SerialNumber,
                    OperatingWeightTons = request.OperatingWeightTons,
                    LengthMeters = request.LengthMeters,
                    WidthMeters = request.WidthMeters,
                    HeightMeters = request.HeightMeters,
                    RequiresOverweightPermit = request.RequiresOverweightPermit,
                    OverweightPermitFolio = request.OverweightPermitFolio,
                    RequiresEscortVehicle = request.RequiresEscortVehicle,
                    EscortFolio = request.EscortFolio,
                    SpecialTiedownRequirements = request.SpecialTiedownRequirements,
                    CompanyId = CurrentCompanyId,
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = username
                };
            }
            else
            {
                order.MachinerySpec.MachineryType = request.MachineryType;
                order.MachinerySpec.Brand = request.Brand;
                order.MachinerySpec.Model = request.Model;
                order.MachinerySpec.SerialNumber = request.SerialNumber;
                order.MachinerySpec.OperatingWeightTons = request.OperatingWeightTons;
                order.MachinerySpec.LengthMeters = request.LengthMeters;
                order.MachinerySpec.WidthMeters = request.WidthMeters;
                order.MachinerySpec.HeightMeters = request.HeightMeters;
                order.MachinerySpec.RequiresOverweightPermit = request.RequiresOverweightPermit;
                order.MachinerySpec.OverweightPermitFolio = request.OverweightPermitFolio;
                order.MachinerySpec.RequiresEscortVehicle = request.RequiresEscortVehicle;
                order.MachinerySpec.EscortFolio = request.EscortFolio;
                order.MachinerySpec.SpecialTiedownRequirements = request.SpecialTiedownRequirements;
                order.MachinerySpec.UpdatedAtUtc = DateTime.UtcNow;
                order.MachinerySpec.UpdatedBy = username;
            }

            order.IsHeavyMachinery = true;
            order.CargoClassification = "HeavyMachinery";
            order.UpdatedAtUtc = DateTime.UtcNow;
            order.UpdatedBy = username;

            await _context.SaveChangesAsync(ct);
            return Result<ShippingOrderDto>.Success(MapToDto(order));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al configurar maquinaria pesada para pedido {OrderId}", orderId);
            return Result<ShippingOrderDto>.Failure($"Error al registrar maquinaria: {ex.Message}");
        }
    }
}
