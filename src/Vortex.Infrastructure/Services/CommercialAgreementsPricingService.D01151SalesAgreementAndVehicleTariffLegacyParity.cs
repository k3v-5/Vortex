using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class CommercialAgreementsPricingService
{
    public async Task<Result<List<CommercialSalesAgreementBrowseLegacyDto>>> BrowseCommercialSalesAgreementsLegacyAsync(
        int companyId,
        string? status = null,
        bool showAll = false,
        string? agreementCode = null,
        string? clientName = null,
        string? businessUnit = null,
        string? originName = null,
        string? destinationName = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<CommercialSalesAgreementBrowseLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _dbContext.CommercialSalesAgreementBrowseRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (!showAll && !string.IsNullOrWhiteSpace(status))
            query = query.Where(x => x.Status == status.Trim().ToUpperInvariant());

        if (!string.IsNullOrWhiteSpace(agreementCode))
            query = query.Where(x => x.AgreementCode.Contains(agreementCode.Trim()));

        if (!string.IsNullOrWhiteSpace(clientName))
            query = query.Where(x => x.ClientName.Contains(clientName.Trim()));

        if (!string.IsNullOrWhiteSpace(businessUnit))
            query = query.Where(x => x.BusinessUnitName.Contains(businessUnit.Trim()));

        if (!string.IsNullOrWhiteSpace(originName))
            query = query.Where(x => x.OriginName.Contains(originName.Trim()));

        if (!string.IsNullOrWhiteSpace(destinationName))
            query = query.Where(x => x.DestinationName.Contains(destinationName.Trim()));

        var rows = await query.OrderByDescending(x => x.Id).ToListAsync(ct);
        return Result<List<CommercialSalesAgreementBrowseLegacyDto>>.Success(rows.Select(MapSalesAgreementBrowseDto).ToList());
    }

    public async Task<Result<CommercialSalesAgreementBrowseLegacyDto>> SaveCommercialSalesAgreementBrowseLegacyAsync(
        SaveCommercialSalesAgreementBrowseLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new SaveCommercialSalesAgreementBrowseLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<CommercialSalesAgreementBrowseLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var statusUpper = string.IsNullOrWhiteSpace(request.Status) ? "ACTIVO" : request.Status.Trim().ToUpperInvariant();
        if (!request.CanEditInactiveAgreement && statusUpper == "INACTIVO")
            return Result<CommercialSalesAgreementBrowseLegacyDto>.Failure("No tienes permisos para editar un convenio de venta.", "FORBIDDEN_INACTIVE_EDIT");

        if (request.HasUnstampedOrders)
            return Result<CommercialSalesAgreementBrowseLegacyDto>.Failure("No es posible modificar el convenio ya que tiene pedidos sin timbrar", "UNSTAMPED_ORDERS_LOCK");

        if (request.HasCcpIngress && request.HasCcpTransfer && request.DoNotStampEmptyDispatch)
            return Result<CommercialSalesAgreementBrowseLegacyDto>.Failure("No se puede seleccionar la opcion \"NoTimbrar\" si se selecciono la opcion de complemento \"(Ingreso/Traslado)\"", "CCP_CONFLICT");

        if (string.Equals(request.DriverPayType?.Trim(), "PORCENTAJE FACTURADO", StringComparison.OrdinalIgnoreCase) && request.BilledPercentage <= 0m)
            return Result<CommercialSalesAgreementBrowseLegacyDto>.Failure("Para la forma de pago PORCENTAJE FACTURADO es necesario capturar el porcentaje", "BILLED_PERCENTAGE_REQUIRED");

        var code = request.AgreementCode.Trim().ToUpperInvariant();
        var actor = request.User.Trim();
        var nowUtc = DateTime.UtcNow;

        CommercialSalesAgreementBrowseRecord? entity = null;
        if (request.AgreementId is > 0)
        {
            entity = await _dbContext.CommercialSalesAgreementBrowseRecords
                .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.Id == request.AgreementId.Value, ct);
        }

        if (entity == null)
        {
            entity = new CommercialSalesAgreementBrowseRecord
            {
                CompanyId = request.CompanyId,
                AgreementCode = code,
                AgreementName = request.AgreementName.Trim(),
                BusinessUnitName = request.BusinessUnitName.Trim(),
                ClientName = request.ClientName.Trim(),
                OriginName = request.OriginName.Trim(),
                PositioningName = string.IsNullOrWhiteSpace(request.PositioningName) ? null : request.PositioningName.Trim(),
                DestinationName = request.DestinationName.Trim(),
                TripType = request.TripType.Trim(),
                CargoType = request.CargoType.Trim(),
                DriverPayType = string.IsNullOrWhiteSpace(request.DriverPayType) ? null : request.DriverPayType.Trim(),
                FreightCost = request.FreightCost,
                BillingKilometers = request.BillingKilometers,
                OperationalKilometers = request.OperationalKilometers,
                BilledPercentage = request.BilledPercentage,
                HasCcpIngress = request.HasCcpIngress,
                HasCcpTransfer = request.HasCcpTransfer,
                DoNotStampEmptyDispatch = request.DoNotStampEmptyDispatch,
                Status = statusUpper,
                CreatedAtUtc = nowUtc,
                CreatedBy = actor
            };
            _dbContext.CommercialSalesAgreementBrowseRecords.Add(entity);
        }
        else
        {
            entity.AgreementCode = code;
            entity.AgreementName = request.AgreementName.Trim();
            entity.BusinessUnitName = request.BusinessUnitName.Trim();
            entity.ClientName = request.ClientName.Trim();
            entity.OriginName = request.OriginName.Trim();
            entity.PositioningName = string.IsNullOrWhiteSpace(request.PositioningName) ? null : request.PositioningName.Trim();
            entity.DestinationName = request.DestinationName.Trim();
            entity.TripType = request.TripType.Trim();
            entity.CargoType = request.CargoType.Trim();
            entity.DriverPayType = string.IsNullOrWhiteSpace(request.DriverPayType) ? null : request.DriverPayType.Trim();
            entity.FreightCost = request.FreightCost;
            entity.BillingKilometers = request.BillingKilometers;
            entity.OperationalKilometers = request.OperationalKilometers;
            entity.BilledPercentage = request.BilledPercentage;
            entity.HasCcpIngress = request.HasCcpIngress;
            entity.HasCcpTransfer = request.HasCcpTransfer;
            entity.DoNotStampEmptyDispatch = request.DoNotStampEmptyDispatch;
            entity.Status = statusUpper;
            entity.UpdatedAtUtc = nowUtc;
            entity.UpdatedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<CommercialSalesAgreementBrowseLegacyDto>.Success(MapSalesAgreementBrowseDto(entity));
    }

    public async Task<Result<CommercialSalesAgreementBrowseLegacyDto>> CloneCommercialSalesAgreementBrowseLegacyAsync(
        int companyId,
        int agreementId,
        string user,
        CancellationToken ct = default)
    {
        var source = await _dbContext.CommercialSalesAgreementBrowseRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.Id == agreementId, ct);

        if (source == null)
            return Result<CommercialSalesAgreementBrowseLegacyDto>.Failure("Por favor seleccione un Convenio.", "NOT_FOUND");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var cloneCount = await _dbContext.CommercialSalesAgreementBrowseRecords
            .CountAsync(x => x.CompanyId == companyId && x.AgreementCode.StartsWith(source.AgreementCode + "-CLON"), ct);

        var clone = new CommercialSalesAgreementBrowseRecord
        {
            CompanyId = source.CompanyId,
            AgreementCode = $"{source.AgreementCode}-CLON{cloneCount + 1}",
            AgreementName = $"{source.AgreementName} (Clon)",
            BusinessUnitName = source.BusinessUnitName,
            ClientName = source.ClientName,
            OriginName = source.OriginName,
            PositioningName = source.PositioningName,
            DestinationName = source.DestinationName,
            TripType = source.TripType,
            CargoType = source.CargoType,
            DriverPayType = source.DriverPayType,
            FreightCost = source.FreightCost,
            BillingKilometers = source.BillingKilometers,
            OperationalKilometers = source.OperationalKilometers,
            BilledPercentage = source.BilledPercentage,
            HasCcpIngress = source.HasCcpIngress,
            HasCcpTransfer = source.HasCcpTransfer,
            DoNotStampEmptyDispatch = source.DoNotStampEmptyDispatch,
            Status = "ACTIVO",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = actor
        };

        _dbContext.CommercialSalesAgreementBrowseRecords.Add(clone);
        await _dbContext.SaveChangesAsync(ct);
        return Result<CommercialSalesAgreementBrowseLegacyDto>.Success(MapSalesAgreementBrowseDto(clone));
    }

    public async Task<Result<bool>> DeleteCommercialSalesAgreementBrowseLegacyAsync(
        DeleteCommercialSalesAgreementBrowseLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new DeleteCommercialSalesAgreementBrowseLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<bool>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        if (request.HasUnstampedOrders)
            return Result<bool>.Failure("No es posible modificar el convenio ya que tiene pedidos sin timbrar", "UNSTAMPED_ORDERS_LOCK");

        var wordCount = request.DeletionReason.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length;
        if (wordCount < 5)
            return Result<bool>.Failure("El comentario debe contener al menos cinco palabras", "REASON_MIN_WORDS");

        var entity = await _dbContext.CommercialSalesAgreementBrowseRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.Id == request.AgreementId, ct);

        if (entity == null)
            return Result<bool>.Failure("Convenio no encontrado.", "NOT_FOUND");

        var nowUtc = DateTime.UtcNow;
        var actor = request.User.Trim();
        entity.DeletionReason = request.DeletionReason.Trim();
        entity.IsDeleted = true;
        entity.DeletedAtUtc = nowUtc;
        entity.DeletedBy = actor;
        entity.UpdatedAtUtc = nowUtc;
        entity.UpdatedBy = actor;

        await _dbContext.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }

    public async Task<Result<List<VehicleRouteTariffConfigLegacyDto>>> ListVehicleRouteTariffsLegacyAsync(
        int companyId,
        string? clientName = null,
        string? vehicleCategory = null,
        string? corridorName = null,
        bool? onlyActive = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<VehicleRouteTariffConfigLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _dbContext.VehicleRouteTariffConfigRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(clientName))
            query = query.Where(x => x.ClientName.Contains(clientName.Trim()));

        if (!string.IsNullOrWhiteSpace(vehicleCategory))
            query = query.Where(x => x.VehicleCategory.Contains(vehicleCategory.Trim()));

        if (!string.IsNullOrWhiteSpace(corridorName))
            query = query.Where(x => x.CorridorName != null && x.CorridorName.Contains(corridorName.Trim()));

        if (onlyActive == true)
            query = query.Where(x => x.IsActive);

        var rows = await query.OrderBy(x => x.ClientName).ThenBy(x => x.VehicleCategory).ThenBy(x => x.Id).ToListAsync(ct);
        return Result<List<VehicleRouteTariffConfigLegacyDto>>.Success(rows.Select(MapVehicleTariffDto).ToList());
    }

    public async Task<Result<VehicleRouteTariffConfigLegacyDto>> UpsertVehicleRouteTariffLegacyAsync(
        UpsertVehicleRouteTariffConfigLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpsertVehicleRouteTariffConfigLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<VehicleRouteTariffConfigLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var actor = request.User.Trim();
        var nowUtc = DateTime.UtcNow;

        VehicleRouteTariffConfigRecord? entity = null;
        if (request.TariffId is > 0)
        {
            entity = await _dbContext.VehicleRouteTariffConfigRecords
                .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.Id == request.TariffId.Value, ct);
        }

        if (entity == null)
        {
            entity = new VehicleRouteTariffConfigRecord
            {
                CompanyId = request.CompanyId,
                VehicleCategory = request.VehicleCategory.Trim(),
                TripType = request.TripType.Trim(),
                CargoType = request.CargoType.Trim(),
                Modality = request.Modality.Trim(),
                ClientName = request.ClientName.Trim(),
                CorridorName = string.IsNullOrWhiteSpace(request.CorridorName) ? null : request.CorridorName.Trim(),
                ZoneName = string.IsNullOrWhiteSpace(request.ZoneName) ? null : request.ZoneName.Trim(),
                PricePerKm = request.PricePerKm,
                TripRate = request.TripRate,
                VehicleUnitRate = request.VehicleUnitRate,
                DriverPayPerKm = request.DriverPayPerKm,
                DriverFixedPay = request.DriverFixedPay,
                DriverPercentagePay = request.DriverPercentagePay,
                OtherCharge = request.OtherCharge,
                IsReturnLeg = request.IsReturnLeg,
                EffectiveFromUtc = request.EffectiveFromUtc,
                IsActive = request.IsActive,
                Notes = string.IsNullOrWhiteSpace(request.Notes) ? null : request.Notes.Trim(),
                CreatedAtUtc = nowUtc,
                CreatedBy = actor
            };
            _dbContext.VehicleRouteTariffConfigRecords.Add(entity);
        }
        else
        {
            entity.VehicleCategory = request.VehicleCategory.Trim();
            entity.TripType = request.TripType.Trim();
            entity.CargoType = request.CargoType.Trim();
            entity.Modality = request.Modality.Trim();
            entity.ClientName = request.ClientName.Trim();
            entity.CorridorName = string.IsNullOrWhiteSpace(request.CorridorName) ? null : request.CorridorName.Trim();
            entity.ZoneName = string.IsNullOrWhiteSpace(request.ZoneName) ? null : request.ZoneName.Trim();
            entity.PricePerKm = request.PricePerKm;
            entity.TripRate = request.TripRate;
            entity.VehicleUnitRate = request.VehicleUnitRate;
            entity.DriverPayPerKm = request.DriverPayPerKm;
            entity.DriverFixedPay = request.DriverFixedPay;
            entity.DriverPercentagePay = request.DriverPercentagePay;
            entity.OtherCharge = request.OtherCharge;
            entity.IsReturnLeg = request.IsReturnLeg;
            entity.EffectiveFromUtc = request.EffectiveFromUtc;
            entity.IsActive = request.IsActive;
            entity.Notes = string.IsNullOrWhiteSpace(request.Notes) ? null : request.Notes.Trim();
            entity.UpdatedAtUtc = nowUtc;
            entity.UpdatedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<VehicleRouteTariffConfigLegacyDto>.Success(MapVehicleTariffDto(entity));
    }

    public async Task<Result<int>> BulkUpdateVehicleRouteTariffsLegacyAsync(
        BulkUpdateVehicleRouteTariffLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new BulkUpdateVehicleRouteTariffLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<int>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var query = _dbContext.VehicleRouteTariffConfigRecords
            .Where(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.ClientName == request.ClientName.Trim() && x.IsReturnLeg == request.IsReturnLeg);

        if (!string.IsNullOrWhiteSpace(request.CorridorName))
            query = query.Where(x => x.CorridorName == request.CorridorName.Trim());

        if (!string.IsNullOrWhiteSpace(request.ZoneName))
            query = query.Where(x => x.ZoneName == request.ZoneName.Trim());

        var rows = await query.ToListAsync(ct);
        if (rows.Count == 0)
            return Result<int>.Failure("No se encontraron tarifas coincidentes para actualización masiva.", "NOT_FOUND");

        var nowUtc = DateTime.UtcNow;
        var actor = request.User.Trim();
        foreach (var row in rows)
        {
            row.PricePerKm = request.PricePerKm;
            row.TripRate = request.TripRate;
            row.VehicleUnitRate = request.VehicleUnitRate;
            row.OtherCharge = request.OtherCharge;
            row.EffectiveFromUtc = request.EffectiveFromUtc;
            if (!string.IsNullOrWhiteSpace(request.Notes))
                row.Notes = request.Notes.Trim();
            row.UpdatedAtUtc = nowUtc;
            row.UpdatedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<int>.Success(rows.Count);
    }

    private static CommercialSalesAgreementBrowseLegacyDto MapSalesAgreementBrowseDto(CommercialSalesAgreementBrowseRecord x) =>
        new(x.Id, x.CompanyId, x.AgreementCode, x.AgreementName, x.BusinessUnitName, x.ClientName, x.OriginName, x.PositioningName, x.DestinationName, x.TripType, x.CargoType, x.DriverPayType, x.FreightCost, x.BillingKilometers, x.OperationalKilometers, x.BilledPercentage, x.HasCcpIngress, x.HasCcpTransfer, x.DoNotStampEmptyDispatch, x.Status);

    private static VehicleRouteTariffConfigLegacyDto MapVehicleTariffDto(VehicleRouteTariffConfigRecord x) =>
        new(x.Id, x.CompanyId, x.VehicleCategory, x.TripType, x.CargoType, x.Modality, x.ClientName, x.CorridorName, x.ZoneName, x.PricePerKm, x.TripRate, x.VehicleUnitRate, x.DriverPayPerKm, x.DriverFixedPay, x.DriverPercentagePay, x.OtherCharge, x.IsReturnLeg, x.EffectiveFromUtc, x.IsActive, x.Notes);
}
