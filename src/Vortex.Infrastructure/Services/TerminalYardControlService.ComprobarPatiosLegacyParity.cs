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

public partial class TerminalYardControlService
{
    private const string MsgYardSelectExpense = "Es necesario seleccionar un Gasto!";
    private const string MsgYardAuthEditLock = "No puede modificar el gasto porque ya está autorizado.";
    private const string MsgYardAuthCancelLock = "No puede cancelar el gasto porque ya está autorizado.";
    private const string MsgYardMaxAmount = "El monto es mayor al Monto Maximo permitido para ese Gasto!";
    private const string MsgYardObservations = "La sección observaciones debe contener 1 palabras como mínimo.";
    private const string MsgYardArticulatedTeam = "¡Es necesario que el Operador este asignado a un Team Articulado!";
    private const string MsgYardAdded = "Gasto Agregado Correctamente";
    private const string MsgYardDeleted = "Eliminado Correctamente";

    public async Task<Result<YardExpenseComplementsSummaryLegacyDto>> GetYardExpenseComplementsLegacyAsync(
        int companyId,
        int? operatorId = null,
        bool hideLiquidated = false,
        CancellationToken ct = default)
    {
        var query = _context.YardExpenseComplementLegacyRecords
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId);

        if (operatorId.HasValue && operatorId.Value > 0)
            query = query.Where(x => x.OperatorId == operatorId.Value);

        var rows = await query.OrderByDescending(x => x.Id).ToListAsync(ct);

        var totalPagado = rows.Where(x => !x.IsDeleted && x.Status == "PAGADO").Sum(x => x.AmountMxn);
        var totalPendiente = rows.Where(x => !x.IsDeleted && x.Status == "PENDIENTE").Sum(x => x.AmountMxn);
        var totalAutorizado = rows.Where(x => !x.IsDeleted && x.Status == "AUTORIZADO").Sum(x => x.AmountMxn);
        var totalEliminado = rows.Where(x => x.IsDeleted || x.Status == "ELIMINADO").Sum(x => x.AmountMxn);

        var visibleRows = rows.Where(x => !x.IsDeleted && x.Status != "ELIMINADO" && (!hideLiquidated || !x.IsLiquidated));
        var items = visibleRows.Select(MapYardComplementDto).ToList();

