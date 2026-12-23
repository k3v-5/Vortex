using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class MobileTelephonyService
{
    public async Task<Result<TelephonyReportWave02Dto>> QueryTelephonyReportWave02Async(
        int companyId,
        string? employeeSearch = null,
        string? phoneNumber = null,
        string? accountNumber = null,
        bool? parentAccountOnly = null,
        string? status = null,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<TelephonyReportWave02Dto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var devices = await _dbContext.MobileTelephonyDevices
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(d => !d.IsDeleted && d.CompanyId == companyId)
            .ToDictionaryAsync(d => d.Id, cancellationToken);

        var sims = await _dbContext.MobileTelephonySimChips
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(s => !s.IsDeleted && s.CompanyId == companyId)
            .ToDictionaryAsync(s => s.Id, cancellationToken);

        var accounts = await _dbContext.MobileTelephonyCorporateAccounts
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(a => !a.IsDeleted && a.CompanyId == companyId)
            .ToDictionaryAsync(a => a.Id, cancellationToken);

        var query = _dbContext.MobileTelephonyAssignments
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(a => !a.IsDeleted && a.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(employeeSearch))
        {
            var term = employeeSearch.Trim();
            query = query.Where(a => a.EmployeeFullName.Contains(term) || a.AssignmentFolio.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(phoneNumber))
        {
            var term = phoneNumber.Trim();
            query = query.Where(a => a.SimChipPhoneNumber.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            var st = status.Trim().ToUpperInvariant();
            query = query.Where(a => a.Status.ToUpper() == st);
        }

        var rows = await query.OrderByDescending(a => a.AssignmentDateUtc).ToListAsync(cancellationToken);

        var items = rows.Select(a =>
        {
            Domain.Entities.MobileTelephonyDevice? dev = null;
            if (a.DeviceId.HasValue)
                devices.TryGetValue(a.DeviceId.Value, out dev);

            Domain.Entities.MobileTelephonySimChip? sim = null;
            if (a.SimChipId.HasValue)
                sims.TryGetValue(a.SimChipId.Value, out sim);

            Domain.Entities.MobileTelephonyCorporateAccount? acct = null;
            if (sim?.CorporateAccountId is > 0)
                accounts.TryGetValue(sim.CorporateAccountId.Value, out acct);

            var corpNumber = acct?.AccountNumber ?? sim?.CorporateAccountNumber ?? string.Empty;
            var isParent = acct?.IsParentAccount ?? false;
            var carrierName = acct?.CarrierName ?? sim?.CarrierCompany ?? string.Empty;

            return new TelephonyReportItemWave02Dto(
                a.Id,
                a.AssignmentFolio,
                a.EmployeeId,
                a.EmployeeFullName,
                a.SimChipPhoneNumber,
                a.DeviceModelAndImei,
                dev?.Brand ?? string.Empty,
                dev?.Model ?? string.Empty,
                dev?.Imei ?? string.Empty,
                corpNumber,
                isParent,
                carrierName,
                a.AssignmentDateUtc,
                a.Status);
        }).Where(i =>
            (string.IsNullOrWhiteSpace(accountNumber)
                || i.CorporateAccountNumber.Contains(accountNumber.Trim(), StringComparison.OrdinalIgnoreCase))
            && (!parentAccountOnly.HasValue || i.IsParentAccount == parentAccountOnly.Value))
            .ToList();

        return Result<TelephonyReportWave02Dto>.Success(new TelephonyReportWave02Dto(companyId, items.Count, items));
    }
}
