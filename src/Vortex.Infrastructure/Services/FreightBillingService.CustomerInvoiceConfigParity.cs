using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.FreightBilling.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class FreightBillingService
{
    public async Task<Result<CustomerInvoiceConfigLegacyDto>> GetCustomerInvoiceConfigLegacyAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<CustomerInvoiceConfigLegacyDto>.Failure("Empresa requerida.");

        var entity = await _context.CustomerDefaultInvoiceConfigurations
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);

        if (entity == null)
            return Result<CustomerInvoiceConfigLegacyDto>.Failure("Configuración de factura no encontrada.");

        return Result<CustomerInvoiceConfigLegacyDto>.Success(await BuildCustomerInvoiceConfigDtoAsync(entity, string.Empty, ct));
    }

    public async Task<Result<CustomerInvoiceConfigLegacyDto>> SaveCustomerInvoiceConfigLegacyAsync(
        SaveCustomerInvoiceConfigLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<CustomerInvoiceConfigLegacyDto>.Failure("Empresa requerida.");

        if (request.IdCliente <= 0)
            return Result<CustomerInvoiceConfigLegacyDto>.Failure("Cliente requerido.");

        var performer = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();

        if (request.Id <= 0)
        {
            var existsForCustomer = await _context.CustomerDefaultInvoiceConfigurations
                .AsNoTracking()
                .AnyAsync(x => x.CompanyId == request.CompanyId && x.CustomerId == request.IdCliente && !x.IsDeleted, ct);

            if (existsForCustomer)
                return Result<CustomerInvoiceConfigLegacyDto>.Failure("Ya existe una configuracin para este cliente!");
        }

        CustomerDefaultInvoiceConfiguration entity;
        if (request.Id > 0)
        {
            var existing = await _context.CustomerDefaultInvoiceConfigurations
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == request.CompanyId && !x.IsDeleted, ct);

            if (existing == null)
                return Result<CustomerInvoiceConfigLegacyDto>.Failure("El registro no fue actualizado! intente mas tarde o llame a soporte por favor.");

            entity = existing;
        }
        else
        {
            entity = new CustomerDefaultInvoiceConfiguration
            {
                CompanyId = request.CompanyId,
                Status = "ACTIVO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = performer
            };
            _context.CustomerDefaultInvoiceConfigurations.Add(entity);
        }

        entity.CustomerId = request.IdCliente;
        entity.CustomerName = string.IsNullOrWhiteSpace(request.Cliente) ? $"CLIENTE-{request.IdCliente}" : request.Cliente.Trim();
        entity.PaymentMethodCode = string.IsNullOrWhiteSpace(request.CveMetodoPago) ? "-1" : request.CveMetodoPago.Trim();
        entity.PaymentFormCode = string.IsNullOrWhiteSpace(request.CveFormaPago) ? "-1" : request.CveFormaPago.Trim();
        entity.CfdiUseCode = string.IsNullOrWhiteSpace(request.CveUsoCfdi) ? "-1" : request.CveUsoCfdi.Trim();
        entity.CurrencyCode = string.IsNullOrWhiteSpace(request.Moneda) ? "MXN" : request.Moneda.Trim();
        entity.TaxObjectCode = request.UseObjetoImp ? (request.ObjetoImp?.Trim() ?? string.Empty) : string.Empty;
        entity.PaymentTerms = (request.CondicionesPago ?? string.Empty).Trim().ToUpperInvariant();
        entity.OmitPaymentTermsInXml = request.OmitirCondicionesPagoXml;
        entity.FiscalIncomeConceptId = request.IdConceptoComprobanteFiscal > 0 ? request.IdConceptoComprobanteFiscal : null;
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = performer;

        await _context.SaveChangesAsync(ct);

        if (request.Observaciones != null)
        {
            await UpsertObservationAsync(request.CompanyId, entity.Id, request.Observaciones.Trim(), performer, ct);
        }

        var message = $"El registro {entity.Id} fue actualizado!.";
        return Result<CustomerInvoiceConfigLegacyDto>.Success(await BuildCustomerInvoiceConfigDtoAsync(entity, message, ct));
    }

    public async Task<Result<string>> DeleteCustomerInvoiceConfigLegacyAsync(
        int companyId,
        int id,
        string? user,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || id <= 0)
            return Result<string>.Failure("Registro inválido.");

        var entity = await _context.CustomerDefaultInvoiceConfigurations
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);

        if (entity == null)
            return Result<string>.Failure("Configuración de factura no encontrada.");

        var performer = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        entity.IsDeleted = true;
        entity.Status = "CANCELADO";
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = performer;

        var obsList = await _context.InvoiceDynamicObservationConfigs
            .Where(o => o.CompanyId == companyId && o.CustomerInvoiceConfigId == id && !o.IsDeleted)
            .ToListAsync(ct);

        foreach (var obs in obsList)
        {
            obs.IsDeleted = true;
            obs.Status = "CANCELADO";
            obs.DeletedAtUtc = DateTime.UtcNow;
            obs.DeletedBy = performer;
        }

        await _context.SaveChangesAsync(ct);
        return Result<string>.Success("Registro eliminado");
    }

    public async Task<Result<InvoiceDynamicConceptLegacyDto>> SaveDynamicConceptLegacyAsync(
        SaveInvoiceDynamicConceptLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<InvoiceDynamicConceptLegacyDto>.Failure("Empresa requerida.");

        if (request.IdConfiguracionFactura <= 0)
            return Result<InvoiceDynamicConceptLegacyDto>.Failure("Selecciona una configuracin de factura primero");

        if (request.IdConcepto <= 0)
            return Result<InvoiceDynamicConceptLegacyDto>.Failure("Selecciona un concepto base para poder continuar");

        if (string.IsNullOrWhiteSpace(request.Descripcion))
            return Result<InvoiceDynamicConceptLegacyDto>.Failure("Escribe un concepto para poder continuar");

        var configExists = await _context.CustomerDefaultInvoiceConfigurations
            .AnyAsync(c => c.Id == request.IdConfiguracionFactura && c.CompanyId == request.CompanyId && !c.IsDeleted, ct);

        if (!configExists)
            return Result<InvoiceDynamicConceptLegacyDto>.Failure("El concepto no fue guardado! intente mas tarde o llame a soporte por favor.");

        var performer = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var existing = await _context.InvoiceDynamicConceptConfigs
            .FirstOrDefaultAsync(c =>
                c.CompanyId == request.CompanyId &&
                c.CustomerInvoiceConfigId == request.IdConfiguracionFactura &&
                c.BillingConceptId == request.IdConcepto &&
                !c.IsDeleted, ct);

        int resultado;
        string message;
        if (existing != null)
        {
            existing.Description = request.Descripcion.Trim();
            existing.UpdatedAtUtc = DateTime.UtcNow;
            existing.UpdatedBy = performer;
            resultado = 2;
            message = "El concepto fue actualizado exitosamente.";
        }
        else
        {
            existing = new InvoiceDynamicConceptConfig
            {
                CompanyId = request.CompanyId,
                CustomerInvoiceConfigId = request.IdConfiguracionFactura,
                BillingConceptId = request.IdConcepto,
                Description = request.Descripcion.Trim(),
                Status = "ACTIVO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = performer
            };
            _context.InvoiceDynamicConceptConfigs.Add(existing);
            resultado = 1;
            message = "El concepto fue agregado exitosamente.";
        }

        await _context.SaveChangesAsync(ct);

        return Result<InvoiceDynamicConceptLegacyDto>.Success(new InvoiceDynamicConceptLegacyDto(
            existing.Id,
            existing.CustomerInvoiceConfigId,
            existing.BillingConceptId,
            existing.Description,
            resultado,
            message));
    }

    public async Task<Result<string>> DeleteDynamicConceptLegacyAsync(
        int companyId,
        int invoiceConfigId,
        int conceptId,
        string? user,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || invoiceConfigId <= 0 || conceptId <= 0)
            return Result<string>.Failure("No se pudo eliminar el concepto. Intente ms tarde o contacte a soporte.");

        var existing = await _context.InvoiceDynamicConceptConfigs
            .FirstOrDefaultAsync(c =>
                c.CompanyId == companyId &&
                c.CustomerInvoiceConfigId == invoiceConfigId &&
                c.BillingConceptId == conceptId &&
                !c.IsDeleted, ct);

        if (existing == null)
            return Result<string>.Failure("No se pudo eliminar el concepto. Intente ms tarde o contacte a soporte.");

        existing.IsDeleted = true;
        existing.Status = "CANCELADO";
        existing.DeletedAtUtc = DateTime.UtcNow;
        existing.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();

        await _context.SaveChangesAsync(ct);
        return Result<string>.Success("Concepto eliminado correctamente.");
    }

    public async Task<Result<CustomerInvoiceConfigLegacyDto>> UpdateFiscalIncomeConceptOnlyAsync(
        int companyId,
        int id,
        int conceptId,
        string? user,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || id <= 0)
            return Result<CustomerInvoiceConfigLegacyDto>.Failure("no se pudo actualizar, contacte a soporte ");

        var entity = await _context.CustomerDefaultInvoiceConfigurations
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);

        if (entity == null)
            return Result<CustomerInvoiceConfigLegacyDto>.Failure("no se pudo actualizar, contacte a soporte ");

        entity.FiscalIncomeConceptId = conceptId > 0 ? conceptId : null;
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();

        await _context.SaveChangesAsync(ct);
        return Result<CustomerInvoiceConfigLegacyDto>.Success(await BuildCustomerInvoiceConfigDtoAsync(
            entity,
            $"El registro {entity.Id} fue actualizado!.",
            ct));
    }

    private async Task UpsertObservationAsync(
        int companyId,
        int configId,
        string text,
        string performer,
        CancellationToken ct)
    {
        var obs = await _context.InvoiceDynamicObservationConfigs
            .FirstOrDefaultAsync(o => o.CompanyId == companyId && o.CustomerInvoiceConfigId == configId && !o.IsDeleted, ct);

        if (obs == null)
        {
            obs = new InvoiceDynamicObservationConfig
            {
                CompanyId = companyId,
                CustomerInvoiceConfigId = configId,
                ObservationsText = text,
                Status = "ACTIVO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = performer
            };
            _context.InvoiceDynamicObservationConfigs.Add(obs);
        }
        else
        {
            obs.ObservationsText = text;
            obs.UpdatedAtUtc = DateTime.UtcNow;
            obs.UpdatedBy = performer;
        }

        await _context.SaveChangesAsync(ct);
    }

    private async Task<CustomerInvoiceConfigLegacyDto> BuildCustomerInvoiceConfigDtoAsync(
        CustomerDefaultInvoiceConfiguration entity,
        string message,
        CancellationToken ct)
    {
        var obs = await _context.InvoiceDynamicObservationConfigs
            .AsNoTracking()
            .FirstOrDefaultAsync(o => o.CompanyId == entity.CompanyId && o.CustomerInvoiceConfigId == entity.Id && !o.IsDeleted, ct);

        var concepts = await _context.InvoiceDynamicConceptConfigs
            .AsNoTracking()
            .Where(c => c.CompanyId == entity.CompanyId && c.CustomerInvoiceConfigId == entity.Id && !c.IsDeleted)
            .OrderBy(c => c.Id)
            .Select(c => new InvoiceDynamicConceptLegacyDto(
                c.Id,
                c.CustomerInvoiceConfigId,
                c.BillingConceptId,
                c.Description,
                1,
                string.Empty))
            .ToListAsync(ct);

        return new CustomerInvoiceConfigLegacyDto(
            entity.Id,
            entity.CompanyId,
            entity.CustomerId,
            entity.CustomerName,
            entity.PaymentMethodCode,
            entity.PaymentFormCode,
            entity.CfdiUseCode,
            entity.CurrencyCode,
            entity.TaxObjectCode,
            entity.PaymentTerms,
            entity.OmitPaymentTermsInXml,
            entity.FiscalIncomeConceptId,
            obs?.ObservationsText ?? string.Empty,
            concepts,
            message);
    }
}
