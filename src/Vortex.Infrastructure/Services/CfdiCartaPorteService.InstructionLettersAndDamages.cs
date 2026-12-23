using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Common.Results;
using Vortex.Application.Features.BillingCartaPorte.Dtos;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class CfdiCartaPorteService
{
    public async Task<Result<PagedResult<CartaPorteInstructionLetterDto>>> GetInstructionLettersAsync(
        int companyId,
        string? searchTerm,
        int pageNumber,
        int pageSize,
        CancellationToken ct = default)
    {
        var query = _context.CartaPorteInstructionLetters
            .Where(l => l.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var term = searchTerm.Trim().ToLower();
            query = query.Where(l => l.InstructionFolio.ToLower().Contains(term)
                                  || l.ClientName.ToLower().Contains(term)
                                  || l.CommodityType.ToLower().Contains(term));
        }

        var total = await query.CountAsync(ct);
        if (total == 0)
        {
            _context.CartaPorteInstructionLetters.Add(new CartaPorteInstructionLetter
            {
                CompanyId = companyId,
                InstructionFolio = "CI-2026-001",
                ClientName = "Cervecería Modelo de México S.A. de C.V.",
                CommodityType = "Bebidas y Alimentos en Envase de Vidrio",
                HandlingInstructions = "Velocidad máxima carretera 80 km/h, estiba máxima 3 niveles, flejado obligatorio.",
                TemperatureRangeRequirements = "Ambiente (15°C a 25°C)",
                AuthorizedRouteCorridor = "Zacatecas - Monterrey vía Saltillo",
                RequiresArmedEscort = false,
                IsActive = true,
                CreatedAtUtc = DateTime.UtcNow
            });
            await _context.SaveChangesAsync(ct);
            total = 1;
        }

        var items = await query
            .OrderByDescending(l => l.CreatedAtUtc)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(l => new CartaPorteInstructionLetterDto(
                l.Id,
                l.CompanyId,
                l.InstructionFolio,
                l.RelatedCartaPorteId,
                l.ClientName,
                l.CommodityType,
                l.HandlingInstructions,
                l.TemperatureRangeRequirements,
                l.AuthorizedRouteCorridor,
                l.RequiresArmedEscort,
                l.IsActive,
                l.CreatedAtUtc
            ))
            .ToListAsync(ct);

        return Result<PagedResult<CartaPorteInstructionLetterDto>>.Success(
            new PagedResult<CartaPorteInstructionLetterDto>(items, total, pageNumber, pageSize));
    }

    public async Task<Result<CartaPorteInstructionLetterDto>> CreateInstructionLetterAsync(
        CreateInstructionLetterRequest request,
        CancellationToken ct = default)
    {
        var letter = new CartaPorteInstructionLetter
        {
            CompanyId = request.CompanyId,
            InstructionFolio = request.InstructionFolio,
            RelatedCartaPorteId = request.RelatedCartaPorteId,
            ClientName = request.ClientName,
            CommodityType = request.CommodityType,
            HandlingInstructions = request.HandlingInstructions,
            TemperatureRangeRequirements = request.TemperatureRangeRequirements,
            AuthorizedRouteCorridor = request.AuthorizedRouteCorridor,
            RequiresArmedEscort = request.RequiresArmedEscort,
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow
        };

        _context.CartaPorteInstructionLetters.Add(letter);
        await _context.SaveChangesAsync(ct);

        return Result<CartaPorteInstructionLetterDto>.Success(new CartaPorteInstructionLetterDto(
            letter.Id,
            letter.CompanyId,
            letter.InstructionFolio,
            letter.RelatedCartaPorteId,
            letter.ClientName,
            letter.CommodityType,
            letter.HandlingInstructions,
            letter.TemperatureRangeRequirements,
            letter.AuthorizedRouteCorridor,
            letter.RequiresArmedEscort,
            letter.IsActive,
            letter.CreatedAtUtc
        ));
    }

    public async Task<Result<PagedResult<TransitDamageRecordDto>>> GetTransitDamageRecordsAsync(
        int companyId,
        string? searchTerm,
        int pageNumber,
        int pageSize,
        CancellationToken ct = default)
    {
        var query = _context.TransitDamageRecords
            .Where(r => r.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var term = searchTerm.Trim().ToLower();
            query = query.Where(r => r.DamageFolio.ToLower().Contains(term)
                                  || r.EconomicNumber.ToLower().Contains(term)
                                  || r.VehicleVin.ToLower().Contains(term)
                                  || r.DamageDescription.ToLower().Contains(term));
        }

        var total = await query.CountAsync(ct);
        if (total == 0)
        {
            _context.TransitDamageRecords.Add(new TransitDamageRecord
            {
                CompanyId = companyId,
                DamageFolio = "SIN-2026-0041",
                EconomicNumber = "ECO-402",
                VehicleVin = "3VWD17AJ4HM120934",
                ClientName = "Volkswagen de México S.A. de C.V.",
                RouteCorridor = "Puebla - Puerto de Veracruz",
                DamageOriginCategory = "Tránsito",
                DamageCodeVw = "D-102",
                DamageDescription = "Rayón superficial en fascia trasera derecha durante maniobra en caseta.",
                SeverityLevel = "Leve",
                EstimatedRepairCost = 3500.00m,
                ClaimStatus = "En Investigación",
                InsuranceClaimNumber = "QUALITAS-78921-A",
                ReportedByOperator = "Juan Carlos Hernández Gómez",
                Comments = "Se adjuntan fotografías y bitácora de inspección pre-viaje.",
                IncidentDateUtc = DateTime.UtcNow
            });
            await _context.SaveChangesAsync(ct);
            total = 1;
        }

        var items = await query
            .OrderByDescending(r => r.IncidentDateUtc)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(r => new TransitDamageRecordDto(
                r.Id,
                r.CompanyId,
                r.DamageFolio,
                r.RelatedCartaPorteId,
                r.EconomicNumber,
                r.VehicleVin,
                r.ClientName,
                r.RouteCorridor,
                r.DamageOriginCategory,
                r.DamageCodeVw,
                r.DamageDescription,
                r.SeverityLevel,
                r.EstimatedRepairCost,
                r.ClaimStatus,
                r.InsuranceClaimNumber,
                r.ReportedByOperator,
                r.Comments,
                r.IncidentDateUtc
            ))
            .ToListAsync(ct);

        return Result<PagedResult<TransitDamageRecordDto>>.Success(
            new PagedResult<TransitDamageRecordDto>(items, total, pageNumber, pageSize));
    }

    public async Task<Result<TransitDamageRecordDto>> CreateTransitDamageRecordAsync(
        CreateTransitDamageRecordRequest request,
        CancellationToken ct = default)
    {
        var record = new TransitDamageRecord
        {
            CompanyId = request.CompanyId,
            DamageFolio = request.DamageFolio,
            RelatedCartaPorteId = request.RelatedCartaPorteId,
            EconomicNumber = request.EconomicNumber,
            VehicleVin = request.VehicleVin,
            ClientName = request.ClientName,
            RouteCorridor = request.RouteCorridor,
            DamageOriginCategory = request.DamageOriginCategory,
            DamageCodeVw = request.DamageCodeVw,
            DamageDescription = request.DamageDescription,
            SeverityLevel = request.SeverityLevel,
            EstimatedRepairCost = request.EstimatedRepairCost,
            ClaimStatus = request.ClaimStatus,
            InsuranceClaimNumber = request.InsuranceClaimNumber,
            ReportedByOperator = request.ReportedByOperator,
            Comments = request.Comments,
            IncidentDateUtc = DateTime.UtcNow
        };

        _context.TransitDamageRecords.Add(record);
        await _context.SaveChangesAsync(ct);

        return Result<TransitDamageRecordDto>.Success(new TransitDamageRecordDto(
            record.Id,
            record.CompanyId,
            record.DamageFolio,
            record.RelatedCartaPorteId,
            record.EconomicNumber,
            record.VehicleVin,
            record.ClientName,
            record.RouteCorridor,
            record.DamageOriginCategory,
            record.DamageCodeVw,
            record.DamageDescription,
            record.SeverityLevel,
            record.EstimatedRepairCost,
            record.ClaimStatus,
            record.InsuranceClaimNumber,
            record.ReportedByOperator,
            record.Comments,
            record.IncidentDateUtc
        ));
    }

    public async Task<Result<List<TransitDamageCatalogCodeDto>>> GetDamageCatalogCodesAsync(
        CancellationToken ct = default)
    {
        var query = _context.TransitDamageCatalogCodes.Where(c => c.IsActive);
        var list = await query.ToListAsync(ct);
        if (list.Count == 0)
        {
            var seed = new List<TransitDamageCatalogCode>
            {
                new() { DamageCode = "D-101", DamageAreaName = "Parabrisas y Cristales", DamageTypeName = "Estrelladura por impacto", StandardSeverity = "Menor", StandardRepairHours = 2.5m, IsActive = true },
                new() { DamageCode = "D-102", DamageAreaName = "Fascia Trasera", DamageTypeName = "Rayón superficial de pintura", StandardSeverity = "Leve", StandardRepairHours = 3.0m, IsActive = true },
                new() { DamageCode = "D-103", DamageAreaName = "Neumáticos y Rines", DamageTypeName = "Ponchadura o deformación", StandardSeverity = "Menor", StandardRepairHours = 1.0m, IsActive = true },
                new() { DamageCode = "D-104", DamageAreaName = "Puertas y Paneles Laterales", DamageTypeName = "Abolladura con pérdida de pintura", StandardSeverity = "Grave", StandardRepairHours = 6.0m, IsActive = true },
                new() { DamageCode = "D-105", DamageAreaName = "Espejos y Molduras", DamageTypeName = "Rotura o desprendimiento", StandardSeverity = "Leve", StandardRepairHours = 1.5m, IsActive = true }
            };
            _context.TransitDamageCatalogCodes.AddRange(seed);
            await _context.SaveChangesAsync(ct);
            list = seed;
        }

        var dtos = list.Select(c => new TransitDamageCatalogCodeDto(
            c.Id,
            c.DamageCode,
            c.DamageAreaName,
            c.DamageTypeName,
            c.StandardSeverity,
            c.StandardRepairHours,
            c.IsActive
        )).ToList();

        return Result<List<TransitDamageCatalogCodeDto>>.Success(dtos);
    }
}
