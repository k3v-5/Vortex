using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.BillingAndSat.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class BillingAndSatPaymentService
{
    public async Task<Result<FiscalConceptLegacyDto>> GetBillingConceptByIdLegacyAsync(
        int companyId,
        int id,
        CancellationToken cancellationToken = default)
    {
        var item = await _dbContext.BillingConceptCatalogItems
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, cancellationToken);

        if (item == null)
            return Result<FiscalConceptLegacyDto>.Failure("Concepto no encontrado.");

        return Result<FiscalConceptLegacyDto>.Success(new FiscalConceptLegacyDto(
            item.Id,
            item.CompanyId,
            item.ConceptCode,
            item.ConceptName,
            item.AccountingAccountId,
            item.AccountingAccountCode,
            item.ProvisionAccountId,
            item.SatUnitCode,
            item.VatRate,
            item.VatRetentionRate,
            item.AppliesToPaymentComplement,
            item.TaxObjectCode,
            item.SapConceptCode,
            item.IsIncome,
            item.IsExpense,
            item.ConceptGroupId,
            string.Empty));
    }

    public async Task<Result<FiscalConceptLegacyDto>> SaveBillingConceptLegacyAsync(
        int companyId,
        SaveFiscalConceptLegacyCommand command,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(command.Codigo))
            return Result<FiscalConceptLegacyDto>.Failure("El código del sat es obligatorio.");

        if (command.RequiresAccountingAccount && command.IdCuenta is null or <= 0)
            return Result<FiscalConceptLegacyDto>.Failure("La cuenta contable es obligatoria.");

        if (!command.Ingreso && !command.Egreso)
            return Result<FiscalConceptLegacyDto>.Failure("Favor de especificar si el concepto es <b>Ingreso</b> y/o <b>Egreso</b>");

        var performer = string.IsNullOrWhiteSpace(command.User) ? "System" : command.User.Trim();
        BillingConceptCatalogItem entity;

        if (command.Id > 0)
        {
            var existing = await _dbContext.BillingConceptCatalogItems
                .FirstOrDefaultAsync(x => x.Id == command.Id && x.CompanyId == companyId && !x.IsDeleted, cancellationToken);

            if (existing == null)
                return Result<FiscalConceptLegacyDto>.Failure("El registro no fue actualizado! intente mas tarde o llame a soporte por favor.");

            entity = existing;
        }
        else
        {
            entity = new BillingConceptCatalogItem
            {
                CompanyId = companyId,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = performer
            };
            await _dbContext.BillingConceptCatalogItems.AddAsync(entity, cancellationToken);
        }

        entity.ConceptCode = command.Codigo.Trim().ToUpperInvariant();
        entity.SatProductServiceCode = command.Codigo.Trim().ToUpperInvariant();
        entity.ConceptName = command.Descripcion?.Trim() ?? string.Empty;
        entity.AccountingAccountId = command.IdCuenta;
        entity.AccountingAccountCode = command.Cuenta?.Trim();
        entity.ProvisionAccountId = command.IdCuentaContableProvision;
        entity.SatUnitCode = string.IsNullOrWhiteSpace(command.ClaveUnidad) ? "E48" : command.ClaveUnidad.Trim().ToUpperInvariant();
        entity.VatRate = command.IvaRate;
        entity.VatRetentionRate = command.RetencionRate;
        entity.AppliesToPaymentComplement = command.AplicaCcp;
        entity.TaxObjectCode = command.ObjetoImp?.Trim();
        entity.SapConceptCode = command.CodigoSap?.Trim();
        entity.IsIncome = command.Ingreso;
        entity.IsExpense = command.Egreso;
        entity.ConceptGroupId = command.IdAgrupacionConcepto;
        entity.IsActive = true;
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = performer;

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<FiscalConceptLegacyDto>.Success(new FiscalConceptLegacyDto(
            entity.Id,
            entity.CompanyId,
            entity.ConceptCode,
            entity.ConceptName,
            entity.AccountingAccountId,
            entity.AccountingAccountCode,
            entity.ProvisionAccountId,
            entity.SatUnitCode,
            entity.VatRate,
            entity.VatRetentionRate,
            entity.AppliesToPaymentComplement,
            entity.TaxObjectCode,
            entity.SapConceptCode,
            entity.IsIncome,
            entity.IsExpense,
            entity.ConceptGroupId,
            $"El registro {entity.Id} fue actualizado!."));
    }

    public async Task<Result<string>> DeleteBillingConceptLegacyAsync(
        int companyId,
        int id,
        string? user,
        CancellationToken cancellationToken = default)
    {
        if (id <= 0)
            return Result<string>.Failure("El registro no fue Eliminado! intente mas tarde o llame a soporte por favor.");

        var existing = await _dbContext.BillingConceptCatalogItems
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, cancellationToken);

        if (existing == null)
            return Result<string>.Failure("El registro no fue Eliminado! intente mas tarde o llame a soporte por favor.");

        existing.IsDeleted = true;
        existing.DeletedAtUtc = DateTime.UtcNow;
        existing.DeletedBy = string.IsNullOrWhiteSpace(user) ? "System" : user.Trim();

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<string>.Success($"El registro {id} fue Eliminado!.");
    }

    public async Task<Result<BillingConceptExternalSystemDto>> AddBillingConceptExternalSystemAsync(
        int companyId,
        AddBillingConceptExternalSystemCommand command,
        CancellationToken cancellationToken = default)
    {
        var duplicate = await _dbContext.BillingConceptExternalSystemMappings
            .AnyAsync(m => m.CompanyId == companyId
                && m.BillingConceptCatalogItemId == command.ConceptId
                && m.ExternalSystemId == command.ExternalSystemId
                && !m.IsDeleted, cancellationToken);

        if (duplicate)
            return Result<BillingConceptExternalSystemDto>.Failure("Ya se encuentra guardado un código para el sistema seleccionado, elimínalo e intentalo de nuevo!");

        var performer = string.IsNullOrWhiteSpace(command.User) ? "System" : command.User.Trim();
        var mapping = new BillingConceptExternalSystemMapping
        {
            CompanyId = companyId,
            BillingConceptCatalogItemId = command.ConceptId,
            ExternalSystemId = command.ExternalSystemId,
            ExternalCode = command.ExternalCode?.Trim() ?? string.Empty,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = performer
        };

        await _dbContext.BillingConceptExternalSystemMappings.AddAsync(mapping, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<BillingConceptExternalSystemDto>.Success(new BillingConceptExternalSystemDto(
            mapping.Id,
            mapping.BillingConceptCatalogItemId,
            mapping.ExternalSystemId,
            mapping.ExternalCode,
            "Sistema Externo Guardado Correctamente para el concepto!"));
    }

    public async Task<Result<string>> DeleteBillingConceptExternalSystemAsync(
        int companyId,
        int mappingId,
        string? user,
        CancellationToken cancellationToken = default)
    {
        var existing = await _dbContext.BillingConceptExternalSystemMappings
            .FirstOrDefaultAsync(m => m.Id == mappingId && m.CompanyId == companyId && !m.IsDeleted, cancellationToken);

        if (existing == null)
            return Result<string>.Failure("El registro no fue Eliminado! intente mas tarde o llame a soporte por favor.");

        existing.IsDeleted = true;
        existing.DeletedAtUtc = DateTime.UtcNow;
        existing.DeletedBy = string.IsNullOrWhiteSpace(user) ? "System" : user.Trim();

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<string>.Success("Sistema Externo Eliminado Correctamente para el concepto!");
    }
}
