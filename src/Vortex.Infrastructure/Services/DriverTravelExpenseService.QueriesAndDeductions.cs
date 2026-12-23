using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.DriverTravelExpenses.Dtos;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class DriverTravelExpenseService
{
    public async Task<PartnerExpenseDeductionDto> CreatePartnerDeductionAsync(int advanceId, CreatePartnerDeductionPayload payload, int companyId, CancellationToken ct = default)
    {
        var advance = await _context.DriverTravelAdvances
            .FirstOrDefaultAsync(a => a.Id == advanceId && a.CompanyId == companyId, ct)
            ?? throw new KeyNotFoundException($"No se encontró el anticipo de viático con ID {advanceId}.");

        var deduction = new PartnerExpenseDeduction
        {
            CompanyId = companyId,
            PartnerOwnerId = payload.PartnerOwnerId,
            PartnerName = payload.PartnerName,
            DriverTravelAdvanceId = advanceId,
            TravelExpenseProofId = payload.TravelExpenseProofId,
            DeductionAmount = payload.DeductionAmount,
            DeductionReason = payload.DeductionReason,
            DeductionDateUtc = DateTime.UtcNow,
            IsAppliedToSettlement = false,
            AppliedBy = payload.User,
            AppliedAtUtc = DateTime.UtcNow,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = payload.User
        };

        _context.PartnerExpenseDeductions.Add(deduction);
        await _context.SaveChangesAsync(ct);

        return new PartnerExpenseDeductionDto(
            deduction.Id,
            deduction.CompanyId,
            deduction.PartnerOwnerId,
            deduction.PartnerName,
            deduction.DriverTravelAdvanceId,
            deduction.TravelExpenseProofId,
            deduction.DeductionAmount,
            deduction.DeductionReason,
            deduction.DeductionDateUtc,
            deduction.IsAppliedToSettlement,
            deduction.SettlementBatchId,
            deduction.AppliedBy,
            deduction.AppliedAtUtc
        );
    }

    public async Task<DriverTravelAdvanceDetailDto?> GetAdvanceDetailAsync(int advanceId, int companyId, CancellationToken ct = default)
    {
        var advance = await _context.DriverTravelAdvances
            .Include(a => a.ExpenseProofs)
            .FirstOrDefaultAsync(a => a.Id == advanceId && a.CompanyId == companyId, ct);

        if (advance == null) return null;

        var deductions = await _context.PartnerExpenseDeductions
            .Where(d => d.CompanyId == companyId && d.DriverTravelAdvanceId == advanceId)
            .ToListAsync(ct);

        var advanceDto = MapToDto(advance, advance.ExpenseProofs.Count);
        var proofDtos = advance.ExpenseProofs.Select(MapProofToDto).ToList();
        var deductionDtos = deductions.Select(d => new PartnerExpenseDeductionDto(
            d.Id,
            d.CompanyId,
            d.PartnerOwnerId,
            d.PartnerName,
            d.DriverTravelAdvanceId,
            d.TravelExpenseProofId,
            d.DeductionAmount,
            d.DeductionReason,
            d.DeductionDateUtc,
            d.IsAppliedToSettlement,
            d.SettlementBatchId,
            d.AppliedBy,
            d.AppliedAtUtc
        )).ToList();

        return new DriverTravelAdvanceDetailDto(advanceDto, proofDtos, deductionDtos);
    }

    public async Task<List<DriverTravelAdvanceDto>> GetAdvancesAsync(string? status, int? operatorId, int companyId, CancellationToken ct = default)
    {
        var query = _context.DriverTravelAdvances
            .Include(a => a.ExpenseProofs)
            .Where(a => a.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(status) && Enum.TryParse<DriverAdvanceStatus>(status, true, out var statusEnum))
        {
            query = query.Where(a => a.Status == statusEnum);
        }

        if (operatorId.HasValue && operatorId.Value > 0)
        {
            query = query.Where(a => a.OperatorEmployeeId == operatorId.Value);
        }

        var list = await query.OrderByDescending(a => a.RequestDateUtc).Take(100).ToListAsync(ct);
        return list.Select(a => MapToDto(a, a.ExpenseProofs.Count)).ToList();
    }

    public async Task<DriverTravelExpenseSummaryDto> GetSummaryAsync(int companyId, CancellationToken ct = default)
    {
        var advances = await _context.DriverTravelAdvances
            .Where(a => a.CompanyId == companyId)
            .ToListAsync(ct);

        var today = DateTime.UtcNow.Date;

        var totalAdvances = advances.Count;
        var activeInRoute = advances.Count(a => a.Status == DriverAdvanceStatus.DISPERSADO || a.Status == DriverAdvanceStatus.EN_COMPROBACION);
        var pendingVerification = advances.Count(a => a.Status == DriverAdvanceStatus.EN_COMPROBACION);
        var totalDisbursed = advances.Sum(a => a.DisbursedAmount);
        var totalVerified = advances.Sum(a => a.VerifiedAmount);
        var totalPendingBalance = advances.Where(a => a.Status != DriverAdvanceStatus.CANCELADO).Sum(a => a.BalanceAmount);
        var liquidatedToday = advances.Count(a => a.Status == DriverAdvanceStatus.LIQUIDADO && a.ActualReturnDateUtc.HasValue && a.ActualReturnDateUtc.Value.Date == today);

        var pendingProofs = await _context.TravelExpenseProofs
            .CountAsync(p => p.CompanyId == companyId && p.Status == ExpenseProofStatus.REGISTRADO, ct);

        return new DriverTravelExpenseSummaryDto(
            totalAdvances,
            activeInRoute,
            pendingVerification,
            totalDisbursed,
            totalVerified,
            totalPendingBalance,
            pendingProofs,
            liquidatedToday
        );
    }

    public async Task<List<DriverTravelExpenseLookupItem>> GetLookupsAsync(string catalogType, int companyId, CancellationToken ct = default)
    {
        var norm = catalogType?.Trim().ToUpperInvariant() ?? string.Empty;
        var items = await _context.DriverTravelExpenseLookupItems
            .Where(i => i.CompanyId == companyId && (string.IsNullOrEmpty(norm) || i.CatalogType.ToUpper() == norm) && i.IsActive)
            .ToListAsync(ct);

        if (!items.Any())
        {
            return norm switch
            {
                "CONCEPTO_GASTO" or "CONCEPTOS" => new List<DriverTravelExpenseLookupItem>
                {
                    new() { Id = 1, CompanyId = companyId, CatalogType = "CONCEPTO_GASTO", Code = "DIESEL", Description = "Combustible Diésel en Ruta" },
                    new() { Id = 2, CompanyId = companyId, CatalogType = "CONCEPTO_GASTO", Code = "CASETA", Description = "Peajes y Casetas de Autopista" },
                    new() { Id = 3, CompanyId = companyId, CatalogType = "CONCEPTO_GASTO", Code = "ALIMENTOS", Description = "Consumo de Alimentos Operador" },
                    new() { Id = 4, CompanyId = companyId, CatalogType = "CONCEPTO_GASTO", Code = "HOSPEDAJE", Description = "Hospedaje en Parador / Hotel" },
                    new() { Id = 5, CompanyId = companyId, CatalogType = "CONCEPTO_GASTO", Code = "MANIOBRA", Description = "Maniobras de Carga y Descarga" }
                },
                "CATEGORIAS" or "CATEGORIA_GASTO" => new List<DriverTravelExpenseLookupItem>
                {
                    new() { Id = 6, CompanyId = companyId, CatalogType = "CATEGORIAS", Code = "COMBUSTIBLE_DIESEL", Description = "Combustible Diésel" },
                    new() { Id = 7, CompanyId = companyId, CatalogType = "CATEGORIAS", Code = "CASETAS_PEAJE", Description = "Casetas y Peajes" },
                    new() { Id = 8, CompanyId = companyId, CatalogType = "CATEGORIAS", Code = "ALIMENTOS", Description = "Alimentos" },
                    new() { Id = 9, CompanyId = companyId, CatalogType = "CATEGORIAS", Code = "HOSPEDAJE", Description = "Hospedaje" },
                    new() { Id = 10, CompanyId = companyId, CatalogType = "CATEGORIAS", Code = "MANIOBRAS", Description = "Maniobras" },
                    new() { Id = 11, CompanyId = companyId, CatalogType = "CATEGORIAS", Code = "OTRO", Description = "Otros Gastos" }
                },
                "ESTATUS_VIATICO" or "ESTATUS" => new List<DriverTravelExpenseLookupItem>
                {
                    new() { Id = 12, CompanyId = companyId, CatalogType = "ESTATUS_VIATICO", Code = "SOLICITADO", Description = "Solicitado por Tráfico" },
                    new() { Id = 13, CompanyId = companyId, CatalogType = "ESTATUS_VIATICO", Code = "AUTORIZADO", Description = "Autorizado por Jefatura" },
                    new() { Id = 14, CompanyId = companyId, CatalogType = "ESTATUS_VIATICO", Code = "DISPERSADO", Description = "Dispersado Bancariamente" },
                    new() { Id = 15, CompanyId = companyId, CatalogType = "ESTATUS_VIATICO", Code = "EN_COMPROBACION", Description = "En Comprobación de Gastos" },
                    new() { Id = 16, CompanyId = companyId, CatalogType = "ESTATUS_VIATICO", Code = "LIQUIDADO", Description = "Liquidado y Cuadrado" }
                },
                _ => new List<DriverTravelExpenseLookupItem>
                {
                    new() { Id = 20, CompanyId = companyId, CatalogType = catalogType ?? "GENERAL", Code = "DEF", Description = "Registro Estándar" }
                }
            };
        }

        return items;
    }
}
