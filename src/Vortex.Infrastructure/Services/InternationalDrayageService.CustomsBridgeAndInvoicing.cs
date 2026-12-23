using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Common.Results;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Application.Validators;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Vortex.Infrastructure.Services;

public partial class InternationalDrayageService
{
    public async Task<PagedResult<CustomsPedimentoRegistrationDto>> GetPedimentosAsync(
        string? filter,
        string? customsPort,
        int page = 1,
        int pageSize = 15,
        CancellationToken cancellationToken = default)
    {
        var companyId = GetCurrentCompanyId();
        var query = _context.CustomsPedimentoRegistrations
            .AsNoTracking()
            .Where(p => p.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(filter))
        {
            var f = filter.Trim().ToLower();
            query = query.Where(p =>
                p.PedimentoNumber.ToLower().Contains(f) ||
                p.CommercialInvoiceNumber.ToLower().Contains(f) ||
                p.ImporterExporterName.ToLower().Contains(f) ||
                p.ImporterExporterRfcOrTaxId.ToLower().Contains(f));
        }

        if (!string.IsNullOrWhiteSpace(customsPort))
        {
            query = query.Where(p => p.CustomsPortCode == customsPort);
        }

        var total = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderByDescending(p => p.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(p => new CustomsPedimentoRegistrationDto(
                p.Id,
                p.CompanyId,
                p.DrayageTransferTripId,
                p.PedimentoNumber,
                p.CustomsKey,
                p.CustomsPortCode,
                p.CustomsBrokerPatent,
                p.CommercialInvoiceNumber,
                p.CommercialValueUsd,
                p.CommercialValueMxn,
                p.ExchangeRate,
                p.ImporterExporterRfcOrTaxId,
                p.ImporterExporterName,
                p.TariffFractionCode,
                p.TotalGrossWeightKg,
                p.DodaGenerated,
                p.ValidationStatus,
                p.CreatedAtUtc
            ))
            .ToListAsync(cancellationToken);

        return new PagedResult<CustomsPedimentoRegistrationDto>(items, total, page, pageSize);
    }

    public async Task<Result<CustomsPedimentoRegistrationDto>> CreatePedimentoAsync(CreateCustomsPedimentoRegistrationDto dto, string user, CancellationToken cancellationToken = default)
    {
        var valResult = await _createPedimentoValidator.ValidateAsync(dto, cancellationToken);
        if (!valResult.IsValid)
            return Result<CustomsPedimentoRegistrationDto>.Failure(string.Join(" | ", valResult.Errors.Select(e => e.ErrorMessage)));

        var companyId = GetCurrentCompanyId();
        var rate = dto.ExchangeRate > 0 ? dto.ExchangeRate : 18.50m;
        var valueMxn = Math.Round(dto.CommercialValueUsd * rate, 2);

        var entity = new CustomsPedimentoRegistration
        {
            CompanyId = companyId,
            DrayageTransferTripId = dto.DrayageTransferTripId,
            PedimentoNumber = dto.PedimentoNumber,
            CustomsKey = dto.CustomsKey,
            CustomsPortCode = dto.CustomsPortCode,
            CustomsBrokerPatent = dto.CustomsBrokerPatent,
            CommercialInvoiceNumber = dto.CommercialInvoiceNumber,
            CommercialValueUsd = dto.CommercialValueUsd,
            CommercialValueMxn = valueMxn,
            ExchangeRate = rate,
            ImporterExporterRfcOrTaxId = dto.ImporterExporterRfcOrTaxId,
            ImporterExporterName = dto.ImporterExporterName,
            TariffFractionCode = dto.TariffFractionCode,
            TotalGrossWeightKg = dto.TotalGrossWeightKg,
            DodaGenerated = dto.DodaGenerated,
            ValidationStatus = string.IsNullOrWhiteSpace(dto.ValidationStatus) ? "VALIDADO_SAT" : dto.ValidationStatus,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = user
        };

        _context.CustomsPedimentoRegistrations.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);

        var resultDto = new CustomsPedimentoRegistrationDto(
            entity.Id,
            entity.CompanyId,
            entity.DrayageTransferTripId,
            entity.PedimentoNumber,
            entity.CustomsKey,
            entity.CustomsPortCode,
            entity.CustomsBrokerPatent,
            entity.CommercialInvoiceNumber,
            entity.CommercialValueUsd,
            entity.CommercialValueMxn,
            entity.ExchangeRate,
            entity.ImporterExporterRfcOrTaxId,
            entity.ImporterExporterName,
            entity.TariffFractionCode,
            entity.TotalGrossWeightKg,
            entity.DodaGenerated,
            entity.ValidationStatus,
            entity.CreatedAtUtc
        );

        return Result<CustomsPedimentoRegistrationDto>.Success(resultDto);
    }

