using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using FonacotRetentionCreditDto = Vortex.Application.Features.PayrollCompensation.DTOs.FonacotRetentionCreditDto;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class PayrollCompensationService
{
    public async Task<Result<IReadOnlyList<FonacotRetentionCreditDto>>> ListFonacotWorkersLegacyAsync(
        int companyId,
        string? noFonacot,
        string? trabajador,
        string? rfc,
        string? noCredito,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<FonacotRetentionCreditDto>>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var query = _context.PayrollFonacotCredits
            .AsNoTracking()
            .Where(f => f.CompanyId == companyId && !f.IsDeleted);

        if (!string.IsNullOrWhiteSpace(noFonacot))
        {
            var term = noFonacot.Trim().ToLowerInvariant();
            query = query.Where(f => f.FonacotWorkerId.ToLower().Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(trabajador))
        {
            var term = trabajador.Trim().ToLowerInvariant();
            query = query.Where(f => f.EmployeeName.ToLower().Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(rfc))
        {
            var term = rfc.Trim().ToLowerInvariant();
            query = query.Where(f => f.Rfc.ToLower().Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(noCredito))
        {
            var term = noCredito.Trim().ToLowerInvariant();
            query = query.Where(f => f.CreditNumber.ToLower().Contains(term));
        }

        var items = await query
            .OrderBy(f => f.EmployeeName)
            .ThenBy(f => f.Id)
            .Select(f => new FonacotRetentionCreditDto(
                f.Id,
                f.CompanyId,
                f.LayoutBatchNumber,
                f.CreditNumber,
                f.FonacotWorkerId,
                f.Rfc,
                f.EmployeeName,
                f.EmployeeId,
                f.MonthlyRetentionFee,
                f.RealWithheldFee,
                f.TermMonths,
                f.InstallmentsPaid,
                f.TotalDebt,
                f.TotalPaid,
                f.Status.ToString()))
            .ToListAsync(ct);

        return Result<IReadOnlyList<FonacotRetentionCreditDto>>.Success(items);
    }

    public async Task<Result<CompanyStateTaxLegacyDto>> GetCompanyStateTaxLegacyAsync(
        int companyId,
        int id = 0,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<CompanyStateTaxLegacyDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var query = _context.PayrollCompanyStateTaxLegacyRecords
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted);

        if (id > 0)
            query = query.Where(x => x.Id == id);

        var entity = await query.OrderByDescending(x => x.Id).FirstOrDefaultAsync(ct);
        if (entity == null)
            return Result<CompanyStateTaxLegacyDto>.Failure("No se encontró impuesto estatal para la empresa.", "NOT_FOUND");

        return Result<CompanyStateTaxLegacyDto>.Success(new CompanyStateTaxLegacyDto(
            entity.Id,
            entity.CompanyId,
            entity.Porcentaje,
            entity.Vigencia,
            entity.Estatus,
            "OK"));
    }

    public async Task<Result<CompanyStateTaxLegacyDto>> SaveCompanyStateTaxLegacyAsync(
        SaveCompanyStateTaxLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<CompanyStateTaxLegacyDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        PayrollCompanyStateTaxLegacyRecord entity;

        if (request.Id <= 0)
        {
            bool exists = await _context.PayrollCompanyStateTaxLegacyRecords
                .AnyAsync(x => x.CompanyId == request.CompanyId && !x.IsDeleted, ct);

            if (exists)
            {
                return Result<CompanyStateTaxLegacyDto>.Failure(
                    "Está Empresa ya cuenta con un impuesto,Favor de actualizar el registro",
                    "-1");
            }

            entity = new PayrollCompanyStateTaxLegacyRecord
            {
                CompanyId = request.CompanyId,
                Porcentaje = request.Porcentaje,
                Vigencia = request.Vigencia,
                Estatus = "ACTIVO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };

            await _context.PayrollCompanyStateTaxLegacyRecords.AddAsync(entity, ct);
        }
        else
        {
            var found = await _context.PayrollCompanyStateTaxLegacyRecords
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == request.CompanyId && !x.IsDeleted, ct);

            if (found == null)
                return Result<CompanyStateTaxLegacyDto>.Failure("No se encontró el registro de impuesto estatal.", "NOT_FOUND");

            found.Porcentaje = request.Porcentaje;
            found.Vigencia = request.Vigencia;
            found.UpdatedAtUtc = DateTime.UtcNow;
            found.UpdatedBy = actor;
            entity = found;
        }

        await _context.SaveChangesAsync(ct);

        return Result<CompanyStateTaxLegacyDto>.Success(new CompanyStateTaxLegacyDto(
            entity.Id,
            entity.CompanyId,
            entity.Porcentaje,
            entity.Vigencia,
            entity.Estatus,
            "Se ha guardado el registro."));
    }

    public async Task<Result<string>> DeleteCompanyStateTaxLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var existing = await _context.PayrollCompanyStateTaxLegacyRecords
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);

        if (existing == null)
            return Result<string>.Failure("No se encontró el registro de impuesto estatal.", "NOT_FOUND");

        existing.Estatus = "INACTIVO";
        existing.IsDeleted = true;
        existing.DeletedAtUtc = DateTime.UtcNow;
        existing.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _context.SaveChangesAsync(ct);

        return Result<string>.Success("Se ha eliminado el registro.");
    }
}
