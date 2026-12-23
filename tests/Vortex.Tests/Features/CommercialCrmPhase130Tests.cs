using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.CommercialCrm.Dtos;
using Vortex.Application.Features.CommercialCrm.Validators;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Application.Tenancy;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;

using Vortex.Infrastructure.Data.Seeders.ServiceCatalogs;

namespace Vortex.Tests.Features;

public class CommercialCrmPhase130Tests
{
    private VortexDbContext CreateInMemoryDbContext(string dbName)
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;

        var db = new VortexDbContext(options);
        CommercialCrmCatalogSeeder.SeedAsync(db, 1).GetAwaiter().GetResult();
        CommercialCrmCatalogSeeder.SeedAsync(db, 2).GetAwaiter().GetResult();
        return db;
    }

    [Fact]
    public void CommercialCrmPolicies_ShouldDifferentiateBetweenTcuAndSpecializedStrict()
    {

        var tcuPolicy = new CommercialCrmDefaultPolicy();
        var rloPolicy = new CommercialCrmStrictPolicy();

        decimal tcuMargin = tcuPolicy.CalculateMinimumAcceptableMargin(500m, false, false, false);
        tcuMargin.Should().Be(15.0m);
        tcuPolicy.DefaultPaymentTermsDays.Should().Be(30);
        tcuPolicy.RequiresExecutivePricingApproval(200000m, 14.0m).Should().BeFalse();
        tcuPolicy.RequiresExecutivePricingApproval(300000m, 14.0m).Should().BeTrue(); 

        decimal rloMargin = rloPolicy.CalculateMinimumAcceptableMargin(500m, true, true, true);
        rloMargin.Should().Be(33.5m); 
        rloPolicy.DefaultPaymentTermsDays.Should().Be(15);
        rloPolicy.RequiresExecutivePricingApproval(80000m, 19.0m).Should().BeFalse();
        rloPolicy.RequiresExecutivePricingApproval(120000m, 19.0m).Should().BeTrue(); 
    }

    [Fact]
    public void CommercialCrmPolicies_CofeprisValidation_ShouldEnforceStrictSanitaryNumber()
    {

        var tcuPolicy = new CommercialCrmDefaultPolicy();
        var rloPolicy = new CommercialCrmStrictPolicy();

        tcuPolicy.ValidateCofeprisCompliance("Farmacéutico", "COF123").Should().BeTrue();
        tcuPolicy.ValidateCofeprisCompliance("Farmacéutico", "123").Should().BeFalse();

        rloPolicy.ValidateCofeprisCompliance("Farmacéutico", "COF1234").Should().BeFalse(); 
        rloPolicy.ValidateCofeprisCompliance("Farmacéutico", "COFEPRIS-2026-99").Should().BeTrue();
    }

    [Fact]
    public async Task CommercialCrmService_GetDashboardKpis_ShouldSeedAndReturnMetrics()
    {

        var db = CreateInMemoryDbContext("Crm_Kpis_Db");
        var policyProvider = new Mock<ITenantPolicyProvider>();
        policyProvider.Setup(p => p.GetPolicy<ICommercialCrmPolicy>(It.IsAny<int>()))
            .Returns(new CommercialCrmDefaultPolicy());

        var service = new CommercialCrmService(db, policyProvider.Object, NullLogger<CommercialCrmService>.Instance);

        var result = await service.GetDashboardKpisAsync(1);

        result.IsSuccess.Should().BeTrue();
        result.Value.TotalActiveAccounts.Should().BeGreaterThan(0);
        result.Value.ActiveSalesAgreementsCount.Should().BeGreaterThan(0);
        result.Value.PipelineQuotationVolumeMxn.Should().BeGreaterThan(0m);
    }

    [Fact]
    public async Task CommercialCrmService_SimulateFreightPricing_ShouldCalculateCostsAndMargins()
    {

        var db = CreateInMemoryDbContext("Crm_Simulate_Db");
        var policyProvider = new Mock<ITenantPolicyProvider>();
        policyProvider.Setup(p => p.GetPolicy<ICommercialCrmPolicy>(1))
            .Returns(new CommercialCrmDefaultPolicy());

        var service = new CommercialCrmService(db, policyProvider.Object, NullLogger<CommercialCrmService>.Instance);

        var request = new SimulateFreightPricingRequest(
            DistanceKm: 650m,
            VehicleConfiguration: "T3-S2",
            IsHazMat: false,
            IsRefrigerated: false,
            RequiresCofepris: false,
            TargetMarginPercentage: 20m
        );

        var result = await service.CalculateFreightPricingAsync(1, request);

        result.IsSuccess.Should().BeTrue();
        result.Value.RecommendedFreightCharge.Should().BeGreaterThan(15000m);
        result.Value.EstimatedDieselCost.Should().BeGreaterThan(0m);
        result.Value.EstimatedTollsCost.Should().BeGreaterThan(0m);
        result.Value.ProjectedMarginAmount.Should().BeGreaterThan(0m);
        result.Value.TotalMxn.Should().Be(result.Value.Subtotal + result.Value.VatTax - result.Value.VatRetention);
    }

    [Fact]
    public async Task CommercialCrmService_CreateAndAuthorizeQuotation_ShouldGenerateTokenAndApprove()
    {

        var db = CreateInMemoryDbContext("Crm_Quotation_Db");
        var policyProvider = new Mock<ITenantPolicyProvider>();
        policyProvider.Setup(p => p.GetPolicy<ICommercialCrmPolicy>(1))
            .Returns(new CommercialCrmDefaultPolicy());

        var service = new CommercialCrmService(db, policyProvider.Object, NullLogger<CommercialCrmService>.Instance);
        await service.GetDashboardKpisAsync(1); 

        var accounts = await service.GetCompanyAccountsPagedAsync(1, 1, 10, null, null);
        int accountId = accounts.Items[0].Id;

        var request = new CreateFreightQuotationRequest(
            CrmCompanyAccountId: accountId,
            ExecutiveId: 1,
            OriginCity: "Guadalajara, Jal.",
            DestinationCity: "Nuevo Laredo, Tamps.",
            DistanceKm: 980m,
            VehicleConfiguration: "T3-S2",
            IsHazMat: true,
            IsRefrigerated: false,
            RequiresCofepris: false,
            BaseFreightCharge: 42000m,
            EstimatedDieselCost: 17500m,
            EstimatedTollsCost: 5200m,
            SpecialChargesAmount: 2500m,
            MarginPercentage: 21m,
            LegalTermsConditions: "Sujeto a confirmación de flete de retorno.",
            Items: new List<CreateQuotationItemRequest>
            {
                new("FLETE-LINEAL", "Flete carretero Guadalajara - Laredo", 1m, "VIAJE", 42000m, true),
                new("MANIOBRA-CRUCE", "Servicio de cruce internacional B1", 1m, "SERVICIO", 2500m, true)
            }
        );

        var createdResult = await service.CreateQuotationAsync(1, request, "TEST_USER");

        createdResult.IsSuccess.Should().BeTrue();
        createdResult.Value.FolioNumber.Should().StartWith("COT-");
        createdResult.Value.AuditTokenHash.Should().NotBeNullOrEmpty();
        createdResult.Value.Items.Should().HaveCount(2);

        var authResult = await service.AuthorizeQuotationAsync(1, new AuthorizeQuotationRequest(
            QuotationId: createdResult.Value.Id,
            AuthorizedBy: "DIRECTOR_PRICING",
            Comments: "Tarifa aprobada para flete consolidado."
        ));

        authResult.IsSuccess.Should().BeTrue();
        authResult.Value.QuotationStatus.Should().Be("PRICING_APPROVED");
        authResult.Value.AuthorizedBy.Should().Be("DIRECTOR_PRICING");
    }

    [Fact]
    public async Task CommercialCrmService_CreateSalesAgreement_CofeprisEnforcement_ShouldValidatePolicy()
    {

        var db = CreateInMemoryDbContext("Crm_Agreement_Db");
        var policyProvider = new Mock<ITenantPolicyProvider>();
        policyProvider.Setup(p => p.GetPolicy<ICommercialCrmPolicy>(2))
            .Returns(new CommercialCrmStrictPolicy());

        var service = new CommercialCrmService(db, policyProvider.Object, NullLogger<CommercialCrmService>.Instance);
        await service.GetDashboardKpisAsync(2);

        var accounts = await service.GetCompanyAccountsPagedAsync(2, 1, 10, null, null);
        int accountId = accounts.Items[0].Id;

        var invalidReq = new CreateSalesAgreementRequest(
            CrmCompanyAccountId: accountId,
            AgreementTitle: "Convenio Vacunas y Medicamentos Cadena Frío",
            ValidFrom: DateTime.UtcNow.Date,
            ValidTo: DateTime.UtcNow.Date.AddYears(1),
            AgreedFreightRate: 35000m,
            RateType: "PER_TRIP",
            RequiresCofeprisValidation: true,
            CofeprisSector: "Farmacéutico",
            SanitaryRegistrationNumber: "12345" 
        );

        var failResult = await service.CreateSalesAgreementAsync(2, invalidReq, "TEST_USER");
        failResult.IsSuccess.Should().BeFalse();
        failResult.Error.Should().Contain("COFEPRIS");

        var validReq = invalidReq with { SanitaryRegistrationNumber = "COFEPRIS-2026-FARM-9988" };
        var okResult = await service.CreateSalesAgreementAsync(2, validReq, "TEST_USER");
        okResult.IsSuccess.Should().BeTrue();
        okResult.Value.AgreementFolio.Should().StartWith("CNV-");
        okResult.Value.AgreementStatus.Should().Be("PENDING_APPROVAL");

        var authResult = await service.AuthorizeSalesAgreementAsync(2, new AuthorizeSalesAgreementRequest(
            AgreementId: okResult.Value.Id,
            ApprovedBy: "GERENCIA_COMERCIAL",
            Comments: "Convenio validado con auditoría de calidad."
        ));
        authResult.IsSuccess.Should().BeTrue();
        authResult.Value.AgreementStatus.Should().Be("AUTHORIZED");
    }

    [Fact]
    public async Task CommercialCrmService_ScheduleAndCompleteActivity_ShouldManageCrmCalendar()
    {

        var db = CreateInMemoryDbContext("Crm_Activity_Db");
        var policyProvider = new Mock<ITenantPolicyProvider>();
        policyProvider.Setup(p => p.GetPolicy<ICommercialCrmPolicy>(1))
            .Returns(new CommercialCrmDefaultPolicy());

        var service = new CommercialCrmService(db, policyProvider.Object, NullLogger<CommercialCrmService>.Instance);
        await service.GetDashboardKpisAsync(1);

        var accounts = await service.GetCompanyAccountsPagedAsync(1, 1, 10, null, null);
        int accountId = accounts.Items[0].Id;

        var req = new ScheduleCrmActivityRequest(
            CrmCompanyAccountId: accountId,
            ExecutiveId: 1,
            ActivityType: "MEETING",
            Subject: "Revisión trimestral de KPI de entregas a tiempo",
            Description: "Presentación ejecutiva de porcentaje On-Time Delivery (OTD).",
            ScheduledStartUtc: DateTime.UtcNow.AddDays(2),
            ScheduledEndUtc: DateTime.UtcNow.AddDays(2).AddHours(1)
        );

        var scheduled = await service.ScheduleActivityAsync(1, req, "TEST_USER");
        scheduled.IsSuccess.Should().BeTrue();
        scheduled.Value.ActivityStatus.Should().Be("SCHEDULED");

        var completed = await service.CompleteActivityAsync(1, new CompleteCrmActivityRequest(
            ActivityId: scheduled.Value.Id,
            OutcomeNotes: "El cliente solicitó cotización adicional para 10 tolvas semanales."
        ), "TEST_USER");

        completed.IsSuccess.Should().BeTrue();
        completed.Value.ActivityStatus.Should().Be("COMPLETED");
        completed.Value.OutcomeNotes.Should().Contain("tolvas");
    }

    [Fact]
    public void CommercialCrmValidators_ShouldDetectInvalidInputs()
    {
        var accValidator = new CreateCrmCompanyAccountValidator();
        var badAcc = new CreateCrmCompanyAccountRequest(
            AccountCode: "",
            TaxIdRfc: "RFC_CORTO",
            LegalName: "",
            TradeName: "Test",
            IndustryGiro: "Transporte",
            Website: null,
            MainPhoneNumber: "123",
            MainEmail: "correo-invalido",
            AssignedExecutiveId: null,
            CreditTermsDays: -5,
            CreditLimitAmount: -100m,
            OperationalNotes: null
        );

        var accValidation = accValidator.Validate(badAcc);
        accValidation.IsValid.Should().BeFalse();
        accValidation.Errors.Should().Contain(e => e.PropertyName == "AccountCode");
        accValidation.Errors.Should().Contain(e => e.PropertyName == "TaxIdRfc");
        accValidation.Errors.Should().Contain(e => e.PropertyName == "MainEmail");

        var quoteValidator = new CreateFreightQuotationValidator();
        var badQuote = new CreateFreightQuotationRequest(
            CrmCompanyAccountId: 0,
            ExecutiveId: null,
            OriginCity: "",
            DestinationCity: "",
            DistanceKm: -10m,
            VehicleConfiguration: "T3-S2",
            IsHazMat: false,
            IsRefrigerated: false,
            RequiresCofepris: false,
            BaseFreightCharge: 0m,
            EstimatedDieselCost: 0m,
            EstimatedTollsCost: 0m,
            SpecialChargesAmount: 0m,
            MarginPercentage: 300m,
            LegalTermsConditions: null,
            Items: null
        );

        var quoteValidation = quoteValidator.Validate(badQuote);
        quoteValidation.IsValid.Should().BeFalse();
        quoteValidation.Errors.Should().Contain(e => e.PropertyName == "CrmCompanyAccountId");
        quoteValidation.Errors.Should().Contain(e => e.PropertyName == "OriginCity");
        quoteValidation.Errors.Should().Contain(e => e.PropertyName == "DistanceKm");
    }
}
