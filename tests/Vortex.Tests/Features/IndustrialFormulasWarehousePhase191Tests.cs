using Vortex.Application.Tenancy;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.IndustrialFormulasWarehouse.Dtos;
using Vortex.Application.Features.IndustrialFormulasWarehouse.Services;
using Vortex.Application.Features.IndustrialFormulasWarehouse.Validators;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Vortex.Tests.Features;

public class IndustrialFormulasWarehousePhase191Tests
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _tenantPolicyProvider;
    private readonly IIndustrialFormulasWarehouseService _service;

    public IndustrialFormulasWarehousePhase191Tests()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"Vortex_Phase191_Tests_{Guid.NewGuid()}")
            .Options;

        _dbContext = new VortexDbContext(options);

        var services = new ServiceCollection();
        services.AddTransient<DefaultIndustrialFormulasWarehousePolicy>();
        services.AddTransient<StrictProfileIndustrialFormulasWarehousePolicy>();
        var sp = Vortex.Tests.Helpers.TenantTestRuleHelper.AddStrictProfileCache(services, 2).BuildServiceProvider();

        _tenantPolicyProvider = new TenantPolicyProvider(sp);
        _service = new IndustrialFormulasWarehouseService(_dbContext, _tenantPolicyProvider);
    }

    [Fact]
    public void TenantPolicy_Default_ProvidesStandardThresholds()
    {
        var policy = _tenantPolicyProvider.GetPolicy<IIndustrialFormulasWarehousePolicy>(companyId: 1);

        policy.GetMaxMixQuantityVariancePercentage(1).Should().Be(8.0m);
        policy.RequiresMassBalanceVerification(1).Should().BeFalse();
        policy.GetMaxMassBalanceTolerancePercentage(1).Should().Be(5.0m);
        policy.RequiresSupervisoryApprovalForWarehouseScrap(1).Should().BeTrue();
        policy.GetDefaultCgiValidityMonths(1).Should().Be(12);

        var orderQty = policy.CalculateReplenishmentOrderQuantity(20, 10, 15, 100, 50);
        orderQty.Should().Be(70m);

        var noOrder = policy.CalculateReplenishmentOrderQuantity(60, 0, 15, 100, 50);
        noOrder.Should().Be(0m);
    }

    [Fact]
    public void TenantPolicy_SpecializedCompany2_AppliesStrictMassBalanceAndBuffer()
    {
        var policy = _tenantPolicyProvider.GetPolicy<IIndustrialFormulasWarehousePolicy>(companyId: 2);

        policy.GetMaxMixQuantityVariancePercentage(2).Should().Be(2.5m);
        policy.RequiresMassBalanceVerification(2).Should().BeTrue();
        policy.GetMaxMassBalanceTolerancePercentage(2).Should().Be(1.5m);
        policy.GetDefaultCgiValidityMonths(2).Should().Be(24);

        var orderQty = policy.CalculateReplenishmentOrderQuantity(20, 10, 15, 100, 50);
        orderQty.Should().Be(77.0m);
    }

    [Fact]
    public async Task CreateFormulaAsync_CalculatesTotalAmountAndAverageCost()
    {
        var request = new CreateIndustrialFormulaRequest(
            Code: "FORM-SOLV-01",
            Name: "Solvente Industrial Desengrasante 200L",
            OutputProductId: 101,
            OutputProductName: "Solvente Desengrasante Tambor 200L",
            Quantity: 200m,
            MeasurementUnitId: 5,
            MeasurementUnitCode: "LT",
            TotalWeightKg: 180.5m,
            Details: new List<CreateIndustrialFormulaDetailItem>
            {
                new(1001, "INS-BASE-A", "Base Hidrocarburo Alifático", 150m, 12.50m, 5, "LT", 1.0m, 1.0m),
                new(1002, "INS-SURF-B", "Surfactante No Iónico 9EO", 50m, 28.00m, 5, "LT", 1.0m, 0.5m)
            }
        );

        var formula = await _service.CreateFormulaAsync(companyId: 1, request, "TEST_ADMIN");

        formula.Should().NotBeNull();
        formula.Folio.Should().StartWith("FORM-");
        formula.Details.Should().HaveCount(2);

        formula.TotalAmount.Should().Be(3275.0m);

        formula.AverageCost.Should().Be(16.375m);
        formula.Status.Should().Be("ACTIVA");
    }

    [Fact]
    public async Task CreateBatchMixAsync_AndConfirm_EnforcesVariancePolicy()
    {

        var formulaReq = new CreateIndustrialFormulaRequest(
            Code: "FORM-LUB-01",
            Name: "Lubricante Sintético Grado 50",
            OutputProductId: 205,
            OutputProductName: "Aceite Sintético Grado 50",
            Quantity: 100m,
            MeasurementUnitId: 5,
            MeasurementUnitCode: "LT",
            TotalWeightKg: 90m,
            Details: new List<CreateIndustrialFormulaDetailItem>
            {
                new(2001, "BASE-SINT", "Base Sintética PAO", 80m, 50.0m, 5, "LT", 1.0m, 0m),
                new(2002, "PAQ-ADIT", "Paquete Aditivos Extrema Presión", 20m, 110.0m, 5, "LT", 1.0m, 0m)
            }
        );
        var formula = await _service.CreateFormulaAsync(companyId: 2, formulaReq, "CHEMIST_01");

        var mixReq = new CreateProductionBatchMixRequest(
            FormulaId: formula.Id,
            TargetProductId: formula.OutputProductId,
            TargetProductName: formula.OutputProductName,
            WarehouseId: 3,
            WarehouseName: "Almacén Central Químicos",
            ScheduledQuantity: 500m,
            MeasurementUnitId: formula.MeasurementUnitId,
            MeasurementUnitName: formula.MeasurementUnitCode,
            PreparationDate: DateTime.UtcNow,
            ResponsibleUserId: 42,
            ResponsibleUserName: "Ing. Roberto Peña"
        );

        var mix = await _service.CreateBatchMixAsync(companyId: 2, mixReq, "CHEMIST_01");
        mix.Should().NotBeNull();
        mix.ScheduledQuantity.Should().Be(500m);
        mix.Status.Should().Be("PROGRAMADA");
        mix.Details.Should().HaveCount(2);

        mix.Details.First(d => d.IngredientCode == "BASE-SINT").PlannedQuantity.Should().Be(400m);
        mix.Details.First(d => d.IngredientCode == "PAQ-ADIT").PlannedQuantity.Should().Be(100m);

        var unauthConfirm = new ConfirmMixPreparationRequest(
            ConfirmedQuantity: 450m,
            Comments: "Fuga en ducto de recirculación",
            SupervisorAuthorizationCode: null
        );

        var act = async () => await _service.ConfirmBatchMixAsync(mix.Id, unauthConfirm, "OPERATOR_01");
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*supera el límite permitido*");

        var authConfirm = new ConfirmMixPreparationRequest(
            ConfirmedQuantity: 450m,
            Comments: "Fuga controlada y merma autorizada",
            SupervisorAuthorizationCode: "SUP-AUTH-7782"
        );

        var confirmedMix = await _service.ConfirmBatchMixAsync(mix.Id, authConfirm, "SUPERVISOR_01");
        confirmedMix.Status.Should().Be("CONFIRMADA");
        confirmedMix.ConfirmedQuantity.Should().Be(450m);
        confirmedMix.PreparationStatus.Should().Be("FINALIZADA");
    }

    [Fact]
    public async Task ProductKitMaster_CRUD_CalculatesEstimatedCostCorrectly()
    {
        var kitReq = new CreateProductKitMasterRequest(
            KitCode: "KIT-AFIN-TRACTO",
            Name: "Kit de Afinación Mayor Motor Cummins ISX",
            Description: "Incluye filtros de aire, aceite, combustible y separador",
            Items: new List<CreateProductKitItemRequest>
            {
                new(301, "FLT-LUB-01", "Filtro de Aceite Lubricante", 2m, 1, "PZA", 350.0m, true),
                new(302, "FLT-COMB-01", "Filtro Primario de Diesel", 1m, 1, "PZA", 420.0m, true),
                new(303, "FLT-AIRE-01", "Filtro de Aire Radial", 1m, 1, "PZA", 850.0m, true)
            }
        );

        var kit = await _service.CreateKitAsync(companyId: 1, kitReq, "PARTS_MGR");
        kit.Should().NotBeNull();
        kit.Items.Should().HaveCount(3);

        kit.EstimatedTotalCost.Should().Be(1970.0m);

        var addItemReq = new AddKitItemRequest(
            ProductId: 304,
            ProductCode: "ANTICONG-HD",
            ProductName: "Galón Anticongelante Heavy Duty",
            Quantity: 4m,
            MeasurementUnitId: 2,
            MeasurementUnitCode: "GAL",
            UnitCost: 210.0m,
            IsRequired: false
        );

        var addedItem = await _service.AddKitItemAsync(kit.Id, addItemReq, "PARTS_MGR");
        addedItem.Should().NotBeNull();

        var refreshedKit = await _service.GetKitByIdAsync(kit.Id);

        refreshedKit!.EstimatedTotalCost.Should().Be(2810.0m);
    }

    [Fact]
    public async Task WarrantyCardCgi_CreatesWithTenantPolicyValidity()
    {
        var actDate = new DateTime(2026, 4, 15, 0, 0, 0, DateTimeKind.Utc);
        var request = new CreateWarrantyCardCgiRequest(
            CardNumber: "CGI-EATON-99882",
            ActivationDate: actDate,
            AssociatedProductId: 405,
            AssociatedProductCode: "TRANS-EATON-18",
            AssociatedProductName: "Transmisión Fuller 18 Vel Reconstruida",
            SupplierOrVendor: "Eaton Corporation",
            Comments: "Garantía de ensamble de fábrica"
        );

        var cgi = await _service.CreateCgiCardAsync(companyId: 1, request, "WARRANTY_OFFICER");
        cgi.Should().NotBeNull();
        cgi.Status.Should().Be("ACTIVA");
        cgi.ExpirationDate.Should().Be(actDate.AddMonths(12));

        var updateReq = new UpdateWarrantyCardCgiStatusRequest("APLICADA", "Garantía reclamada por rotura de sincronizador");
        var updated = await _service.UpdateCgiCardStatusAsync(cgi.Id, updateReq, "WARRANTY_OFFICER");
        updated.Status.Should().Be("APLICADA");
        updated.Comments.Should().Contain("sincronizador");
    }

    [Fact]
    public async Task WarehouseReorder_EvaluatesStatus_AndGeneratesAutomatedRequisitions()
    {
        var item = new Vortex.Domain.Entities.WarehouseReorderReplenishment
        {
            WarehouseId = 1,
            WarehouseName = "Almacén Central Monterrey",
            ProductId = 501,
            ProductCode = "BALERO-6205",
            ProductName = "Balero Rígido de Bolas 6205-2RS",
            CurrentStock = 8m,
            InTransitStock = 0m,
            MinimumStock = 10m,
            MaximumStock = 50m,
            ReorderPoint = 20m,
            RecommendedReplenishmentQty = 42m,
            AisleLocation = "PASILLO-B",
            RackLocation = "RACK-03",
            ShelfLocation = "NIVEL-2",
            BinLocation = "GAVETA-14",
            Status = "CRITICO_DESABASTO",
            AutoRequisitionGenerated = false,
            CompanyId = 1,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SEED"
        };
        _dbContext.WarehouseReorderReplenishments.Add(item);
        await _dbContext.SaveChangesAsync();

        var genReq = new GenerateReorderRequisitionsRequest(
            WarehouseId: 1,
            ProductIds: null
        );

        var result = await _service.GenerateReorderRequisitionsAsync(companyId: 1, genReq, "BUYER_01");
        result.Should().NotBeNull();
        result.RequisitionsCreated.Should().Be(1);
        result.GeneratedRequisitionFolio.Should().StartWith("REQ-REORD-");
        result.TotalProductsReplenished.Should().Be(1);
        result.TotalQuantityRequested.Should().Be(42m);

        var refreshed = await _dbContext.WarehouseReorderReplenishments.FirstAsync(r => r.Id == item.Id);
        refreshed.AutoRequisitionGenerated.Should().BeTrue();
        refreshed.InTransitStock.Should().Be(42m);
        refreshed.Status.Should().Be("EN_REQUISICION");
    }

    [Fact]
    public void Validators_EnforceRequiredBusinessRules()
    {
        var formulaValidator = new CreateIndustrialFormulaRequestValidator();
        var invalidFormula = new CreateIndustrialFormulaRequest(
            Code: "",
            Name: "",
            OutputProductId: 0,
            OutputProductName: "",
            Quantity: 0,
            MeasurementUnitId: 0,
            MeasurementUnitCode: "",
            TotalWeightKg: 0,
            Details: new List<CreateIndustrialFormulaDetailItem>()
        );
        var formulaValidation = formulaValidator.Validate(invalidFormula);
        formulaValidation.IsValid.Should().BeFalse();
        formulaValidation.Errors.Should().Contain(e => e.PropertyName == "Code");
        formulaValidation.Errors.Should().Contain(e => e.PropertyName == "Details");

        var reorderValidator = new UpdateReorderParametersRequestValidator();
        var invalidReorder = new UpdateReorderParametersRequest(
            MinimumStock: 100,
            MaximumStock: 50, 
            ReorderPoint: 200, 
            AisleLocation: "A",
            RackLocation: "B",
            ShelfLocation: "C",
            BinLocation: "D"
        );
        var reorderValidation = reorderValidator.Validate(invalidReorder);
        reorderValidation.IsValid.Should().BeFalse();
        reorderValidation.Errors.Should().Contain(e => e.PropertyName == "MaximumStock");
        reorderValidation.Errors.Should().Contain(e => e.PropertyName == "ReorderPoint");
    }
}
