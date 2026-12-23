using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using FluentValidation;
using Vortex.Application.Features.Distribution.Dtos;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class DealerNetworkAndPricingService
{
    public async Task<List<CommercialAgreementPricingDto>> GetAgreementPricingsAsync(int companyId, CancellationToken ct = default)
    {
        var list = await _dbContext.CommercialAgreementPricings
            .Where(a => (companyId == 0 || a.CompanyId == companyId) && !a.IsDeleted)
            .OrderByDescending(a => a.Id)
            .ToListAsync(ct);

        return list.Select(a => new CommercialAgreementPricingDto(
            a.Id,
            a.CompanyId,
            a.AgreementFolio,
            a.ClientBeneficiaryId,
            a.ClientName,
            a.RouteDescription,
            a.PricingScheme,
            a.AgreedBaseRateMxn,
            a.HasB1Bonus,
            a.B1BonusPercentage,
            a.AuthorizedOverheadExpensesMxn,
            a.ValidFromUtc,
            a.ValidUntilUtc,
            a.IsActive,
            a.TermsSummary
        )).ToList();
    }

    public async Task<CommercialAgreementPricingDto> CreateAgreementPricingAsync(int companyId, CreateCommercialAgreementPricingRequest request, CancellationToken ct = default)
    {
        await _agreementValidator.ValidateAndThrowAsync(request, ct);

        var policy = _policyProvider.GetPolicy<IDealerNetworkAndPricingPolicy>(companyId);

        if (request.HasB1Bonus && request.B1BonusPercentage > policy.GetMaxPermissibleB1BonusPercentage())
        {
            throw new InvalidOperationException($"El porcentaje de bonificación B1 ({request.B1BonusPercentage}%) supera el máximo permitido de {policy.GetMaxPermissibleB1BonusPercentage()}%.");
        }

        var agreement = new CommercialAgreementPricing
        {
            CompanyId = companyId,
            AgreementFolio = request.AgreementFolio.Trim().ToUpperInvariant(),
            ClientBeneficiaryId = request.ClientBeneficiaryId,
            ClientName = request.ClientName.Trim(),
            RouteDescription = request.RouteDescription.Trim(),
            PricingScheme = request.PricingScheme.Trim().ToUpperInvariant(),
            AgreedBaseRateMxn = request.AgreedBaseRateMxn,
            HasB1Bonus = request.HasB1Bonus,
            B1BonusPercentage = request.B1BonusPercentage,
            AuthorizedOverheadExpensesMxn = request.AuthorizedOverheadExpensesMxn,
            ValidFromUtc = DateTime.UtcNow,
            ValidUntilUtc = DateTime.UtcNow.AddYears(1),
            IsActive = true,
            TermsSummary = request.TermsSummary.Trim(),
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "COMMERCIAL_DIRECTOR"
        };

        _dbContext.CommercialAgreementPricings.Add(agreement);
        await _dbContext.SaveChangesAsync(ct);

        return new CommercialAgreementPricingDto(
            agreement.Id,
            agreement.CompanyId,
            agreement.AgreementFolio,
            agreement.ClientBeneficiaryId,
            agreement.ClientName,
            agreement.RouteDescription,
            agreement.PricingScheme,
            agreement.AgreedBaseRateMxn,
            agreement.HasB1Bonus,
            agreement.B1BonusPercentage,
            agreement.AuthorizedOverheadExpensesMxn,
            agreement.ValidFromUtc,
            agreement.ValidUntilUtc,
            agreement.IsActive,
            agreement.TermsSummary
        );
    }

    public async Task<List<DirectPaymentAgreementDto>> GetDirectPaymentAgreementsAsync(int companyId, CancellationToken ct = default)
    {
        var list = await _dbContext.DirectPaymentAgreements
            .Where(d => (companyId == 0 || d.CompanyId == companyId) && !d.IsDeleted)
            .OrderByDescending(d => d.Id)
            .ToListAsync(ct);

        return list.Select(d => new DirectPaymentAgreementDto(
            d.Id,
            d.CompanyId,
            d.AgreementFolio,
            d.ClientBeneficiaryId,
            d.ClientName,
            d.PayorEntityName,
            d.PayorRfc,
            d.PaymentTermsDays,
            d.AuthorizedCreditLimitMxn,
            d.IsDirectSettlementEnabled,
            d.IsActive,
            d.Notes
        )).ToList();
    }

    public async Task<DirectPaymentAgreementDto> CreateDirectPaymentAgreementAsync(int companyId, CreateDirectPaymentAgreementRequest request, CancellationToken ct = default)
    {
        await _directPaymentValidator.ValidateAndThrowAsync(request, ct);

        var policy = _policyProvider.GetPolicy<IDealerNetworkAndPricingPolicy>(companyId);

        if (!policy.CanDirectSettleWithoutDeposit(request.AuthorizedCreditLimitMxn))
        {
            throw new InvalidOperationException($"El límite de crédito solicitado (${request.AuthorizedCreditLimitMxn} MXN) requiere depósito en garantía según la política activa.");
        }

        var directPayment = new DirectPaymentAgreement
        {
            CompanyId = companyId,
            AgreementFolio = request.AgreementFolio.Trim().ToUpperInvariant(),
            ClientBeneficiaryId = request.ClientBeneficiaryId,
            ClientName = request.ClientName.Trim(),
            PayorEntityName = request.PayorEntityName.Trim(),
            PayorRfc = request.PayorRfc.Trim().ToUpperInvariant(),
            PaymentTermsDays = request.PaymentTermsDays > 0 ? request.PaymentTermsDays : 30,
            AuthorizedCreditLimitMxn = request.AuthorizedCreditLimitMxn,
            IsDirectSettlementEnabled = true,
            IsActive = true,
            Notes = request.Notes.Trim(),
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "CREDIT_MANAGER"
        };

        _dbContext.DirectPaymentAgreements.Add(directPayment);
        await _dbContext.SaveChangesAsync(ct);

        return new DirectPaymentAgreementDto(
            directPayment.Id,
            directPayment.CompanyId,
            directPayment.AgreementFolio,
            directPayment.ClientBeneficiaryId,
            directPayment.ClientName,
            directPayment.PayorEntityName,
            directPayment.PayorRfc,
            directPayment.PaymentTermsDays,
            directPayment.AuthorizedCreditLimitMxn,
            directPayment.IsDirectSettlementEnabled,
            directPayment.IsActive,
            directPayment.Notes
        );
    }

    public async Task<List<LogisticsProjectDto>> GetLogisticsProjectsAsync(int companyId, CancellationToken ct = default)
    {
        var list = await _dbContext.LogisticsProjects
            .Where(p => (companyId == 0 || p.CompanyId == companyId) && !p.IsDeleted)
            .OrderByDescending(p => p.Id)
            .ToListAsync(ct);

        return list.Select(p => new LogisticsProjectDto(
            p.Id,
            p.CompanyId,
            p.ProjectCode,
            p.Name,
            p.ClientBeneficiaryId,
            p.ClientName,
            p.StartDateUtc,
            p.TargetCompletionDateUtc,
            p.AllocatedBudgetMxn,
            p.ProjectStatus,
            p.ProjectManagerName,
            p.Description
        )).ToList();
    }

    public async Task<LogisticsProjectDto> CreateLogisticsProjectAsync(int companyId, CreateLogisticsProjectRequest request, CancellationToken ct = default)
    {
        await _projectValidator.ValidateAndThrowAsync(request, ct);

        var project = new LogisticsProject
        {
            CompanyId = companyId,
            ProjectCode = request.ProjectCode.Trim().ToUpperInvariant(),
            Name = request.Name.Trim(),
            ClientBeneficiaryId = request.ClientBeneficiaryId,
            ClientName = request.ClientName.Trim(),
            StartDateUtc = request.StartDateUtc,
            TargetCompletionDateUtc = request.TargetCompletionDateUtc,
            AllocatedBudgetMxn = request.AllocatedBudgetMxn,
            ProjectStatus = "ACTIVO",
            ProjectManagerName = request.ProjectManagerName.Trim(),
            Description = request.Description.Trim(),
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "PROJECT_OFFICE"
        };

        _dbContext.LogisticsProjects.Add(project);
        await _dbContext.SaveChangesAsync(ct);

        return new LogisticsProjectDto(
            project.Id,
            project.CompanyId,
            project.ProjectCode,
            project.Name,
            project.ClientBeneficiaryId,
            project.ClientName,
            project.StartDateUtc,
            project.TargetCompletionDateUtc,
            project.AllocatedBudgetMxn,
            project.ProjectStatus,
            project.ProjectManagerName,
            project.Description
        );
    }

    public async Task<List<DistributionPlacementOrderDto>> GetPlacementOrdersAsync(int companyId, CancellationToken ct = default)
    {
        var list = await _dbContext.DistributionPlacementOrders
            .Where(p => (companyId == 0 || p.CompanyId == companyId) && !p.IsDeleted)
            .OrderByDescending(p => p.Id)
            .ToListAsync(ct);

        return list.Select(p => new DistributionPlacementOrderDto(
            p.Id,
            p.CompanyId,
            p.PlacementFolio,
            p.DealerId,
            p.OrderId,
            p.OrderFolio,
            p.VehicleId,
            p.VehiclePlate,
            p.PlacedDateUtc,
            p.PlacementStatus,
            p.AssignedDispatcher,
            p.Notes
        )).ToList();
    }

    public async Task<DistributionPlacementOrderDto> CreatePlacementOrderAsync(int companyId, CreateDistributionPlacementOrderRequest request, CancellationToken ct = default)
    {
        await _placementValidator.ValidateAndThrowAsync(request, ct);

        var count = await _dbContext.DistributionPlacementOrders
            .CountAsync(p => p.CompanyId == companyId, ct);

        var placement = new DistributionPlacementOrder
        {
            CompanyId = companyId,
            PlacementFolio = $"PLC-{DateTime.UtcNow.Year}-{count + 1:D5}",
            DealerId = request.DealerId,
            OrderId = request.OrderId,
            OrderFolio = request.OrderFolio.Trim().ToUpperInvariant(),
            VehicleId = request.VehicleId,
            VehiclePlate = request.VehiclePlate.Trim().ToUpperInvariant(),
            PlacedDateUtc = DateTime.UtcNow,
            PlacementStatus = "COLOCADO",
            AssignedDispatcher = request.AssignedDispatcher.Trim(),
            Notes = request.Notes.Trim(),
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "DISPATCHER"
        };

        _dbContext.DistributionPlacementOrders.Add(placement);
        await _dbContext.SaveChangesAsync(ct);

        return new DistributionPlacementOrderDto(
            placement.Id,
            placement.CompanyId,
            placement.PlacementFolio,
            placement.DealerId,
            placement.OrderId,
            placement.OrderFolio,
            placement.VehicleId,
            placement.VehiclePlate,
            placement.PlacedDateUtc,
            placement.PlacementStatus,
            placement.AssignedDispatcher,
            placement.Notes
        );
    }
}
