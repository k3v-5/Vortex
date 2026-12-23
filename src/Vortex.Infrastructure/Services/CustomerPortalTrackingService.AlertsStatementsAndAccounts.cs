using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Common.Results;
using Vortex.Application.Features.CustomerPortalTracking.Dtos;
using Vortex.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Vortex.Infrastructure.Services;

public partial class CustomerPortalTrackingService
{
    public async Task<Result<SuatSecurityAlertDto>> ResolveSuatAlertAsync(int companyId, ResolveSuatAlertRequest request, CancellationToken cancellationToken = default)
    {
        var alert = await _dbContext.SuatSecurityAlerts
            .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.Id == request.AlertId, cancellationToken);

        if (alert == null)
        {
            return Result<SuatSecurityAlertDto>.Failure($"No se encontró la alerta SUAT ID {request.AlertId}.");
        }

        alert.IsResolved = true;
        alert.ResolvedAtUtc = DateTime.UtcNow;
        alert.ResolutionNotes = request.ResolutionNotes;
        alert.ResolvedBy = request.ResolvedBy;

        await _dbContext.SaveChangesAsync(cancellationToken);

        var dto = new SuatSecurityAlertDto(
            alert.Id,
            alert.CompanyId,
            alert.ShipmentId,
            alert.ShipmentFolio,
            alert.VehicleUnitEconomic,
            alert.AlertType,
            alert.Severity,
            alert.TriggeredAtUtc,
            alert.Latitude,
            alert.Longitude,
            alert.LocationDescription,
            alert.IsResolved,
            alert.ResolvedAtUtc,
            alert.ResolutionNotes,
            alert.ResolvedBy
        );

        return Result<SuatSecurityAlertDto>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<SuatSecurityAlertDto>>> GetActiveSuatAlertsAsync(int companyId, CancellationToken cancellationToken = default)
    {
        var items = await _dbContext.SuatSecurityAlerts
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsResolved)
            .OrderByDescending(x => x.TriggeredAtUtc)
            .ToListAsync(cancellationToken);

        var dtos = items.Select(x => new SuatSecurityAlertDto(
            x.Id,
            x.CompanyId,
            x.ShipmentId,
            x.ShipmentFolio,
            x.VehicleUnitEconomic,
            x.AlertType,
            x.Severity,
            x.TriggeredAtUtc,
            x.Latitude,
            x.Longitude,
            x.LocationDescription,
            x.IsResolved,
            x.ResolvedAtUtc,
            x.ResolutionNotes,
            x.ResolvedBy
        )).ToList();

