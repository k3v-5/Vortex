using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.SavingsAndLoans.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class SavingsAndLoansService
{
    public Task<Result<CalculatedPromissoryNoteScheduleDto>> CalculatePromissoryNotesLegacyAsync(
        CalculatePromissoryNotesRequest request,
        CancellationToken ct = default)
    {
        var pendingBalance = Math.Round(request.ImporteTotal - request.ImportePagado, 2);
        if (pendingBalance < 0)
            return Task.FromResult(Result<CalculatedPromissoryNoteScheduleDto>.Failure("El importe pagado no puede exceder el importe total."));

        int count;
        decimal amountPerNote;

        if (request.EsMontoxPagare)
        {
            if (request.MontoPagare <= 0)
                return Task.FromResult(Result<CalculatedPromissoryNoteScheduleDto>.Failure("El monto por pagaré debe ser mayor a cero."));

            decimal exactCount = pendingBalance / request.MontoPagare;
            decimal fractionalPart = exactCount - Math.Truncate(exactCount);
            count = fractionalPart > 0.7m ? (int)Math.Ceiling(exactCount) : (int)Math.Truncate(exactCount);
            if (count <= 0 && pendingBalance > 0)
                count = 1;

            amountPerNote = Math.Round(request.MontoPagare, 2);
        }
        else
        {
            if (request.NoPagares <= 0)
                return Task.FromResult(Result<CalculatedPromissoryNoteScheduleDto>.Failure("El número de pagarés debe ser mayor a cero."));

            count = request.NoPagares;
            amountPerNote = Math.Round(pendingBalance / count, 2);
        }

        var schedule = BuildPromissorySchedule(count, amountPerNote, pendingBalance, request.Frecuencia, request.FechaInicio ?? DateTime.UtcNow.Date);
        return Task.FromResult(Result<CalculatedPromissoryNoteScheduleDto>.Success(
            new CalculatedPromissoryNoteScheduleDto(count, amountPerNote, pendingBalance, schedule)));
    }

    private static List<OperatorPromissoryNoteLegacyDto> BuildPromissorySchedule(
        int count,
        decimal amountPerNote,
        decimal pendingBalance,
        string frequency,
        DateTime startDate)
    {
        var list = new List<OperatorPromissoryNoteLegacyDto>(count);
        var freq = string.IsNullOrWhiteSpace(frequency) ? "SEMANAL" : frequency.Trim().ToUpperInvariant();
        decimal running = 0m;

        for (int i = 1; i <= count; i++)
        {
            decimal noteAmount = i == count ? Math.Round(pendingBalance - running, 2) : amountPerNote;
            if (noteAmount < 0) noteAmount = 0m;
            running += noteAmount;

            DateTime due = freq switch
            {
                "MENSUAL" => startDate.AddMonths(i - 1),
                "QUINCENAL" => startDate.AddDays((i - 1) * 15),
                _ => startDate.AddDays((i - 1) * 7)
            };

            list.Add(new OperatorPromissoryNoteLegacyDto(0, i, freq, due, noteAmount, noteAmount, "PENDIENTE", null, null));
        }

        return list;
    }

    private static void ApplyAgreementFields(
        OperatorLoanAgreement entity,
        SaveOperatorLoanAgreementLegacyRequest request,
        CalculatedPromissoryNoteScheduleDto calc,
        string actor)
    {
        entity.ConceptTypeId = request.ConceptoId;
        entity.ConceptTypeName = request.ConceptoNombre.Trim();
        entity.AgreementDateUtc = request.Fecha == default ? DateTime.UtcNow : request.Fecha.ToUniversalTime();
        entity.TotalAmount = request.Importe;
        entity.PaidOrBackedAmount = request.ImporteRespaldado;
        entity.IsRelatedToTripLog = request.RelacionadoBitacora;
        entity.TripLogId = request.Bitacora;
        entity.UnitId = request.IdUnidad;
        entity.UnitEconomicNumber = request.NoEconomico?.Trim() ?? string.Empty;
        entity.OperatorId = request.IdOperador;
        entity.OperatorName = request.OperadorNombre.Trim();
        entity.InstallmentsCount = calc.ComputedNoPagares;
        entity.Frequency = request.Frecuencia.Trim().ToUpperInvariant();
        entity.StartDateUtc = request.FechaInicio == default ? DateTime.UtcNow.Date : request.FechaInicio.Date.ToUniversalTime();
        entity.Comments = request.Comentarios?.Trim() ?? string.Empty;
        entity.EvidenceFileName = request.EvidenceFileName?.Trim();
        entity.DepositReceiptId = request.DepositReceiptId;
        entity.ExpenseToAccountId = request.ExpenseToAccountId;
        entity.IsFixedInstallmentAmount = request.EsMontoxPagare;
        entity.InstallmentAmount = calc.ComputedMontoPagare;
        entity.DiscountAmount = request.MontoDescuento >= 0 ? request.MontoDescuento : 0m;
        entity.UpdatedBy = actor;
        entity.UpdatedAtUtc = DateTime.UtcNow;

        foreach (var existing in entity.PromissoryNotes.Where(n => !n.IsDeleted))
        {
            existing.IsDeleted = true;
            existing.DeletedBy = actor;
            existing.DeletedAtUtc = DateTime.UtcNow;
        }

        foreach (var note in calc.Schedule)
        {
            entity.PromissoryNotes.Add(new OperatorAgreementPromissoryNote
            {
                CompanyId = entity.CompanyId,
                PromissoryNumber = note.NoPagare,
                NoteType = note.Tipo,
                DueDateUtc = DateTime.SpecifyKind(note.Vencimiento, DateTimeKind.Utc),
                Amount = note.Importe,
                Balance = note.Saldo,
                Status = "PENDIENTE",
                CreatedBy = actor,
                CreatedAtUtc = DateTime.UtcNow
            });
        }
    }

    private static OperatorLoanAgreementLegacyDto MapOperatorAgreement(OperatorLoanAgreement a, string message) => new(
        a.Id,
        a.CompanyId,
        a.AgreementFolio,
        a.ConceptTypeId,
        a.ConceptTypeName,
        a.AgreementDateUtc,
        a.TotalAmount,
        a.PaidOrBackedAmount,
        a.IsRelatedToTripLog,
        a.TripLogId,
        a.UnitId,
        a.UnitEconomicNumber,
        a.OperatorId,
        a.OperatorName,
        a.InstallmentsCount,
        a.Frequency,
        a.StartDateUtc,
        a.Comments,
        a.IsFixedInstallmentAmount,
        a.InstallmentAmount,
        a.DiscountAmount,
        a.IsAuthorized,
        a.AuthorizedBy,
        a.SuspendCollection,
        a.SuspensionComment,
        a.Status,
        a.SettlementId,
        a.DepositReceiptId,
        a.PromissoryNotes.Where(n => !n.IsDeleted).OrderBy(n => n.PromissoryNumber)
            .Select(n => new OperatorPromissoryNoteLegacyDto(n.Id, n.PromissoryNumber, n.NoteType, n.DueDateUtc, n.Amount, n.Balance, n.Status, n.CollectionDateUtc, n.CollectionFolio))
            .ToList(),
        message);
}