        return Result<YardExpenseComplementsSummaryLegacyDto>.Success(new YardExpenseComplementsSummaryLegacyDto(
            TotalPagado: totalPagado,
            TotalPendiente: totalPendiente,
            TotalAutorizado: totalAutorizado,
            TotalEliminado: totalEliminado,
            Items: items));
    }

    public async Task<Result<(string Message, YardExpenseComplementLegacyDto Data)>> SaveYardExpenseComplementLegacyAsync(
        SaveYardExpenseComplementLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<(string, YardExpenseComplementLegacyDto)>.Failure("Empresa inválida.");

        YardExpenseComplementLegacyRecord? existing = null;
        if (request.Id > 0)
        {
            existing = await _context.YardExpenseComplementLegacyRecords
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == request.CompanyId && !x.IsDeleted, ct);
            if (existing is null)
                return Result<(string, YardExpenseComplementLegacyDto)>.Failure("Complemento de gasto de patio no encontrado.");
            if (existing.Status == "AUTORIZADO")
                return Result<(string, YardExpenseComplementLegacyDto)>.Failure(MsgYardAuthEditLock);
        }

        if (request.YardExpenseConceptId <= 0)
            return Result<(string, YardExpenseComplementLegacyDto)>.Failure(MsgYardSelectExpense);
        if (request.AmountMxn <= 0m)
            return Result<(string, YardExpenseComplementLegacyDto)>.Failure("El monto del gasto debe ser mayor a cero.");

        if (request.MaxAllowedAmountMxn > 0m)
        {
            if (request.AmountMxn > request.MaxAllowedAmountMxn)
                return Result<(string, YardExpenseComplementLegacyDto)>.Failure(MsgYardMaxAmount);

            var openSum = await _context.YardExpenseComplementLegacyRecords
                .IgnoreQueryFilters()
                .Where(x => x.CompanyId == request.CompanyId
                    && x.OperatorId == request.OperatorId
                    && x.YardExpenseConceptId == request.YardExpenseConceptId
                    && !x.IsDeleted
                    && !x.IsLiquidated
                    && x.Status != "ELIMINADO"
                    && x.Id != request.Id)
                .SumAsync(x => x.AmountMxn, ct);

            if (openSum + request.AmountMxn > request.MaxAllowedAmountMxn)
                return Result<(string, YardExpenseComplementLegacyDto)>.Failure(MsgYardMaxAmount);
        }

        var obsWords = (request.Observations ?? string.Empty)
            .Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries)
            .Length;
        if (obsWords < 1)
            return Result<(string, YardExpenseComplementLegacyDto)>.Failure(MsgYardObservations);

        if (request.RequiresArticulatedTeam && (request.TeamId <= 0 || request.TeamId == -2))
            return Result<(string, YardExpenseComplementLegacyDto)>.Failure(MsgYardArticulatedTeam);

        var user = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var conceptName = string.IsNullOrWhiteSpace(request.ConceptName) ? $"PATIO-{request.YardExpenseConceptId}" : request.ConceptName.Trim();
        var operatorName = string.IsNullOrWhiteSpace(request.OperatorName) ? $"OP-{request.OperatorId}" : request.OperatorName.Trim();

        if (existing is null)
        {
            existing = new YardExpenseComplementLegacyRecord
            {
                CompanyId = request.CompanyId,
                YardExpenseConceptId = request.YardExpenseConceptId,
                ConceptName = conceptName,
                OperatorId = request.OperatorId,
                OperatorName = operatorName,
                TeamId = request.TeamId,
                AmountMxn = request.AmountMxn,
                MaxAllowedAmountMxn = request.MaxAllowedAmountMxn,
                Observations = request.Observations!.Trim(),
                EvidenceReference = request.EvidenceReference?.Trim(),
                Status = "PENDIENTE",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = user
            };
            _context.YardExpenseComplementLegacyRecords.Add(existing);
        }
        else
        {
            existing.YardExpenseConceptId = request.YardExpenseConceptId;
            existing.ConceptName = conceptName;
            existing.OperatorId = request.OperatorId;
            existing.OperatorName = operatorName;
            existing.TeamId = request.TeamId;
            existing.AmountMxn = request.AmountMxn;
            existing.MaxAllowedAmountMxn = request.MaxAllowedAmountMxn;
            existing.Observations = request.Observations!.Trim();
            existing.EvidenceReference = request.EvidenceReference?.Trim();
            existing.UpdatedAtUtc = DateTime.UtcNow;
            existing.UpdatedBy = user;
        }

        await _context.SaveChangesAsync(ct);
        return Result<(string, YardExpenseComplementLegacyDto)>.Success((MsgYardAdded, MapYardComplementDto(existing)));
    }

    public async Task<Result<string>> AuthorizeYardExpenseComplementLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        var entity = await _context.YardExpenseComplementLegacyRecords
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);
        if (entity is null)
            return Result<string>.Failure("Complemento de gasto de patio no encontrado.");

        entity.Status = "AUTORIZADO";
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _context.SaveChangesAsync(ct);

        return Result<string>.Success("Gasto autorizado correctamente.");
    }

    public async Task<Result<string>> DeleteYardExpenseComplementLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        var entity = await _context.YardExpenseComplementLegacyRecords
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);
        if (entity is null)
            return Result<string>.Failure("Complemento de gasto de patio no encontrado.");
        if (entity.Status == "AUTORIZADO")
            return Result<string>.Failure(MsgYardAuthCancelLock);

        entity.Status = "ELIMINADO";
        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _context.SaveChangesAsync(ct);

        return Result<string>.Success(MsgYardDeleted);
    }

    private static YardExpenseComplementLegacyDto MapYardComplementDto(YardExpenseComplementLegacyRecord e) =>
        new(e.Id, e.CompanyId, e.YardExpenseConceptId, e.ConceptName, e.OperatorId, e.OperatorName,
            e.TeamId, e.AmountMxn, e.MaxAllowedAmountMxn, e.Observations, e.EvidenceReference, e.IsLiquidated, e.Status);
}
