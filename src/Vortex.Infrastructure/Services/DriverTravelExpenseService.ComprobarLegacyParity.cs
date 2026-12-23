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

public partial class DriverTravelExpenseService
{
    public async Task<Result<TravelExpenseComplementsSummaryDto>> GetTravelExpenseComplementsLegacyAsync(
        int companyId,
        int? operatorId = null,
        int? assignmentOrderId = null,
        CancellationToken ct = default)
    {
        var extQuery = _context.TravelExpenseProofLegacyExtensions
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId);

        if (operatorId is > 0)
            extQuery = extQuery.Where(x => x.OperatorId == operatorId.Value);

        if (assignmentOrderId is > 0)
            extQuery = extQuery.Where(x => x.AssignmentOrderId == assignmentOrderId.Value);

        var exts = await extQuery.OrderByDescending(x => x.Id).ToListAsync(ct);
        var proofIds = exts.Select(e => e.TravelExpenseProofId).ToList();
        var proofs = await _context.TravelExpenseProofs
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(p => p.CompanyId == companyId && proofIds.Contains(p.Id))
            .ToDictionaryAsync(p => p.Id, ct);

        var caps = await _context.ExpenseConceptCapCatalogItems
            .AsNoTracking()
            .Where(c => c.CompanyId == companyId)
            .ToDictionaryAsync(c => c.Id, c => c.ConceptName, ct);

        decimal pagadoTotal = 0m;
        decimal pendienteTotal = 0m;
        decimal autorizadoTotal = 0m;
        decimal eliminadoTotal = 0m;
        var items = new List<TravelExpenseComplementLegacyDto>();

        foreach (var ext in exts)
        {
            if (!proofs.TryGetValue(ext.TravelExpenseProofId, out var proof))
                continue;

            if (ext.LegacyStatus == "PAGADO")
                pagadoTotal += ext.PaidAmountMxn > 0 ? ext.PaidAmountMxn : proof.TotalAmount;
            else if (ext.LegacyStatus == "AUTORIZADO")
                autorizadoTotal += proof.TotalAmount;
            else if (ext.LegacyStatus == "ELIMINADO" || ext.IsDeleted)
                eliminadoTotal += proof.TotalAmount;
            else
                pendienteTotal += proof.TotalAmount;

            var conceptName = proof.ExpenseConceptId.HasValue
                ? caps.GetValueOrDefault(proof.ExpenseConceptId.Value, string.Empty)
                : string.Empty;

            items.Add(MapComplementDto(proof, ext, conceptName, string.Empty));
        }

