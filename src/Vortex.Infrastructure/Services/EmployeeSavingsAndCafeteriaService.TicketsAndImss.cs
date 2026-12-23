using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Dtos;
using Vortex.Application.Services;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class EmployeeSavingsAndCafeteriaService
{
    public async Task<IEnumerable<CafeteriaMealTicketDto>> GetMealTicketsAsync(int? companyId = null, string? status = null, CancellationToken cancellationToken = default)
    {
        var targetCompanyId = ResolveCompanyId(companyId);
        var query = _context.CafeteriaMealTickets.AsNoTracking().Where(t => t.CompanyId == targetCompanyId);

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(t => t.Status == status);
        }

        var list = await query.OrderByDescending(t => t.IssueDateUtc).ToListAsync(cancellationToken);

        return list.Select(t => new CafeteriaMealTicketDto(
            t.Id,
            t.CompanyId,
            t.TicketFolio,
            t.TicketToken,
            t.QrSecurityToken,
            t.EmployeeId,
            t.EmployeeFullName,
            t.EmployeePosition,
            t.IsExternalGuest,
            t.ExternalGuestName,
            t.MenuItemId,
            t.MenuItemName,
            t.Quantity,
            t.UnitPrice,
            t.TotalCost,
            t.CompanySubsidyAmount,
            t.EmployeePayrollDeductionAmount,
            t.MeetsImssExemptionRule,
            t.Status,
            t.IssueDateUtc,
            t.ConsumedDateUtc,
            t.ConsumedConfirmedBy,
            t.DiningHallLocation
        ));
    }

    public async Task<CafeteriaMealTicketDto> IssueMealTicketAsync(IssueMealTicketRequest request, int? companyId = null, CancellationToken cancellationToken = default)
    {
        var validation = await _issueMealTicketValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            throw new ValidationException(validation.Errors);

        var targetCompanyId = ResolveCompanyId(companyId);
        var menuItem = await _context.CafeteriaMenuItems
            .FirstOrDefaultAsync(m => m.Id == request.MenuItemId && m.CompanyId == targetCompanyId, cancellationToken);
        if (menuItem == null)
            throw new KeyNotFoundException($"Menú de platillo #{request.MenuItemId} no encontrado.");

        var policy = SavingsAndCafeteriaPolicyFactory.GetPolicy(targetCompanyId);
        var pricing = policy.CalculateMealPricing(menuItem.BasePrice * request.Quantity, request.CurrentUmaDaily);

        string? empName = null;
        string? empPos = null;
        if (request.EmployeeId.HasValue && !request.IsExternalGuest)
        {
            var emp = await _context.Employees.AsNoTracking()
                .FirstOrDefaultAsync(e => e.Id == request.EmployeeId.Value && e.CompanyId == targetCompanyId, cancellationToken);
            if (emp != null)
            {
                empName = !string.IsNullOrEmpty(emp.FullName) ? emp.FullName : $"{emp.FirstName} {emp.LastName}".Trim();
                empPos = emp.JobTitle ?? "OPERADOR";
            }
        }

        var count = await _context.CafeteriaMealTickets.CountAsync(t => t.CompanyId == targetCompanyId, cancellationToken);
        var folio = $"TCK-{DateTime.UtcNow.Year}-{count + 1:D6}";
        var token = Guid.NewGuid().ToString("N")[..12].ToUpperInvariant();
        var qrSecurity = policy.SignTransaction($"{folio}|{token}|{menuItem.Id}|{pricing.EmployeeChargeAmount}", "QR_COMEDOR_SECRET");

        var ticket = new CafeteriaMealTicket
        {
            CompanyId = targetCompanyId,
            TicketFolio = folio,
            TicketToken = token,
            QrSecurityToken = qrSecurity,
            EmployeeId = request.EmployeeId,
            EmployeeFullName = request.IsExternalGuest ? request.ExternalGuestName : empName,
            EmployeePosition = empPos,
            IsExternalGuest = request.IsExternalGuest,
            ExternalGuestName = request.ExternalGuestName,
            ExternalAuthorizedBy = request.ExternalAuthorizedBy,
            MenuItemId = menuItem.Id,
            MenuItemName = menuItem.Name,
            Quantity = request.Quantity,
            UnitPrice = menuItem.BasePrice,
            TotalCost = pricing.MenuItemBasePrice,
            CompanySubsidyAmount = pricing.EmployerSubsidyAmount,
            EmployeePayrollDeductionAmount = pricing.EmployeeChargeAmount,
            MeetsImssExemptionRule = pricing.IsExemptFromSbcIntegration,
            Status = "EMITIDO",
            IssueDateUtc = DateTime.UtcNow,
            DiningHallLocation = request.DiningHallLocation ?? "COMEDOR_PATIO_CENTRAL",
            Notes = pricing.ComplianceNotes
        };

        _context.CafeteriaMealTickets.Add(ticket);
        await LogAuditAsync(targetCompanyId, "CafeteriaMealTicket", ticket.Id, "ISSUE_TICKET", null, ticket, policy, cancellationToken);

        await _context.SaveChangesAsync(cancellationToken);

        return new CafeteriaMealTicketDto(
            ticket.Id,
            ticket.CompanyId,
            ticket.TicketFolio,
            ticket.TicketToken,
            ticket.QrSecurityToken,
            ticket.EmployeeId,
            ticket.EmployeeFullName,
            ticket.EmployeePosition,
            ticket.IsExternalGuest,
            ticket.ExternalGuestName,
            ticket.MenuItemId,
            ticket.MenuItemName,
            ticket.Quantity,
            ticket.UnitPrice,
            ticket.TotalCost,
            ticket.CompanySubsidyAmount,
            ticket.EmployeePayrollDeductionAmount,
            ticket.MeetsImssExemptionRule,
            ticket.Status,
            ticket.IssueDateUtc,
            null,
            null,
            ticket.DiningHallLocation
        );
    }

    public async Task<CafeteriaMealTicketDto> ConfirmMealTicketConsumptionAsync(ConfirmMealTicketConsumptionRequest request, int? companyId = null, CancellationToken cancellationToken = default)
    {
        var targetCompanyId = ResolveCompanyId(companyId);
        var tokenParam = request.TicketTokenOrQr.Trim().ToUpperInvariant();

        var ticket = await _context.CafeteriaMealTickets
            .FirstOrDefaultAsync(t => (t.TicketToken == tokenParam || t.QrSecurityToken == tokenParam || t.TicketFolio == tokenParam) && t.CompanyId == targetCompanyId, cancellationToken);
        if (ticket == null)
            throw new KeyNotFoundException($"Ticket de comedor '{tokenParam}' no encontrado o inválido.");

        if (ticket.Status == "CONFIRMADO_CONSUMIDO")
            throw new InvalidOperationException($"El ticket {ticket.TicketFolio} ya fue consumido el {ticket.ConsumedDateUtc:yyyy-MM-dd HH:mm} por {ticket.ConsumedConfirmedBy}.");

        ticket.Status = "CONFIRMADO_CONSUMIDO";
        ticket.ConsumedDateUtc = DateTime.UtcNow;
        ticket.ConsumedConfirmedBy = request.ConfirmedBy;
        ticket.DiningHallLocation = request.DiningHallLocation;
        ticket.UpdatedAtUtc = DateTime.UtcNow;

        var policy = SavingsAndCafeteriaPolicyFactory.GetPolicy(targetCompanyId);
        await LogAuditAsync(targetCompanyId, "CafeteriaMealTicket", ticket.Id, "CONFIRM_CONSUMPTION", null, ticket, policy, cancellationToken);

        await _context.SaveChangesAsync(cancellationToken);

        return new CafeteriaMealTicketDto(
            ticket.Id,
            ticket.CompanyId,
            ticket.TicketFolio,
            ticket.TicketToken,
            ticket.QrSecurityToken,
            ticket.EmployeeId,
            ticket.EmployeeFullName,
            ticket.EmployeePosition,
            ticket.IsExternalGuest,
            ticket.ExternalGuestName,
            ticket.MenuItemId,
            ticket.MenuItemName,
            ticket.Quantity,
            ticket.UnitPrice,
            ticket.TotalCost,
            ticket.CompanySubsidyAmount,
            ticket.EmployeePayrollDeductionAmount,
            ticket.MeetsImssExemptionRule,
            ticket.Status,
            ticket.IssueDateUtc,
            ticket.ConsumedDateUtc,
            ticket.ConsumedConfirmedBy,
            ticket.DiningHallLocation
        );
    }

    public async Task<IEnumerable<OperatorAnnualSocialSecurityDeductionDto>> GetOperatorAnnualDeductionsAsync(int fiscalYear, int? companyId = null, CancellationToken cancellationToken = default)
    {
        var targetCompanyId = ResolveCompanyId(companyId);
        var list = await _context.AnnualSocialSecurityOperatorDeductions.AsNoTracking()
            .Where(d => d.FiscalYear == fiscalYear && d.CompanyId == targetCompanyId)
            .OrderBy(d => d.EmployeeFullName)
            .ToListAsync(cancellationToken);

        return list.Select(d => new OperatorAnnualSocialSecurityDeductionDto(
            d.Id,
            d.CompanyId,
            d.FiscalYear,
            d.EmployeeId,
            d.EmployeeNumber,
            d.EmployeeFullName,
            d.SocialSecurityNumber,
            d.JobPosition,
            d.DailyBaseWage,
            d.DailyIntegratedWageSbc,
            d.TotalDaysWorked,
            d.AnnualGrossWage,
            d.TotalImssWorkerDeduction,
            d.TotalImssEmployerQuota,
            d.TotalInfonavitRetention,
            d.TotalInfonavitEmployerContribution,
            d.TotalRetirementSavingsSar,
            d.TotalSavingsDeductionsWorker,
            d.TotalSavingsContributionsEmployer,
            d.TotalCafeteriaDeductionsWorker,
            d.TotalCafeteriaSubsidiesEmployer,
            d.TotalNetPrevisionSocialBenefit,
            d.ConciliationStatus,
            d.AuditNotes
        ));
    }

    public async Task<OperatorAnnualSocialSecurityDeductionDto> CalculateOperatorAnnualDeductionAsync(CalculateOperatorAnnualDeductionRequest request, int? companyId = null, CancellationToken cancellationToken = default)
    {
        var validation = await _calculateDeductionValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            throw new ValidationException(validation.Errors);

        var targetCompanyId = ResolveCompanyId(companyId);
        var emp = await _context.Employees.AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == request.EmployeeId && e.CompanyId == targetCompanyId, cancellationToken);
        if (emp == null)
            throw new KeyNotFoundException($"Empleado #{request.EmployeeId} no encontrado.");

        var days = request.TotalDaysWorked > 0 ? request.TotalDaysWorked : 365m;
        var annualGrossWage = request.DailyBaseWage * days;

        var imssWorker = request.DailyIntegratedWageSbc * days * 0.02725m;

        var imssEmployer = request.DailyIntegratedWageSbc * days * 0.205m;

        var infonavitRetention = annualGrossWage * 0.05m;

        var infonavitEmployer = request.DailyIntegratedWageSbc * days * 0.05m;

        var sar = request.DailyIntegratedWageSbc * days * 0.02m;

        var savingsWorker = request.AccumulatedSavingsWorker;
        var savingsEmployer = savingsWorker * 0.5m; 
        var cafeteriaWorker = request.AccumulatedCafeteriaWorker;
        var cafeteriaEmployer = cafeteriaWorker * 1.5m; 
        var netPrevisionBenefit = (savingsWorker + savingsEmployer + cafeteriaEmployer) - (imssWorker + cafeteriaWorker);

        var deduction = await _context.AnnualSocialSecurityOperatorDeductions
            .FirstOrDefaultAsync(d => d.FiscalYear == request.FiscalYear && d.EmployeeId == request.EmployeeId && d.CompanyId == targetCompanyId, cancellationToken);

        if (deduction == null)
        {
            deduction = new AnnualSocialSecurityOperatorDeduction
            {
                CompanyId = targetCompanyId,
                FiscalYear = request.FiscalYear,
                EmployeeId = emp.Id,
                EmployeeNumber = emp.EmployeeNumber,
                EmployeeFullName = !string.IsNullOrEmpty(emp.FullName) ? emp.FullName : $"{emp.FirstName} {emp.LastName}".Trim(),
                SocialSecurityNumber = emp.SocialSecurity?.Nss ?? emp.Curp ?? "N/A",
                JobPosition = emp.JobTitle ?? "OPERADOR",
                DailyBaseWage = request.DailyBaseWage,
                DailyIntegratedWageSbc = request.DailyIntegratedWageSbc,
                TotalDaysWorked = days,
                AnnualGrossWage = Math.Round(annualGrossWage, 2),
                TotalImssWorkerDeduction = Math.Round(imssWorker, 2),
                TotalImssEmployerQuota = Math.Round(imssEmployer, 2),
                TotalInfonavitRetention = Math.Round(infonavitRetention, 2),
                TotalInfonavitEmployerContribution = Math.Round(infonavitEmployer, 2),
                TotalRetirementSavingsSar = Math.Round(sar, 2),
                TotalSavingsDeductionsWorker = Math.Round(savingsWorker, 2),
                TotalSavingsContributionsEmployer = Math.Round(savingsEmployer, 2),
                TotalCafeteriaDeductionsWorker = Math.Round(cafeteriaWorker, 2),
                TotalCafeteriaSubsidiesEmployer = Math.Round(cafeteriaEmployer, 2),
                TotalNetPrevisionSocialBenefit = Math.Round(netPrevisionBenefit, 2),
                ConciliationStatus = "CONCILIADO",
                AuditNotes = "Conciliación anual calculada conforme a LSS Art. 27 y LISR Art. 27"
            };

            _context.AnnualSocialSecurityOperatorDeductions.Add(deduction);
        }
        else
        {
            deduction.DailyBaseWage = request.DailyBaseWage;
            deduction.DailyIntegratedWageSbc = request.DailyIntegratedWageSbc;
            deduction.TotalDaysWorked = days;
            deduction.AnnualGrossWage = Math.Round(annualGrossWage, 2);
            deduction.TotalImssWorkerDeduction = Math.Round(imssWorker, 2);
            deduction.TotalImssEmployerQuota = Math.Round(imssEmployer, 2);
            deduction.TotalInfonavitRetention = Math.Round(infonavitRetention, 2);
            deduction.TotalInfonavitEmployerContribution = Math.Round(infonavitEmployer, 2);
            deduction.TotalRetirementSavingsSar = Math.Round(sar, 2);
            deduction.TotalSavingsDeductionsWorker = Math.Round(savingsWorker, 2);
            deduction.TotalSavingsContributionsEmployer = Math.Round(savingsEmployer, 2);
            deduction.TotalCafeteriaDeductionsWorker = Math.Round(cafeteriaWorker, 2);
            deduction.TotalCafeteriaSubsidiesEmployer = Math.Round(cafeteriaEmployer, 2);
            deduction.TotalNetPrevisionSocialBenefit = Math.Round(netPrevisionBenefit, 2);
            deduction.ConciliationStatus = "CONCILIADO";
            deduction.UpdatedAtUtc = DateTime.UtcNow;
        }

        var policy = SavingsAndCafeteriaPolicyFactory.GetPolicy(targetCompanyId);
        await LogAuditAsync(targetCompanyId, "AnnualSocialSecurityOperatorDeduction", deduction.Id, "CALCULATE_ANNUAL_DEDUCTION", null, deduction, policy, cancellationToken);

        await _context.SaveChangesAsync(cancellationToken);

        return new OperatorAnnualSocialSecurityDeductionDto(
            deduction.Id,
            deduction.CompanyId,
            deduction.FiscalYear,
            deduction.EmployeeId,
            deduction.EmployeeNumber,
            deduction.EmployeeFullName,
            deduction.SocialSecurityNumber,
            deduction.JobPosition,
            deduction.DailyBaseWage,
            deduction.DailyIntegratedWageSbc,
            deduction.TotalDaysWorked,
            deduction.AnnualGrossWage,
            deduction.TotalImssWorkerDeduction,
            deduction.TotalImssEmployerQuota,
            deduction.TotalInfonavitRetention,
            deduction.TotalInfonavitEmployerContribution,
            deduction.TotalRetirementSavingsSar,
            deduction.TotalSavingsDeductionsWorker,
            deduction.TotalSavingsContributionsEmployer,
            deduction.TotalCafeteriaDeductionsWorker,
            deduction.TotalCafeteriaSubsidiesEmployer,
            deduction.TotalNetPrevisionSocialBenefit,
            deduction.ConciliationStatus,
            deduction.AuditNotes
        );
    }

    private async Task LogAuditAsync(int companyId, string entityType, int entityId, string action, object? prevState, object? newState, ISavingsAndCafeteriaPolicy policy, CancellationToken cancellationToken)
    {
        var prevJson = prevState != null ? JsonSerializer.Serialize(prevState) : null;
        var newJson = newState != null ? JsonSerializer.Serialize(newState) : null;
        var signaturePayload = $"{companyId}|{entityType}|{entityId}|{action}|{DateTime.UtcNow:O}";
        var hmac = policy.SignTransaction(signaturePayload, "SOX_SAVINGS_AUDIT_SECRET_2026");

        var audit = new SavingsAndCafeteriaAuditLog
        {
            CompanyId = companyId,
            ModuleName = "EMPLOYEE_SAVINGS_AND_CAFETERIA",
            EntityType = entityType,
            EntityId = entityId,
            Action = action,
            PreviousStateJson = prevJson,
            NewStateJson = newJson,
            PerformedBy = _tenantContext.CurrentUser ?? "SYSTEM",
            PerformedAtUtc = DateTime.UtcNow,
            HmacSignature = hmac
        };

        _context.SavingsAndCafeteriaAuditLogs.Add(audit);
    }
}
