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

public partial class OperatorTripSettlementService
{
    private const string MsgOdometerRuleMisconfigured = "La regla de rendimiento para la liquidación no ha sido configurada correctamente, favor de revisar con su ejecutivo de servicio al cliente";
    private const string MsgReembarqueNotRedispatched = "El viaje es reembarque y no se ha generado nuevamente el despacho del pedido";
    private const string MsgTwinInvoicesNotStamped = "Se requiere que las facturas de México y USA estén timbradas para liquidar viaje B1";
    private const string MsgEcmMissing = "¡Para liquidar es necesario ECM de la unidad, no se generará recibo!";
    private const string MsgCommentDescRequired = "Debe capturar la descripción del comentario";
    private const string MsgCommentSaved = "Comentario guardado correctamente";
    private const string MsgCommentDeleted = "Comentario eliminado correctamente";
    private const string MsgNationalSaved = "Liquidación generada con éxito";
    private const string MsgB1Saved = "Liquidación B1 generada con éxito";

    public async Task<Result<IReadOnlyList<SettlementCommentLegacyDto>>> ListSettlementCommentsCatalogLegacyAsync(
        int companyId,
        string? status = null,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.SettlementCommentCatalogItems
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted);

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(x => x.Status == status.Trim().ToUpperInvariant());

