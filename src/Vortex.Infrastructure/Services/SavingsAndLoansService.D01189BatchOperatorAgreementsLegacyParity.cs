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

public partial class SavingsAndLoansService
{
    public async Task<Result<BatchCreateOperatorAgreementsResultLegacyDto>> BatchCreateOperatorAgreementsLegacyAsync(
        BatchCreateOperatorAgreementsLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<BatchCreateOperatorAgreementsResultLegacyDto>.Failure("Empresa requerida.", "VALIDATION_ERROR");
        if (request.Items is null || request.Items.Count == 0)
            return Result<BatchCreateOperatorAgreementsResultLegacyDto>.Failure(
                "La carga del lote no contiene registros para generar convenios.",
                "EMPTY_ROWS");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var now = DateTime.UtcNow;
        var maxFolio = await _dbContext.OperatorLoanAgreements
            .Where(a => a.CompanyId == request.CompanyId)
            .Select(a => (int?)a.AgreementFolio)
            .MaxAsync(ct) ?? 0;

        var created = new List<OperatorLoanAgreement>();
        foreach (var row in request.Items)
        {
            if (row.OperatorId <= 0 || string.IsNullOrWhiteSpace(row.OperatorName))
                return Result<BatchCreateOperatorAgreementsResultLegacyDto>.Failure("Cada registro debe indicar operador válido.", "INVALID_ROW");
            if (row.TotalAmount <= 0m || row.InstallmentsCount <= 0)
                return Result<BatchCreateOperatorAgreementsResultLegacyDto>.Failure("Monto y parcialidades deben ser mayores a cero.", "INVALID_AMOUNT");

            maxFolio++;
            var freq = string.IsNullOrWhiteSpace(row.Frequency) ? "SEMANAL" : row.Frequency.Trim().ToUpperInvariant();
            var agreement = new OperatorLoanAgreement
            {
                CompanyId = request.CompanyId,
                AgreementFolio = maxFolio,
                ConceptTypeId = row.ConceptTypeId,
                ConceptTypeName = string.IsNullOrWhiteSpace(row.ConceptTypeName) ? "CONVENIO" : row.ConceptTypeName.Trim(),
                AgreementDateUtc = now,
                TotalAmount = row.TotalAmount,
                OperatorId = row.OperatorId,
                OperatorName = row.OperatorName.Trim(),
                UnitEconomicNumber = row.UnitEconomicNumber?.Trim() ?? string.Empty,
                InstallmentsCount = row.InstallmentsCount,
                Frequency = freq,
                StartDateUtc = row.StartDateUtc ?? now.Date,
                Comments = row.Comments?.Trim() ?? string.Empty,
                InstallmentAmount = Math.Round(row.TotalAmount / row.InstallmentsCount, 2, MidpointRounding.AwayFromZero),
                IsAuthorized = false,
                Status = "ACTIVO",
                CreatedBy = actor
            };

            BuildLoanInstallmentNotes(agreement, actor, now);
            _dbContext.OperatorLoanAgreements.Add(agreement);
            created.Add(agreement);
        }

        await _dbContext.SaveChangesAsync(ct);

        var summaries = created.Select(a => new OperatorAgreementBatchSummaryLegacyDto(
            a.Id, a.AgreementFolio, a.OperatorId, a.OperatorName, a.TotalAmount,
            a.InstallmentsCount, a.IsAuthorized, a.Status)).ToList();

        return Result<BatchCreateOperatorAgreementsResultLegacyDto>.Success(new BatchCreateOperatorAgreementsResultLegacyDto(
            summaries.Count, summaries, "¡Convenio(s) registrado(s) correctamente!"));
    }

    public async Task<Result<BatchAuthorizeOperatorAgreementsResultLegacyDto>> BatchAuthorizeOperatorAgreementsLegacyAsync(
        BatchAuthorizeOperatorAgreementsLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<BatchAuthorizeOperatorAgreementsResultLegacyDto>.Failure("Empresa requerida.", "VALIDATION_ERROR");
        if (request.AgreementIds is null || request.AgreementIds.Count == 0)
            return Result<BatchAuthorizeOperatorAgreementsResultLegacyDto>.Failure(
                "¡Selecciona los convenios a autorizar, por favor!",
                "EMPTY_SELECTION");

        var ids = request.AgreementIds.Distinct().ToList();
        var entities = await _dbContext.OperatorLoanAgreements
            .Where(a => a.CompanyId == request.CompanyId && !a.IsDeleted && ids.Contains(a.Id))
            .ToListAsync(ct);

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var now = DateTime.UtcNow;
        var authorizedIds = new List<int>(entities.Count);

        foreach (var e in entities)
        {
            e.IsAuthorized = true;
            e.AuthorizedBy = actor;
            e.AuthorizedAtUtc = now;
            e.Status = "AUTORIZADO";
            e.UpdatedAtUtc = now;
            e.UpdatedBy = actor;
            authorizedIds.Add(e.Id);
        }

        if (authorizedIds.Count > 0)
            await _dbContext.SaveChangesAsync(ct);

        return Result<BatchAuthorizeOperatorAgreementsResultLegacyDto>.Success(
            new BatchAuthorizeOperatorAgreementsResultLegacyDto(
                authorizedIds.Count,
                authorizedIds,
                $"Se autorizaron {authorizedIds.Count} convenios."));
    }
}
