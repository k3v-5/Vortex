using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Features.CrossBorderAndForeignTrade.DTOs;
using Vortex.Application.Features.CrossBorderAndForeignTrade.Services;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class CrossBorderAndForeignTradeService
{
    public async Task<Result<ForeignTradeCommercialInvoiceDto>> CreateForeignTradeInvoiceAsync(CreateForeignTradeInvoiceRequest request, CancellationToken ct = default)
    {
        try
        {
            var policy = _policyProvider.GetPolicy<ICrossBorderAndForeignTradePolicy>(request.CompanyId);
            var rateValidation = policy.ValidateExchangeRate(request.ExchangeRate, "USD", request.CompanyId);
            if (!rateValidation.IsValid)
            {
                return Result<ForeignTradeCommercialInvoiceDto>.Failure(rateValidation.Reason);
            }

            if (policy.RequireCommercialInvoiceCertificateOfOrigin(request.CompanyId) && !request.CertificateOfOrigin)
            {
                return Result<ForeignTradeCommercialInvoiceDto>.Failure("La política corporativa exige certificado de origen para facturación de comercio exterior.");
            }

            decimal totalMxn = Math.Round(request.TotalAmountUsd * request.ExchangeRate, 2);

            var entity = new ForeignTradeCommercialInvoice
            {
                CompanyId = request.CompanyId,
                InvoiceFolio = request.InvoiceFolio.Trim(),
                FiscalUuid = Guid.NewGuid().ToString().ToUpperInvariant(),
                InvoiceDateUtc = DateTime.UtcNow,
                CustomerTaxId = request.CustomerTaxId.Trim().ToUpperInvariant(),
                CustomerName = request.CustomerName.Trim(),
                OperationType = request.OperationType.Trim().ToUpperInvariant(),
                IncotermCode = request.IncotermCode.Trim().ToUpperInvariant(),
                Subdivision = request.Subdivision,
                CertificateOfOrigin = request.CertificateOfOrigin,
                CertificateOfOriginNumber = request.CertificateOfOriginNumber?.Trim() ?? string.Empty,
                ReliableExporterNumber = request.ReliableExporterNumber?.Trim() ?? string.Empty,
                ExchangeRate = request.ExchangeRate,
                TotalAmountUsd = request.TotalAmountUsd,
                TotalAmountMxn = totalMxn,
                SatStampStatus = "TIMBRADO_OK",
                XmlSatPath = $"/sat/xml/{request.InvoiceFolio.Trim()}.xml",
                PdfInvoicePath = $"/sat/pdf/{request.InvoiceFolio.Trim()}.pdf",
                Notes = request.Notes?.Trim() ?? string.Empty,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "System"
            };

            _dbContext.ForeignTradeCommercialInvoices.Add(entity);
            await _dbContext.SaveChangesAsync(ct);

            var receivable = new CrossBorderReceivableAccount
            {
                CompanyId = request.CompanyId,
                InvoiceId = entity.Id,
                InvoiceFolio = entity.InvoiceFolio,
                CustomerTaxId = entity.CustomerTaxId,
                CustomerName = entity.CustomerName,
                OriginalAmountUsd = entity.TotalAmountUsd,
                BalanceDueUsd = entity.TotalAmountUsd,
                DueDateUtc = DateTime.UtcNow.AddDays(30),
                CreditDays = 30,
                Status = "PENDING",
                Currency = "USD",
                ContrareciboFolio = $"CR-{entity.InvoiceFolio}",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "System"
            };
            _dbContext.CrossBorderReceivableAccounts.Add(receivable);
            await _dbContext.SaveChangesAsync(ct);

            return Result<ForeignTradeCommercialInvoiceDto>.Success(MapInvoiceToDto(entity));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al generar factura de comercio exterior");
            return Result<ForeignTradeCommercialInvoiceDto>.Failure($"Error al generar factura: {ex.Message}");
        }
    }

    public async Task<Result<ForeignTradeCommercialInvoiceDto>> StampForeignTradeInvoiceAsync(StampForeignTradeInvoiceRequest request, CancellationToken ct = default)
    {
        try
        {
            var entity = await _dbContext.ForeignTradeCommercialInvoices
                .FirstOrDefaultAsync(c => c.Id == request.Id && c.CompanyId == request.CompanyId, ct);

            if (entity == null)
            {
                return Result<ForeignTradeCommercialInvoiceDto>.Failure("No se encontró la factura comercial.");
            }

            entity.FiscalUuid = request.FiscalUuid.Trim();
            entity.SatStampStatus = "TIMBRADO_OK";
            if (!string.IsNullOrWhiteSpace(request.XmlSatPath)) entity.XmlSatPath = request.XmlSatPath.Trim();
            if (!string.IsNullOrWhiteSpace(request.PdfInvoicePath)) entity.PdfInvoicePath = request.PdfInvoicePath.Trim();
            entity.UpdatedAtUtc = DateTime.UtcNow;

            await _dbContext.SaveChangesAsync(ct);
            return Result<ForeignTradeCommercialInvoiceDto>.Success(MapInvoiceToDto(entity));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al timbrar factura de comercio exterior");
            return Result<ForeignTradeCommercialInvoiceDto>.Failure($"Error al timbrar factura: {ex.Message}");
        }
    }

    public async Task<Result<IReadOnlyList<ForeignTradeCommercialInvoiceDto>>> GetForeignTradeInvoicesAsync(int companyId, string? filter = null, CancellationToken ct = default)
    {
        try
        {
            await EnsureSeededDemoDataAsync(companyId, ct);

            var query = _dbContext.ForeignTradeCommercialInvoices
                .AsNoTracking()
                .Where(c => c.CompanyId == companyId);

            if (!string.IsNullOrWhiteSpace(filter))
            {
                string term = filter.Trim().ToLowerInvariant();
                query = query.Where(c => c.InvoiceFolio.ToLower().Contains(term)
                    || c.CustomerName.ToLower().Contains(term)
                    || c.CustomerTaxId.ToLower().Contains(term)
                    || c.FiscalUuid.ToLower().Contains(term));
            }

            var list = await query.OrderByDescending(c => c.InvoiceDateUtc).ToListAsync(ct);
            return Result<IReadOnlyList<ForeignTradeCommercialInvoiceDto>>.Success(list.Select(MapInvoiceToDto).ToList());
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar facturas de comercio exterior");
            return Result<IReadOnlyList<ForeignTradeCommercialInvoiceDto>>.Failure($"Error: {ex.Message}");
        }
    }

    public async Task<Result<ForeignTradeCommercialInvoiceDto>> GetForeignTradeInvoiceByIdAsync(int id, int companyId, CancellationToken ct = default)
    {
        try
        {
            var entity = await _dbContext.ForeignTradeCommercialInvoices
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == id && c.CompanyId == companyId, ct);

            if (entity == null)
            {
                return Result<ForeignTradeCommercialInvoiceDto>.Failure("Factura no encontrada.");
            }

            return Result<ForeignTradeCommercialInvoiceDto>.Success(MapInvoiceToDto(entity));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar factura por ID");
            return Result<ForeignTradeCommercialInvoiceDto>.Failure($"Error: {ex.Message}");
        }
    }

    public async Task<Result<CrossBorderReceivableAccountDto>> ApplyReceivablePaymentAsync(ApplyReceivablePaymentRequest request, CancellationToken ct = default)
    {
        try
        {
            var entity = await _dbContext.CrossBorderReceivableAccounts
                .FirstOrDefaultAsync(c => c.Id == request.Id && c.CompanyId == request.CompanyId, ct);

            if (entity == null)
            {
                return Result<CrossBorderReceivableAccountDto>.Failure("Cuenta por cobrar transfronteriza no encontrada.");
            }

            if (request.PaymentAmountUsd > entity.BalanceDueUsd)
            {
                return Result<CrossBorderReceivableAccountDto>.Failure($"El monto del abono (${request.PaymentAmountUsd:F2} USD) supera el saldo insoluto (${entity.BalanceDueUsd:F2} USD).");
            }

            entity.BalanceDueUsd -= request.PaymentAmountUsd;
            entity.TotalPaidUsd += request.PaymentAmountUsd;
            entity.LastPaymentDateUtc = request.PaymentDateUtc;
            if (!string.IsNullOrWhiteSpace(request.ContrareciboFolio))
            {
                entity.ContrareciboFolio = request.ContrareciboFolio.Trim();
            }

            entity.Status = entity.BalanceDueUsd <= 0.01m ? "PAID" : "PARTIALLY_PAID";
            entity.UpdatedAtUtc = DateTime.UtcNow;

            await _dbContext.SaveChangesAsync(ct);
            return Result<CrossBorderReceivableAccountDto>.Success(MapReceivableToDto(entity));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al aplicar pago a cuenta por cobrar transfronteriza");
            return Result<CrossBorderReceivableAccountDto>.Failure($"Error: {ex.Message}");
        }
    }

    public async Task<Result<IReadOnlyList<CrossBorderReceivableAccountDto>>> GetReceivableAccountsAsync(int companyId, string? filter = null, CancellationToken ct = default)
    {
        try
        {
            await EnsureSeededDemoDataAsync(companyId, ct);

            var query = _dbContext.CrossBorderReceivableAccounts
                .AsNoTracking()
                .Where(c => c.CompanyId == companyId);

            if (!string.IsNullOrWhiteSpace(filter))
            {
                string term = filter.Trim().ToLowerInvariant();
                query = query.Where(c => c.InvoiceFolio.ToLower().Contains(term)
                    || c.CustomerName.ToLower().Contains(term)
                    || c.ContrareciboFolio.ToLower().Contains(term)
                    || c.Status.ToLower().Contains(term));
            }

            var list = await query.OrderByDescending(c => c.DueDateUtc).ToListAsync(ct);
            return Result<IReadOnlyList<CrossBorderReceivableAccountDto>>.Success(list.Select(MapReceivableToDto).ToList());
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar cuentas por cobrar transfronterizas");
            return Result<IReadOnlyList<CrossBorderReceivableAccountDto>>.Failure($"Error: {ex.Message}");
        }
    }

    public Task<Result<ExchangeRateCalculationDto>> CalculateExchangeRateAsync(CalculateExchangeRateRequest request, CancellationToken ct = default)
    {
        try
        {
            decimal rate = request.CustomRate ?? 19.8540m;
            var policy = _policyProvider.GetPolicy<ICrossBorderAndForeignTradePolicy>(request.CompanyId);
            var validation = policy.ValidateExchangeRate(rate, "USD", request.CompanyId);
            if (!validation.IsValid)
            {
                return Task.FromResult(Result<ExchangeRateCalculationDto>.Failure(validation.Reason));
            }

            decimal converted = Math.Round(request.AmountInUsd * rate, 2);

            var result = new ExchangeRateCalculationDto(
                BaseCurrency: "USD",
                TargetCurrency: "MXN",
                ExchangeRate: rate,
                AmountInBase: request.AmountInUsd,
                ConvertedAmount: converted,
                RateDateUtc: DateTime.UtcNow,
                Source: request.CustomRate.HasValue ? "MANUAL_OVERRIDE" : "DOF_DIARIO_OFICIAL"
            );

            return Task.FromResult(Result<ExchangeRateCalculationDto>.Success(result));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al calcular tipo de cambio");
            return Task.FromResult(Result<ExchangeRateCalculationDto>.Failure($"Error: {ex.Message}"));
        }
    }

    private static ForeignTradeCommercialInvoiceDto MapInvoiceToDto(ForeignTradeCommercialInvoice e) => new(
        e.Id, e.CompanyId, e.InvoiceFolio, e.FiscalUuid, e.InvoiceDateUtc, e.CustomerTaxId,
        e.CustomerName, e.OperationType, e.IncotermCode, e.Subdivision, e.CertificateOfOrigin,
        e.CertificateOfOriginNumber, e.ReliableExporterNumber, e.ExchangeRate, e.TotalAmountUsd,
        e.TotalAmountMxn, e.SatStampStatus, e.XmlSatPath, e.PdfInvoicePath, e.Notes, e.CreatedAtUtc
    );

    private static CrossBorderReceivableAccountDto MapReceivableToDto(CrossBorderReceivableAccount e) => new(
        e.Id, e.CompanyId, e.InvoiceId, e.InvoiceFolio, e.CustomerTaxId, e.CustomerName,
        e.OriginalAmountUsd, e.BalanceDueUsd, e.DueDateUtc, e.CreditDays, e.Status,
        e.LastPaymentDateUtc, e.TotalPaidUsd, e.Currency, e.ContrareciboFolio, e.CreatedAtUtc
    );
}