        return Result<IReadOnlyList<SuatSecurityAlertDto>>.Success(dtos);
    }

    public async Task<PagedResult<CustomerAccountStatementItemDto>> GetAccountStatementItemsPagedAsync(
        int companyId,
        int? customerId,
        string? status,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.CustomerAccountStatementItems
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId);

        if (customerId.HasValue && customerId.Value > 0)
        {
            query = query.Where(x => x.CustomerId == customerId.Value);
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(x => x.Status == status);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(x => x.IssueDate)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        var dtos = items.Select(x => new CustomerAccountStatementItemDto(
            x.Id,
            x.CompanyId,
            x.CustomerId,
            x.CustomerName,
            x.InvoiceFolio,
            x.FiscalUuid,
            x.IssueDate,
            x.DueDate,
            x.TotalAmount,
            x.BalancePending,
            x.Currency,
            x.Status,
            x.OverdueDays
        )).ToList();

        return new PagedResult<CustomerAccountStatementItemDto>(dtos, totalCount, pageNumber, pageSize);
    }

    public async Task<Result<IReadOnlyList<CustomerPaymentReceiptDto>>> GetCustomerPaymentReceiptsAsync(int companyId, int customerId, CancellationToken cancellationToken = default)
    {
        var items = await _dbContext.CustomerPaymentReceipts
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && x.CustomerId == customerId)
            .OrderByDescending(x => x.PaymentDate)
            .ToListAsync(cancellationToken);

        var dtos = items.Select(x => new CustomerPaymentReceiptDto(
            x.Id,
            x.CompanyId,
            x.CustomerId,
            x.PaymentFolio,
            x.PaymentDate,
            x.TotalPaidAmount,
            x.Currency,
            x.PaymentMethodSat,
            x.BankName,
            x.TransactionReference,
            x.AssociatedInvoices
        )).ToList();

        return Result<IReadOnlyList<CustomerPaymentReceiptDto>>.Success(dtos);
    }

    public async Task<Result<CustomerGeofenceLocationDto>> CreateGeofenceLocationAsync(int companyId, CreateCustomerGeofenceRequest request, CancellationToken cancellationToken = default)
    {
        var entity = new CustomerGeofenceLocation
        {
            CompanyId = companyId,
            CustomerId = request.CustomerId,
            LocationName = request.LocationName,
            LocationType = request.LocationType,
            Latitude = request.Latitude,
            Longitude = request.Longitude,
            RadiusMeters = request.RadiusMeters,
            FullAddress = request.FullAddress,
            NotifyOnEntry = request.NotifyOnEntry,
            NotifyOnExit = request.NotifyOnExit,
            IsActive = true
        };

        _dbContext.CustomerGeofenceLocations.Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var dto = new CustomerGeofenceLocationDto(
            entity.Id,
            entity.CompanyId,
            entity.CustomerId,
            entity.LocationName,
            entity.LocationType,
            entity.Latitude,
            entity.Longitude,
            entity.RadiusMeters,
            entity.FullAddress,
            entity.NotifyOnEntry,
            entity.NotifyOnExit,
            entity.IsActive
        );

        return Result<CustomerGeofenceLocationDto>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<CustomerGeofenceLocationDto>>> GetCustomerGeofencesAsync(int companyId, int? customerId, CancellationToken cancellationToken = default)
    {
        var query = _dbContext.CustomerGeofenceLocations
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && x.IsActive);

        if (customerId.HasValue && customerId.Value > 0)
        {
            query = query.Where(x => x.CustomerId == customerId.Value);
        }

        var items = await query.OrderBy(x => x.LocationName).ToListAsync(cancellationToken);

        var dtos = items.Select(x => new CustomerGeofenceLocationDto(
            x.Id,
            x.CompanyId,
            x.CustomerId,
            x.LocationName,
            x.LocationType,
            x.Latitude,
            x.Longitude,
            x.RadiusMeters,
            x.FullAddress,
            x.NotifyOnEntry,
            x.NotifyOnExit,
            x.IsActive
        )).ToList();

        return Result<IReadOnlyList<CustomerGeofenceLocationDto>>.Success(dtos);
    }

    public async Task<Result<CustomerPortalAccountDto>> CreatePortalAccountAsync(int companyId, CreateCustomerPortalAccountRequest request, CancellationToken cancellationToken = default)
    {
        var exists = await _dbContext.CustomerPortalAccounts
            .AnyAsync(x => x.CompanyId == companyId && x.Username == request.Username, cancellationToken);

        if (exists)
        {
            return Result<CustomerPortalAccountDto>.Failure($"Ya existe una cuenta de portal con el usuario '{request.Username}'.");
        }

        var entity = new CustomerPortalAccount
        {
            CompanyId = companyId,
            Username = request.Username,
            Email = request.Email,
            PasswordHash = "HASH_" + Guid.NewGuid().ToString("N")[..12],
            CustomerId = request.CustomerId,
            CustomerName = request.CustomerName,
            ContactName = request.ContactName,
            PhoneNumber = request.PhoneNumber,
            IsActive = true,
            AllowedModules = request.AllowedModules,
            RestrictToOwnBranches = request.RestrictToOwnBranches,
            AllowedBranchCodes = request.AllowedBranchCodes
        };

        _dbContext.CustomerPortalAccounts.Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var dto = new CustomerPortalAccountDto(
            entity.Id,
            entity.CompanyId,
            entity.Username,
            entity.Email,
            entity.CustomerId,
            entity.CustomerName,
            entity.ContactName,
            entity.PhoneNumber,
            entity.IsActive,
            entity.LastLoginUtc,
            entity.AllowedModules,
            entity.RestrictToOwnBranches,
            entity.AllowedBranchCodes
        );

        return Result<CustomerPortalAccountDto>.Success(dto);
    }

    public async Task<PagedResult<CustomerPortalAccountDto>> GetPortalAccountsPagedAsync(
        int companyId,
        int? customerId,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.CustomerPortalAccounts
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId);

        if (customerId.HasValue && customerId.Value > 0)
        {
            query = query.Where(x => x.CustomerId == customerId.Value);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderBy(x => x.CustomerName)
            .ThenBy(x => x.Username)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        var dtos = items.Select(x => new CustomerPortalAccountDto(
            x.Id,
            x.CompanyId,
            x.Username,
            x.Email,
            x.CustomerId,
            x.CustomerName,
            x.ContactName,
            x.PhoneNumber,
            x.IsActive,
            x.LastLoginUtc,
            x.AllowedModules,
            x.RestrictToOwnBranches,
            x.AllowedBranchCodes
        )).ToList();

        return new PagedResult<CustomerPortalAccountDto>(dtos, totalCount, pageNumber, pageSize);
    }
}