    public async Task<PagedResult<CrossBorderBridgeTollRecordDto>> GetBridgeTollsAsync(
        string? filter,
        string? bridgeName,
        int page = 1,
        int pageSize = 15,
        CancellationToken cancellationToken = default)
    {
        var companyId = GetCurrentCompanyId();
        var query = _context.CrossBorderBridgeTollRecords
            .AsNoTracking()
            .Where(b => b.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(filter))
        {
            var f = filter.Trim().ToLower();
            query = query.Where(b =>
                b.TollFolio.ToLower().Contains(f) ||
                b.TransponderTagNumber.ToLower().Contains(f) ||
                b.TicketReceiptNumber.ToLower().Contains(f));
        }

        if (!string.IsNullOrWhiteSpace(bridgeName))
        {
            query = query.Where(b => b.BridgeName == bridgeName);
        }

        var total = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderByDescending(b => b.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(b => new CrossBorderBridgeTollRecordDto(
                b.Id,
                b.CompanyId,
                b.DrayageTransferTripId,
                b.TollFolio,
                b.BridgeName,
                b.CrossingDirection,
                b.CrossingDateTimeUtc,
                b.TransponderTagNumber,
                b.AxlesCount,
                b.TollCostUsd,
                b.TollCostMxn,
                b.PaymentMethod,
                b.TicketReceiptNumber,
                b.CreatedAtUtc
            ))
            .ToListAsync(cancellationToken);

        return new PagedResult<CrossBorderBridgeTollRecordDto>(items, total, page, pageSize);
    }

    public async Task<Result<CrossBorderBridgeTollRecordDto>> CreateBridgeTollAsync(CreateCrossBorderBridgeTollRecordDto dto, string user, CancellationToken cancellationToken = default)
    {
        var valResult = await _createBridgeTollValidator.ValidateAsync(dto, cancellationToken);
        if (!valResult.IsValid)
            return Result<CrossBorderBridgeTollRecordDto>.Failure(string.Join(" | ", valResult.Errors.Select(e => e.ErrorMessage)));

        var companyId = GetCurrentCompanyId();
        var countToday = await _context.CrossBorderBridgeTollRecords.CountAsync(x => x.CompanyId == companyId, cancellationToken);
        var folio = $"TOLL-{DateTime.UtcNow:yyyy}-{countToday + 1:D5}";

        var rate = dto.ExchangeRate > 0 ? dto.ExchangeRate : 18.50m;
        var costMxn = Math.Round(dto.TollCostUsd * rate, 2);

        var entity = new CrossBorderBridgeTollRecord
        {
            CompanyId = companyId,
            DrayageTransferTripId = dto.DrayageTransferTripId,
            TollFolio = folio,
            BridgeName = dto.BridgeName,
            CrossingDirection = dto.CrossingDirection,
            CrossingDateTimeUtc = dto.CrossingDateTimeUtc,
            TransponderTagNumber = dto.TransponderTagNumber,
            AxlesCount = dto.AxlesCount,
            TollCostUsd = dto.TollCostUsd,
            TollCostMxn = costMxn,
            PaymentMethod = dto.PaymentMethod,
            TicketReceiptNumber = dto.TicketReceiptNumber,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = user
        };

        _context.CrossBorderBridgeTollRecords.Add(entity);

        if (dto.DrayageTransferTripId.HasValue && dto.DrayageTransferTripId.Value > 0)
        {
            var trip = await _context.DrayageTransferTrips.FirstOrDefaultAsync(t => t.Id == dto.DrayageTransferTripId.Value && t.CompanyId == companyId, cancellationToken);
            if (trip != null)
            {
                trip.CrossBorderBridgeTollAmountUsd = dto.TollCostUsd;
            }
        }

        await _context.SaveChangesAsync(cancellationToken);

        var resultDto = new CrossBorderBridgeTollRecordDto(
            entity.Id,
            entity.CompanyId,
            entity.DrayageTransferTripId,
            entity.TollFolio,
            entity.BridgeName,
            entity.CrossingDirection,
            entity.CrossingDateTimeUtc,
            entity.TransponderTagNumber,
            entity.AxlesCount,
            entity.TollCostUsd,
            entity.TollCostMxn,
            entity.PaymentMethod,
            entity.TicketReceiptNumber,
            entity.CreatedAtUtc
        );

        return Result<CrossBorderBridgeTollRecordDto>.Success(resultDto);
    }

    public async Task<PagedResult<InternationalFreightInvoiceDto>> GetInvoicesAsync(
        string? filter,
        string? paymentStatus,
        int page = 1,
        int pageSize = 15,
        CancellationToken cancellationToken = default)
    {
        var companyId = GetCurrentCompanyId();
        var query = _context.InternationalFreightInvoices
            .AsNoTracking()
            .Where(i => i.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(filter))
        {
            var f = filter.Trim().ToLower();
            query = query.Where(i =>
                i.InvoiceFolio.ToLower().Contains(f) ||
                i.CustomerName.ToLower().Contains(f) ||
                i.CustomerRfcOrTaxId.ToLower().Contains(f) ||
                i.FiscalStampUuid.ToLower().Contains(f));
        }

        if (!string.IsNullOrWhiteSpace(paymentStatus))
        {
            query = query.Where(i => i.PaymentStatus == paymentStatus);
        }

        var total = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderByDescending(i => i.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(i => new InternationalFreightInvoiceDto(
                i.Id,
                i.CompanyId,
                i.InvoiceFolio,
                i.DrayageTransferTripId,
                i.CustomerId,
                i.CustomerName,
                i.CustomerRfcOrTaxId,
                i.Currency,
                i.ExchangeRate,
                i.SubtotalUsd,
                i.SubtotalMxn,
                i.VatRatePercent,
                i.VatAmount,
                i.VatWithholdingRatePercent,
                i.VatWithholdingAmount,
                i.TotalUsd,
                i.TotalMxn,
                i.CfdiVersion,
                i.CartaPorteVersion,
                i.ComercioExteriorVersion,
                i.FiscalStampUuid,
                i.FiscalStampDateTimeUtc,
                i.PaymentStatus,
                i.CreatedAtUtc
            ))
            .ToListAsync(cancellationToken);

        return new PagedResult<InternationalFreightInvoiceDto>(items, total, page, pageSize);
    }

    public async Task<Result<InternationalFreightInvoiceDto>> GenerateInternationalFreightInvoiceAsync(GenerateInternationalInvoiceDto dto, string user, CancellationToken cancellationToken = default)
    {
        var valResult = await _generateInvoiceValidator.ValidateAsync(dto, cancellationToken);
        if (!valResult.IsValid)
            return Result<InternationalFreightInvoiceDto>.Failure(string.Join(" | ", valResult.Errors.Select(e => e.ErrorMessage)));

        var companyId = GetCurrentCompanyId();
        var policy = _policyProvider.GetPolicy<IInternationalDrayagePolicy>(companyId);

        var calc = policy.CalculateCrossBorderFreightInvoice(dto.BaseRateUsd, dto.IsInternationalExportShuttle, dto.ApplicableVatRate);

        var countToday = await _context.InternationalFreightInvoices.CountAsync(x => x.CompanyId == companyId, cancellationToken);
        var folio = $"FINT-{DateTime.UtcNow:yyyy}-{countToday + 1:D5}";

        var rate = dto.ExchangeRate > 0 ? dto.ExchangeRate : 18.50m;
        var subtotalMxn = Math.Round(calc.SubtotalUsd * rate, 2);
        var totalMxn = Math.Round(calc.TotalUsd * rate, 2);

        var entity = new InternationalFreightInvoice
        {
            CompanyId = companyId,
            InvoiceFolio = folio,
            DrayageTransferTripId = dto.DrayageTransferTripId,
            CustomerId = dto.CustomerId,
            CustomerName = dto.CustomerName,
            CustomerRfcOrTaxId = dto.CustomerRfcOrTaxId,
            Currency = dto.Currency,
            ExchangeRate = rate,
            SubtotalUsd = calc.SubtotalUsd,
            SubtotalMxn = subtotalMxn,
            VatRatePercent = calc.VatRate,
            VatAmount = calc.VatAmount,
            VatWithholdingRatePercent = calc.VatRetentionRate,
            VatWithholdingAmount = calc.VatRetentionAmount,
            TotalUsd = calc.TotalUsd,
            TotalMxn = totalMxn,
            CfdiVersion = "4.0",
            CartaPorteVersion = "3.1",
            ComercioExteriorVersion = "2.0",
            FiscalStampUuid = Guid.NewGuid().ToString().ToUpperInvariant(),
            FiscalStampDateTimeUtc = DateTime.UtcNow,
            PaymentStatus = "PENDIENTE",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = user
        };

        _context.InternationalFreightInvoices.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);

        var resultDto = new InternationalFreightInvoiceDto(
            entity.Id,
            entity.CompanyId,
            entity.InvoiceFolio,
            entity.DrayageTransferTripId,
            entity.CustomerId,
            entity.CustomerName,
            entity.CustomerRfcOrTaxId,
            entity.Currency,
            entity.ExchangeRate,
            entity.SubtotalUsd,
            entity.SubtotalMxn,
            entity.VatRatePercent,
            entity.VatAmount,
            entity.VatWithholdingRatePercent,
            entity.VatWithholdingAmount,
            entity.TotalUsd,
            entity.TotalMxn,
            entity.CfdiVersion,
            entity.CartaPorteVersion,
            entity.ComercioExteriorVersion,
            entity.FiscalStampUuid,
            entity.FiscalStampDateTimeUtc,
            entity.PaymentStatus,
            entity.CreatedAtUtc
        );

        return Result<InternationalFreightInvoiceDto>.Success(resultDto);
    }
}
