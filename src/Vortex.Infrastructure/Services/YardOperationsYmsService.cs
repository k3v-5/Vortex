using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Features.YardOperationsYms.Dtos;
using Vortex.Application.Features.YardOperationsYms.Services;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class YardOperationsYmsService : IYardOperationsYmsService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _tenantPolicyProvider;
    private readonly ILogger<YardOperationsYmsService> _logger;

    public YardOperationsYmsService(
        VortexDbContext dbContext,
        ITenantPolicyProvider tenantPolicyProvider,
        ILogger<YardOperationsYmsService> logger)
    {
        _dbContext = dbContext;
        _tenantPolicyProvider = tenantPolicyProvider;
        _logger = logger;
    }

    public async Task<Result<YardDashboardKpisDto>> GetDashboardKpisAsync(int? terminalId, CancellationToken ct = default)
    {
        var companyId = _dbContext.CurrentCompanyId != 0 ? _dbContext.CurrentCompanyId : 1;

        var termQuery = _dbContext.YardTerminals.Where(t => t.CompanyId == companyId);
        var stayQuery = _dbContext.YardVehicleStayRecords.Where(s => s.CompanyId == companyId);
        var slotQuery = _dbContext.YardParkingBaySlots.Where(s => s.CompanyId == companyId);
        var moveQuery = _dbContext.YardInternalMoveOrders.Where(m => m.CompanyId == companyId);
        var vouchQuery = _dbContext.YardManeuverVouchers.Where(v => v.CompanyId == companyId);
        var reconQuery = _dbContext.YardManeuverInvoiceReconciliations.Where(r => r.CompanyId == companyId);

        if (terminalId.HasValue && terminalId.Value > 0)
        {
            termQuery = termQuery.Where(t => t.Id == terminalId.Value);
            stayQuery = stayQuery.Where(s => s.TerminalId == terminalId.Value);
            vouchQuery = vouchQuery.Where(v => v.TerminalId == terminalId.Value);
        }

        var totalTerminals = await termQuery.CountAsync(ct);
        var activeVehicles = await stayQuery.CountAsync(s => s.Status == "IN_YARD", ct);
        var occupiedBays = await slotQuery.CountAsync(s => s.OccupancyStatus == "OCCUPIED", ct);
        var availableBays = await slotQuery.CountAsync(s => s.OccupancyStatus == "AVAILABLE", ct);
        var totalBays = occupiedBays + availableBays;
        var occupancyRate = totalBays > 0 ? Math.Round((decimal)occupiedBays / totalBays * 100m, 1) : 0m;
        var pendingMoves = await moveQuery.CountAsync(m => m.MoveStatus == "PENDING" || m.MoveStatus == "IN_PROGRESS", ct);
        var vouchersTotal = await vouchQuery.SumAsync(v => (decimal?)v.TotalAmount, ct) ?? 0m;
        var reconciledCount = await reconQuery.CountAsync(r => r.ReconciliationStatus == "CONCILIATED", ct);

        var kpis = new YardDashboardKpisDto(
            totalTerminals,
            activeVehicles,
            occupiedBays,
            availableBays,
            occupancyRate,
            pendingMoves,
            vouchersTotal,
            reconciledCount
        );

        return Result<YardDashboardKpisDto>.Success(kpis);
    }

    public async Task<Result<List<YardTerminalDto>>> GetTerminalsAsync(CancellationToken ct = default)
    {
        var companyId = _dbContext.CurrentCompanyId != 0 ? _dbContext.CurrentCompanyId : 1;

        var terminals = await _dbContext.YardTerminals
            .Include(t => t.ZoneBlocks)
            .Where(t => t.CompanyId == companyId)
            .OrderBy(t => t.TerminalCode)
            .ToListAsync(ct);

        var dtos = terminals.Select(t => new YardTerminalDto(
            t.Id,
            t.CompanyId,
            t.TerminalCode,
            t.Name,
            t.Address,
            t.City,
            t.State,
            t.Latitude,
            t.Longitude,
            t.TotalTractorCapacity,
            t.TotalTrailerCapacity,
            t.TotalReeferSlots,
            t.SurfaceSquareMeters,
            t.HasGateSecurity,
            t.HasScaleWim,
            t.Status,
            t.Remarks ?? string.Empty,
            t.ZoneBlocks.Count,
            0,
            t.TotalTractorCapacity + t.TotalTrailerCapacity
        )).ToList();

        return Result<List<YardTerminalDto>>.Success(dtos);
    }

    public async Task<Result<YardTerminalDto>> GetTerminalByIdAsync(int id, CancellationToken ct = default)
    {
        var companyId = _dbContext.CurrentCompanyId != 0 ? _dbContext.CurrentCompanyId : 1;

        var t = await _dbContext.YardTerminals
            .Include(x => x.ZoneBlocks)
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId, ct);

        if (t == null)
            return Result<YardTerminalDto>.Failure($"No se encontró la terminal con ID {id}.");

        var dto = new YardTerminalDto(
            t.Id,
            t.CompanyId,
            t.TerminalCode,
            t.Name,
            t.Address,
            t.City,
            t.State,
            t.Latitude,
            t.Longitude,
            t.TotalTractorCapacity,
            t.TotalTrailerCapacity,
            t.TotalReeferSlots,
            t.SurfaceSquareMeters,
            t.HasGateSecurity,
            t.HasScaleWim,
            t.Status,
            t.Remarks ?? string.Empty,
            t.ZoneBlocks.Count,
            0,
            t.TotalTractorCapacity + t.TotalTrailerCapacity
        );

        return Result<YardTerminalDto>.Success(dto);
    }

    public async Task<Result<YardTerminalDto>> CreateTerminalAsync(CreateYardTerminalRequest request, CancellationToken ct = default)
    {
        var companyId = _dbContext.CurrentCompanyId != 0 ? _dbContext.CurrentCompanyId : 1;

        var exists = await _dbContext.YardTerminals.AnyAsync(t => t.CompanyId == companyId && t.TerminalCode == request.TerminalCode, ct);
        if (exists)
            return Result<YardTerminalDto>.Failure($"Ya existe una terminal con el código {request.TerminalCode}.");

        var terminal = new YardTerminal
        {
            CompanyId = companyId,
            TerminalCode = request.TerminalCode,
            Name = request.Name,
            Address = request.Address,
            City = request.City,
            State = request.State,
            Latitude = request.Latitude,
            Longitude = request.Longitude,
            TotalTractorCapacity = request.TotalTractorCapacity,
            TotalTrailerCapacity = request.TotalTrailerCapacity,
            TotalReeferSlots = request.TotalReeferSlots,
            SurfaceSquareMeters = request.SurfaceSquareMeters,
            HasGateSecurity = request.HasGateSecurity,
            HasScaleWim = request.HasScaleWim,
            Status = "ACTIVE",
            Remarks = request.Remarks,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "API_USER"
        };

        _dbContext.YardTerminals.Add(terminal);
        await _dbContext.SaveChangesAsync(ct);

        return await GetTerminalByIdAsync(terminal.Id, ct);
    }

    internal static string GenerateHmacToken(string identifier, decimal amount) =>
        Vortex.Common.Security.AuditDigestHelper.ComputeHexUpper($"{identifier}:{amount:F2}:{DateTime.UtcNow:yyyyMMdd}");
}
