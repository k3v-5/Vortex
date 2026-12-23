using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Common.Results;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Vortex.Infrastructure.Services;

public partial class FiscalAuditService
{
    public async Task<Result<FiscalReconciliationDto>> ProcessReconciliationAsync(RunFiscalReconciliationCommand command, CancellationToken ct = default)
    {
        try
        {
            var policy = _policyProvider.GetPolicy<IFiscalAuditPolicy>(command.CompanyId);

            var satRecords = await _dbContext.SatMetadataRecords
                .Where(m => m.CompanyId == command.CompanyId &&
                            m.IssueDateUtc.Year == command.FiscalYear &&
                            m.IssueDateUtc.Month == command.FiscalMonth)
                .ToListAsync(ct);

            var blacklistRecords = await _dbContext.SatBlacklistRecords
                .Where(b => b.IsActiveRisk)
                .ToListAsync(ct);
            var blacklistDict = blacklistRecords
                .GroupBy(b => b.Rfc.ToUpperInvariant())
                .ToDictionary(g => g.Key, g => g.First());

            var erpInvoicesDict = new Dictionary<string, (decimal Total, string Status, string IssuerRfc, string ReceiverRfc, string IssuerName, string ReceiverName)>(StringComparer.OrdinalIgnoreCase);

            if (command.Direction == "EMITIDOS" || command.Direction == "GLOBAL")
            {
                var invoices = await _dbContext.Invoices
                    .Include(i => i.Timbre)
                    .Include(i => i.Totals)
                    .Where(i => i.CompanyId == command.CompanyId &&
                                i.IssueDateUtc.Year == command.FiscalYear &&
                                i.IssueDateUtc.Month == command.FiscalMonth)
                    .ToListAsync(ct);

                foreach (var inv in invoices)
                {
                    if (inv.Timbre != null && !string.IsNullOrWhiteSpace(inv.Timbre.Uuid))
                    {
                        var status = inv.Status.Equals("CANCELADO", StringComparison.OrdinalIgnoreCase) ? "CANCELADO" : "VIGENTE";
                        erpInvoicesDict[inv.Timbre.Uuid] = (
                            inv.Totals?.Total ?? 0m,
                            status,
                            "VTX901201XX1",
                            inv.ClientRfc,
                            "Vortex Transportes S.A. de C.V.",
                            inv.ClientBusinessName
                        );
                    }
                }
            }

            if (command.Direction == "RECIBIDOS" || command.Direction == "GLOBAL")
            {
                var vendorInvoices = await _dbContext.VendorInvoices
                    .Where(v => v.CompanyId == command.CompanyId &&
                                v.IssueDateUtc.Year == command.FiscalYear &&
                                v.IssueDateUtc.Month == command.FiscalMonth)
                    .ToListAsync(ct);

                foreach (var vinv in vendorInvoices)
                {
                    if (!string.IsNullOrWhiteSpace(vinv.Uuid))
                    {
                        var status = vinv.Status.Equals("CANCELADA", StringComparison.OrdinalIgnoreCase) ||
                                     vinv.Status.Equals("CANCELADO", StringComparison.OrdinalIgnoreCase) ? "CANCELADO" : "VIGENTE";
                        erpInvoicesDict[vinv.Uuid] = (
                            vinv.TotalAmount,
                            status,
                            vinv.VendorRfc,
                            "VTX901201XX1",
                            vinv.VendorLegalName,
                            "Vortex Transportes S.A. de C.V."
                        );
                    }
                }
            }

            var reconciliationItems = new List<FiscalReconciliationItem>();
            var processedUuids = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            var matchedCount = 0;
            var discrepanciesCount = 0;
            var criticalRiskCount = 0;

            foreach (var sat in satRecords)
            {
                processedUuids.Add(sat.Uuid);
                blacklistDict.TryGetValue(sat.IssuerRfc.ToUpperInvariant(), out var blacklistMatch);

                if (erpInvoicesDict.TryGetValue(sat.Uuid, out var erpData))
                {
                    var eval = policy.EvaluateDiscrepancy(sat.TotalAmount, erpData.Total, sat.SatStatus, erpData.Status, blacklistMatch);

                    if (eval.DiscrepancyType == "CONCILIADO_OK")
                        matchedCount++;
                    else
                        discrepanciesCount++;

                    if (eval.RiskLevel == "CRITICO")
                        criticalRiskCount++;

                    reconciliationItems.Add(new FiscalReconciliationItem
                    {
                        Uuid = sat.Uuid,
                        IssuerRfc = sat.IssuerRfc,
                        IssuerName = sat.IssuerName,
                        ReceiverRfc = sat.ReceiverRfc,
                        ReceiverName = sat.ReceiverName,
                        VoucherType = sat.VoucherType,
                        SatAmount = sat.TotalAmount,
                        ErpAmount = erpData.Total,
                        SatStatus = sat.SatStatus,
                        ErpStatus = erpData.Status,
                        SatCancellationDateUtc = sat.CancellationDateUtc,
                        DiscrepancyType = eval.DiscrepancyType,
                        RiskLevel = eval.RiskLevel,
                        BlacklistSituation = blacklistMatch?.TaxpayerSituation,
                        RemediationRecommendation = eval.Recommendation,
                        CreatedBy = command.ExecutedBy,
                        CreatedAtUtc = DateTime.UtcNow
                    });
                }
                else
                {
                    var eval = policy.EvaluateDiscrepancy(sat.TotalAmount, 0m, sat.SatStatus, "NO_REGISTRADO", blacklistMatch);
                    discrepanciesCount++;
                    if (eval.RiskLevel == "CRITICO")
                        criticalRiskCount++;

                    reconciliationItems.Add(new FiscalReconciliationItem
                    {
                        Uuid = sat.Uuid,
                        IssuerRfc = sat.IssuerRfc,
                        IssuerName = sat.IssuerName,
                        ReceiverRfc = sat.ReceiverRfc,
                        ReceiverName = sat.ReceiverName,
                        VoucherType = sat.VoucherType,
                        SatAmount = sat.TotalAmount,
                        ErpAmount = 0m,
                        SatStatus = sat.SatStatus,
                        ErpStatus = "NO_REGISTRADO",
                        SatCancellationDateUtc = sat.CancellationDateUtc,
                        DiscrepancyType = eval.DiscrepancyType,
                        RiskLevel = eval.RiskLevel,
                        BlacklistSituation = blacklistMatch?.TaxpayerSituation,
                        RemediationRecommendation = eval.Recommendation,
                        CreatedBy = command.ExecutedBy,
                        CreatedAtUtc = DateTime.UtcNow
                    });
                }
            }

            foreach (var kvp in erpInvoicesDict)
            {
                if (!processedUuids.Contains(kvp.Key))
                {
                    blacklistDict.TryGetValue(kvp.Value.IssuerRfc.ToUpperInvariant(), out var blacklistMatch);
                    var eval = policy.EvaluateDiscrepancy(0m, kvp.Value.Total, "NO_ENCONTRADO", kvp.Value.Status, blacklistMatch);
                    discrepanciesCount++;
                    if (eval.RiskLevel == "CRITICO")
                        criticalRiskCount++;

                    reconciliationItems.Add(new FiscalReconciliationItem
                    {
                        Uuid = kvp.Key,
                        IssuerRfc = kvp.Value.IssuerRfc,
                        IssuerName = kvp.Value.IssuerName,
                        ReceiverRfc = kvp.Value.ReceiverRfc,
                        ReceiverName = kvp.Value.ReceiverName,
                        VoucherType = "I",
                        SatAmount = 0m,
                        ErpAmount = kvp.Value.Total,
                        SatStatus = "NO_ENCONTRADO",
                        ErpStatus = kvp.Value.Status,
                        DiscrepancyType = "FALTANTE_EN_SAT",
                        RiskLevel = "ALTO",
                        BlacklistSituation = blacklistMatch?.TaxpayerSituation,
                        RemediationRecommendation = "Comprobante emitido en ERP no reportado por el SAT. Verificar si fue cancelado ante el PAC o reexpedir.",
                        CreatedBy = command.ExecutedBy,
                        CreatedAtUtc = DateTime.UtcNow
                    });
                }
            }

            var sumSat = satRecords.Sum(s => s.TotalAmount);
            var sumErp = erpInvoicesDict.Values.Sum(v => v.Total);
            var overallRisk = criticalRiskCount > 0 ? "CRITICO" : (discrepanciesCount > 0 ? "ALTO" : "BAJO");

            var reconciliation = new FiscalReconciliation
            {
                CompanyId = command.CompanyId,
                Folio = $"CONC-SAT-{command.FiscalYear}-{command.FiscalMonth:D2}-{command.Direction[..3]}",
                FiscalYear = command.FiscalYear,
                FiscalMonth = command.FiscalMonth,
                Direction = command.Direction,
                ExecutionDateUtc = DateTime.UtcNow,
                Status = discrepanciesCount > 0 ? "CON_OBSERVACIONES" : "CONCLUIDA",
                TotalSatRecords = satRecords.Count,
                TotalErpRecords = erpInvoicesDict.Count,
                MatchedRecordsCount = matchedCount,
                DiscrepanciesCount = discrepanciesCount,
                CriticalRiskCount = criticalRiskCount,
                TotalAmountSat = sumSat,
                TotalAmountErp = sumErp,
                NetDiscrepancyAmount = Math.Abs(sumSat - sumErp),
                OverallRiskLevel = overallRisk,
                PolicyEvaluationRemarks = $"Evaluado conforme a política tenant (Tolerancia centavos: ${policy.MaxCentTolerance:N2} MXN, Bloqueo EFOS presuntos: {policy.BlockPresumedEfos}).",
                ExecutedBy = command.ExecutedBy,
                Items = reconciliationItems,
                CreatedBy = command.ExecutedBy,
                CreatedAtUtc = DateTime.UtcNow
            };

            _dbContext.FiscalReconciliations.Add(reconciliation);
            await _dbContext.SaveChangesAsync(ct);

            _logger.LogInformation("Conciliación fiscal ejecutada con éxito: {Folio} (Matched: {Matched}, Discrepancies: {Discrepancies}, Critical: {Critical})",
                reconciliation.Folio, matchedCount, discrepanciesCount, criticalRiskCount);

            return await GetReconciliationByIdAsync(reconciliation.Id, ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al ejecutar conciliación fiscal");
            return Result<FiscalReconciliationDto>.Failure(ex.Message);
        }
    }

    public async Task<Result<FiscalReconciliationDto>> GetReconciliationByIdAsync(int id, CancellationToken ct = default)
    {
        try
        {
            var r = await _dbContext.FiscalReconciliations
                .Include(x => x.Items)
                .FirstOrDefaultAsync(x => x.Id == id, ct);

            if (r == null)
                return Result<FiscalReconciliationDto>.Failure($"No se encontró la conciliación fiscal #{id}.");

            var itemsDto = r.Items.Select(i => new FiscalReconciliationItemDto(
                i.Id,
                i.FiscalReconciliationId,
                i.Uuid,
                i.IssuerRfc,
                i.IssuerName,
                i.ReceiverRfc,
                i.ReceiverName,
                i.VoucherType,
                i.SatAmount,
                i.ErpAmount,
                i.DifferenceAmount,
                i.SatStatus,
                i.ErpStatus,
                i.SatCancellationDateUtc,
                i.DiscrepancyType,
                i.RiskLevel,
                i.BlacklistSituation,
                i.RemediationRecommendation,
                i.IsResolved,
                i.ResolutionNotes
            )).ToList();

            var dto = new FiscalReconciliationDto(
                r.Id,
                r.CompanyId,
                r.Folio,
                r.FiscalYear,
                r.FiscalMonth,
                r.Direction,
                r.ExecutionDateUtc,
                r.Status,
                r.TotalSatRecords,
                r.TotalErpRecords,
                r.MatchedRecordsCount,
                r.DiscrepanciesCount,
                r.CriticalRiskCount,
                r.TotalAmountSat,
                r.TotalAmountErp,
                r.NetDiscrepancyAmount,
                r.OverallRiskLevel,
                r.PolicyEvaluationRemarks,
                r.ExecutedBy,
                itemsDto
            );

            return Result<FiscalReconciliationDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener conciliación #{Id}", id);
            return Result<FiscalReconciliationDto>.Failure(ex.Message);
        }
    }

    public async Task<Result<List<FiscalReconciliationDto>>> GetReconciliationsAsync(int companyId, CancellationToken ct = default)
    {
        try
        {
            var list = await _dbContext.FiscalReconciliations
                .Where(r => r.CompanyId == companyId)
                .OrderByDescending(r => r.ExecutionDateUtc)
                .Select(r => new FiscalReconciliationDto(
                    r.Id,
                    r.CompanyId,
                    r.Folio,
                    r.FiscalYear,
                    r.FiscalMonth,
                    r.Direction,
                    r.ExecutionDateUtc,
                    r.Status,
                    r.TotalSatRecords,
                    r.TotalErpRecords,
                    r.MatchedRecordsCount,
                    r.DiscrepanciesCount,
                    r.CriticalRiskCount,
                    r.TotalAmountSat,
                    r.TotalAmountErp,
                    r.NetDiscrepancyAmount,
                    r.OverallRiskLevel,
                    r.PolicyEvaluationRemarks,
                    r.ExecutedBy,
                    new List<FiscalReconciliationItemDto>()
                ))
                .ToListAsync(ct);

            return Result<List<FiscalReconciliationDto>>.Success(list);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al listar conciliaciones fiscales");
            return Result<List<FiscalReconciliationDto>>.Failure(ex.Message);
        }
    }

    public async Task<Result<FiscalReconciliationDto>> EvaluateReconciliationWithPolicyAsync(int id, CancellationToken ct = default)
    {
        try
        {
            var reconciliation = await _dbContext.FiscalReconciliations
                .Include(r => r.Items)
                .FirstOrDefaultAsync(r => r.Id == id, ct);

            if (reconciliation == null)
                return Result<FiscalReconciliationDto>.Failure($"Conciliación #{id} no encontrada.");

            var policy = _policyProvider.GetPolicy<IFiscalAuditPolicy>(reconciliation.CompanyId);

            var blacklistRecords = await _dbContext.SatBlacklistRecords.Where(b => b.IsActiveRisk).ToListAsync(ct);
            var blacklistDict = blacklistRecords.ToDictionary(b => b.Rfc.ToUpperInvariant(), b => b);

            var critCount = 0;
            var discCount = 0;

            foreach (var item in reconciliation.Items)
            {
                blacklistDict.TryGetValue(item.IssuerRfc.ToUpperInvariant(), out var blMatch);
                var eval = policy.EvaluateDiscrepancy(item.SatAmount, item.ErpAmount, item.SatStatus, item.ErpStatus, blMatch);

                item.DiscrepancyType = eval.DiscrepancyType;
                item.RiskLevel = eval.RiskLevel;
                item.RemediationRecommendation = eval.Recommendation;
                item.BlacklistSituation = blMatch?.TaxpayerSituation;

                if (eval.RiskLevel == "CRITICO") critCount++;
                if (eval.DiscrepancyType != "CONCILIADO_OK") discCount++;
            }

            reconciliation.CriticalRiskCount = critCount;
            reconciliation.DiscrepanciesCount = discCount;
            reconciliation.OverallRiskLevel = critCount > 0 ? "CRITICO" : (discCount > 0 ? "ALTO" : "BAJO");
            reconciliation.PolicyEvaluationRemarks = $"Re-evaluación completada con {policy.GetType().Name}.";
            reconciliation.UpdatedAtUtc = DateTime.UtcNow;

            await _dbContext.SaveChangesAsync(ct);

            return await GetReconciliationByIdAsync(id, ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al evaluar conciliación con política");
            return Result<FiscalReconciliationDto>.Failure(ex.Message);
        }
    }
}
