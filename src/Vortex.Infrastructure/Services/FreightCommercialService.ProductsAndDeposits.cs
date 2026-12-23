using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.CommercialAgreements.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Vortex.Infrastructure.Services;

public partial class FreightCommercialService
{
    public async Task<Result<IReadOnlyList<CommercialAgreementProductDto>>> GetAgreementProductsAsync(int agreementId, CancellationToken cancellationToken = default)
    {
        try
        {
            var items = await _dbContext.CommercialAgreementProducts
                .Where(p => (agreementId == 0 || p.CommercialAgreementId == agreementId) && !p.IsDeleted)
                .OrderBy(p => p.ProductName)
                .Select(p => new CommercialAgreementProductDto(
                    p.Id,
                    p.CompanyId,
                    p.CommercialAgreementId,
                    p.ProductCode,
                    p.ProductName,
                    p.SatProductCode,
                    p.CargoSector,
                    p.TemperatureControl,
                    p.AgreedUnitRateMxn,
                    p.BillingUnit,
                    p.RequiresCofeprisPermit,
                    p.Status,
                    p.Notes,
                    p.CreatedAtUtc
                ))
                .ToListAsync(cancellationToken);

            return Result<IReadOnlyList<CommercialAgreementProductDto>>.Success(items);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar productos de convenio comercial.");
            return Result<IReadOnlyList<CommercialAgreementProductDto>>.Failure($"Error al consultar productos: {ex.Message}");
        }
    }

