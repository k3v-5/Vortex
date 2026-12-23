using System;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Application.Validators;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;
using Xunit;

namespace Vortex.Tests.Features;

public class ThirdPartyCarrierTests
{
    private static (VortexDbContext Context, IThirdPartyCarrierService Service, ITenantPolicyProvider PolicyProvider) CreateTestEnvironment(int companyId = 1)
    {
        var services = new ServiceCollection();
        services.AddLogging();
        var dbName = Guid.NewGuid().ToString();
        services.AddDbContext<VortexDbContext>(options =>
            options.UseInMemoryDatabase(dbName));

        services.AddScoped<ITenantContext>(_ =>
        {
            var tc = new TenantContext();
            tc.SetTenant(companyId);
            return tc;
        });

        services.AddTransient<DefaultThirdPartyCarrierPolicy>();
        services.AddTransient<StrictProfileThirdPartyCarrierPolicy>();
        services.AddScoped<ITenantPolicyProvider, TenantPolicyProvider>();

        services.AddScoped<IValidator<CreateThirdPartyCarrierDto>, CreateThirdPartyCarrierValidator>();
        services.AddScoped<IValidator<CreateCarrierBankAccountDto>, CreateCarrierBankAccountValidator>();
        services.AddScoped<IValidator<CreateCarrierAssignedEquipmentDto>, CreateCarrierAssignedEquipmentValidator>();
        services.AddScoped<IValidator<CreateSubcontractedTripAssignmentDto>, CreateSubcontractedTripAssignmentValidator>();
        services.AddScoped<IValidator<CreateCarrierFreightSettlementDto>, CreateCarrierFreightSettlementValidator>();
        services.AddScoped<IValidator<CreateInvoiceReconciliationDto>, CreateInvoiceReconciliationValidator>();

        services.AddScoped<IThirdPartyCarrierService, ThirdPartyCarrierService>();

        var provider = services.BuildServiceProvider();
        var context = provider.GetRequiredService<VortexDbContext>();
        var service = provider.GetRequiredService<IThirdPartyCarrierService>();
        var policyProvider = provider.GetRequiredService<ITenantPolicyProvider>();

        return (context, service, policyProvider);
    }

    [Fact]
    public async Task ThirdPartyCarrierService_CreateCarrier_Succeeds_AndRejectsDuplicates()
    {
        var (_, service, _) = CreateTestEnvironment(1);

        var dto = new CreateThirdPartyCarrierDto(
            Code: "PERM-TEST-01",
            BusinessName: "AUTOTRANSPORTES MEXICANOS SA DE CV",
            CommercialName: "ATM CARGO",
            TaxIdRfc: "ATM980512KK2",
            FiscalRegime: "601",
            PostalCode: "64000",
            StreetAddress: "Av. Constitución 1200",
            Neighborhood: "Centro",
            City: "Monterrey",
            State: "Nuevo León",
            ContactPhone: "818-123-4567",
            ContactEmail: "contacto@atmcargo.mx",
            CarrierType: "LineaTransportista",
            SctPermitType: "TPAF01",
            SctPermitNumber: "SCT-NL-552199",
            CommissionPercentage: 8.50m,
            RequiresCtpatCertification: false,
            IsForeignCarrier: false,
            Notes: "Transportista evaluado y certificado."
        );

        var result = await service.CreateCarrierAsync(dto);
        var duplicateResult = await service.CreateCarrierAsync(dto);

        result.IsSuccess.Should().BeTrue();
        result.Value.TaxIdRfc.Should().Be("ATM980512KK2");
        result.Value.Status.Should().Be("Activo");

        duplicateResult.IsFailure.Should().BeTrue();
        duplicateResult.Error.Should().Contain("Ya existe un transportista registrado");
    }

    [Fact]
    public async Task ThirdPartyCarrierService_AddBankAccount_EnforcesSinglePrimary()
    {
        var (db, service, _) = CreateTestEnvironment(1);

        var carrier = new ThirdPartyCarrier
        {
            Id = 1,
            CompanyId = 1,
            Code = "PERM-B1",
            BusinessName = "FLETES RAPIDOS SA",
            TaxIdRfc = "FRA101010AB1",
            PostalCode = "66450",
            CarrierType = "HombreCamion",
            SctPermitType = "TPAF01",
            SctPermitNumber = "SCT-991288",
            Status = "Activo"
        };
        db.ThirdPartyCarriers.Add(carrier);
        await db.SaveChangesAsync();

        var acc1 = await service.CreateBankAccountAsync(new CreateCarrierBankAccountDto(
            ThirdPartyCarrierId: 1,
            BankName: "BBVA",
            AccountNumber: "0123456789",
            ClabeInterbancaria: "012580001234567890",
            Currency: "MXN",
            AccountHolder: "FLETES RAPIDOS SA",
            BranchName: "Monterrey",
            IsPrimary: true));

        var acc2 = await service.CreateBankAccountAsync(new CreateCarrierBankAccountDto(
            ThirdPartyCarrierId: 1,
            BankName: "BANORTE",
            AccountNumber: "9876543210",
            ClabeInterbancaria: "072580009876543210",
            Currency: "MXN",
            AccountHolder: "FLETES RAPIDOS SA",
            BranchName: "San Pedro",
            IsPrimary: true));

        acc1.IsSuccess.Should().BeTrue();
        acc2.IsSuccess.Should().BeTrue();

        var list = await service.GetBankAccountsAsync(1);

        list.IsSuccess.Should().BeTrue();
        list.Value.Should().HaveCount(2);
        list.Value.First(a => a.BankName == "BANORTE").IsPrimary.Should().BeTrue();
        list.Value.First(a => a.BankName == "BBVA").IsPrimary.Should().BeFalse();
    }

