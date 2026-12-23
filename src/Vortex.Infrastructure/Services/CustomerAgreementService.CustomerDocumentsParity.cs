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

public partial class CustomerAgreementService
{
    public async Task<Result<CustomerDocumentLegacyDto>> SaveCustomerDocumentLegacyAsync(SaveCustomerDocumentLegacyRequest request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Codigo))
        {
            return Result<CustomerDocumentLegacyDto>.Failure("El código del documento es requerido.");
        }

        if (string.IsNullOrWhiteSpace(request.Descripcion))
        {
            return Result<CustomerDocumentLegacyDto>.Failure("La descripción del documento es requerida.");
        }

        CustomerDocumentCatalogItem? item;
        if (request.Id.HasValue && request.Id.Value > 0)
        {
            item = await _context.CustomerDocumentCatalogItems
                .FirstOrDefaultAsync(d => d.Id == request.Id.Value && d.CompanyId == request.CompanyId, cancellationToken);

            if (item == null)
            {
                return Result<CustomerDocumentLegacyDto>.Failure($"Documento de cliente con ID {request.Id.Value} no encontrado.");
            }

            item.Codigo = request.Codigo.Trim().ToUpperInvariant();
            item.Descripcion = request.Descripcion.Trim();
            item.PPE = request.PPE;
            item.GenerateDamage = request.GenerateDamage;
            item.Orden = request.Orden;
            item.UpdatedAtUtc = DateTime.UtcNow;
            item.UpdatedBy = request.User ?? "SYSTEM";
        }
        else
        {
            item = new CustomerDocumentCatalogItem
            {
                CompanyId = request.CompanyId,
                Codigo = request.Codigo.Trim().ToUpperInvariant(),
                Descripcion = request.Descripcion.Trim(),
                PPE = request.PPE,
                GenerateDamage = request.GenerateDamage,
                Orden = request.Orden,
                Status = "ACTIVO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = request.User ?? "SYSTEM"
            };
            _context.CustomerDocumentCatalogItems.Add(item);
        }

        await _context.SaveChangesAsync(cancellationToken);

        var dto = new CustomerDocumentLegacyDto(
            item.Id,
            item.CompanyId,
            item.Codigo,
            item.Descripcion,
            item.PPE,
            item.GenerateDamage,
            item.Orden,
            item.Status,
            item.CreatedAtUtc,
            item.CreatedBy
        );

        return Result<CustomerDocumentLegacyDto>.Success(dto);
    }

    public async Task<Result<string>> DeleteCustomerDocumentLegacyAsync(int companyId, int id, string user, CancellationToken cancellationToken = default)
    {
        var item = await _context.CustomerDocumentCatalogItems
            .FirstOrDefaultAsync(d => d.Id == id && d.CompanyId == companyId, cancellationToken);

        if (item == null)
        {
            return Result<string>.Failure($"Documento de cliente {id} no encontrado.");
        }

        item.IsDeleted = true;
        item.DeletedAtUtc = DateTime.UtcNow;
        item.DeletedBy = user;

        await _context.SaveChangesAsync(cancellationToken);

        return Result<string>.Success("Eliminado Correctamente");
    }

    public async Task<Result<CustomerDocumentLegacyDto>> GetCustomerDocumentByIdLegacyAsync(int companyId, int id, CancellationToken cancellationToken = default)
    {
        var item = await _context.CustomerDocumentCatalogItems
            .AsNoTracking()
            .FirstOrDefaultAsync(d => d.Id == id && d.CompanyId == companyId, cancellationToken);

        if (item == null)
        {
            return Result<CustomerDocumentLegacyDto>.Failure($"Documento de cliente {id} no encontrado.");
        }

        var dto = new CustomerDocumentLegacyDto(
            item.Id,
            item.CompanyId,
            item.Codigo,
            item.Descripcion,
            item.PPE,
            item.GenerateDamage,
            item.Orden,
            item.Status,
            item.CreatedAtUtc,
            item.CreatedBy
        );

        return Result<CustomerDocumentLegacyDto>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<CustomerDocumentLegacyDto>>> GetCustomerDocumentsLegacyAsync(int companyId, CancellationToken cancellationToken = default)
    {
        var list = await _context.CustomerDocumentCatalogItems
            .AsNoTracking()
            .Where(d => d.CompanyId == companyId)
            .OrderBy(d => d.Orden)
            .ThenBy(d => d.Id)
            .Select(item => new CustomerDocumentLegacyDto(
                item.Id,
                item.CompanyId,
                item.Codigo,
                item.Descripcion,
                item.PPE,
                item.GenerateDamage,
                item.Orden,
                item.Status,
                item.CreatedAtUtc,
                item.CreatedBy
            ))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<CustomerDocumentLegacyDto>>.Success(list);
    }
}