    public async Task<Result<CommercialAgreementProductDto>> CreateAgreementProductAsync(CreateCommercialAgreementProductRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var entity = new CommercialAgreementProduct
            {
                CompanyId = CurrentCompanyId,
                CommercialAgreementId = request.CommercialAgreementId,
                ProductCode = request.ProductCode.Trim().ToUpperInvariant(),
                ProductName = request.ProductName.Trim(),
                SatProductCode = string.IsNullOrWhiteSpace(request.SatProductCode) ? "78101802" : request.SatProductCode.Trim(),
                CargoSector = request.CargoSector,
                TemperatureControl = request.TemperatureControl,
                AgreedUnitRateMxn = request.AgreedUnitRateMxn,
                BillingUnit = request.BillingUnit,
                RequiresCofeprisPermit = request.RequiresCofeprisPermit,
                Status = "ACTIVO",
                Notes = request.Notes?.Trim() ?? string.Empty
            };

            _dbContext.CommercialAgreementProducts.Add(entity);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return Result<CommercialAgreementProductDto>.Success(new CommercialAgreementProductDto(
                entity.Id,
                entity.CompanyId,
                entity.CommercialAgreementId,
                entity.ProductCode,
                entity.ProductName,
                entity.SatProductCode,
                entity.CargoSector,
                entity.TemperatureControl,
                entity.AgreedUnitRateMxn,
                entity.BillingUnit,
                entity.RequiresCofeprisPermit,
                entity.Status,
                entity.Notes,
                entity.CreatedAtUtc
            ));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al registrar producto bajo convenio comercial.");
            return Result<CommercialAgreementProductDto>.Failure($"Error al registrar producto: {ex.Message}");
        }
    }

    public async Task<Result<IReadOnlyList<CustomerFreightDepositDto>>> GetCustomerDepositsAsync(int? customerId, CancellationToken cancellationToken = default)
    {
        try
        {
            var items = await _dbContext.CustomerFreightDeposits
                .Where(d => (!customerId.HasValue || d.CustomerId == customerId.Value) && !d.IsDeleted)
                .OrderByDescending(d => d.DepositDateUtc)
                .Select(d => new CustomerFreightDepositDto(
                    d.Id,
                    d.CompanyId,
                    d.DepositFolio,
                    d.CustomerId,
                    d.CustomerName,
                    d.CustomerRfc,
                    d.DepositType,
                    d.BankAccountName,
                    d.BankReferenceTrackingCode,
                    d.PaymentMethod,
                    d.Currency,
                    d.TotalDepositAmountMxn,
                    d.AppliedAmountMxn,
                    d.RefundedAmountMxn,
                    d.AvailableBalanceMxn,
                    d.DepositDateUtc,
                    d.Status,
                    d.Notes,
                    d.CreatedAtUtc
                ))
                .ToListAsync(cancellationToken);

            return Result<IReadOnlyList<CustomerFreightDepositDto>>.Success(items);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar depósitos de clientes.");
            return Result<IReadOnlyList<CustomerFreightDepositDto>>.Failure($"Error al consultar depósitos: {ex.Message}");
        }
    }

    public async Task<Result<CustomerFreightDepositDto>> CreateCustomerDepositAsync(CreateCustomerFreightDepositRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var entity = new CustomerFreightDeposit
            {
                CompanyId = CurrentCompanyId,
                DepositFolio = request.DepositFolio.Trim().ToUpperInvariant(),
                CustomerId = request.CustomerId,
                CustomerName = request.CustomerName.Trim(),
                CustomerRfc = request.CustomerRfc?.Trim().ToUpperInvariant() ?? string.Empty,
                DepositType = request.DepositType,
                BankAccountName = request.BankAccountName.Trim(),
                BankReferenceTrackingCode = request.BankReferenceTrackingCode?.Trim().ToUpperInvariant() ?? string.Empty,
                PaymentMethod = request.PaymentMethod,
                Currency = request.Currency,
                TotalDepositAmountMxn = request.TotalDepositAmountMxn,
                AppliedAmountMxn = 0m,
                RefundedAmountMxn = 0m,
                AvailableBalanceMxn = request.TotalDepositAmountMxn,
                DepositDateUtc = request.DepositDateUtc,
                Status = "DISPONIBLE",
                Notes = request.Notes?.Trim() ?? string.Empty
            };

            _dbContext.CustomerFreightDeposits.Add(entity);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return Result<CustomerFreightDepositDto>.Success(new CustomerFreightDepositDto(
                entity.Id,
                entity.CompanyId,
                entity.DepositFolio,
                entity.CustomerId,
                entity.CustomerName,
                entity.CustomerRfc,
                entity.DepositType,
                entity.BankAccountName,
                entity.BankReferenceTrackingCode,
                entity.PaymentMethod,
                entity.Currency,
                entity.TotalDepositAmountMxn,
                entity.AppliedAmountMxn,
                entity.RefundedAmountMxn,
                entity.AvailableBalanceMxn,
                entity.DepositDateUtc,
                entity.Status,
                entity.Notes,
                entity.CreatedAtUtc
            ));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al registrar depósito de cliente.");
            return Result<CustomerFreightDepositDto>.Failure($"Error al registrar depósito: {ex.Message}");
        }
    }

    public async Task<Result<IReadOnlyList<CustomerFreightDepositRefundDto>>> GetDepositRefundsAsync(int? depositId, CancellationToken cancellationToken = default)
    {
        try
        {
            var items = await _dbContext.CustomerFreightDepositRefunds
                .Where(r => (!depositId.HasValue || r.CustomerFreightDepositId == depositId.Value) && !r.IsDeleted)
                .OrderByDescending(r => r.CreatedAtUtc)
                .Select(r => new CustomerFreightDepositRefundDto(
                    r.Id,
                    r.CompanyId,
                    r.CustomerFreightDepositId,
                    r.RefundFolio,
                    r.CustomerId,
                    r.CustomerName,
                    r.RefundAmountMxn,
                    r.SourceBankAccountName,
                    r.CustomerDestinationAccountClabe,
                    r.SpeiTrackingKey,
                    r.RefundReason,
                    r.Status,
                    r.AuthorizedBy,
                    r.AuthorizedAtUtc,
                    r.CreatedAtUtc
                ))
                .ToListAsync(cancellationToken);

            return Result<IReadOnlyList<CustomerFreightDepositRefundDto>>.Success(items);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar devoluciones de depósitos.");
            return Result<IReadOnlyList<CustomerFreightDepositRefundDto>>.Failure($"Error al consultar devoluciones: {ex.Message}");
        }
    }

    public async Task<Result<CustomerFreightDepositRefundDto>> CreateDepositRefundAsync(CreateCustomerFreightDepositRefundRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var deposit = await _dbContext.CustomerFreightDeposits
                .FirstOrDefaultAsync(d => d.Id == request.CustomerFreightDepositId && !d.IsDeleted, cancellationToken);

            if (deposit == null)
                return Result<CustomerFreightDepositRefundDto>.Failure($"No se encontró el depósito en garantía con ID {request.CustomerFreightDepositId}.");

            if (request.RefundAmountMxn > deposit.AvailableBalanceMxn)
                return Result<CustomerFreightDepositRefundDto>.Failure($"El importe a devolver (${request.RefundAmountMxn:N2}) supera el saldo disponible (${deposit.AvailableBalanceMxn:N2}).");

            if (!Policy.AllowPartialDepositRefunds && request.RefundAmountMxn < deposit.AvailableBalanceMxn)
                return Result<CustomerFreightDepositRefundDto>.Failure("La política multi-tenant restringe las devoluciones parciales en esta empresa.");

            var requiresDirector = request.RefundAmountMxn > Policy.MaxAllowedDepositRefundWithoutDirectorAuthorizationMxn;

            deposit.AvailableBalanceMxn -= request.RefundAmountMxn;
            deposit.RefundedAmountMxn += request.RefundAmountMxn;
            deposit.Status = deposit.AvailableBalanceMxn <= 0 ? "DEVUELTO" : "PARCIALMENTE_APLICADO";

            var entity = new CustomerFreightDepositRefund
            {
                CompanyId = CurrentCompanyId,
                CustomerFreightDepositId = deposit.Id,
                RefundFolio = request.RefundFolio.Trim().ToUpperInvariant(),
                CustomerId = request.CustomerId,
                CustomerName = request.CustomerName.Trim(),
                RefundAmountMxn = request.RefundAmountMxn,
                SourceBankAccountName = request.SourceBankAccountName.Trim(),
                CustomerDestinationAccountClabe = request.CustomerDestinationAccountClabe.Trim(),
                SpeiTrackingKey = request.SpeiTrackingKey?.Trim().ToUpperInvariant() ?? string.Empty,
                RefundReason = request.RefundReason,
                Status = "DISPERSADO",
                AuthorizedBy = requiresDirector ? "DIRECCION_FINANZAS" : "TESORERIA_OPERATIVA",
                AuthorizedAtUtc = DateTime.UtcNow
            };

            _dbContext.CustomerFreightDepositRefunds.Add(entity);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return Result<CustomerFreightDepositRefundDto>.Success(new CustomerFreightDepositRefundDto(
                entity.Id,
                entity.CompanyId,
                entity.CustomerFreightDepositId,
                entity.RefundFolio,
                entity.CustomerId,
                entity.CustomerName,
                entity.RefundAmountMxn,
                entity.SourceBankAccountName,
                entity.CustomerDestinationAccountClabe,
                entity.SpeiTrackingKey,
                entity.RefundReason,
                entity.Status,
                entity.AuthorizedBy,
                entity.AuthorizedAtUtc,
                entity.CreatedAtUtc
            ));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al registrar devolución de depósito en garantía.");
            return Result<CustomerFreightDepositRefundDto>.Failure($"Error al registrar devolución: {ex.Message}");
        }
    }
}
