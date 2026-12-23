using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class SpecializedOperationsPayrollService
{
    public static decimal CalculateDeathBenefitPerOperatorAmountLegacy(decimal totalAmount, int operatorsCount)
    {
        if (operatorsCount <= 0 || totalAmount <= 0m)
            return 0m;

        return Math.Round(Math.Round(totalAmount, 2) / operatorsCount, 2);
    }

    public async Task<Result<int>> GetActiveOperatorsCountForSupportLegacyAsync(int companyId, CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<int>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var masterNumbers = await _context.EmployeeMasters
            .AsNoTracking()
            .Where(e => e.CompanyId == companyId && !e.IsDeleted
                && (e.EmploymentStatus == "ACTIVE" || e.EmploymentStatus == "ACTIVO")
                && (e.WorkerType.Contains("OPERAD") || e.WorkerType.Contains("OPERAT") || e.PositionTitle.Contains("OPERAD")))
            .Select(e => string.IsNullOrWhiteSpace(e.EmployeeNumber) ? $"M-{e.Id}" : e.EmployeeNumber.ToUpperInvariant())
            .ToListAsync(ct);

        var payrollNumbers = await _context.Employees
            .AsNoTracking()
            .Where(e => e.CompanyId == companyId && !e.IsDeleted && e.Status == "ACTIVO"
                && e.JobTitle.ToUpper().Contains("OPERADOR"))
            .Select(e => string.IsNullOrWhiteSpace(e.EmployeeNumber) ? $"E-{e.Id}" : e.EmployeeNumber.ToUpperInvariant())
            .ToListAsync(ct);

        var distinctCount = masterNumbers.Concat(payrollNumbers).Distinct(StringComparer.OrdinalIgnoreCase).Count();
        return Result<int>.Success(distinctCount);
    }

    public async Task<Result<IReadOnlyList<DeathBenefitSupportLegacyRowDto>>> GetDeathBenefitSupportsLegacyAsync(
        int companyId, CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<DeathBenefitSupportLegacyRowDto>>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var rows = await _context.UnionDeathBenefitSupportRecords
            .AsNoTracking()
            .Where(s => s.CompanyId == companyId && !s.IsDeleted)
            .OrderByDescending(s => s.Id)
            .ToListAsync(ct);

        var result = rows.Select(MapDeathBenefitRow).ToList();
        return Result<IReadOnlyList<DeathBenefitSupportLegacyRowDto>>.Success(result);
    }

    public async Task<Result<DeathBenefitSupportLegacyRowDto>> GenerateDeathBenefitSupportLegacyAsync(
        GenerateDeathBenefitSupportLegacyRequest request, CancellationToken ct = default)
    {
        var validation = await new GenerateDeathBenefitSupportLegacyRequestValidator().ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<DeathBenefitSupportLegacyRowDto>.Failure(validation.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        int operatorsCount = request.OperatorsCountOverride.HasValue && request.OperatorsCountOverride.Value > 0
            ? request.OperatorsCountOverride.Value
            : (await GetActiveOperatorsCountForSupportLegacyAsync(request.CompanyId, ct)).Value;

        if (operatorsCount <= 0)
            return Result<DeathBenefitSupportLegacyRowDto>.Failure("No existen operadores activos para calcular el descuento por operador.", "VALIDATION_ERROR");

        decimal totalRounded = Math.Round(request.TotalAmount, 2);
        decimal perOperator = CalculateDeathBenefitPerOperatorAmountLegacy(totalRounded, operatorsCount);

        var entity = new UnionDeathBenefitSupportRecord
        {
            CompanyId = request.CompanyId,
            OperatorId = request.OperatorId,
            OperatorName = request.OperatorName?.Trim() ?? string.Empty,
            SupportType = "DEFUNCION",
            BeneficiaryName = request.BeneficiaryName?.Trim() ?? string.Empty,
            TotalAmount = totalRounded,
            AmountPerOperator = perOperator,
            ActiveContributingOperatorsCount = operatorsCount,
            InstallmentDays = 1m,
            EffectiveDate = request.EffectiveDateUtc,
            IsDeductionSuspended = false,
            Status = "AUTORIZADO",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = request.User.Trim()
        };

        _context.UnionDeathBenefitSupportRecords.Add(entity);
        await _context.SaveChangesAsync(ct);
        return Result<DeathBenefitSupportLegacyRowDto>.Success(MapDeathBenefitRow(entity));
    }

    public async Task<Result<string>> CancelDeathBenefitSupportLegacyAsync(
        CancelDeathBenefitSupportLegacyRequest request, CancellationToken ct = default)
    {
        var validation = await new CancelDeathBenefitSupportLegacyRequestValidator().ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<string>.Failure(validation.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var entity = await _context.UnionDeathBenefitSupportRecords
            .FirstOrDefaultAsync(s => s.Id == request.Id && s.CompanyId == request.CompanyId && !s.IsDeleted, ct);

        if (entity == null)
            return Result<string>.Failure($"No se encontró el apoyo por defunción {request.Id}.", "NOT_FOUND");

        if (string.Equals(entity.Status, "CANCELADO", StringComparison.OrdinalIgnoreCase)
            || string.Equals(entity.Status, "LIQUIDADO", StringComparison.OrdinalIgnoreCase)
            || string.Equals(entity.Status, "APLICADO", StringComparison.OrdinalIgnoreCase))
        {
            return Result<string>.Failure($"El registro {request.Id} no puede cancelarse en estatus '{entity.Status}'.", "CONFLICT");
        }

        entity.Status = "CANCELADO";
        entity.IsDeductionSuspended = true;
        entity.SuspendedBy = request.User.Trim();
        entity.SuspendedAtUtc = DateTime.UtcNow;
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = request.User.Trim();

        await _context.SaveChangesAsync(ct);
        return Result<string>.Success($"El registro <b>{request.Id}</b> fue Cancelado!.");
    }

    private static DeathBenefitSupportLegacyRowDto MapDeathBenefitRow(UnionDeathBenefitSupportRecord s)
    {
        bool canCancel = (string.Equals(s.Status, "AUTORIZADO", StringComparison.OrdinalIgnoreCase)
            || string.Equals(s.Status, "ACTIVO", StringComparison.OrdinalIgnoreCase))
            && !s.IsDeductionSuspended;

        return new DeathBenefitSupportLegacyRowDto(
            s.Id,
            s.CompanyId,
            s.TotalAmount,
            s.ActiveContributingOperatorsCount,
            s.AmountPerOperator,
            s.EffectiveDate,
            s.CreatedBy,
            s.CreatedAtUtc,
            s.Status,
            canCancel);
    }
}
