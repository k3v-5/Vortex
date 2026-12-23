using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class PettyCashService
{
    public async Task<Result<PettyCashMovementOperationResult>> SavePettyCashMovementLegacyAsync(
        SavePettyCashMovementLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
        {
            return Result<PettyCashMovementOperationResult>.Failure("Empresa requerida.", "INVALID_COMPANY");
        }

        if (request.IdCajaChica <= 0)
        {
            return Result<PettyCashMovementOperationResult>.Failure("Caja chica requerida.", "INVALID_FUND");
        }

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User;
        var subtotal = request.Subtotal ?? request.Neto;

        PettyCashMovementHeaderRecord entity;
        if (request.Id > 0)
        {
            var existing = await _context.PettyCashMovementHeaderRecords
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == request.CompanyId && !x.IsDeleted, ct);

            if (existing == null)
            {
                return Result<PettyCashMovementOperationResult>.Failure("No fue posible guardar la informacion. Contacte a soporte por favor", "NOT_FOUND");
            }

            existing.IdCajaChica = request.IdCajaChica;
            existing.IdProveedor = request.IdProveedor;
            existing.IdTrabajador = request.IdTrabajador;
            existing.Folio = request.Folio;
            existing.Fecha = request.Fecha;
            existing.IdConcepto = request.IdConcepto;
            existing.TipoComprobante = request.TipoComprobante;
            existing.Observaciones = request.Observaciones;
            existing.Subtotal = subtotal;
            existing.Neto = request.Neto;
            existing.IdXml = request.IdXml;
            existing.IdPdf = request.IdPdf;
            existing.ConDepositoATesoreria = request.ConDeposito;
            existing.UpdatedAtUtc = DateTime.UtcNow;
            existing.UpdatedBy = actor;
            entity = existing;
        }
        else
        {
            entity = new PettyCashMovementHeaderRecord
            {
                IdCajaChica = request.IdCajaChica,
                IdProveedor = request.IdProveedor,
                IdTrabajador = request.IdTrabajador,
                Folio = request.Folio,
                Fecha = request.Fecha,
                IdConcepto = request.IdConcepto,
                TipoComprobante = request.TipoComprobante,
                Observaciones = request.Observaciones,
                Subtotal = subtotal,
                Neto = request.Neto,
                IdXml = request.IdXml,
                IdPdf = request.IdPdf,
                ConDepositoATesoreria = request.ConDeposito,
                Estatus = "ACTIVO",
                CompanyId = request.CompanyId,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            await _context.PettyCashMovementHeaderRecords.AddAsync(entity, ct);
        }

        await _context.SaveChangesAsync(ct);

        return Result<PettyCashMovementOperationResult>.Success(
            new PettyCashMovementOperationResult(true, entity.Id, $" Movimiento Caja Chica {entity.Id} Guardado."));
    }

    public async Task<Result<PettyCashMovementLegacyDto>> GetPettyCashMovementLegacyByIdAsync(
        int companyId, int id, CancellationToken ct = default)
    {
        if (companyId <= 0)
        {
            return Result<PettyCashMovementLegacyDto>.Failure("Empresa requerida.", "INVALID_COMPANY");
        }

        var header = await _context.PettyCashMovementHeaderRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);

        if (header == null)
        {
            return Result<PettyCashMovementLegacyDto>.Failure("No se encontró la información solicitada.", "NOT_FOUND");
        }

        var taxes = await _context.PettyCashMovementTaxRecords
            .AsNoTracking()
            .Where(x => x.IdMovimiento == id && !x.IsDeleted)
            .OrderBy(x => x.Id)
            .Select(x => new PettyCashMovementTaxLegacyDto(
                x.Id,
                x.IdMovimiento,
                x.TipoImpuesto,
                x.Cargo,
                x.Porcentaje,
                x.Importe,
                x.Estatus))
            .ToListAsync(ct);

        return Result<PettyCashMovementLegacyDto>.Success(new PettyCashMovementLegacyDto(
            header.Id,
            header.IdCajaChica,
            header.IdProveedor,
            header.IdTrabajador,
            header.Folio,
            header.Fecha,
            header.IdConcepto,
            header.TipoComprobante,
            header.Observaciones,
            header.Subtotal,
            header.Neto,
            header.IdXml,
            header.IdPdf,
            header.ConDepositoATesoreria,
            header.Estatus,
            header.CompanyId,
            taxes));
    }

    public async Task<Result<string>> DeletePettyCashMovementLegacyAsync(
        int companyId, int id, string user, CancellationToken ct = default)
    {
        if (companyId <= 0)
        {
            return Result<string>.Failure("Empresa requerida.", "INVALID_COMPANY");
        }

        var header = await _context.PettyCashMovementHeaderRecords
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);

        if (header == null)
        {
            return Result<string>.Failure("No se encontró la información solicitada.", "NOT_FOUND");
        }

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user;
        header.IsDeleted = true;
        header.DeletedAtUtc = DateTime.UtcNow;
        header.DeletedBy = actor;

        var relatedTaxes = await _context.PettyCashMovementTaxRecords
            .Where(x => x.IdMovimiento == id && !x.IsDeleted)
            .ToListAsync(ct);

        foreach (var tax in relatedTaxes)
        {
            tax.IsDeleted = true;
            tax.DeletedAtUtc = DateTime.UtcNow;
            tax.DeletedBy = actor;
        }

        await _context.SaveChangesAsync(ct);
        return Result<string>.Success($" Movimiento {id} Eliminado.");
    }

    public async Task<Result<PettyCashMovementTaxOperationResult>> AddPettyCashMovementTaxLegacyAsync(
        SavePettyCashMovementTaxLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.IdMovimiento <= 0)
        {
            return Result<PettyCashMovementTaxOperationResult>.Failure("Movimiento requerido.", "INVALID_MOVEMENT_ID");
        }

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User;

        var tax = new PettyCashMovementTaxRecord
        {
            IdMovimiento = request.IdMovimiento,
            TipoImpuesto = request.TipoImpuesto,
            Cargo = request.Cargo,
            Porcentaje = request.Porcentaje,
            Importe = request.Importe,
            Estatus = "ACTIVO",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = actor
        };

        await _context.PettyCashMovementTaxRecords.AddAsync(tax, ct);
        await _context.SaveChangesAsync(ct);

        return Result<PettyCashMovementTaxOperationResult>.Success(
            new PettyCashMovementTaxOperationResult(true, tax.Id, $"Impuesto {tax.Id} Guardado"));
    }

    public async Task<Result<string>> DeletePettyCashMovementTaxLegacyAsync(
        int taxId, string user, CancellationToken ct = default)
    {
        if (taxId <= 0)
        {
            return Result<string>.Failure("No se Puede Eliminar Impuesto.", "INVALID_ID");
        }

        var tax = await _context.PettyCashMovementTaxRecords
            .FirstOrDefaultAsync(x => x.Id == taxId && !x.IsDeleted, ct);

        if (tax == null)
        {
            return Result<string>.Failure("No se Puede Eliminar Impuesto.", "NOT_FOUND");
        }

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user;
        tax.IsDeleted = true;
        tax.DeletedAtUtc = DateTime.UtcNow;
        tax.DeletedBy = actor;

        await _context.SaveChangesAsync(ct);
        return Result<string>.Success($"El registro <b>{taxId}</b> fue Cancelado!.");
    }
}
