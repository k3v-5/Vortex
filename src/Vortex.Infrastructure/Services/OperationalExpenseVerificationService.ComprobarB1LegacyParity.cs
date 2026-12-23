using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class OperationalExpenseVerificationService
{
    private const string MsgB1SelectConcept = "Es necesario seleccionar un Gasto!";
    private const string MsgB1Observations = "Las observaciones deben contener como mínimo 2 palabras completas.";
    private const string MsgB1RequireTrip = "Debe seleccionar un viaje.";
    private const string MsgB1RequirePromissory = "Ingrese la información de los pagarés";
    private const string MsgB1RequireCurrency = "Seleccione la moneda, si no tiene opciones, contacte a sistemas para que le asigne la moneda correspondiente.";
    private const string MsgB1RequireOperator = "Seleccione el operador";
    private const string MsgB1RequirePaymentMethod = "Seleccione un metodo de pago.";
    private const string MsgB1RequireEvidence = "El metodo de pago requiere que anexe evidencia para guardar el complemento, favor de anexarla.";
    private const string MsgB1SalaryAdvanceLimit = "El operador alcanzó el limite de ANTICIPO DE SUELDO";
    private const string MsgB1RepeatOne = "No esta permitido mas de un concepto de gasto ya registrado para la bitacora ";
    private const string MsgB1RepeatMany = "Tiene el maximo permitido de conceptos de gastos repetidos para la bitacora";
    private const string MsgB1Duplicate = "No se guardó, por favor revise que no haya otro complemento con los mismos datos.";
    private const string MsgB1Saved = "Se ha guardado el registro.";
    private const string MsgB1Deleted = "Se elimino el registro.";

    public async Task<Result<ExpenseConceptB1PolicyDto>> SaveExpenseConceptB1PolicyLegacyAsync(
        SaveExpenseConceptB1PolicyRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.CompanyId <= 0)
            return Result<ExpenseConceptB1PolicyDto>.Failure("Empresa inválida.");
        if (string.IsNullOrWhiteSpace(request.ConceptCode) || string.IsNullOrWhiteSpace(request.ConceptName))
            return Result<ExpenseConceptB1PolicyDto>.Failure("Es necesario capturar código y nombre del concepto.");

        var normalizedCode = request.ConceptCode.Trim().ToUpperInvariant();
        var normalizedName = request.ConceptName.Trim();
        var user = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();

        ExpenseConceptB1PolicyRecord entity;
        if (request.Id > 0)
        {
            var existing = await _dbContext.ExpenseConceptB1PolicyRecords
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == request.CompanyId && !x.IsDeleted, cancellationToken);
            if (existing is null)
                return Result<ExpenseConceptB1PolicyDto>.Failure("Concepto de gasto B1 no encontrado.");

            existing.ConceptCode = normalizedCode;
            existing.ConceptName = normalizedName;
            existing.RequiresTrip = request.RequiresTrip;
            existing.RequiresPromissoryNotes = request.RequiresPromissoryNotes;
            existing.IsSalaryAdvance = request.IsSalaryAdvance;
            existing.MaxAdvanceLimitMxn = request.MaxAdvanceLimitMxn;
            existing.MaxRepetitionsPerTrip = request.MaxRepetitionsPerTrip;
            existing.UpdatedAtUtc = DateTime.UtcNow;
            existing.UpdatedBy = user;
            entity = existing;
        }
        else
        {
            entity = new ExpenseConceptB1PolicyRecord
            {
                CompanyId = request.CompanyId,
                ConceptCode = normalizedCode,
                ConceptName = normalizedName,
                RequiresTrip = request.RequiresTrip,
                RequiresPromissoryNotes = request.RequiresPromissoryNotes,
                IsSalaryAdvance = request.IsSalaryAdvance,
                MaxAdvanceLimitMxn = request.MaxAdvanceLimitMxn,
                MaxRepetitionsPerTrip = request.MaxRepetitionsPerTrip,
                IsActive = true,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = user
            };
            _dbContext.ExpenseConceptB1PolicyRecords.Add(entity);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<ExpenseConceptB1PolicyDto>.Success(MapConceptPolicyDto(entity));
    }

    public async Task<Result<IReadOnlyList<ExpenseConceptB1PolicyDto>>> GetExpenseConceptB1PoliciesLegacyAsync(
        int companyId,
        CancellationToken cancellationToken = default)
    {
        var items = await _dbContext.ExpenseConceptB1PolicyRecords
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted && x.IsActive)
            .OrderBy(x => x.ConceptName)
            .ToListAsync(cancellationToken);

        IReadOnlyList<ExpenseConceptB1PolicyDto> dtos = items.Select(MapConceptPolicyDto).ToList();
        return Result<IReadOnlyList<ExpenseConceptB1PolicyDto>>.Success(dtos);
    }

    public async Task<Result<ExpenseComplementB1SummaryLegacyDto>> GetExpenseComplementsB1SummaryLegacyAsync(
        int companyId,
        int? operatorId = null,
        decimal totalSueldo = 0m,
        decimal totalDeducciones = 0m,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.ExpenseComplementB1Records
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId);

        if (operatorId.HasValue && operatorId.Value > 0)
            query = query.Where(x => x.OperatorId == operatorId.Value);

        var rows = await query.OrderByDescending(x => x.Id).ToListAsync(cancellationToken);

        var totalPagado = rows.Where(x => !x.IsDeleted && x.Status == "PAGADO").Sum(x => x.AmountMxn);
        var totalPendiente = rows.Where(x => !x.IsDeleted && x.Status == "PENDIENTE").Sum(x => x.AmountMxn);
        var totalAutorizado = rows.Where(x => !x.IsDeleted && x.Status == "AUTORIZADO").Sum(x => x.AmountMxn);
        var totalEliminado = rows.Where(x => x.IsDeleted || x.Status == "ELIMINADO").Sum(x => x.AmountMxn);
        var activeItems = rows.Where(x => !x.IsDeleted && x.Status != "ELIMINADO").Select(MapB1Dto).ToList();

        return Result<ExpenseComplementB1SummaryLegacyDto>.Success(new ExpenseComplementB1SummaryLegacyDto(
            TotalPagado: totalPagado,
            TotalPendiente: totalPendiente,
            TotalAutorizado: totalAutorizado,
            TotalEliminado: totalEliminado,
            TotalSueldo: totalSueldo,
            TotalDeducciones: totalDeducciones,
            TotalNeto: totalSueldo - totalDeducciones,
            Items: activeItems));
    }

    public async Task<Result<(string Message, ExpenseComplementB1LegacyDto Data)>> SaveExpenseComplementB1LegacyAsync(
        SaveExpenseComplementB1LegacyRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.CompanyId <= 0)
            return Result<(string, ExpenseComplementB1LegacyDto)>.Failure("Empresa inválida.");
        if (request.ConceptB1PolicyId <= 0)
            return Result<(string, ExpenseComplementB1LegacyDto)>.Failure(MsgB1SelectConcept);

        var policy = await _dbContext.ExpenseConceptB1PolicyRecords
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(x => x.Id == request.ConceptB1PolicyId && x.CompanyId == request.CompanyId && !x.IsDeleted, cancellationToken);
        if (policy is null)
            return Result<(string, ExpenseComplementB1LegacyDto)>.Failure(MsgB1SelectConcept);

        var validationError = ValidateB1Request(request, policy);
        if (validationError is not null)
            return Result<(string, ExpenseComplementB1LegacyDto)>.Failure(validationError);

        var existingActive = await _dbContext.ExpenseComplementB1Records
            .IgnoreQueryFilters()
            .Where(x => x.CompanyId == request.CompanyId && !x.IsDeleted && x.Status != "ELIMINADO" && x.Id != request.Id)
            .ToListAsync(cancellationToken);

        var businessError = ValidateB1BusinessCapsAndDuplicates(request, policy, existingActive);
        if (businessError is not null)
            return Result<(string, ExpenseComplementB1LegacyDto)>.Failure(businessError);

        var user = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var exchangeRate = request.ExchangeRate <= 0m ? 1m : request.ExchangeRate;
        var amountCurrency = request.AmountCurrency > 0m ? request.AmountCurrency : request.AmountMxn;
        var status = string.IsNullOrWhiteSpace(request.Status) ? "PENDIENTE" : request.Status.Trim().ToUpperInvariant();

        ExpenseComplementB1Record entity;
        if (request.Id > 0)
        {
            var found = await _dbContext.ExpenseComplementB1Records
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == request.CompanyId && !x.IsDeleted, cancellationToken);
            if (found is null)
                return Result<(string, ExpenseComplementB1LegacyDto)>.Failure("Complemento de gasto B1 no encontrado.");
            entity = found;
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = user;
        }
        else
        {
            entity = new ExpenseComplementB1Record
            {
                CompanyId = request.CompanyId,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = user
            };
            _dbContext.ExpenseComplementB1Records.Add(entity);
        }

        ApplyB1Fields(entity, policy, request, exchangeRate, amountCurrency, status);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<(string, ExpenseComplementB1LegacyDto)>.Success((MsgB1Saved, MapB1Dto(entity)));
    }

    public async Task<Result<string>> DeleteExpenseComplementB1LegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken cancellationToken = default)
    {
        var entity = await _dbContext.ExpenseComplementB1Records
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, cancellationToken);

        if (entity is null)
            return Result<string>.Failure("Complemento de gasto B1 no encontrado.");

        entity.Status = "ELIMINADO";
        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<string>.Success(MsgB1Deleted);
    }

    private static string? ValidateB1Request(SaveExpenseComplementB1LegacyRequest request, ExpenseConceptB1PolicyRecord policy)
    {
        var completeWords = (request.Observations ?? string.Empty)
            .Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries)
            .Count(w => w.Trim().Length > 1);
        if (completeWords < 2)
            return MsgB1Observations;

        if ((policy.RequiresTrip || request.RrpCount > 0) && (request.TripId ?? 0) <= 0)
            return MsgB1RequireTrip;

        if (policy.RequiresPromissoryNotes && string.IsNullOrWhiteSpace(request.PromissoryNoteInfo))
            return MsgB1RequirePromissory;

        if (string.IsNullOrWhiteSpace(request.CurrencyCode))
            return MsgB1RequireCurrency;

        if (request.OperatorId <= 0)
            return MsgB1RequireOperator;

        if (request.PaymentMethodId <= 0)
            return MsgB1RequirePaymentMethod;

        if (request.Id <= 0 && request.PaymentMethodRequiresEvidence && string.IsNullOrWhiteSpace(request.EvidenceReference))
            return MsgB1RequireEvidence;

        if (request.AmountMxn <= 0m)
            return "El monto debe ser mayor a cero.";

        return null;
    }

    private static string? ValidateB1BusinessCapsAndDuplicates(
        SaveExpenseComplementB1LegacyRequest request,
        ExpenseConceptB1PolicyRecord policy,
        List<ExpenseComplementB1Record> existingActive)
    {
        if (policy.IsSalaryAdvance && policy.MaxAdvanceLimitMxn.HasValue)
        {
            var limit = policy.MaxAdvanceLimitMxn.Value;
            var currentAdvance = existingActive
                .Where(x => x.OperatorId == request.OperatorId && x.ConceptB1PolicyId == policy.Id && (!request.TripId.HasValue || x.TripId == request.TripId))
                .Sum(x => x.AmountMxn);

            if (currentAdvance >= limit)
                return MsgB1SalaryAdvanceLimit;
            if (currentAdvance + request.AmountMxn > limit)
                return $"El monto sobrepasa lo permitido de: {limit.ToString("0.##", CultureInfo.InvariantCulture)}";
        }

        if (policy.MaxRepetitionsPerTrip.HasValue && (request.TripId ?? 0) > 0)
        {
            var countForTrip = existingActive.Count(x => x.TripId == request.TripId && x.ConceptB1PolicyId == policy.Id);
            if (countForTrip >= policy.MaxRepetitionsPerTrip.Value)
                return policy.MaxRepetitionsPerTrip.Value <= 1 ? MsgB1RepeatOne : MsgB1RepeatMany;
        }

        var normalizedObs = (request.Observations ?? string.Empty).Trim();
        var duplicate = existingActive.Any(x =>
            x.OperatorId == request.OperatorId &&
            x.TripId == request.TripId &&
            x.ConceptB1PolicyId == policy.Id &&
            x.PaymentMethodId == request.PaymentMethodId &&
            x.AmountMxn == request.AmountMxn &&
            string.Equals(x.Observations.Trim(), normalizedObs, StringComparison.OrdinalIgnoreCase));

        return duplicate ? MsgB1Duplicate : null;
    }

    private static void ApplyB1Fields(
        ExpenseComplementB1Record entity,
        ExpenseConceptB1PolicyRecord policy,
        SaveExpenseComplementB1LegacyRequest request,
        decimal exchangeRate,
        decimal amountCurrency,
        string status)
    {
        entity.ConceptB1PolicyId = policy.Id;
        entity.ConceptName = policy.ConceptName;
        entity.ConceptCategory = policy.ConceptCode;
        entity.CurrencyCode = request.CurrencyCode.Trim().ToUpperInvariant();
        entity.OperatorId = request.OperatorId;
        entity.OperatorName = request.OperatorName.Trim();
        entity.PaymentMethodId = request.PaymentMethodId;
        entity.PaymentMethodName = request.PaymentMethodName.Trim();
        entity.PaymentMethodRequiresEvidence = request.PaymentMethodRequiresEvidence;
        entity.TripId = request.TripId;
        entity.BitacoraFolio = request.BitacoraFolio?.Trim();
        entity.AmountMxn = request.AmountMxn;
        entity.AmountCurrency = amountCurrency;
        entity.ExchangeRate = exchangeRate;
        entity.Observations = request.Observations.Trim();
        entity.PromissoryNoteInfo = request.PromissoryNoteInfo?.Trim();
        entity.EvidenceReference = request.EvidenceReference?.Trim();
        entity.CargoOperador = request.CargoOperador;
        entity.SinDeposito = request.SinDeposito;
        entity.EsperaRefacciones = request.EsperaRefacciones;
        entity.Transferencia = request.Transferencia;
        entity.CantidadLlantas = request.CantidadLlantas;
        entity.GastoTransfer = request.GastoTransfer;
        entity.GastoCarretera = request.GastoCarretera;
        entity.RrpCount = request.RrpCount;
        entity.Status = status;
    }

    private static ExpenseConceptB1PolicyDto MapConceptPolicyDto(ExpenseConceptB1PolicyRecord e) =>
        new(e.Id, e.CompanyId, e.ConceptCode, e.ConceptName, e.RequiresTrip, e.RequiresPromissoryNotes, e.IsSalaryAdvance, e.MaxAdvanceLimitMxn, e.MaxRepetitionsPerTrip, e.IsActive);

    private static ExpenseComplementB1LegacyDto MapB1Dto(ExpenseComplementB1Record e) =>
        new(e.Id, e.CompanyId, e.ConceptB1PolicyId, e.ConceptName, e.CurrencyCode, e.OperatorId, e.OperatorName,
            e.PaymentMethodId, e.PaymentMethodName, e.TripId, e.BitacoraFolio, e.AmountMxn, e.AmountCurrency,
            e.ExchangeRate, e.Observations, e.PromissoryNoteInfo, e.EvidenceReference, e.CargoOperador, e.SinDeposito,
            e.EsperaRefacciones, e.Transferencia, e.CantidadLlantas, e.GastoTransfer, e.GastoCarretera, e.Status);
}
