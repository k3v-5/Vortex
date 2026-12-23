using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class FleetMasterService
{
    public async Task<Result<string>> UpdatePermisionarioEconomicNumberWave10Async(
        int companyId, UpdatePermisionarioUnitEcoWave10Request request, string user = "system", CancellationToken ct = default)
    {
        var eco = request.NewEconomicNumber.Trim().ToUpperInvariant();
        var unit = await _context.Units
            .FirstOrDefaultAsync(u => u.Id == request.UnitId && u.CompanyId == companyId && !u.IsDeleted, ct);
        if (unit == null)
            return Result<string>.Failure("Unidad permisionario no encontrada.", "UNIT_NOT_FOUND");

        var dup = await _context.Units
            .AsNoTracking()
            .AnyAsync(u => u.CompanyId == companyId && u.Id != unit.Id && !u.IsDeleted && u.EconomicNumber == eco, ct);
        if (dup)
            return Result<string>.Failure($"El numero economico {eco} ya esta asignado.", "DUPLICATE_ECO");

        unit.EconomicNumber = eco;
        unit.UpdatedAtUtc = DateTime.UtcNow;
        unit.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "system" : user;
        await _context.SaveChangesAsync(ct);

        return Result<string>.Success($"Numero economico actualizado a {eco}.");
    }

    public async Task<Result<string>> ToggleEnterpriseKpiChartWave10Async(
        int companyId, ToggleEnterpriseKpiChartWave10Request request, string user = "system", CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;
        var existing = await _context.DigitalAttachmentRecords
            .FirstOrDefaultAsync(d => d.CompanyId == companyId && d.EntityType == "KPI_MOVIL" && d.EntityId == request.ChartCode && !d.IsDeleted, ct);
        if (existing == null)
        {
            _context.DigitalAttachmentRecords.Add(new DigitalAttachmentRecord
            {
                CompanyId = companyId,
                EntityType = "KPI_MOVIL",
                EntityId = request.ChartCode.Trim(),
                Folio = $"KPI-{request.ChartCode.Trim()}",
                DocumentCategory = "GraficaKpiEmpresa",
                DocumentTypeName = request.Enabled ? "ACTIVA" : "INACTIVA",
                FileName = request.ChartCode.Trim(),
                FilePath = "/kpi-config",
                ValidationStatus = request.Enabled ? "Vigente" : "Deshabilitada",
                CreatedAtUtc = now,
                CreatedBy = string.IsNullOrWhiteSpace(user) ? "system" : user
            });
        }
        else
        {
            existing.ValidationStatus = request.Enabled ? "Vigente" : "Deshabilitada";
            existing.UpdatedAtUtc = now;
            existing.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "system" : user;
        }
        await _context.SaveChangesAsync(ct);

        return Result<string>.Success($"Grafica KPI {request.ChartCode} {(request.Enabled ? "habilitada" : "deshabilitada")}.");
    }

    public async Task<Result<int>> ManageForeignContainerAttachmentWave10Async(
        int companyId, ManageDigitalAttachmentWave10Request request, string user = "system", CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;
        if (request.IsDelete)
        {
            var att = await _context.DigitalAttachmentRecords
                .FirstOrDefaultAsync(a => a.Id == request.AttachmentId && a.CompanyId == companyId && !a.IsDeleted, ct);
            if (att == null)
                return Result<int>.Failure("Evidencia de caja extranjera no encontrada.", "ATTACHMENT_NOT_FOUND");

            att.IsDeleted = true;
            att.DeletedAtUtc = now;
            att.DeletedBy = string.IsNullOrWhiteSpace(user) ? "system" : user;
            await _context.SaveChangesAsync(ct);
            return Result<int>.Success(att.Id);
        }

        var doc = new DigitalAttachmentRecord
        {
            CompanyId = companyId,
            EntityType = "CAJA_EXTRANJERA",
            EntityId = request.EntityId,
            Folio = $"CAJ-{request.EntityId}",
            DocumentCategory = "EvidenciaMovCajaExtranjera",
            DocumentTypeName = request.DocumentTypeName,
            FileName = request.FileName,
            FilePath = request.FilePath,
            ValidationStatus = "Vigente",
            CreatedAtUtc = now,
            CreatedBy = string.IsNullOrWhiteSpace(user) ? "system" : user
        };

        _context.DigitalAttachmentRecords.Add(doc);
        await _context.SaveChangesAsync(ct);
        return Result<int>.Success(doc.Id);
    }
}
