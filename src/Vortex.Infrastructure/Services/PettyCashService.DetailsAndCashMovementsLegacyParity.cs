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
    public async Task<Result<PettyCashMovementDetailResponseDto>> SavePettyCashMovementDetailLegacyAsync(
        SavePettyCashMovementDetailDto dto,
        CancellationToken ct = default)
    {
        if (dto.CompanyId <= 0)
        {
            return Result<PettyCashMovementDetailResponseDto>.Failure("Empresa requerida.", "INVALID_COMPANY");
        }

        if (dto.Neto > 2000m)
        {
            return Result<PettyCashMovementDetailResponseDto>.Failure("El comprobante no debe ser mayor a la Cantidad de $2000.00 .", "LIMIT_EXCEEDED");
        }

        var actor = string.IsNullOrWhiteSpace(dto.User) ? "SYSTEM" : dto.User;
        PettyCashMovementDetailRecord entity;

        if (dto.Id > 0)
        {
            var existing = await _context.PettyCashMovementDetailRecords
                .FirstOrDefaultAsync(x => x.Id == dto.Id && x.CompanyId == dto.CompanyId && !x.IsDeleted, ct);

            if (existing == null)
            {
                return Result<PettyCashMovementDetailResponseDto>.Failure("El registro no fue actualizado! intente mas tarde o llame a soporte por favor.", "NOT_FOUND");
            }

            existing.IdMovimiento = dto.IdMovimiento;
            existing.IdProveedor = dto.IdProveedor;
            existing.Proveedor = dto.Proveedor;
            existing.Folio = dto.Folio;
            existing.Fecha = dto.Fecha;
            existing.Concepto = dto.Concepto;
            existing.TipoComprobante = string.IsNullOrWhiteSpace(dto.TipoComprobante) ? "FACTURA" : dto.TipoComprobante;
            existing.Observaciones = dto.Observaciones;
            existing.SubTotal = dto.SubTotal;
            existing.Neto = dto.Neto;
            existing.IdXml = dto.IdXml;
            existing.IdPdf = dto.IdPdf;
            existing.IdFactura = dto.IdFactura;
            existing.IdFacturaCxp = dto.IdFacturaCxp;
            existing.UpdatedAtUtc = DateTime.UtcNow;
            existing.UpdatedBy = actor;

            entity = existing;
        }
        else
        {
            entity = new PettyCashMovementDetailRecord
            {
                IdMovimiento = dto.IdMovimiento,
                IdProveedor = dto.IdProveedor,
                Proveedor = dto.Proveedor,
                Folio = dto.Folio,
                Fecha = dto.Fecha ?? DateTime.UtcNow,
                Concepto = dto.Concepto,
                TipoComprobante = string.IsNullOrWhiteSpace(dto.TipoComprobante) ? "FACTURA" : dto.TipoComprobante,
                Observaciones = dto.Observaciones,
                SubTotal = dto.SubTotal,
                Neto = dto.Neto,
                IdXml = dto.IdXml,
                IdPdf = dto.IdPdf,
                IdFactura = dto.IdFactura,
                IdFacturaCxp = dto.IdFacturaCxp,
                ConDeposito = true,
                Estatus = "ACTIVO",
                CompanyId = dto.CompanyId,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            _context.PettyCashMovementDetailRecords.Add(entity);
        }

        await _context.SaveChangesAsync(ct);
        return Result<PettyCashMovementDetailResponseDto>.Success(
            new PettyCashMovementDetailResponseDto(entity.Id, "El registro fue Guardado", true, entity));
    }

    public async Task<Result<PettyCashMovementDetailResponseDto>> GetPettyCashMovementDetailByIdLegacyAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
        {
            return Result<PettyCashMovementDetailResponseDto>.Failure("Empresa requerida.", "INVALID_COMPANY");
        }

        var record = await _context.PettyCashMovementDetailRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);

        if (record == null)
        {
            return Result<PettyCashMovementDetailResponseDto>.Failure("Detalle no encontrado.", "NOT_FOUND");
        }

        var taxes = await _context.PettyCashMovementTaxRecords
            .AsNoTracking()
            .Where(t => t.IdMovimiento == id && !t.IsDeleted && t.Estatus != "ELIMINADO")
            .ToListAsync(ct);

        return Result<PettyCashMovementDetailResponseDto>.Success(
            new PettyCashMovementDetailResponseDto(record.Id, "OK", true, record, taxes));
    }

    public async Task<Result<string>> DeletePettyCashMovementDetailLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
        {
            return Result<string>.Failure("Empresa requerida.", "INVALID_COMPANY");
        }

        var existing = await _context.PettyCashMovementDetailRecords
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);

        if (existing == null)
        {
            return Result<string>.Failure("Detalle no encontrado.", "NOT_FOUND");
        }

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user;
        existing.IsDeleted = true;
        existing.DeletedAtUtc = DateTime.UtcNow;
        existing.DeletedBy = actor;
        existing.Estatus = "ELIMINADO";

        await SoftDeleteRelatedTaxesAsync(id, actor, ct);
        await _context.SaveChangesAsync(ct);
        return Result<string>.Success($" Tipo de Gasto {id} Eliminado.");
    }

    public async Task<Result<PettyCashMovementTaxOperationResult>> AddPettyCashDetailTaxLegacyAsync(
        AddPettyCashDetailTaxDto dto,
        CancellationToken ct = default)
    {
        if (dto.CompanyId <= 0)
        {
            return Result<PettyCashMovementTaxOperationResult>.Failure("Empresa requerida.", "INVALID_COMPANY");
        }

        if (dto.DetailId <= 0)
        {
            return Result<PettyCashMovementTaxOperationResult>.Failure("El registro no fue actualizado! intente mas tarde o llame a soporte por favor.", "INVALID_MOVEMENT_ID");
        }

        var actor = string.IsNullOrWhiteSpace(dto.User) ? "SYSTEM" : dto.User;
        var tax = new PettyCashMovementTaxRecord
        {
            IdMovimiento = dto.DetailId,
            TipoImpuesto = dto.TipoImpuesto,
            Porcentaje = dto.Porcentaje,
            Cargo = dto.Cargo,
            Importe = dto.Importe,
            Estatus = "ACTIVO",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = actor
        };

        _context.PettyCashMovementTaxRecords.Add(tax);
        await _context.SaveChangesAsync(ct);

        return Result<PettyCashMovementTaxOperationResult>.Success(
            new PettyCashMovementTaxOperationResult(true, tax.Id, $"Impuesto {tax.Id} Guardado"));
    }

    public async Task<Result<string>> DeletePettyCashDetailTaxLegacyAsync(
        int taxId,
        string user,
        CancellationToken ct = default)
    {
        var existing = await _context.PettyCashMovementTaxRecords
            .FirstOrDefaultAsync(t => t.Id == taxId && !t.IsDeleted, ct);

        if (existing == null)
        {
            return Result<string>.Failure("No se Puede Eliminar Impuesto.", "NOT_FOUND");
        }

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user;
        existing.IsDeleted = true;
        existing.DeletedAtUtc = DateTime.UtcNow;
        existing.DeletedBy = actor;
        existing.Estatus = "ELIMINADO";

        await _context.SaveChangesAsync(ct);
        return Result<string>.Success($"El registro <b>{taxId}</b> fue Cancelado!.");
    }

    public async Task<Result<PettyCashCashMovementResponseDto>> SavePettyCashCashMovementLegacyAsync(
        SavePettyCashCashMovementDto dto,
        CancellationToken ct = default)
    {
        if (dto.CompanyId <= 0)
        {
            return Result<PettyCashCashMovementResponseDto>.Failure("Empresa requerida.", "INVALID_COMPANY");
        }

        if (dto.Neto <= 0m || dto.IdConcepto <= 0)
        {
            return Result<PettyCashCashMovementResponseDto>.Failure("Seleccione el concepto e indique el importe.", "VALIDATION_FAILED");
        }

        var actor = string.IsNullOrWhiteSpace(dto.User) ? "SYSTEM" : dto.User;
        PettyCashCashMovementRecord entity;

        if (dto.Id > 0)
        {
            var existing = await _context.PettyCashCashMovementRecords
                .FirstOrDefaultAsync(x => x.Id == dto.Id && x.CompanyId == dto.CompanyId && !x.IsDeleted, ct);

            if (existing == null)
            {
                return Result<PettyCashCashMovementResponseDto>.Failure("El registro no fue actualizado! intente mas tarde o llame a soporte por favor.", "NOT_FOUND");
            }

            existing.IdCajaChica = dto.IdCajaChica;
            existing.IdProveedor = dto.IdProveedor;
            existing.IdTrabajador = dto.IdTrabajador;
            existing.Folio = dto.Folio;
            existing.Fecha = dto.Fecha;
            existing.TipoComprobante = string.IsNullOrWhiteSpace(dto.TipoComprobante) ? "SIN COMPROBANTE" : dto.TipoComprobante;
            existing.Observaciones = dto.Observaciones?.ToUpperInvariant();
            existing.SubTotal = dto.SubTotal;
            existing.Neto = dto.Neto;
            existing.IdXml = dto.IdXml;
            existing.IdPdf = dto.IdPdf;
            existing.IdConcepto = dto.IdConcepto;
            existing.TipoMov = dto.TipoMov;
            existing.Concepto = dto.Concepto;
            existing.UpdatedAtUtc = DateTime.UtcNow;
            existing.UpdatedBy = actor;

            entity = existing;
        }
        else
        {
            entity = new PettyCashCashMovementRecord
            {
                IdCajaChica = dto.IdCajaChica,
                IdProveedor = dto.IdProveedor,
                IdTrabajador = dto.IdTrabajador,
                Folio = dto.Folio,
                Fecha = dto.Fecha ?? DateTime.UtcNow,
                TipoComprobante = string.IsNullOrWhiteSpace(dto.TipoComprobante) ? "SIN COMPROBANTE" : dto.TipoComprobante,
                Observaciones = dto.Observaciones?.ToUpperInvariant(),
                SubTotal = dto.SubTotal,
                Neto = dto.Neto,
                IdXml = dto.IdXml,
                IdPdf = dto.IdPdf,
                IdConcepto = dto.IdConcepto,
                TipoMov = dto.TipoMov,
                Concepto = dto.Concepto,
                ConDeposito = true,
                Estatus = "ACTIVO",
                CompanyId = dto.CompanyId,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            _context.PettyCashCashMovementRecords.Add(entity);
        }

        await _context.SaveChangesAsync(ct);
        return Result<PettyCashCashMovementResponseDto>.Success(
            new PettyCashCashMovementResponseDto(entity.Id, $" Movimiento Caja Chica {entity.Id} Guardado.", true, entity));
    }

    public async Task<Result<PettyCashCashMovementResponseDto>> GetPettyCashCashMovementByIdLegacyAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
        {
            return Result<PettyCashCashMovementResponseDto>.Failure("Empresa requerida.", "INVALID_COMPANY");
        }

        var record = await _context.PettyCashCashMovementRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);

        if (record == null)
        {
            return Result<PettyCashCashMovementResponseDto>.Failure("Movimiento de efectivo no encontrado.", "NOT_FOUND");
        }

        var taxes = await _context.PettyCashMovementTaxRecords
            .AsNoTracking()
            .Where(t => t.IdMovimiento == id && !t.IsDeleted && t.Estatus != "ELIMINADO")
            .ToListAsync(ct);

        return Result<PettyCashCashMovementResponseDto>.Success(
            new PettyCashCashMovementResponseDto(record.Id, "OK", true, record, taxes));
    }

    public async Task<Result<string>> DeletePettyCashCashMovementLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
        {
            return Result<string>.Failure("Empresa requerida.", "INVALID_COMPANY");
        }

        var existing = await _context.PettyCashCashMovementRecords
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);

        if (existing == null)
        {
            return Result<string>.Failure("Movimiento de efectivo no encontrado.", "NOT_FOUND");
        }

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user;
        existing.IsDeleted = true;
        existing.DeletedAtUtc = DateTime.UtcNow;
        existing.DeletedBy = actor;
        existing.Estatus = "ELIMINADO";

        await SoftDeleteRelatedTaxesAsync(id, actor, ct);
        await _context.SaveChangesAsync(ct);
        return Result<string>.Success($" Movimiento {id} Eliminado.");
    }

    public async Task<Result<PettyCashMovementTaxOperationResult>> AddPettyCashCashMovementTaxLegacyAsync(
        AddPettyCashDetailTaxDto dto,
        CancellationToken ct = default)
    {
        return await AddPettyCashDetailTaxLegacyAsync(dto, ct);
    }

    public async Task<Result<string>> DeletePettyCashCashMovementTaxLegacyAsync(
        int taxId,
        string user,
        CancellationToken ct = default)
    {
        return await DeletePettyCashDetailTaxLegacyAsync(taxId, user, ct);
    }

    private async Task SoftDeleteRelatedTaxesAsync(int movementId, string actor, CancellationToken ct)
    {
        var relatedTaxes = await _context.PettyCashMovementTaxRecords
            .Where(t => t.IdMovimiento == movementId && !t.IsDeleted)
            .ToListAsync(ct);

        foreach (var tax in relatedTaxes)
        {
            tax.IsDeleted = true;
            tax.DeletedAtUtc = DateTime.UtcNow;
            tax.DeletedBy = actor;
            tax.Estatus = "ELIMINADO";
        }
    }
}
