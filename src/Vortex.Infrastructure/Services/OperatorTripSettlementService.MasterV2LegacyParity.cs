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
    public async Task<Result<MasterSettlementV2LegacyResponse>> CalculateMasterSettlementV2LegacyAsync(
        CalculateMasterSettlementV2LegacyRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.CompanyId <= 0)
            return Result<MasterSettlementV2LegacyResponse>.Failure("Empresa requerida.");

        if (request.Operator1Id <= 0)
            return Result<MasterSettlementV2LegacyResponse>.Failure("Operador principal es requerido.");

        if (!request.ReceiptStartDate.HasValue || !request.ReceiptEndDate.HasValue ||
            request.ReceiptStartDate.Value == DateTime.MinValue || request.ReceiptEndDate.Value == DateTime.MinValue)
        {
            return Result<MasterSettlementV2LegacyResponse>.Failure(
                "No se pudieron obtener los días de cálculo para la liquidación, favor de seleccionar fecha Inicio y Fecha Fin");
        }

        var start = request.ReceiptStartDate.Value.Date;
        var end = request.ReceiptEndDate.Value.Date;
        if (end < start)
            return Result<MasterSettlementV2LegacyResponse>.Failure("La fecha de fin no puede ser anterior a la de inicio.");

        int calculatedDays = Math.Max(1, (int)(end - start).TotalDays + 1);

        decimal totalPerceptions1 = request.TripSalary1 + request.OtherIncome1;
        decimal totalDeductions1 = request.Advances1 + request.Gastos1 + request.Deductions1;
        decimal netTotal1 = totalPerceptions1 - totalDeductions1;
        decimal netFiscal1 = Math.Round(netTotal1 * 0.70m, 2);
        decimal netNoFiscal1 = netTotal1 - netFiscal1;

        decimal netTotal2 = 0m;
        if (request.Operator2Id.HasValue && request.Operator2Id.Value > 0)
        {
            decimal totalPerceptions2 = (request.TripSalary2 ?? 0m) + (request.OtherIncome2 ?? 0m);
            decimal totalDeductions2 = (request.Advances2 ?? 0m) + (request.Gastos2 ?? 0m) + (request.Deductions2 ?? 0m);
            netTotal2 = totalPerceptions2 - totalDeductions2;
        }

        var response = new MasterSettlementV2LegacyResponse(
            0,
            "PREVIEW-M2",
            Guid.NewGuid().ToString(),
            request.Operator1Id,
            request.Operator2Id,
            calculatedDays,
            netTotal1,
            netFiscal1,
            netNoFiscal1,
            netTotal2,
            "Cálculo de liquidación master realizado con éxito"
        );

        return await Task.FromResult(Result<MasterSettlementV2LegacyResponse>.Success(response));
    }

    public async Task<Result<MasterSettlementV2LegacyResponse>> SaveMasterSettlementV2LegacyAsync(
        SaveMasterSettlementV2LegacyRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.CompanyId <= 0)
            return Result<MasterSettlementV2LegacyResponse>.Failure("Empresa requerida.");

        if (request.Operator1Id <= 0)
            return Result<MasterSettlementV2LegacyResponse>.Failure("Operador principal es requerido.");

        if (!request.ReceiptStartDate.HasValue || !request.ReceiptEndDate.HasValue ||
            request.ReceiptStartDate.Value == DateTime.MinValue || request.ReceiptEndDate.Value == DateTime.MinValue)
        {
            return Result<MasterSettlementV2LegacyResponse>.Failure(
                "No se pudieron obtener los días de cálculo para la liquidación, favor de seleccionar fecha Inicio y Fecha Fin");
        }

        var calcResult = await CalculateMasterSettlementV2LegacyAsync(
            new CalculateMasterSettlementV2LegacyRequest(
                request.CompanyId,
                request.Operator1Id,
                request.Operator2Id,
                request.TractorId,
                request.ReceiptDate,
                request.ReceiptStartDate,
                request.ReceiptEndDate,
                request.OdometerStart,
                request.OdometerEnd,
                request.PeriodId,
                request.Bitacoras,
                request.TripSalary1,
                request.OtherIncome1,
                request.Advances1,
                request.Gastos1,
                request.Deductions1,
                request.TripSalary2,
                request.OtherIncome2,
                request.Advances2,
                request.Gastos2,
                request.Deductions2,
                request.DeductionsList
            ), cancellationToken);

        if (!calcResult.IsSuccess || calcResult.Value == null)
            return Result<MasterSettlementV2LegacyResponse>.Failure(calcResult.Error);

        var calc = calcResult.Value;
        var existingCount = await _dbContext.MasterSettlementV2Records
            .CountAsync(s => s.CompanyId == request.CompanyId, cancellationToken);
        var folio = $"LIQ-M2-{DateTime.UtcNow:yyyyMM}-{(existingCount + 1):D5}";
        var token = Guid.NewGuid().ToString();

        var record = new MasterSettlementV2Record
        {
            CompanyId = request.CompanyId,
            SettlementFolio = folio,
            SettlementToken = token,
            Operator1Id = request.Operator1Id,
            Operator2Id = request.Operator2Id,
            TractorId = request.TractorId,
            ReceiptDate = request.ReceiptDate ?? DateTime.UtcNow,
            ReceiptStartDate = request.ReceiptStartDate,
            ReceiptEndDate = request.ReceiptEndDate,
            OdometerStart = request.OdometerStart,
            OdometerEnd = request.OdometerEnd,
            CalculatedDays = calc.CalculatedDays,
            TripSalary1 = request.TripSalary1,
            GrossSalary1 = request.TripSalary1 + request.OtherIncome1,
            Advances1 = request.Advances1,
            Expenses1 = request.Gastos1,
            Deductions1 = request.Deductions1,
            OtherIncome1 = request.OtherIncome1,
            NetTotal1 = calc.NetTotal1,
            NetFiscal1 = calc.NetFiscal1,
            NetNoFiscal1 = calc.NetNoFiscal1,
            TripSalary2 = request.TripSalary2 ?? 0m,
            GrossSalary2 = (request.TripSalary2 ?? 0m) + (request.OtherIncome2 ?? 0m),
            Advances2 = request.Advances2 ?? 0m,
            Expenses2 = request.Gastos2 ?? 0m,
            Deductions2 = request.Deductions2 ?? 0m,
            OtherIncome2 = request.OtherIncome2 ?? 0m,
            NetTotal2 = calc.NetTotal2,
            PeriodId = request.PeriodId,
            Bitacoras = request.Bitacoras,
            Observations = request.Observations,
            Status = "GENERADA",
            CreatedBy = request.User ?? _tenantContext.CurrentUser ?? "SYSTEM",
            CreatedAtUtc = DateTime.UtcNow
        };

        _dbContext.MasterSettlementV2Records.Add(record);
        await _dbContext.SaveChangesAsync(cancellationToken);

        if (request.DeductionsList != null && request.DeductionsList.Count > 0)
        {
            foreach (var ded in request.DeductionsList)
            {
                var dedLine = new MasterSettlementV2DeductionLine
                {
                    CompanyId = request.CompanyId,
                    MasterSettlementV2RecordId = record.Id,
                    DeductionConceptId = ded.DeductionConceptId,
                    ConceptName = ded.ConceptName.Trim().ToUpperInvariant(),
                    Amount = ded.Amount,
                    Currency = string.IsNullOrWhiteSpace(ded.Currency) ? "MXN" : ded.Currency.Trim().ToUpperInvariant(),
                    CreatedBy = request.User ?? _tenantContext.CurrentUser ?? "SYSTEM",
                    CreatedAtUtc = DateTime.UtcNow
                };
                _dbContext.MasterSettlementV2DeductionLines.Add(dedLine);
            }
            await _dbContext.SaveChangesAsync(cancellationToken);
        }

        var response = new MasterSettlementV2LegacyResponse(
            record.Id,
            folio,
            token,
            record.Operator1Id,
            record.Operator2Id,
            calc.CalculatedDays,
            calc.NetTotal1,
            calc.NetFiscal1,
            calc.NetNoFiscal1,
            calc.NetTotal2,
            "Liquidación Master generada con éxito"
        );

        return Result<MasterSettlementV2LegacyResponse>.Success(response);
    }
}