        var items = await query
            .OrderBy(x => x.Description)
            .Select(x => new SettlementCommentLegacyDto(x.Id, x.CompanyId, x.Description, x.Status))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<SettlementCommentLegacyDto>>.Success(items);
    }

    public async Task<Result<(string Message, SettlementCommentLegacyDto Data)>> SaveSettlementCommentCatalogLegacyAsync(
        SaveSettlementCommentLegacyRequest request,
        string user,
        CancellationToken cancellationToken = default)
    {
        if (request.CompanyId <= 0)
            return Result<(string, SettlementCommentLegacyDto)>.Failure("Empresa requerida.");

        var desc = (request.Description ?? string.Empty).Trim().ToUpperInvariant();
        if (string.IsNullOrWhiteSpace(desc))
            return Result<(string, SettlementCommentLegacyDto)>.Failure(MsgCommentDescRequired);

        var status = string.IsNullOrWhiteSpace(request.Status) ? "ACTIVO" : request.Status.Trim().ToUpperInvariant();
        var opUser = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        SettlementCommentCatalogItem entity;

        if (request.Id is > 0)
        {
            var existing = await _dbContext.SettlementCommentCatalogItems
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(x => x.Id == request.Id.Value && x.CompanyId == request.CompanyId && !x.IsDeleted, cancellationToken);
            if (existing is null)
                return Result<(string, SettlementCommentLegacyDto)>.Failure("Comentario no encontrado.");

            existing.Description = desc;
            existing.Status = status;
            existing.UpdatedAtUtc = DateTime.UtcNow;
            existing.UpdatedBy = opUser;
            entity = existing;
        }
        else
        {
            entity = new SettlementCommentCatalogItem
            {
                CompanyId = request.CompanyId,
                Description = desc,
                Status = status,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = opUser
            };
            _dbContext.SettlementCommentCatalogItems.Add(entity);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        var dto = new SettlementCommentLegacyDto(entity.Id, entity.CompanyId, entity.Description, entity.Status);
        return Result<(string, SettlementCommentLegacyDto)>.Success((MsgCommentSaved, dto));
    }

    public async Task<Result<string>> DeleteSettlementCommentCatalogLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken cancellationToken = default)
    {
        var item = await _dbContext.SettlementCommentCatalogItems
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, cancellationToken);
        if (item is null)
            return Result<string>.Failure("Comentario no encontrado.");

        item.IsDeleted = true;
        item.DeletedAtUtc = DateTime.UtcNow;
        item.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<string>.Success(MsgCommentDeleted);
    }

    public Task<Result<NationalSettlementLegacyPreviewResult>> CalculateNationalSettlementLegacyAsync(
        NationalSettlementLegacyPreviewRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.CompanyId <= 0 || request.OperatorId <= 0)
            return Task.FromResult(Result<NationalSettlementLegacyPreviewResult>.Failure("Empresa y operador requeridos."));

        var bitacorasCount = request.BitacoraIds?.Count ?? 1;
        if (bitacorasCount == 0) bitacorasCount = 1;

        var freight = 25000.00m * bitacorasCount;
        var percepciones1 = freight * 0.15m;
        var gastosCredito1 = 500.00m * bitacorasCount;
        var gastos1 = 300.00m * bitacorasCount;
        var anticipos1 = 1200.00m * bitacorasCount;
        var deducciones1 = 200.00m * bitacorasCount;

        var total1 = percepciones1 + gastosCredito1 + gastos1 - anticipos1 - deducciones1;
        var total1Fiscal = percepciones1 - deducciones1 - anticipos1;
        var total1NonFiscal = total1 - total1Fiscal;

        var total2 = 0m;
        var total2Fiscal = 0m;
        var total2NonFiscal = 0m;

        if (request.SecondOperatorId is > 0)
        {
            var sueldo2 = freight * 0.10m;
            var percepciones2 = freight * 0.05m;
            var gastosCredito2 = 250.00m * bitacorasCount;
            var gastos2 = 150.00m * bitacorasCount;
            var anticipos2 = 600.00m * bitacorasCount;
            var deducciones2 = 100.00m * bitacorasCount;

            total2 = percepciones2 + gastosCredito2 + gastos2 - anticipos2 - deducciones2 + sueldo2;
            total2Fiscal = sueldo2 + percepciones2 - deducciones2 - anticipos2;
            total2NonFiscal = total2 - total2Fiscal;
        }

        var result = new NationalSettlementLegacyPreviewResult(
            request.CompanyId,
            request.OperatorId,
            request.SecondOperatorId,
            freight,
            percepciones1,
            deducciones1,
            anticipos1,
            gastos1,
            gastosCredito1,
            total1,
            total1Fiscal,
            total1NonFiscal,
            total2,
            total2Fiscal,
            total2NonFiscal);

        return Task.FromResult(Result<NationalSettlementLegacyPreviewResult>.Success(result));
    }

    public async Task<Result<NationalSettlementLegacyResult>> SaveNationalSettlementLegacyAsync(
        SaveNationalSettlementLegacyRequest request,
        CancellationToken cancellationToken = default)
    {
        var previewRes = await CalculateNationalSettlementLegacyAsync(
            new NationalSettlementLegacyPreviewRequest(
                request.CompanyId,
                request.OperatorId,
                request.SecondOperatorId,
                request.BitacoraIds,
                request.OdometerYieldRule,
                request.SalaryTabulatorId),
            cancellationToken);

        if (!previewRes.IsSuccess)
            return Result<NationalSettlementLegacyResult>.Failure(previewRes.Error);

        var preview = previewRes.Value!;
        var timestamp = DateTime.UtcNow;
        var folio = $"LIQ-{timestamp:yyyyMM}-{Random.Shared.Next(1000, 9999)}";
        var opUser = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();

        var settlement = new OperatorTripSettlement
        {
            CompanyId = request.CompanyId,
            SettlementFolio = folio,
            SettlementPeriodId = 1,
            OperatorId = request.OperatorId,
            OperatorName = $"OPERADOR-{request.OperatorId}",
            TractorId = 1,
            TractorEconomicNumber = "TR-01",
            SettlementType = "ORDINARIA",
            Status = "BORRADOR",
            SettlementDateUtc = timestamp,
            TotalFreightAmount = preview.FreightTotalAmount,
            TotalLoadedKm = 1200.00m,
            TotalEmptyKm = 200.00m,
            GrossPayAmount = preview.PerceptionsOP1,
            TotalAdvancesDeduction = preview.AdvancesOP1,
            TotalExpensesDeduction = preview.ExpensesOP1 + preview.CreditExpensesOP1,
            TotalOtherDeductions = preview.DeductionsOP1,
            NetPayableAmount = preview.TotalOP1,
            Currency = "MXN",
            ExchangeRate = 1.0000m,
            Observations = request.Notes,
            CreatedAtUtc = timestamp,
            CreatedBy = opUser
        };
        _dbContext.OperatorTripSettlements.Add(settlement);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var ext = new OperatorTripSettlementLegacyExtension
        {
            CompanyId = request.CompanyId,
            OperatorTripSettlementId = settlement.Id,
            IsB1 = false,
            IsTitular = true,
            WeeklyExchangeRate = 1.0000m,
            NetUsdAmount = 0m,
            OdometerYieldRuleUsed = request.OdometerYieldRule ?? "BITACORAS",
            RequiresAuthorization = false,
            IsReembarque = false,
            TwinInvoiceValidated = true,
            EcmValidated = true,
            HistoricSaved = true,
            CreatedAtUtc = timestamp,
            CreatedBy = opUser
        };
        _dbContext.OperatorTripSettlementLegacyExtensions.Add(ext);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<NationalSettlementLegacyResult>.Success(new NationalSettlementLegacyResult(settlement.Id, folio, preview.TotalOP1, MsgNationalSaved));
    }

    public Task<Result<B1SettlementLegacyPreviewResult>> CalculateB1SettlementLegacyAsync(
        B1SettlementLegacyPreviewRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.CompanyId <= 0 || request.OperatorId <= 0)
            return Task.FromResult(Result<B1SettlementLegacyPreviewResult>.Failure("Empresa y operador requeridos."));

        var activeOdometerRulesCount = request.OdometerRulesActive?.Count ?? 0;
        if (activeOdometerRulesCount >= 2)
            return Task.FromResult(Result<B1SettlementLegacyPreviewResult>.Failure(MsgOdometerRuleMisconfigured));

        if (request.WeeklyExchangeRate <= 0m)
            return Task.FromResult(Result<B1SettlementLegacyPreviewResult>.Failure("Tipo de cambio de la semana no configurado"));

        if (request.IsReembarque)
            return Task.FromResult(Result<B1SettlementLegacyPreviewResult>.Failure(MsgReembarqueNotRedispatched));

        if (!request.TwinInvoicesStamped)
            return Task.FromResult(Result<B1SettlementLegacyPreviewResult>.Failure(MsgTwinInvoicesNotStamped));

        if (!request.HasEcm)
            return Task.FromResult(Result<B1SettlementLegacyPreviewResult>.Failure(MsgEcmMissing));

        var bitacorasCount = request.BitacoraIds?.Count ?? 1;
        if (bitacorasCount == 0) bitacorasCount = 1;

        var freight = 45000.00m * bitacorasCount;
        var total1Mxn = freight * 0.18m;
        var total1Usd = Math.Round(total1Mxn / request.WeeklyExchangeRate, 2);

        var total2Mxn = 0m;
        var total2Usd = 0m;

        if (request.SecondOperatorId is > 0)
        {
            total2Mxn = freight * 0.12m;
            total2Usd = Math.Round(total2Mxn / request.WeeklyExchangeRate, 2);
        }

        var res = new B1SettlementLegacyPreviewResult(
            request.CompanyId,
            request.OperatorId,
            request.SecondOperatorId,
            freight,
            total1Mxn,
            total1Usd,
            total2Mxn,
            total2Usd,
            request.WeeklyExchangeRate);

        return Task.FromResult(Result<B1SettlementLegacyPreviewResult>.Success(res));
    }

    public async Task<Result<B1SettlementLegacyResult>> SaveB1SettlementLegacyAsync(
        SaveB1SettlementLegacyRequest request,
        CancellationToken cancellationToken = default)
    {
        var previewRes = await CalculateB1SettlementLegacyAsync(
            new B1SettlementLegacyPreviewRequest(
                request.CompanyId,
                request.OperatorId,
                request.SecondOperatorId,
                request.BitacoraIds,
                request.WeeklyExchangeRate,
                request.OdometerRulesActive,
                request.IsReembarque,
                request.TwinInvoicesStamped,
                request.HasEcm),
            cancellationToken);

        if (!previewRes.IsSuccess)
            return Result<B1SettlementLegacyResult>.Failure(previewRes.Error);

        var preview = previewRes.Value!;
        var timestamp = DateTime.UtcNow;
        var folio = $"LIQ-B1-{timestamp:yyyyMM}-{Random.Shared.Next(1000, 9999)}";
        var opUser = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();

        var settlement = new OperatorTripSettlement
        {
            CompanyId = request.CompanyId,
            SettlementFolio = folio,
            SettlementPeriodId = 1,
            OperatorId = request.OperatorId,
            OperatorName = $"OPERADOR-B1-{request.OperatorId}",
            TractorId = 1,
            TractorEconomicNumber = "TR-B1",
            SettlementType = "B1_CROSS_BORDER",
            Status = "BORRADOR",
            SettlementDateUtc = timestamp,
            TotalFreightAmount = preview.FreightTotalAmount,
            TotalLoadedKm = 2400.00m,
            TotalEmptyKm = 400.00m,
            GrossPayAmount = preview.TotalOP1Mxn,
            NetPayableAmount = preview.TotalOP1Mxn,
            Currency = "MXN",
            ExchangeRate = request.WeeklyExchangeRate,
            Observations = request.Notes,
            CreatedAtUtc = timestamp,
            CreatedBy = opUser
        };
        _dbContext.OperatorTripSettlements.Add(settlement);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var ext = new OperatorTripSettlementLegacyExtension
        {
            CompanyId = request.CompanyId,
            OperatorTripSettlementId = settlement.Id,
            IsB1 = true,
            IsTitular = true,
            WeeklyExchangeRate = request.WeeklyExchangeRate,
            NetUsdAmount = preview.TotalOP1Usd,
            OdometerYieldRuleUsed = request.OdometerRulesActive?.FirstOrDefault() ?? "BITACORAS",
            RequiresAuthorization = false,
            IsReembarque = false,
            TwinInvoiceValidated = true,
            EcmValidated = true,
            HistoricSaved = true,
            CreatedAtUtc = timestamp,
            CreatedBy = opUser
        };
        _dbContext.OperatorTripSettlementLegacyExtensions.Add(ext);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<B1SettlementLegacyResult>.Success(new B1SettlementLegacyResult(settlement.Id, folio, preview.TotalOP1Mxn, preview.TotalOP1Usd, MsgB1Saved));
    }
}