        return Result<TravelExpenseComplementsSummaryDto>.Success(new TravelExpenseComplementsSummaryDto(
            pagadoTotal,
            pendienteTotal,
            autorizadoTotal,
            eliminadoTotal,
            items));
    }

    public async Task<Result<TravelExpenseComplementLegacyDto>> SaveTravelExpenseComplementLegacyAsync(
        SaveTravelExpenseComplementLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.ExpenseConceptId <= 0)
            return Result<TravelExpenseComplementLegacyDto>.Failure("Es necesario seleccionar un Gasto!");

        var wordCount = (request.Observations ?? string.Empty)
            .Split([' ', '\r', '\n', '\t'], StringSplitOptions.RemoveEmptyEntries)
            .Length;
        if (wordCount < 1)
            return Result<TravelExpenseComplementLegacyDto>.Failure("La sección observaciones debe contener 1 palabras como mínimo.");

        var cap = await _context.ExpenseConceptCapCatalogItems
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == request.ExpenseConceptId && c.CompanyId == request.CompanyId && c.IsActive, ct);

        if (cap != null)
        {
            if (cap.RequiresTripAssignment && !request.IsWithoutBitacoraAuthorized && (!request.AssignmentOrderId.HasValue || request.AssignmentOrderId <= 0))
                return Result<TravelExpenseComplementLegacyDto>.Failure("Debe tener relacionado un viaje y una bitacora de viaje para Guardar");

            if (cap.MaxSingleAmountMxn > 0 && request.AmountMxn > cap.MaxSingleAmountMxn)
                return Result<TravelExpenseComplementLegacyDto>.Failure("El monto es mayor al Monto Maximo permitido para ese Gasto!");

            if (cap.DailyOrPeriodConceptCapMxn > 0)
            {
                var capQuery = _context.TravelExpenseProofs
                    .AsNoTracking()
                    .Where(p => p.CompanyId == request.CompanyId &&
                                p.ExpenseConceptId == request.ExpenseConceptId &&
                                p.OperatorId == request.OperatorId &&
                                p.Id != request.Id &&
                                !p.IsDeleted);

                if (request.AssignmentOrderId is > 0)
                    capQuery = capQuery.Where(p => p.AssignmentOrderId == request.AssignmentOrderId);

                var accumulatedAmount = await capQuery.SumAsync(p => p.TotalAmount, ct);

                if (accumulatedAmount + request.AmountMxn > cap.DailyOrPeriodConceptCapMxn)
                    return Result<TravelExpenseComplementLegacyDto>.Failure("El monto supera el tope maximo permitido para ese concepto!");
            }
        }
        else if (!request.IsWithoutBitacoraAuthorized && (!request.AssignmentOrderId.HasValue || request.AssignmentOrderId <= 0))
        {
            return Result<TravelExpenseComplementLegacyDto>.Failure("Debe tener relacionado un viaje y una bitacora de viaje para Guardar");
        }

        if (request.IsArticulatedTeamExpense && (!request.TeamPartnerOperatorId.HasValue || request.TeamPartnerOperatorId <= 0))
            return Result<TravelExpenseComplementLegacyDto>.Failure("¡Es necesario que el Operador este asignado a un Team Articulado!");

        var performer = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        TravelExpenseProof proof;
        TravelExpenseProofLegacyExtension ext;

        if (request.Id > 0)
        {
            var existingProof = await _context.TravelExpenseProofs
                .FirstOrDefaultAsync(p => p.Id == request.Id && p.CompanyId == request.CompanyId && !p.IsDeleted, ct);
            var existingExt = await _context.TravelExpenseProofLegacyExtensions
                .FirstOrDefaultAsync(e => e.TravelExpenseProofId == request.Id && e.CompanyId == request.CompanyId, ct);

            if (existingProof == null || existingExt == null)
                return Result<TravelExpenseComplementLegacyDto>.Failure("No se encontró el gasto complementario.");

            if (existingExt.LegacyStatus == "AUTORIZADO" || existingProof.Status == ExpenseProofStatus.AUTORIZADO_CONTABILIDAD)
                return Result<TravelExpenseComplementLegacyDto>.Failure("No puede modificar el gasto porque ya está autorizado.");

            proof = existingProof;
            ext = existingExt;
            proof.UpdatedBy = performer;
            ext.UpdatedBy = performer;
        }
        else
        {
            int advanceId = await ResolveOrCreateAdvanceIdAsync(request.CompanyId, request.DriverTravelAdvanceId, request.OperatorId, request.AssignmentOrderId, performer, ct);
            proof = new TravelExpenseProof
            {
                CompanyId = request.CompanyId,
                DriverTravelAdvanceId = advanceId,
                Status = ExpenseProofStatus.REGISTRADO,
                DocumentDateUtc = DateTime.UtcNow,
                CreatedBy = performer
            };
            _context.TravelExpenseProofs.Add(proof);
            await _context.SaveChangesAsync(ct);

            ext = new TravelExpenseProofLegacyExtension
            {
                CompanyId = request.CompanyId,
                TravelExpenseProofId = proof.Id,
                LegacyStatus = "PENDIENTE",
                CreatedBy = performer
            };
            _context.TravelExpenseProofLegacyExtensions.Add(ext);
        }

        bool effectiveCharge = cap?.RequiresOperatorCharge == true ||
                               (cap?.AllowsChargeToOperatorToggle ?? true) && request.ChargeToOperator;

        proof.ExpenseConceptId = request.ExpenseConceptId;
        proof.OperatorId = request.OperatorId;
        proof.AssignmentOrderId = request.AssignmentOrderId;
        proof.IsWithoutTrip = request.IsWithoutBitacoraAuthorized;
        proof.DocumentFolio = string.IsNullOrWhiteSpace(request.DocumentFolio) ? $"COMP-{proof.Id}" : request.DocumentFolio.Trim();
        proof.TotalAmount = Math.Round(request.AmountMxn, 2, MidpointRounding.AwayFromZero);
        proof.Subtotal = proof.TotalAmount;
        proof.Observations = (request.Observations ?? string.Empty).Trim();

        ext.OperatorId = request.OperatorId;
        ext.AssignmentOrderId = request.AssignmentOrderId;
        ext.TripBitacoraFolio = request.TripBitacoraFolio?.Trim();
        ext.IsWithoutBitacoraAuthorized = request.IsWithoutBitacoraAuthorized;
        ext.ChargeToOperator = effectiveCharge;
        ext.IsArticulatedTeamExpense = request.IsArticulatedTeamExpense;
        ext.TeamPartnerOperatorId = request.TeamPartnerOperatorId;
        ext.PaymentFrequency = request.PaymentFrequency?.Trim();

        await _context.SaveChangesAsync(ct);
        return Result<TravelExpenseComplementLegacyDto>.Success(
            MapComplementDto(proof, ext, cap?.ConceptName ?? string.Empty, "Gasto Agregado Correctamente"));
    }

    public async Task<Result<string>> CancelTravelExpenseComplementLegacyAsync(
        int proofId,
        int companyId,
        string user = "SYSTEM",
        CancellationToken ct = default)
    {
        var proof = await _context.TravelExpenseProofs
            .FirstOrDefaultAsync(p => p.Id == proofId && p.CompanyId == companyId && !p.IsDeleted, ct);
        var ext = await _context.TravelExpenseProofLegacyExtensions
            .FirstOrDefaultAsync(e => e.TravelExpenseProofId == proofId && e.CompanyId == companyId, ct);

        if (proof == null || ext == null)
            return Result<string>.Failure("No se encontró el gasto.");

        if (ext.LegacyStatus == "AUTORIZADO" || proof.Status == ExpenseProofStatus.AUTORIZADO_CONTABILIDAD)
            return Result<string>.Failure("No puede cancelar el gasto porque ya está autorizado.");

        var performer = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        ext.LegacyStatus = "ELIMINADO";
        ext.DeletedBy = performer;
        proof.IsDeleted = true;
        proof.DeletedAtUtc = DateTime.UtcNow;
        proof.DeletedBy = performer;
        _context.TravelExpenseProofLegacyExtensions.Remove(ext);

        await _context.SaveChangesAsync(ct);
        return Result<string>.Success("Eliminado Correctamente");
    }

    public async Task<Result<TravelExpenseComplementLegacyDto>> SetTravelExpenseComplementStatusLegacyAsync(
        int proofId,
        int companyId,
        string newStatus,
        decimal? paidAmountMxn = null,
        string user = "SYSTEM",
        CancellationToken ct = default)
    {
        var proof = await _context.TravelExpenseProofs
            .FirstOrDefaultAsync(p => p.Id == proofId && p.CompanyId == companyId && !p.IsDeleted, ct);
        var ext = await _context.TravelExpenseProofLegacyExtensions
            .FirstOrDefaultAsync(e => e.TravelExpenseProofId == proofId && e.CompanyId == companyId, ct);

        if (proof == null || ext == null)
            return Result<TravelExpenseComplementLegacyDto>.Failure("No se encontró el gasto.");

        var normalized = (newStatus ?? "PENDIENTE").Trim().ToUpperInvariant();
        if (normalized != "PENDIENTE" && normalized != "AUTORIZADO" && normalized != "PAGADO")
            return Result<TravelExpenseComplementLegacyDto>.Failure("Estatus inválido.");

        ext.LegacyStatus = normalized;
        ext.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        if (normalized == "AUTORIZADO")
        {
            proof.Status = ExpenseProofStatus.AUTORIZADO_CONTABILIDAD;
            proof.AuthorizedAmount = proof.TotalAmount;
        }
        else if (normalized == "PAGADO")
        {
            proof.Status = ExpenseProofStatus.AUTORIZADO_CONTABILIDAD;
            ext.PaidAmountMxn = Math.Round(paidAmountMxn ?? proof.TotalAmount, 2, MidpointRounding.AwayFromZero);
        }

        await _context.SaveChangesAsync(ct);
        return Result<TravelExpenseComplementLegacyDto>.Success(MapComplementDto(proof, ext, string.Empty, "Estatus actualizado"));
    }
}