    [Fact]
    public async Task ThirdPartyCarrierService_AssignTrip_EnforcesPolicyEligibility_AndUpdatesEquipmentStatus()
    {
        var (db, service, _) = CreateTestEnvironment(1);

        var carrier = new ThirdPartyCarrier
        {
            Id = 10,
            CompanyId = 1,
            Code = "PERM-ELIG-01",
            BusinessName = "TRANSPORTADORA DEL NORTE SA",
            TaxIdRfc = "TDN120101XYZ",
            PostalCode = "66450",
            CarrierType = "HombreCamion",
            SctPermitType = "TPAF01",
            SctPermitNumber = "SCT-110022",
            Status = "Activo"
        };

        var equipment = new CarrierAssignedEquipment
        {
            Id = 20,
            CompanyId = 1,
            ThirdPartyCarrierId = 10,
            EconomicNumber = "T-PERM-55",
            LicensePlate = "99AA8B",
            VehicleConfiguration = "T3S2",
            InsuranceCarrier = "QUALITAS",
            InsurancePolicyNumber = "POL-88291",
            InsuranceExpirationDate = DateTime.UtcNow.AddMonths(6),
            DriverFullName = "Armando Vega",
            Trailer1Plate = "33TR7A",
            Trailer1Type = "CTR001",
            Status = "Disponible"
        };

        db.ThirdPartyCarriers.Add(carrier);
        db.CarrierAssignedEquipments.Add(equipment);
        await db.SaveChangesAsync();

        var assignDto = new CreateSubcontractedTripAssignmentDto(
            ThirdPartyCarrierId: 10,
            CarrierAssignedEquipmentId: 20,
            TripAssignmentOrderId: 501,
            ClientName: "TERNIUM MEXICO",
            OriginCity: "Monterrey, N.L.",
            DestinationCity: "Saltillo, Coah.",
            AgreedFreightRate: 18500.00m,
            AdvanceFuelAmount: 4000.00m,
            AdvanceTollAmount: 1200.00m,
            AdvanceCashAmount: 800.00m,
            Currency: "MXN",
            ScheduledDeparture: DateTime.UtcNow.AddHours(2),
            InstructionSheetNumber: "CI-501",
            CartaPorteFolio: "CP-501",
            Notes: "Carga pesada industrial."
        );

        var result = await service.AssignTripAsync(assignDto);

        result.IsSuccess.Should().BeTrue();
        result.Value.AssignmentFolio.Should().StartWith("SUB-");
        result.Value.Status.Should().Be("Asignado");

        var updatedEquip = await db.CarrierAssignedEquipments.FindAsync(20);
        updatedEquip!.Status.Should().Be("Asignado");
    }

    [Fact]
    public async Task ThirdPartyCarrierService_CreateSettlement_CalculatesTaxes_AndChangesStatus()
    {
        var (db, service, _) = CreateTestEnvironment(1);

        var carrier = new ThirdPartyCarrier
        {
            Id = 1,
            CompanyId = 1,
            Code = "PERM-SETTLE",
            BusinessName = "FLETES NACIONALES SA",
            TaxIdRfc = "FNA050607AA1",
            PostalCode = "64000",
            CarrierType = "HombreCamion",
            SctPermitType = "TPAF01",
            SctPermitNumber = "SCT-774411",
            Status = "Activo"
        };

        var assignment = new SubcontractedTripAssignment
        {
            Id = 100,
            CompanyId = 1,
            AssignmentFolio = "SUB-202610-00100",
            ThirdPartyCarrierId = 1,
            CarrierAssignedEquipmentId = 1,
            TripAssignmentOrderId = 88,
            ClientName = "DEACERO SA DE CV",
            OriginCity = "Guadalupe, N.L.",
            DestinationCity = "Querétaro, Qro.",
            AgreedFreightRate = 35000.00m,
            AdvanceFuelAmount = 7000.00m,
            AdvanceTollAmount = 2500.00m,
            AdvanceCashAmount = 1500.00m,
            Currency = "MXN",
            Status = "Entregado"
        };

        db.ThirdPartyCarriers.Add(carrier);
        db.SubcontractedTripAssignments.Add(assignment);
        await db.SaveChangesAsync();

        var settleDto = new CreateCarrierFreightSettlementDto(
            SubcontractedTripAssignmentId: 100,
            ManeuversAndAccessorials: 2000.00m,
            CargoDamageDeduction: 0.00m,
            IsResico: false,
            Notes: "Liquidación viaje Deacero"
        );

        var result = await service.CreateSettlementAsync(settleDto);

        result.IsSuccess.Should().BeTrue();
        result.Value.SettlementFolio.Should().StartWith("LIQ-PERM-");
        result.Value.TaxableAmount.Should().Be(37000.00m);
        result.Value.IvaAmount.Should().Be(5920.00m);
        result.Value.IvaWithholdingAmount.Should().Be(1480.00m);
        result.Value.TotalAdvancesDeduction.Should().Be(11000.00m);
        result.Value.NetPayableAmount.Should().Be(30440.00m);
        result.Value.Status.Should().Be("Borrador");

        var updatedAssign = await db.SubcontractedTripAssignments.FindAsync(100);
        updatedAssign!.Status.Should().Be("Liquidado");
    }

