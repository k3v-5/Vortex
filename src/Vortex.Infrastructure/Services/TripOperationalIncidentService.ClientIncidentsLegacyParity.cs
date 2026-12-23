using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class TripOperationalIncidentService
{
    public async Task<Result<IReadOnlyList<ClientIncidentTypeLegacyDto>>> GetClientIncidentTypesLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<ClientIncidentTypeLegacyDto>>.Failure("Empresa requerida.");

        var list = await _dbContext.ClientOperationalIncidentTypes.IgnoreQueryFilters().AsNoTracking()
            .Where(t => !t.IsDeleted && t.CompanyId == companyId)
            .OrderBy(t => t.Description)
            .Select(t => new ClientIncidentTypeLegacyDto(t.Id, t.Code, t.Description, t.OperationType))
            .ToListAsync(ct);

        return Result<IReadOnlyList<ClientIncidentTypeLegacyDto>>.Success(list);
    }

    public async Task<Result<IReadOnlyList<ClientIncidentReportLegacyDto>>> ListClientIncidentReportsLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<ClientIncidentReportLegacyDto>>.Failure("Empresa requerida.");

        var items = await _dbContext.ClientIncidentReportRecords.IgnoreQueryFilters().AsNoTracking()
            .Where(r => !r.IsDeleted && r.CompanyId == companyId)
            .OrderByDescending(r => r.Id)
            .Select(r => new ClientIncidentReportLegacyDto(
                r.Id, r.CompanyId, r.ReporterEmployeeId, r.ReporterName, r.IncidentDateUtc,
                r.Hour, r.Minute, r.EmployeeId, r.EmployeeName, r.ClientId, r.ClientName,
                r.UnitId, r.UnitCode, r.OperatorComment, r.IncidentComment, r.ClientIncidentTypeId,
                r.Status, null))
            .ToListAsync(ct);

        return Result<IReadOnlyList<ClientIncidentReportLegacyDto>>.Success(items);
    }

    public async Task<Result<ClientIncidentReportLegacyDto>> GetClientIncidentReportByIdLegacyAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<ClientIncidentReportLegacyDto>.Failure("Empresa requerida.");

        var item = await _dbContext.ClientIncidentReportRecords.IgnoreQueryFilters().AsNoTracking()
            .FirstOrDefaultAsync(r => !r.IsDeleted && r.CompanyId == companyId && r.Id == id, ct);

        if (item is null)
            return Result<ClientIncidentReportLegacyDto>.Failure("Incidencia de cliente no encontrada.");

        return Result<ClientIncidentReportLegacyDto>.Success(MapClientIncidentDto(item));
    }

    public async Task<Result<ClientIncidentReportLegacyDto>> SaveClientIncidentReportLegacyAsync(
        int companyId,
        SaveClientIncidentReportLegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<ClientIncidentReportLegacyDto>.Failure("Empresa requerida.");
        if (request.Hour < 0 || request.Hour >= 24 || request.Minute < 0 || request.Minute >= 60)
            return Result<ClientIncidentReportLegacyDto>.Failure("La hora no puede ser mayor a 23:59");
        if (request.ClientIncidentTypeId <= 0)
            return Result<ClientIncidentReportLegacyDto>.Failure("Tipo de incidencia de cliente requerido.");

        var reporterName = request.ReporterName?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(reporterName) && request.ReporterEmployeeId > 0)
        {
            reporterName = await _dbContext.Employees.IgnoreQueryFilters().AsNoTracking()
                .Where(e => !e.IsDeleted && e.CompanyId == companyId && e.Id == request.ReporterEmployeeId)
                .Select(e => e.FullName)
                .FirstOrDefaultAsync(ct) ?? string.Empty;
        }

        var employeeName = request.EmployeeName?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(employeeName) && request.EmployeeId > 0)
        {
            employeeName = await _dbContext.Employees.IgnoreQueryFilters().AsNoTracking()
                .Where(e => !e.IsDeleted && e.CompanyId == companyId && e.Id == request.EmployeeId)
                .Select(e => e.FullName)
                .FirstOrDefaultAsync(ct) ?? string.Empty;
        }

        var clientName = request.ClientName?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(clientName) && request.ClientId > 0)
        {
            clientName = await _dbContext.Customers.IgnoreQueryFilters().AsNoTracking()
                .Where(c => !c.IsDeleted && c.CompanyId == companyId && c.Id == request.ClientId)
                .Select(c => !string.IsNullOrWhiteSpace(c.TradeName) ? c.TradeName : c.LegalName)
                .FirstOrDefaultAsync(ct) ?? string.Empty;
        }

        var unitCode = request.UnitCode?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(unitCode) && request.UnitId > 0)
        {
            unitCode = await _dbContext.Units.IgnoreQueryFilters().AsNoTracking()
                .Where(u => !u.IsDeleted && u.CompanyId == companyId && u.Id == request.UnitId)
                .Select(u => u.EconomicNumber)
                .FirstOrDefaultAsync(ct) ?? string.Empty;
        }

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;

        ClientIncidentReportRecord record;
        if (request.Id > 0)
        {
            var existing = await _dbContext.ClientIncidentReportRecords.IgnoreQueryFilters()
                .FirstOrDefaultAsync(r => !r.IsDeleted && r.CompanyId == companyId && r.Id == request.Id, ct);
            if (existing is null)
                return Result<ClientIncidentReportLegacyDto>.Failure("Incidencia de cliente no encontrada.");
            record = existing;
            record.UpdatedAtUtc = now;
            record.UpdatedBy = actor;
        }
        else
        {
            record = new ClientIncidentReportRecord
            {
                CompanyId = companyId,
                Status = "ACTIVO",
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            await _dbContext.ClientIncidentReportRecords.AddAsync(record, ct);
        }

        record.ReporterEmployeeId = request.ReporterEmployeeId;
        record.ReporterName = reporterName;
        record.IncidentDateUtc = request.IncidentDateUtc;
        record.Hour = request.Hour;
        record.Minute = request.Minute;
        record.EmployeeId = request.EmployeeId;
        record.EmployeeName = employeeName;
        record.ClientId = request.ClientId;
        record.ClientName = clientName;
        record.UnitId = request.UnitId;
        record.UnitCode = unitCode;
        record.OperatorComment = request.OperatorComment?.Trim() ?? string.Empty;
        record.IncidentComment = request.IncidentComment?.Trim() ?? string.Empty;
        record.ClientIncidentTypeId = request.ClientIncidentTypeId;

        await _dbContext.SaveChangesAsync(ct);

        return Result<ClientIncidentReportLegacyDto>.Success(
            MapClientIncidentDto(record, "Incidencia guardada correctamente."));
    }

    public async Task<Result<string>> DeleteClientIncidentReportLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.");

        var item = await _dbContext.ClientIncidentReportRecords.IgnoreQueryFilters()
            .FirstOrDefaultAsync(r => !r.IsDeleted && r.CompanyId == companyId && r.Id == id, ct);

        if (item is null)
            return Result<string>.Failure("Incidencia de cliente no encontrada.");

        item.IsDeleted = true;
        item.Status = "INACTIVO";
        item.DeletedAtUtc = DateTime.UtcNow;
        item.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success("Incidencia eliminada correctamente.");
    }

    private static ClientIncidentReportLegacyDto MapClientIncidentDto(
        ClientIncidentReportRecord record,
        string? message = null) =>
        new(
            record.Id,
            record.CompanyId,
            record.ReporterEmployeeId,
            record.ReporterName,
            record.IncidentDateUtc,
            record.Hour,
            record.Minute,
            record.EmployeeId,
            record.EmployeeName,
            record.ClientId,
            record.ClientName,
            record.UnitId,
            record.UnitCode,
            record.OperatorComment,
            record.IncidentComment,
            record.ClientIncidentTypeId,
            record.Status,
            message);
}
