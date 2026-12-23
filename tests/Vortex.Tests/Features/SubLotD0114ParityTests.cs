using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.TripSettlements.DTOs;
using Vortex.Application.Features.TripSettlements.Validators;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD0114ParityTests
{
    private VortexDbContext CreateInMemoryDbContext(string dbName)
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;
        return new VortexDbContext(options);
    }

    private TripSettlementService CreateTripSettlementService(VortexDbContext context, ITenantContext tenantContext)
    {
        var policyProviderMock = new Mock<ITenantPolicyProvider>();
        policyProviderMock.Setup(p => p.GetPolicy<IPartnerTripTreasurySettlementPolicy>(It.IsAny<int>()))
            .Returns(new DefaultPartnerTripTreasurySettlementPolicy());

        return new TripSettlementService(context, policyProviderMock.Object, tenantContext);
    }

    private TripCashAdvanceService CreateTripCashAdvanceService(VortexDbContext context, ITenantContext tenantContext)
    {
        var policyProviderMock = new Mock<ITenantPolicyProvider>();
        policyProviderMock.Setup(p => p.GetPolicy<ITripCashAdvanceDisbursementPolicy>(It.IsAny<int>()))
            .Returns(new DefaultTripCashAdvanceDisbursementPolicy());

        return new TripCashAdvanceService(
            context,
            policyProviderMock.Object,
            NullLogger<TripCashAdvanceService>.Instance,
            tenantContext
        );
    }

    [Fact]
    public async Task abcAmarradoresConceptos_Validation_RequiresConceptNameAndCode()
    {
        var validator = new UpsertCargoLasherConceptRequestValidator();
        var invalidReq = new UpsertCargoLasherConceptRequest
        {
            ConceptName = "",
            ConceptCode = "",
            StandardRate = -10m
        };

        var result = await validator.ValidateAsync(invalidReq);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.ErrorMessage.Contains("Debes escribir una descripción"));
        result.Errors.Should().Contain(e => e.ErrorMessage.Contains("código del concepto es obligatorio"));
        result.Errors.Should().Contain(e => e.ErrorMessage.Contains("tarifa estándar no puede ser negativa"));
    }

    [Fact]
    public async Task abcAmarradoresConceptos_UpsertAndQuery_PersistsAllTaxAndAccountingFlags()
    {
        var db = CreateInMemoryDbContext(Guid.NewGuid().ToString());
        var tenant = new FakeTenantContext(10, "AUDITOR_AMARRES");
        var service = CreateTripSettlementService(db, tenant);

        var request = new UpsertCargoLasherConceptRequest
        {
            CompanyId = 10,
            ConceptCode = "AMARRE_ESPECIAL",
            ConceptName = "Amarre Plataforma Extendida",
            Description = "Maniobra con cadenas de alta tensión",
            StandardRate = 450.50m,
            RequiresVehiclePlate = true, IsActive = true,
            IsPerception = true, IsExpense = false, IsAdvance = false, IsDeduction = false,
            RequiresVoucher = true, BreakdownTaxes = true, SubjectToDiot = true, IsExemptVat = false,
            VatRate = 0.16m, IncomeTaxRate = 0.10m, VatRetentionRate = 0.04m, HasIeps = false,
            AppliesToLogbook = true, AppliesToTrip = true, AppliesToSettlement = true, IsExtraExpense = false,
            CfdiReportCode = "84111506", IsTaxable = true, IsIncome = true,
            RelatedAccountId = 101020, AnnualDeductionId = 5, GroupDeductionId = 8
        };

        var created = await service.UpsertLasherConceptAsync(request);
        created.IsSuccess.Should().BeTrue();
        created.Value.Should().NotBeNull();
        created.Value!.Id.Should().BeGreaterThan(0);
        created.Value.ConceptCode.Should().Be("AMARRE_ESPECIAL");
        created.Value.ConceptName.Should().Be("Amarre Plataforma Extendida");
        created.Value.StandardRate.Should().Be(450.50m);
        created.Value.IsPerception.Should().BeTrue();
        created.Value.RequiresVoucher.Should().BeTrue();
        created.Value.BreakdownTaxes.Should().BeTrue();
        created.Value.VatRate.Should().Be(0.16m);

        var query = await service.GetLasherConceptByIdAsync(created.Value.Id, 10);
        query.IsSuccess.Should().BeTrue();
        query.Value!.RelatedAccountId.Should().Be(101020);
        query.Value.AnnualDeductionId.Should().Be(5);
        query.Value.GroupDeductionId.Should().Be(8);
    }

    [Fact]
    public async Task abcAmarradoresConceptos_Delete_SoftDeletesAndAudits()
    {
        var db = CreateInMemoryDbContext(Guid.NewGuid().ToString());
        var tenant = new FakeTenantContext(10, "AUDITOR_AMARRES");
        var service = CreateTripSettlementService(db, tenant);

        var request = new UpsertCargoLasherConceptRequest
        {
            CompanyId = 10,
            ConceptCode = "AMARRE_DESC",
            ConceptName = "Maniobra a Descartar",
            StandardRate = 200m
        };

        var created = await service.UpsertLasherConceptAsync(request);
        var deleteResult = await service.DeleteLasherConceptAsync(created.Value!.Id, 10);
        deleteResult.IsSuccess.Should().BeTrue();

        var query = await service.GetLasherConceptByIdAsync(created.Value.Id, 10);
        query.IsSuccess.Should().BeFalse();
        query.Error.Should().Contain("no encontrado");

        var rawEntity = await db.CargoLasherConceptCatalogs.IgnoreQueryFilters()
            .FirstOrDefaultAsync(c => c.Id == created.Value.Id);
        rawEntity.Should().NotBeNull();
        rawEntity!.IsDeleted.Should().BeTrue();
        rawEntity.DeletedBy.Should().Be("AUDITOR_AMARRES");
        rawEntity.DeletedAtUtc.Should().NotBeNull();
    }

    [Fact]
    public async Task abcAnticiposFijos_Validation_FixedAdvanceAmountMustBeNonNegative()
    {
        var validator = new UpsertRouteFixedCashAdvancePolicyRequestValidator();
        var invalidReq = new UpsertRouteFixedCashAdvancePolicyRequest(
            Id: null,
            CompanyId: 10,
            PolicyCode: "POL-01",
            RouteId: 1,
            RouteName: "Ruta Saltillo - Mty",
            OriginCity: "Saltillo",
            DestinationCity: "Monterrey",
            VehicleTypeId: 2,
            VehicleTypeName: "Tractocamion",
            CargoType: "General",
            FixedAdvanceAmount: 5000m,
            MaxAdvanceAllowed: 3000m,
            Currency: "MXN",
            IsActive: true,
            Notes: "Invalid max"
        );

        var result = await validator.ValidateAsync(invalidReq);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.ErrorMessage.Contains("no puede ser menor al anticipo fijo"));
    }

    [Fact]
    public async Task abcAnticiposFijos_UpsertAndQuery_PreservesOperationalConditions()
    {
        var db = CreateInMemoryDbContext(Guid.NewGuid().ToString());
        var tenant = new FakeTenantContext(10, "SUPERVISOR_ANTICIPOS");
        var service = CreateTripCashAdvanceService(db, tenant);

        var request = new UpsertRouteFixedCashAdvancePolicyRequest(
            Id: null, CompanyId: 10, PolicyCode: "POL-FIJA-SLW", RouteId: 44,
            RouteName: "Ruta Silao - Nuevo Laredo", OriginCity: "Silao", DestinationCity: "Nuevo Laredo",
            VehicleTypeId: 1, VehicleTypeName: "TRACTOCAMION", CargoType: "SECA",
            FixedAdvanceAmount: 8500m, MaxAdvanceAllowed: 12000m, Currency: "MXN", IsActive: true,
            Notes: "Anticipo de combustible y casetas fijo", ExpenseConceptId: 301,
            LoadedCondition: true, EmptyCondition: false, AppliesTo: "TRACTO", CalculationBasis: "POR_VIAJE",
            DistributorId: 12, RequesterId: 55, LocationId: 9, IsAuthorized: true, AuthorizerUserId: 101
        );

        var result = await service.UpdateFixedPolicyAsync(request);
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.FixedAdvanceAmount.Should().Be(8500m);
        result.Value.ExpenseConceptId.Should().Be(301);
        result.Value.LoadedCondition.Should().BeTrue();
        result.Value.EmptyCondition.Should().BeFalse();
        result.Value.AppliesTo.Should().Be("TRACTO");

        var query = await service.GetFixedPolicyByIdAsync(result.Value.Id, 10);
        query.IsSuccess.Should().BeTrue();
        query.Value!.DistributorId.Should().Be(12);
        query.Value.RequesterId.Should().Be(55);
        query.Value.IsAuthorized.Should().BeTrue();
    }

    [Fact]
    public async Task abcAnticiposFijos_Delete_SoftDeletesPolicyAndLogsAudit()
    {
        var db = CreateInMemoryDbContext(Guid.NewGuid().ToString());
        var tenant = new FakeTenantContext(10, "SUPERVISOR_ANTICIPOS");
        var service = CreateTripCashAdvanceService(db, tenant);

        var request = new UpsertRouteFixedCashAdvancePolicyRequest(
            Id: null,
            CompanyId: 10,
            PolicyCode: "POL-DEL",
            RouteId: 5,
            RouteName: "Ruta Corta Local",
            OriginCity: "Guadalajara",
            DestinationCity: "Zapopan",
            VehicleTypeId: 1,
            VehicleTypeName: "TRACTO",
            CargoType: "URBANA",
            FixedAdvanceAmount: 1200m,
            MaxAdvanceAllowed: 2000m,
            Currency: "MXN",
            IsActive: true,
            Notes: null
        );

        var created = await service.UpdateFixedPolicyAsync(request);
        var delResult = await service.DeleteFixedPolicyAsync(created.Value!.Id, 10);
        delResult.IsSuccess.Should().BeTrue();

        var query = await service.GetFixedPolicyByIdAsync(created.Value.Id, 10);
        query.IsSuccess.Should().BeFalse();

        var audit = await db.CashAdvanceAuditLogs
            .FirstOrDefaultAsync(a => a.EntityId == created.Value.Id && a.Action == "ELIMINACION_POLITICA_FIJA");
        audit.Should().NotBeNull();
        audit!.PerformedBy.Should().Be("SUPERVISOR_ANTICIPOS");
    }

    [Fact]
    public async Task abcAnticiposProveedores_Validation_RequiresValidVendorAndPositiveAmount()
    {
        var validator = new CreateVendorSubcontractorAdvanceRequestValidator();
        var invalidReq = new CreateVendorSubcontractorAdvanceRequest(
            CompanyId: 10,
            VendorId: 0,
            VendorBusinessName: "Transportes Aliados SA",
            AssignmentOrderId: 100,
            TripFolio: "VIAJE-101",
            BankName: "BBVA",
            BankAccountNumber: "0123456789",
            Clabe: "012180001234567890",
            Amount: 0m,
            Currency: "MXN",
            ExchangeRate: 1.0m,
            Notes: null
        );

        var result = await validator.ValidateAsync(invalidReq);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.ErrorMessage.Contains("ID de proveedor requerido"));
        result.Errors.Should().Contain(e => e.ErrorMessage.Contains("mayor a cero"));
    }

    [Fact]
    public async Task abcAnticiposProveedores_Delete_BlockedIfDisbursedOrDeposited()
    {
        var db = CreateInMemoryDbContext(Guid.NewGuid().ToString());
        var tenant = new FakeTenantContext(10, "TESORERO_PROVEEDORES");
        var service = CreateTripCashAdvanceService(db, tenant);

        var advance = new VendorSubcontractorAdvance
        {
            CompanyId = 10,
            AdvanceNumber = "VADV-20261110-8888",
            VendorId = 45,
            VendorBusinessName = "Fletes Especializados del Norte",
            Amount = 15000m,
            BankName = "Banorte",
            BankAccountNumber = "9876543210",
            Clabe = "072180009876543210",
            AuthorizationStatus = "DISPERSADO",
            BankDisbursementReference = "DEP-994821",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "TESORERO_PROVEEDORES"
        };
        db.VendorSubcontractorAdvances.Add(advance);
        await db.SaveChangesAsync();

        var delResult = await service.DeleteVendorAdvanceAsync(advance.Id, 10);
        delResult.IsSuccess.Should().BeFalse();
        delResult.Error.Should().Be("El registro no fue actualizado! Revise que el anticipo no tenga depósitos.");

        var persisted = await db.VendorSubcontractorAdvances.FindAsync(advance.Id);
        persisted!.IsDeleted.Should().BeFalse();
        persisted.AuthorizationStatus.Should().Be("DISPERSADO");
    }

    [Fact]
    public async Task abcAnticiposProveedores_DeleteAndNotification_CancelsAdvanceAndLogsAudit()
    {
        var db = CreateInMemoryDbContext(Guid.NewGuid().ToString());
        var tenant = new FakeTenantContext(10, "TESORERO_PROVEEDORES");
        var service = CreateTripCashAdvanceService(db, tenant);

        var advance = new VendorSubcontractorAdvance
        {
            CompanyId = 10,
            AdvanceNumber = "VADV-20261110-1234",
            VendorId = 45,
            VendorBusinessName = "Fletes Especializados del Norte",
            Amount = 12500m,
            BankName = "Banamex",
            BankAccountNumber = "1234567890",
            Clabe = "002180001234567890",
            AuthorizationStatus = "PENDIENTE",
            BankDisbursementReference = null,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "TESORERO_PROVEEDORES"
        };
        db.VendorSubcontractorAdvances.Add(advance);
        await db.SaveChangesAsync();

        var notifResult = await service.SendVendorAdvanceAuthorizationNotificationAsync(advance.Id, 10);
        notifResult.IsSuccess.Should().BeTrue();

        var auditNotif = await db.CashAdvanceAuditLogs
            .FirstOrDefaultAsync(a => a.EntityId == advance.Id && a.Action == "ENVIO_CORREO_AUTORIZACION");
        auditNotif.Should().NotBeNull();
        auditNotif!.PerformedBy.Should().Be("TESORERO_PROVEEDORES");

        var delResult = await service.DeleteVendorAdvanceAsync(advance.Id, 10);
        delResult.IsSuccess.Should().BeTrue();

        var rawAdvance = await db.VendorSubcontractorAdvances.IgnoreQueryFilters()
            .FirstOrDefaultAsync(a => a.Id == advance.Id);
        rawAdvance!.IsDeleted.Should().BeTrue();
        rawAdvance.AuthorizationStatus.Should().Be("CANCELADO");
        rawAdvance.DeletedBy.Should().Be("TESORERO_PROVEEDORES");

        var auditDel = await db.CashAdvanceAuditLogs
            .FirstOrDefaultAsync(a => a.EntityId == advance.Id && a.Action == "ELIMINACION_ANTICIPO_PROVEEDOR");
        auditDel.Should().NotBeNull();
    }

    private sealed class FakeTenantContext : ITenantContext
    {
        public FakeTenantContext(int companyId, string user = "SYSTEM")
        {
            CurrentCompanyId = companyId;
            CurrentUser = user;
        }

        public int CurrentCompanyId { get; private set; }
        public string CurrentUser { get; private set; }
        public bool IsSystemAdmin => false;

        public void SetTenant(int companyId, string user = "SYSTEM")
        {
            CurrentCompanyId = companyId;
            CurrentUser = user;
        }
    }
}