    [Fact]
    public async Task ThirdPartyCarrierService_AuthorizeAndDisburseSettlement_Succeeds()
    {
        var (db, service, _) = CreateTestEnvironment(1);

        var settlement = new CarrierFreightSettlement
        {
            Id = 50,
            CompanyId = 1,
            SettlementFolio = "LIQ-PERM-202610-00050",
            SubcontractedTripAssignmentId = 1,
            ThirdPartyCarrierId = 1,
            GrossFreightAmount = 25000.00m,
            NetPayableAmount = 23000.00m,
            Status = "Borrador"
        };
        db.CarrierFreightSettlements.Add(settlement);
        await db.SaveChangesAsync();

        var authRes = await service.AuthorizeSettlementAsync(50, new AuthorizeCarrierSettlementDto(
            AuthorizedBy: "Lic. Pedro Infante",
            Notes: "Aprobado"));

        var disbRes = await service.DisburseSettlementAsync(50, new DisburseSettlementDto(
            PaymentReferenceSpei: "SPEI-BANORTE-992182",
            Notes: "Transferencia exitosa"));

        authRes.IsSuccess.Should().BeTrue();
        authRes.Value.Status.Should().Be("Autorizado");
        authRes.Value.AuthorizedBy.Should().Be("Lic. Pedro Infante");

        disbRes.IsSuccess.Should().BeTrue();
        disbRes.Value.Status.Should().Be("Pagado");
        disbRes.Value.PaymentReferenceSpei.Should().Be("SPEI-BANORTE-992182");
    }

    [Fact]
    public async Task ThirdPartyCarrierService_ReconcileInvoice_ValidatesDifferenceAndSatBlacklist()
    {
        var (db, service, _) = CreateTestEnvironment(1);

        var carrier = new ThirdPartyCarrier
        {
            Id = 5,
            CompanyId = 1,
            Code = "PERM-RECON",
            BusinessName = "TRANSPORTES DEL CENTRO SA",
            TaxIdRfc = "TCE110203AA9",
            PostalCode = "64000",
            CarrierType = "LineaTransportista",
            SctPermitType = "TPAF01",
            SctPermitNumber = "SCT-889900",
            Status = "Activo"
        };

        var settlement = new CarrierFreightSettlement
        {
            Id = 75,
            CompanyId = 1,
            SettlementFolio = "LIQ-PERM-202610-00075",
            SubcontractedTripAssignmentId = 1,
            ThirdPartyCarrierId = 5,
            GrossFreightAmount = 20000.00m,
            TaxableAmount = 20000.00m,
            IvaAmount = 3200.00m,
            IvaWithholdingAmount = 800.00m,
            NetPayableAmount = 22400.00m,
            Status = "Autorizado"
        };

        db.ThirdPartyCarriers.Add(carrier);
        db.CarrierFreightSettlements.Add(settlement);
        await db.SaveChangesAsync();

        var reconDto = new CreateInvoiceReconciliationDto(
            CarrierFreightSettlementId: 75,
            CfdiUuid: "AABBCCDD-1122-3344-5566-77889900AABB",
            InvoiceSeries: "FA",
            InvoiceFolio: "5512",
            InvoiceDateUtc: DateTime.UtcNow,
            InvoiceTotalAmount: 22400.00m,
            InvoiceIvaWithheld: 800.00m,
            ReconciliationRemarks: "Factura coincide con liquidación."
        );

        var result = await service.ReconcileInvoiceAsync(reconDto);

        result.IsSuccess.Should().BeTrue();
        result.Value.ReconciliationStatus.Should().Be("Conciliado");
        result.Value.SatBlacklistCompliant.Should().BeTrue();
        result.Value.InvoiceTotalAmount.Should().Be(22400.00m);
    }
}
