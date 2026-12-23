using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.SavingsAndLoans.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class SavingsAndLoansService
{
    private const string ModifyAuthorizedOperatorAgreementParam = "PERMITE_MODIFICAR_CONVENIO_OPERADOR_AUTORIZADO";

    public async Task<Result<List<OperatorLoanAgreementLegacyDto>>> ListOperatorLoanAgreementsLegacyAsync(
        int companyId,
        int? operatorId = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<OperatorLoanAgreementLegacyDto>>.Failure("Empresa requerida.");

        var query = _dbContext.OperatorLoanAgreements
            .AsNoTracking()
            .Include(a => a.PromissoryNotes.Where(n => !n.IsDeleted))
            .Where(a => a.CompanyId == companyId && !a.IsDeleted);

        if (operatorId.HasValue && operatorId.Value > 0)
            query = query.Where(a => a.OperatorId == operatorId.Value);

        var items = await query.OrderByDescending(a => a.AgreementFolio).ThenByDescending(a => a.Id).ToListAsync(ct);
        return Result<List<OperatorLoanAgreementLegacyDto>>.Success(items.Select(a => MapOperatorAgreement(a, string.Empty)).ToList());
    }

    public async Task<Result<OperatorLoanAgreementLegacyDto>> GetOperatorLoanAgreementByIdLegacyAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<OperatorLoanAgreementLegacyDto>.Failure("Empresa requerida.");

        var item = await _dbContext.OperatorLoanAgreements
            .AsNoTracking()
            .Include(a => a.PromissoryNotes.Where(n => !n.IsDeleted))
            .FirstOrDefaultAsync(a => a.Id == id && a.CompanyId == companyId && !a.IsDeleted, ct);

        if (item == null)
            return Result<OperatorLoanAgreementLegacyDto>.Failure("Convenio de operador no encontrado.");

        return Result<OperatorLoanAgreementLegacyDto>.Success(MapOperatorAgreement(item, string.Empty));
    }

    public async Task<Result<OperatorLoanAgreementLegacyDto>> SaveOperatorLoanAgreementLegacyAsync(
        SaveOperatorLoanAgreementLegacyRequest request,
        int companyId,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<OperatorLoanAgreementLegacyDto>.Failure("Empresa requerida.");

        var dbTerminated = await _dbContext.Employees
            .AsNoTracking()
            .AnyAsync(e => e.CompanyId == companyId && e.Id == request.IdOperador && (e.Status == "BAJA" || e.Status == "INACTIVO"), ct);

        if (request.IsOperatorTerminated || dbTerminated)
            return Result<OperatorLoanAgreementLegacyDto>.Failure("Este operador se encuentra dado de Baja");

        if (!request.HasWorkerAccountsConfigured)
            return Result<OperatorLoanAgreementLegacyDto>.Failure("Favor de capturar las cuentas correspondientes del trabajador ");

        if (request.ExistingSettlementId.HasValue && request.ExistingSettlementId.Value > 0)
            return Result<OperatorLoanAgreementLegacyDto>.Failure("El complemento ya cuenta con una liquidación");

        var depositValidationError = await ValidateDepositLinkageAsync(companyId, request, ct);
        if (depositValidationError != null)
            return Result<OperatorLoanAgreementLegacyDto>.Failure(depositValidationError);

        var calcResult = await CalculatePromissoryNotesLegacyAsync(new CalculatePromissoryNotesRequest(
            request.Importe, request.ImporteRespaldado, request.NoPagares, request.MontoPagare, request.EsMontoxPagare, request.Frecuencia, request.FechaInicio), ct);

        if (!calcResult.IsSuccess || calcResult.Value == null)
            return Result<OperatorLoanAgreementLegacyDto>.Failure(calcResult.Error);

        OperatorLoanAgreement? entity = null;
        if (request.Id > 0)
        {
            entity = await _dbContext.OperatorLoanAgreements
                .Include(a => a.PromissoryNotes.Where(n => !n.IsDeleted))
                .FirstOrDefaultAsync(a => a.Id == request.Id && a.CompanyId == companyId && !a.IsDeleted, ct);

            if (entity == null)
                return Result<OperatorLoanAgreementLegacyDto>.Failure("Convenio de operador no encontrado.");

            if (entity.SettlementId.HasValue && entity.SettlementId.Value > 0)
                return Result<OperatorLoanAgreementLegacyDto>.Failure("El complemento ya cuenta con una liquidación");

            var allowAuthorizedEdit = await AllowModifyAuthorizedAgreementAsync(companyId, ct);
            if (entity.IsAuthorized && !allowAuthorizedEdit)
            {
                return Result<OperatorLoanAgreementLegacyDto>.Failure(
                    $"El convenio con el operador '{entity.OperatorName}' ya se encuentra autorizado, por lo cual no se permiten modificaciones.");
            }
        }

        var actor = string.IsNullOrWhiteSpace(request.User) ? user : request.User.Trim();
        if (entity == null)
        {
            var maxFolio = await _dbContext.OperatorLoanAgreements
                .Where(a => a.CompanyId == companyId)
                .Select(a => (int?)a.AgreementFolio)
                .MaxAsync(ct) ?? 0;

            entity = new OperatorLoanAgreement
            {
                CompanyId = companyId,
                AgreementFolio = maxFolio + 1,
                Status = "ACTIVO",
                CreatedBy = actor,
                CreatedAtUtc = DateTime.UtcNow
            };
            _dbContext.OperatorLoanAgreements.Add(entity);
        }

        ApplyAgreementFields(entity, request, calcResult.Value, actor);
        await _dbContext.SaveChangesAsync(ct);

        return Result<OperatorLoanAgreementLegacyDto>.Success(MapOperatorAgreement(entity, "El Registro fue guardado exitosamente"));
    }

    public async Task<Result<OperatorLoanAgreementLegacyDto>> SuspendOrReactivateOperatorAgreementLegacyAsync(
        SuspendOrReactivateOperatorAgreementRequest request,
        int companyId,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<OperatorLoanAgreementLegacyDto>.Failure("Empresa requerida.");

        var entity = await _dbContext.OperatorLoanAgreements
            .Include(a => a.PromissoryNotes.Where(n => !n.IsDeleted))
            .FirstOrDefaultAsync(a => a.Id == request.Id && a.CompanyId == companyId && !a.IsDeleted, ct);

        if (entity == null)
            return Result<OperatorLoanAgreementLegacyDto>.Failure("Convenio de operador no encontrado.");

        if (entity.SettlementId.HasValue && entity.SettlementId.Value > 0)
            return Result<OperatorLoanAgreementLegacyDto>.Failure("El complemento ya cuenta con una liquidación");

        var allowAuthorizedEdit = await AllowModifyAuthorizedAgreementAsync(companyId, ct);
        if (entity.IsAuthorized && !allowAuthorizedEdit)
        {
            return Result<OperatorLoanAgreementLegacyDto>.Failure(
                $"El convenio con el operador '{entity.OperatorName}' ya se encuentra autorizado, por lo cual no se permiten modificaciones.");
        }

        var actor = string.IsNullOrWhiteSpace(request.User) ? user : request.User.Trim();
        entity.SuspendCollection = request.Suspend;
        entity.Status = request.Suspend ? "SUSPENDIDO" : "ACTIVO";
        if (request.Suspend)
        {
            entity.SuspensionComment = request.Comment.Trim();
            entity.SuspendedBy = actor;
            entity.SuspendedAtUtc = DateTime.UtcNow;
        }
        else
        {
            entity.ReactivationComment = request.Comment.Trim();
            entity.ReactivatedBy = actor;
            entity.ReactivatedAtUtc = DateTime.UtcNow;
        }

        foreach (var note in entity.PromissoryNotes.Where(n => !n.IsDeleted && n.Status != "COBRADO"))
            note.Status = request.Suspend ? "SUSPENDIDO" : "PENDIENTE";

        entity.UpdatedBy = actor;
        entity.UpdatedAtUtc = DateTime.UtcNow;
        await _dbContext.SaveChangesAsync(ct);

        return Result<OperatorLoanAgreementLegacyDto>.Success(MapOperatorAgreement(entity, string.Empty));
    }

    public async Task<Result<OperatorLoanAgreementLegacyDto>> AuthorizeOperatorAgreementLegacyAsync(
        int id,
        int companyId,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<OperatorLoanAgreementLegacyDto>.Failure("Empresa requerida.");

        var entity = await _dbContext.OperatorLoanAgreements
            .Include(a => a.PromissoryNotes.Where(n => !n.IsDeleted))
            .FirstOrDefaultAsync(a => a.Id == id && a.CompanyId == companyId && !a.IsDeleted, ct);

        if (entity == null)
            return Result<OperatorLoanAgreementLegacyDto>.Failure("Convenio de operador no encontrado.");

        entity.IsAuthorized = true;
        entity.AuthorizedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        entity.AuthorizedAtUtc = DateTime.UtcNow;
        entity.Status = "AUTORIZADO";
        await _dbContext.SaveChangesAsync(ct);

        return Result<OperatorLoanAgreementLegacyDto>.Success(MapOperatorAgreement(entity, "Convenio autorizado"));
    }

    public async Task<Result<string>> DeleteOperatorLoanAgreementLegacyAsync(
        DeleteOperatorLoanAgreementLegacyRequest request,
        int companyId,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.");

        var entity = await _dbContext.OperatorLoanAgreements
            .Include(a => a.PromissoryNotes.Where(n => !n.IsDeleted))
            .FirstOrDefaultAsync(a => a.Id == request.Id && a.CompanyId == companyId && !a.IsDeleted, ct);

        if (entity == null)
            return Result<string>.Failure("Convenio de operador no encontrado.");

        if (entity.SettlementId.HasValue && entity.SettlementId.Value > 0)
            return Result<string>.Failure("El complemento ya cuenta con una liquidación");

        var actor = string.IsNullOrWhiteSpace(request.User) ? user : request.User.Trim();
        entity.IsDeleted = true;
        entity.Status = "ELIMINADO";
        entity.DeletionComment = request.Reason?.Trim();
        entity.DeletedBy = actor;
        entity.DeletedAtUtc = DateTime.UtcNow;

        foreach (var note in entity.PromissoryNotes.Where(n => !n.IsDeleted))
        {
            note.IsDeleted = true;
            note.Status = "ELIMINADO";
            note.DeletionComment = request.Reason?.Trim();
            note.DeletedBy = actor;
            note.DeletedAtUtc = DateTime.UtcNow;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success("El Registro fue eliminado exitosamente");
    }

    private async Task<string?> ValidateDepositLinkageAsync(
        int companyId,
        SaveOperatorLoanAgreementLegacyRequest request,
        CancellationToken ct)
    {
        if (!request.DepositReceiptId.HasValue || request.DepositReceiptId.Value <= 0)
            return null;

        var duplicateDeposit = await _dbContext.OperatorLoanAgreements
            .AsNoTracking()
            .AnyAsync(a => a.CompanyId == companyId && a.DepositReceiptId == request.DepositReceiptId && a.Id != request.Id && !a.IsDeleted, ct);

        if (request.DepositAlreadyInAgreement || duplicateDeposit)
            return "El Deposito ya se encuentra en un convenio";

        if (request.DepositAmount.HasValue && request.DepositAmount.Value != request.Importe)
            return "EL monto de deposito es diferente al importe del convenio";

        if (request.DepositOperatorId.HasValue && request.DepositOperatorId.Value != request.IdOperador)
            return "El Operador del deposito es diferente al del convenio";

        if (request.DepositHasSettledExpenses)
            return "Existen anticipos o gastos en deposito ya liquidados, no es posible relacionar";

        return null;
    }

    private async Task<bool> AllowModifyAuthorizedAgreementAsync(int companyId, CancellationToken ct)
    {
        var param = await _dbContext.CompanySystemConfigurationParameters
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.CompanyId == companyId && p.ParameterKey == ModifyAuthorizedOperatorAgreementParam && !p.IsDeleted, ct);

        if (param == null) return false;
        return string.Equals(param.ParameterValue, "true", StringComparison.OrdinalIgnoreCase)
            || param.ParameterValue == "1"
            || string.Equals(param.ParameterValue, "SI", StringComparison.OrdinalIgnoreCase);
    }
}
