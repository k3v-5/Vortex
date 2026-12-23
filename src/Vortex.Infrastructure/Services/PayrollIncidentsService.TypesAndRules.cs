using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class PayrollIncidentsService
{
    public async Task<Result<List<PayrollIncidentTypeDto>>> GetIncidentTypesAsync(int companyId, CancellationToken ct = default)
    {
        var list = await _context.PayrollIncidentTypes
            .Where(x => x.CompanyId == companyId)
            .OrderBy(x => x.Code)
            .Select(x => new PayrollIncidentTypeDto(
                x.Id, x.CompanyId, x.Code, x.Name, x.Category, x.AffectsSalary,
                x.AffectsSeventhDay, x.AffectsAguinaldo, x.RequiresJustificationProof,
                x.GeneratesReturnToDepot, x.Status, x.IsActive, x.Description
            ))
            .ToListAsync(ct);

        return Result<List<PayrollIncidentTypeDto>>.Success(list);
    }

    public async Task<Result<PayrollIncidentTypeDto>> GetIncidentTypeByIdAsync(int id, int companyId, CancellationToken ct = default)
    {
        var item = await _context.PayrollIncidentTypes
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId, ct);

        if (item == null)
            return Result<PayrollIncidentTypeDto>.Failure("Tipo de incidencia no encontrado.");

        return Result<PayrollIncidentTypeDto>.Success(new PayrollIncidentTypeDto(
            item.Id, item.CompanyId, item.Code, item.Name, item.Category, item.AffectsSalary,
            item.AffectsSeventhDay, item.AffectsAguinaldo, item.RequiresJustificationProof,
            item.GeneratesReturnToDepot, item.Status, item.IsActive, item.Description
        ));
    }

    public async Task<Result<PayrollIncidentTypeDto>> CreateIncidentTypeAsync(int companyId, CreatePayrollIncidentTypeRequest request, string user, CancellationToken ct = default)
    {
        if (await _context.PayrollIncidentTypes.AnyAsync(x => x.CompanyId == companyId && x.Code == request.Code, ct))
            return Result<PayrollIncidentTypeDto>.Failure($"Ya existe un tipo de incidencia con el código '{request.Code}'.");

        var entity = new PayrollIncidentTypeRecord
        {
            CompanyId = companyId,
            Code = request.Code.ToUpper().Trim(),
            Name = request.Name.Trim(),
            Category = request.Category,
            AffectsSalary = request.AffectsSalary,
            AffectsSeventhDay = request.AffectsSeventhDay,
            AffectsAguinaldo = request.AffectsAguinaldo,
            RequiresJustificationProof = request.RequiresJustificationProof,
            GeneratesReturnToDepot = request.GeneratesReturnToDepot,
            Description = request.Description,
            Status = "ACTIVE",
            IsActive = true,
            CreatedBy = user,
            CreatedAtUtc = DateTime.UtcNow
        };

        await _context.PayrollIncidentTypes.AddAsync(entity, ct);
        await _context.PayrollIncidentsAuditLogs.AddAsync(new PayrollIncidentsAuditLog
        {
            CompanyId = companyId,
            ActionType = "CREATE_INCIDENT_TYPE",
            EntityName = "PayrollIncidentTypeRecord",
            EntityId = 0,
            NewValuesJson = JsonSerializer.Serialize(entity),
            PerformedBy = user,
            AuditTimestampUtc = DateTime.UtcNow
        }, ct);

        await _context.SaveChangesAsync(ct);

        return Result<PayrollIncidentTypeDto>.Success(new PayrollIncidentTypeDto(
            entity.Id, entity.CompanyId, entity.Code, entity.Name, entity.Category,
            entity.AffectsSalary, entity.AffectsSeventhDay, entity.AffectsAguinaldo,
            entity.RequiresJustificationProof, entity.GeneratesReturnToDepot,
            entity.Status, entity.IsActive, entity.Description
        ));
    }

    public async Task<Result<PayrollIncidentTypeDto>> UpdateIncidentTypeAsync(int id, int companyId, UpdatePayrollIncidentTypeRequest request, string user, CancellationToken ct = default)
    {
        var entity = await _context.PayrollIncidentTypes
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId, ct);

        if (entity == null)
            return Result<PayrollIncidentTypeDto>.Failure("Tipo de incidencia no encontrado.");

        entity.Name = request.Name.Trim();
        entity.Category = request.Category;
        entity.AffectsSalary = request.AffectsSalary;
        entity.AffectsSeventhDay = request.AffectsSeventhDay;
        entity.AffectsAguinaldo = request.AffectsAguinaldo;
        entity.RequiresJustificationProof = request.RequiresJustificationProof;
        entity.GeneratesReturnToDepot = request.GeneratesReturnToDepot;
        entity.Status = request.Status;
        entity.IsActive = request.IsActive;
        entity.Description = request.Description;
        entity.UpdatedBy = user;
        entity.UpdatedAtUtc = DateTime.UtcNow;

        await _context.SaveChangesAsync(ct);

        return Result<PayrollIncidentTypeDto>.Success(new PayrollIncidentTypeDto(
            entity.Id, entity.CompanyId, entity.Code, entity.Name, entity.Category,
            entity.AffectsSalary, entity.AffectsSeventhDay, entity.AffectsAguinaldo,
            entity.RequiresJustificationProof, entity.GeneratesReturnToDepot,
            entity.Status, entity.IsActive, entity.Description
        ));
    }

    public async Task<Result<List<ClientOperationalIncidentTypeDto>>> GetClientIncidentTypesAsync(int companyId, CancellationToken ct = default)
    {
        var list = await _context.ClientOperationalIncidentTypes
            .Where(x => x.CompanyId == companyId)
            .OrderBy(x => x.Code)
            .Select(x => new ClientOperationalIncidentTypeDto(
                x.Id, x.CompanyId, x.Code, x.Description, x.ClientId, x.ClientName,
                x.OperationType, x.BillingImpact, x.Status
            ))
            .ToListAsync(ct);

        return Result<List<ClientOperationalIncidentTypeDto>>.Success(list);
    }

    public async Task<Result<ClientOperationalIncidentTypeDto>> CreateClientIncidentTypeAsync(int companyId, CreateClientOperationalIncidentTypeRequest request, string user, CancellationToken ct = default)
    {
        var entity = new ClientOperationalIncidentTypeRecord
        {
            CompanyId = companyId,
            Code = request.Code.ToUpper().Trim(),
            Description = request.Description.Trim(),
            ClientId = request.ClientId,
            ClientName = request.ClientName.Trim(),
            OperationType = request.OperationType.Trim(),
            BillingImpact = request.BillingImpact,
            Status = "ACTIVE",
            CreatedBy = user,
            CreatedAtUtc = DateTime.UtcNow
        };

        await _context.ClientOperationalIncidentTypes.AddAsync(entity, ct);
        await _context.SaveChangesAsync(ct);

        return Result<ClientOperationalIncidentTypeDto>.Success(new ClientOperationalIncidentTypeDto(
            entity.Id, entity.CompanyId, entity.Code, entity.Description, entity.ClientId,
            entity.ClientName, entity.OperationType, entity.BillingImpact, entity.Status
        ));
    }

    public async Task<Result<List<IncidentAuthorizationEmailRuleDto>>> GetAuthorizationEmailRulesAsync(int companyId, CancellationToken ct = default)
    {
        var list = await _context.IncidentAuthorizationEmailRules
            .Where(x => x.CompanyId == companyId)
            .OrderBy(x => x.PositionOrRole)
            .Select(x => new IncidentAuthorizationEmailRuleDto(
                x.Id, x.CompanyId, x.PositionOrRole, x.RecipientEmails,
                x.AutoCcInvolvedDepartment, x.AdditionalCcEmails,
                x.ApprovalThresholdHours, x.RequiresDirectorApproval, x.Status
            ))
            .ToListAsync(ct);

        return Result<List<IncidentAuthorizationEmailRuleDto>>.Success(list);
    }

    public async Task<Result<IncidentAuthorizationEmailRuleDto>> UpdateAuthorizationEmailRuleAsync(int companyId, UpsertIncidentAuthorizationEmailRuleRequest request, string user, CancellationToken ct = default)
    {
        var entity = await _context.IncidentAuthorizationEmailRules
            .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.PositionOrRole == request.PositionOrRole, ct);

        if (entity == null)
        {
            entity = new IncidentAuthorizationEmailRule
            {
                CompanyId = companyId,
                PositionOrRole = request.PositionOrRole.Trim(),
                RecipientEmails = request.RecipientEmails.Trim(),
                AutoCcInvolvedDepartment = request.AutoCcInvolvedDepartment,
                AdditionalCcEmails = request.AdditionalCcEmails?.Trim(),
                ApprovalThresholdHours = request.ApprovalThresholdHours,
                RequiresDirectorApproval = request.RequiresDirectorApproval,
                Status = "ACTIVE",
                CreatedBy = user,
                CreatedAtUtc = DateTime.UtcNow
            };
            await _context.IncidentAuthorizationEmailRules.AddAsync(entity, ct);
        }
        else
        {
            entity.RecipientEmails = request.RecipientEmails.Trim();
            entity.AutoCcInvolvedDepartment = request.AutoCcInvolvedDepartment;
            entity.AdditionalCcEmails = request.AdditionalCcEmails?.Trim();
            entity.ApprovalThresholdHours = request.ApprovalThresholdHours;
            entity.RequiresDirectorApproval = request.RequiresDirectorApproval;
            entity.UpdatedBy = user;
            entity.UpdatedAtUtc = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync(ct);

        return Result<IncidentAuthorizationEmailRuleDto>.Success(new IncidentAuthorizationEmailRuleDto(
            entity.Id, entity.CompanyId, entity.PositionOrRole, entity.RecipientEmails,
            entity.AutoCcInvolvedDepartment, entity.AdditionalCcEmails,
            entity.ApprovalThresholdHours, entity.RequiresDirectorApproval, entity.Status
        ));
    }

    public async Task<Result<List<AguinaldoIncidentImpactConfigDto>>> GetAguinaldoImpactConfigsAsync(int companyId, CancellationToken ct = default)
    {
        var list = await _context.AguinaldoIncidentImpactConfigs
            .Where(x => x.CompanyId == companyId)
            .OrderBy(x => x.IncidentTypeCode)
            .Select(x => new AguinaldoIncidentImpactConfigDto(
                x.Id, x.CompanyId, x.IncidentTypeId, x.IncidentTypeCode, x.IncidentTypeName,
                x.DeductsFromAguinaldoDays, x.DeductsFromPtuDays, x.MaxForgivableAbsencesPerYear,
                x.Status
            ))
            .ToListAsync(ct);

        return Result<List<AguinaldoIncidentImpactConfigDto>>.Success(list);
    }

    public async Task<Result<AguinaldoIncidentImpactConfigDto>> UpdateAguinaldoImpactConfigAsync(int companyId, UpsertAguinaldoIncidentImpactConfigRequest request, string user, CancellationToken ct = default)
    {
        var entity = await _context.AguinaldoIncidentImpactConfigs
            .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.IncidentTypeId == request.IncidentTypeId, ct);

        if (entity == null)
        {
            entity = new AguinaldoIncidentImpactConfig
            {
                CompanyId = companyId,
                IncidentTypeId = request.IncidentTypeId,
                IncidentTypeCode = request.IncidentTypeCode.Trim(),
                IncidentTypeName = request.IncidentTypeName.Trim(),
                DeductsFromAguinaldoDays = request.DeductsFromAguinaldoDays,
                DeductsFromPtuDays = request.DeductsFromPtuDays,
                MaxForgivableAbsencesPerYear = request.MaxForgivableAbsencesPerYear,
                Status = "ACTIVE",
                CreatedBy = user,
                CreatedAtUtc = DateTime.UtcNow
            };
            await _context.AguinaldoIncidentImpactConfigs.AddAsync(entity, ct);
        }
        else
        {
            entity.DeductsFromAguinaldoDays = request.DeductsFromAguinaldoDays;
            entity.DeductsFromPtuDays = request.DeductsFromPtuDays;
            entity.MaxForgivableAbsencesPerYear = request.MaxForgivableAbsencesPerYear;
            entity.UpdatedBy = user;
            entity.UpdatedAtUtc = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync(ct);

        return Result<AguinaldoIncidentImpactConfigDto>.Success(new AguinaldoIncidentImpactConfigDto(
            entity.Id, entity.CompanyId, entity.IncidentTypeId, entity.IncidentTypeCode,
            entity.IncidentTypeName, entity.DeductsFromAguinaldoDays, entity.DeductsFromPtuDays,
            entity.MaxForgivableAbsencesPerYear, entity.Status
        ));
    }
}
