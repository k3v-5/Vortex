using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Features.TollAudit;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class TollAuditService : ITollAuditService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly ITenantContext _tenantContext;
    private readonly ILogger<TollAuditService> _logger;

    public TollAuditService(
        VortexDbContext dbContext,
        ITenantPolicyProvider policyProvider,
        ITenantContext tenantContext,
        ILogger<TollAuditService> logger)
    {
        _dbContext = dbContext;
        _policyProvider = policyProvider;
        _tenantContext = tenantContext;
        _logger = logger;
    }

    private int CurrentCompanyId => _tenantContext.CurrentCompanyId > 0 ? _tenantContext.CurrentCompanyId : 1;

    #region Toll Booths (Casetas)

    public async Task<Result<List<ElectronicTollBoothDto>>> GetAllBoothsAsync(CancellationToken ct = default)
    {
        var booths = await _dbContext.ElectronicTollBooths
            .AsNoTracking()
            .OrderBy(b => b.Name)
            .ToListAsync(ct);

        var dtos = booths.Select(MapToBoothDto).ToList();
        return Result<List<ElectronicTollBoothDto>>.Success(dtos);
    }

    public async Task<Result<ElectronicTollBoothDto>> GetBoothByIdAsync(int id, CancellationToken ct = default)
    {
        var booth = await _dbContext.ElectronicTollBooths
            .AsNoTracking()
            .FirstOrDefaultAsync(b => b.Id == id, ct);

        if (booth == null)
            return Result<ElectronicTollBoothDto>.Failure($"No se encontró la caseta de peaje con ID {id}.");

        return Result<ElectronicTollBoothDto>.Success(MapToBoothDto(booth));
    }

    public async Task<Result<ElectronicTollBoothDto>> CreateBoothAsync(CreateTollBoothCommand command, CancellationToken ct = default)
    {
        if (command == null)
            return Result<ElectronicTollBoothDto>.Failure("El comando de creación no puede ser nulo.");

        string normalizedCode = command.Code?.Trim().ToUpperInvariant() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(normalizedCode))
            return Result<ElectronicTollBoothDto>.Failure("El código de la caseta es obligatorio.");

        bool exists = await _dbContext.ElectronicTollBooths.AnyAsync(b => b.Code.ToUpper() == normalizedCode, ct);
        if (exists)
            return Result<ElectronicTollBoothDto>.Failure($"Ya existe una caseta registrada con el código '{normalizedCode}'.");

        var booth = new ElectronicTollBooth
        {
            CompanyId = CurrentCompanyId,
            Code = normalizedCode,
            Name = command.Name?.Trim() ?? string.Empty,
            SctName = command.SctName?.Trim() ?? string.Empty,
            ConcessionaireProviderId = command.ConcessionaireProviderId,
            ProviderName = command.ProviderName?.Trim() ?? string.Empty,
            RouteType = command.RouteType?.Trim() ?? "Cruce",
            StandardAxleClass = command.StandardAxleClass?.Trim() ?? "C5",
            Rate2Axles = command.Rate2Axles,
            Rate3Axles = command.Rate3Axles,
            Rate4Axles = command.Rate4Axles,
            Rate5Axles = command.Rate5Axles,
            Rate6Axles = command.Rate6Axles,
            Rate7Axles = command.Rate7Axles,
            Rate8Axles = command.Rate8Axles,
            Rate9Axles = command.Rate9Axles,
            TaxRate = command.TaxRate > 0 ? command.TaxRate : 0.16m,
            IsActive = true,
            Latitude = command.Latitude,
            Longitude = command.Longitude,
            Comments = command.Comments?.Trim() ?? string.Empty
        };

        _dbContext.ElectronicTollBooths.Add(booth);
        await _dbContext.SaveChangesAsync(ct);

        _logger.LogInformation("Caseta de peaje {Code} creada exitosamente con ID {Id}.", booth.Code, booth.Id);
        return Result<ElectronicTollBoothDto>.Success(MapToBoothDto(booth));
    }

    public async Task<Result<ElectronicTollBoothDto>> UpdateBoothAsync(UpdateTollBoothCommand command, CancellationToken ct = default)
    {
        if (command == null)
            return Result<ElectronicTollBoothDto>.Failure("El comando de actualización no puede ser nulo.");

        var booth = await _dbContext.ElectronicTollBooths.FirstOrDefaultAsync(b => b.Id == command.Id, ct);
        if (booth == null)
            return Result<ElectronicTollBoothDto>.Failure($"No se encontró la caseta de peaje con ID {command.Id}.");

        booth.Name = command.Name?.Trim() ?? booth.Name;
        booth.SctName = command.SctName?.Trim() ?? booth.SctName;
        booth.ProviderName = command.ProviderName?.Trim() ?? booth.ProviderName;
        booth.RouteType = command.RouteType?.Trim() ?? booth.RouteType;
        booth.StandardAxleClass = command.StandardAxleClass?.Trim() ?? booth.StandardAxleClass;
        booth.Rate2Axles = command.Rate2Axles;
        booth.Rate3Axles = command.Rate3Axles;
        booth.Rate4Axles = command.Rate4Axles;
        booth.Rate5Axles = command.Rate5Axles;
        booth.Rate6Axles = command.Rate6Axles;
        booth.Rate7Axles = command.Rate7Axles;
        booth.Rate8Axles = command.Rate8Axles;
        booth.Rate9Axles = command.Rate9Axles;
        booth.TaxRate = command.TaxRate;
        booth.IsActive = command.IsActive;
        booth.Latitude = command.Latitude;
        booth.Longitude = command.Longitude;
        booth.Comments = command.Comments?.Trim() ?? booth.Comments;

        await _dbContext.SaveChangesAsync(ct);

        _logger.LogInformation("Caseta de peaje {Code} actualizada exitosamente.", booth.Code);
        return Result<ElectronicTollBoothDto>.Success(MapToBoothDto(booth));
    }

    #endregion

    #region Toll Tags & Vehicle Assignments

    public async Task<Result<List<TollTagDto>>> GetAllTagsAsync(CancellationToken ct = default)
    {
        var tags = await _dbContext.TollAuditDeviceTags
            .AsNoTracking()
            .OrderBy(t => t.TagNumber)
            .ToListAsync(ct);

        var dtos = tags.Select(t => new TollTagDto(
            t.Id,
            t.CompanyId,
            t.TagNumber,
            t.Provider,
            t.SerialNumber,
            t.Status,
            t.Balance,
            t.LastRechargeDateUtc,
            t.Comments
        )).ToList();

        return Result<List<TollTagDto>>.Success(dtos);
    }

    public async Task<Result<TollTagDto>> CreateTagAsync(RegisterTollTagCommand command, CancellationToken ct = default)
    {
        if (command == null)
            return Result<TollTagDto>.Failure("El comando de registro de TAG no puede ser nulo.");

        string tagNum = command.TagNumber?.Trim().ToUpperInvariant() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(tagNum))
            return Result<TollTagDto>.Failure("El número identificador de TAG es obligatorio.");

        bool exists = await _dbContext.TollAuditDeviceTags.AnyAsync(t => t.TagNumber.ToUpper() == tagNum, ct);
        if (exists)
            return Result<TollTagDto>.Failure($"Ya existe un TAG registrado con el número '{tagNum}'.");

        var tag = new TollAuditDeviceTag
        {
            CompanyId = CurrentCompanyId,
            TagNumber = tagNum,
            Provider = command.Provider?.Trim() ?? "IAVE",
            SerialNumber = command.SerialNumber?.Trim() ?? string.Empty,
            Balance = command.InitialBalance,
            Status = TollTagStatus.Active,
            Comments = command.Comments?.Trim() ?? string.Empty,
            LastRechargeDateUtc = DateTime.UtcNow
        };

        _dbContext.TollAuditDeviceTags.Add(tag);
        await _dbContext.SaveChangesAsync(ct);

        _logger.LogInformation("TAG {TagNumber} registrado exitosamente con saldo inicial {Balance}.", tag.TagNumber, tag.Balance);

        return Result<TollTagDto>.Success(new TollTagDto(
            tag.Id,
            tag.CompanyId,
            tag.TagNumber,
            tag.Provider,
            tag.SerialNumber,
            tag.Status,
            tag.Balance,
            tag.LastRechargeDateUtc,
            tag.Comments
        ));
    }

    public async Task<Result<VehicleTagAssignmentDto>> AssignTagToVehicleAsync(AssignTagToVehicleCommand command, CancellationToken ct = default)
    {
        if (command == null)
            return Result<VehicleTagAssignmentDto>.Failure("El comando de asignación no puede ser nulo.");

        var activeAssignments = await _dbContext.VehicleTagAssignments
            .Where(a => a.VehicleId == command.VehicleId && a.IsActive)
            .ToListAsync(ct);

        foreach (var old in activeAssignments)
        {
            old.IsActive = false;
            old.UnassignedDateUtc = DateTime.UtcNow;
        }

        var assignment = new VehicleTagAssignment
        {
            CompanyId = CurrentCompanyId,
            VehicleId = command.VehicleId,
            EconomicNumber = command.EconomicNumber?.Trim() ?? string.Empty,
            VehiclePlate = command.VehiclePlate?.Trim() ?? string.Empty,
            TagId = command.TagId,
            TagNumber = command.TagNumber?.Trim() ?? string.Empty,
            TagProvider = command.TagProvider?.Trim() ?? "IAVE",
            AssignedDateUtc = DateTime.UtcNow,
            IsActive = true,
            AssignedBy = "USER_SESSION",
            Comments = command.Comments?.Trim() ?? string.Empty
        };

        _dbContext.VehicleTagAssignments.Add(assignment);
        await _dbContext.SaveChangesAsync(ct);

        _logger.LogInformation("TAG {TagNumber} asignado a unidad {Unit}.", assignment.TagNumber, assignment.EconomicNumber);

        return Result<VehicleTagAssignmentDto>.Success(new VehicleTagAssignmentDto(
            assignment.Id,
            assignment.CompanyId,
            assignment.VehicleId,
            assignment.EconomicNumber,
            assignment.VehiclePlate,
            assignment.TagId,
            assignment.TagNumber,
            assignment.TagProvider,
            assignment.AssignedDateUtc,
            assignment.UnassignedDateUtc,
            assignment.IsActive,
            assignment.AssignedBy,
            assignment.Comments
        ));
    }

    public async Task<Result<List<VehicleTagAssignmentDto>>> GetVehicleTagAssignmentsAsync(int? vehicleId = null, CancellationToken ct = default)
    {
        var query = _dbContext.VehicleTagAssignments.AsNoTracking().AsQueryable();

        if (vehicleId.HasValue && vehicleId.Value > 0)
            query = query.Where(a => a.VehicleId == vehicleId.Value);

        var list = await query
            .OrderByDescending(a => a.AssignedDateUtc)
            .ToListAsync(ct);

        var dtos = list.Select(a => new VehicleTagAssignmentDto(
            a.Id,
            a.CompanyId,
            a.VehicleId,
            a.EconomicNumber,
            a.VehiclePlate,
            a.TagId,
            a.TagNumber,
            a.TagProvider,
            a.AssignedDateUtc,
            a.UnassignedDateUtc,
            a.IsActive,
            a.AssignedBy,
            a.Comments
        )).ToList();

        return Result<List<VehicleTagAssignmentDto>>.Success(dtos);
    }

    #endregion
}
