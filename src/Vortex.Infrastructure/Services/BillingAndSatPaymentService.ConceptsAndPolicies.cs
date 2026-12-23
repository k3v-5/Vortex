using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Features.BillingAndSat.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class BillingAndSatPaymentService
{
    public async Task<Result<IReadOnlyList<BillingConceptItemDto>>> GetBillingConceptsAsync(int companyId, CancellationToken cancellationToken = default)
    {
        try
        {
            var entities = await _dbContext.BillingConceptCatalogItems
                .Where(c => !c.IsDeleted)
                .OrderBy(c => c.ConceptCode)
                .ToListAsync(cancellationToken);

            var dtos = entities.Select(c => new BillingConceptItemDto(
                c.Id,
                c.CompanyId,
                c.ConceptCode,
                c.ConceptName,
                c.ConceptGroupName,
                c.SatProductServiceCode,
                c.SatUnitCode,
                c.DefaultUnitPrice,
                c.VatRate,
                c.VatRetentionRate,
                c.IsCashBillable,
                c.IsActive,
                c.CreatedAtUtc
            )).ToList();

            return Result<IReadOnlyList<BillingConceptItemDto>>.Success(dtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar conceptos de facturación para empresa {CompanyId}", companyId);
            return Result<IReadOnlyList<BillingConceptItemDto>>.Failure("No fue posible listar los conceptos de facturación.");
        }
    }

    public async Task<Result<BillingConceptItemDto>> CreateBillingConceptAsync(int companyId, CreateBillingConceptItemCommand command, CancellationToken cancellationToken = default)
    {
        try
        {
            var item = new BillingConceptCatalogItem
            {
                CompanyId = companyId,
                ConceptCode = command.ConceptCode.Trim().ToUpperInvariant(),
                ConceptName = command.ConceptName.Trim(),
                ConceptGroupName = string.IsNullOrWhiteSpace(command.ConceptGroupName) ? "Fletes" : command.ConceptGroupName.Trim(),
                SatProductServiceCode = command.SatProductServiceCode.Trim(),
                SatUnitCode = command.SatUnitCode.Trim().ToUpperInvariant(),
                DefaultUnitPrice = command.DefaultUnitPrice,
                VatRate = command.VatRate,
                VatRetentionRate = command.VatRetentionRate,
                IsCashBillable = command.IsCashBillable,
                IsActive = true,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "System"
            };

            await _dbContext.BillingConceptCatalogItems.AddAsync(item, cancellationToken);
            await _dbContext.SaveChangesAsync(cancellationToken);

            var dto = new BillingConceptItemDto(
                item.Id,
                item.CompanyId,
                item.ConceptCode,
                item.ConceptName,
                item.ConceptGroupName,
                item.SatProductServiceCode,
                item.SatUnitCode,
                item.DefaultUnitPrice,
                item.VatRate,
                item.VatRetentionRate,
                item.IsCashBillable,
                item.IsActive,
                item.CreatedAtUtc
            );

            return Result<BillingConceptItemDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear concepto de facturación para empresa {CompanyId}", companyId);
            return Result<BillingConceptItemDto>.Failure("No fue posible registrar el concepto de facturación.");
        }
    }

    public async Task<Result<IReadOnlyList<SatPaymentMethodTermDto>>> GetPaymentTermsAsync(int companyId, string? termType = null, CancellationToken cancellationToken = default)
    {
        try
        {
            var query = _dbContext.SatPaymentMethodTerms.Where(t => !t.IsDeleted);

            if (!string.IsNullOrWhiteSpace(termType))
            {
                query = query.Where(t => t.TermType == termType);
            }

            var entities = await query.OrderBy(t => t.Code).ToListAsync(cancellationToken);
            var dtos = entities.Select(t => new SatPaymentMethodTermDto(
                t.Id,
                t.CompanyId,
                t.Code,
                t.Description,
                t.TermType,
                t.IsElectronic,
                t.RequiresVoucher,
                t.DefaultDays,
                t.IsActive,
                t.CreatedAtUtc
            )).ToList();

            return Result<IReadOnlyList<SatPaymentMethodTermDto>>.Success(dtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar términos y formas de pago para empresa {CompanyId}", companyId);
            return Result<IReadOnlyList<SatPaymentMethodTermDto>>.Failure("No fue posible listar las formas/métodos de pago.");
        }
    }

    public async Task<Result<SatPaymentMethodTermDto>> CreatePaymentTermAsync(int companyId, CreateSatPaymentMethodTermCommand command, CancellationToken cancellationToken = default)
    {
        try
        {
            var term = new SatPaymentMethodTerm
            {
                CompanyId = companyId,
                Code = command.Code.Trim().ToUpperInvariant(),
                Description = command.Description.Trim(),
                TermType = command.TermType.Trim(),
                IsElectronic = command.IsElectronic,
                RequiresVoucher = command.RequiresVoucher,
                DefaultDays = command.DefaultDays,
                IsActive = true,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "System"
            };

            await _dbContext.SatPaymentMethodTerms.AddAsync(term, cancellationToken);
            await _dbContext.SaveChangesAsync(cancellationToken);

            var dto = new SatPaymentMethodTermDto(
                term.Id,
                term.CompanyId,
                term.Code,
                term.Description,
                term.TermType,
                term.IsElectronic,
                term.RequiresVoucher,
                term.DefaultDays,
                term.IsActive,
                term.CreatedAtUtc
            );

            return Result<SatPaymentMethodTermDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al registrar término de pago SAT para empresa {CompanyId}", companyId);
            return Result<SatPaymentMethodTermDto>.Failure("No fue posible registrar la forma o método de pago.");
        }
    }

    public async Task<Result<IReadOnlyList<ClientBillingSchedulePolicyDto>>> GetClientPoliciesAsync(int companyId, CancellationToken cancellationToken = default)
    {
        try
        {
            var entities = await _dbContext.ClientBillingSchedulePolicies
                .Where(p => !p.IsDeleted)
                .OrderBy(p => p.CustomerName)
                .ToListAsync(cancellationToken);

            var dtos = entities.Select(p => new ClientBillingSchedulePolicyDto(
                p.Id,
                p.CompanyId,
                p.CustomerId,
                p.CustomerRfc,
                p.CustomerName,
                p.BillingFrequency,
                p.EnforceStampBeforeDispatch,
                p.EnforceCartaPorteXml,
                p.PaymentTermsDays,
                p.InvoiceCustomNotes,
                p.IsActive,
                p.CreatedAtUtc
            )).ToList();

            return Result<IReadOnlyList<ClientBillingSchedulePolicyDto>>.Success(dtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar políticas de timbrado por cliente para empresa {CompanyId}", companyId);
            return Result<IReadOnlyList<ClientBillingSchedulePolicyDto>>.Failure("No fue posible listar las políticas de clientes.");
        }
    }

    public async Task<Result<ClientBillingSchedulePolicyDto>> CreateClientPolicyAsync(int companyId, CreateClientBillingSchedulePolicyCommand command, CancellationToken cancellationToken = default)
    {
        try
        {
            var policy = new ClientBillingSchedulePolicy
            {
                CompanyId = companyId,
                CustomerId = command.CustomerId,
                CustomerRfc = command.CustomerRfc.Trim().ToUpperInvariant(),
                CustomerName = command.CustomerName.Trim(),
                BillingFrequency = command.BillingFrequency.Trim(),
                EnforceStampBeforeDispatch = command.EnforceStampBeforeDispatch,
                EnforceCartaPorteXml = command.EnforceCartaPorteXml,
                PaymentTermsDays = command.PaymentTermsDays <= 0 ? 30 : command.PaymentTermsDays,
                InvoiceCustomNotes = command.InvoiceCustomNotes?.Trim(),
                IsActive = true,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "System"
            };

            await _dbContext.ClientBillingSchedulePolicies.AddAsync(policy, cancellationToken);
            await _dbContext.SaveChangesAsync(cancellationToken);

            var dto = new ClientBillingSchedulePolicyDto(
                policy.Id,
                policy.CompanyId,
                policy.CustomerId,
                policy.CustomerRfc,
                policy.CustomerName,
                policy.BillingFrequency,
                policy.EnforceStampBeforeDispatch,
                policy.EnforceCartaPorteXml,
                policy.PaymentTermsDays,
                policy.InvoiceCustomNotes,
                policy.IsActive,
                policy.CreatedAtUtc
            );

            return Result<ClientBillingSchedulePolicyDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear política de cliente para empresa {CompanyId}", companyId);
            return Result<ClientBillingSchedulePolicyDto>.Failure("No fue posible registrar la política de facturación del cliente.");
        }
    }
}
