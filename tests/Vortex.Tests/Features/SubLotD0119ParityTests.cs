using System;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using Vortex.Application.Features.BeneficiaryMaster.Dtos;
using Vortex.Application.Features.BeneficiaryMaster.Validators;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public sealed class SubLotD0119ParityTests
{
    private readonly CreateBeneficiaryMasterRequestValidator _createValidator = new();
    private readonly CreateBeneficiaryRouteRateRequestValidator _routeRateValidator = new();

    private static VortexDbContext CreateInMemoryDbContext(string dbName)
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;
        return new VortexDbContext(options);
    }

    private static (BeneficiaryMasterService service, VortexDbContext db) CreateBeneficiaryService(string dbName)
    {
        var db = CreateInMemoryDbContext(dbName);
        var policyMock = new Mock<ITenantPolicyProvider>();
        var defaultPolicy = new Vortex.Infrastructure.Policies.DefaultBeneficiaryMasterPolicy();
        policyMock.Setup(p => p.GetPolicy<IBeneficiaryMasterPolicy>(It.IsAny<int>())).Returns(defaultPolicy);
        var service = new BeneficiaryMasterService(db, policyMock.Object);
        return (service, db);
    }

    [Fact]
    public void CreateBeneficiary_WithEmptyRfc_FailsWithExactLegacyMessage()
    {
        var request = new CreateBeneficiaryMasterRequest
        {
            LegalName = "TRANSPORTES NORTE",
            TaxId = "",
            PersonType = "MORAL",
            PostalCode = "64000",
            CompanyId = 1
        };

        var result = _createValidator.Validate(request);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.ErrorMessage == "El RFC es requerido");
    }

    [Fact]
    public void CreateBeneficiary_WithInvalidRfcLength_FailsWithExactLegacyMessage()
    {
        var request = new CreateBeneficiaryMasterRequest
        {
            LegalName = "LOGISTICA NORTE",
            TaxId = "ABC12345",
            PersonType = "MORAL",
            PostalCode = "64000",
            CompanyId = 1
        };

        var result = _createValidator.Validate(request);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.ErrorMessage == "El RFC no corresponde a una persona moral o física.");
    }

    [Fact]
    public void CreateBeneficiary_PersonaFisica_WithMoralMismatchOrInvalidDate_FailsWithExactLegacyMessage()
    {
        // 13 characters with MORAL person type -> exact legacy message
        var reqMoralMismatch = new CreateBeneficiaryMasterRequest
        {
            LegalName = "JUAN PEREZ",
            TaxId = "PEPJ850101XYZ",
            PersonType = "MORAL",
            PostalCode = "64000",
            CompanyId = 1
        };
        var resMoral = _createValidator.Validate(reqMoralMismatch);
        resMoral.IsValid.Should().BeFalse();
        resMoral.Errors.Should().Contain(e => e.ErrorMessage == "El RFC registrado no es válido o no corresponde a una persona moral, verifique bien la información y vuelva a capturar.");

        // 13 characters with invalid date (month 99) -> exact legacy message
        var reqInvalidDate = new CreateBeneficiaryMasterRequest
        {
            LegalName = "JUAN PEREZ",
            TaxId = "PEPJ859901XYZ",
            PersonType = "FISICA",
            PostalCode = "64000",
            CompanyId = 1
        };
        var resDate = _createValidator.Validate(reqInvalidDate);
        resDate.IsValid.Should().BeFalse();
        resDate.Errors.Should().Contain(e => e.ErrorMessage == "El RFC de la persona física no contiene una fecha válida en sus datos, verifique bien la información y vuelva a capturar.");
    }

    [Fact]
    public void CreateBeneficiary_PersonaMoral_WithFisicaMismatchOrInvalidDate_FailsWithExactLegacyMessage()
    {
        // 12 characters with FISICA person type -> exact legacy message
        var reqFisicaMismatch = new CreateBeneficiaryMasterRequest
        {
            LegalName = "EMPRESA SA DE CV",
            TaxId = "ESA900101ABC",
            PersonType = "FISICA",
            PostalCode = "64000",
            CompanyId = 1
        };
        var resFisica = _createValidator.Validate(reqFisicaMismatch);
        resFisica.IsValid.Should().BeFalse();
        resFisica.Errors.Should().Contain(e => e.ErrorMessage == "El RFC registrado no es válido o no corresponde a una persona física, verifique bien la información y vuelva a capturar.");

        // 12 characters with invalid date (day 99) -> exact legacy message
        var reqInvalidDate = new CreateBeneficiaryMasterRequest
        {
            LegalName = "EMPRESA SA DE CV",
            TaxId = "ESA900199ABC",
            PersonType = "MORAL",
            PostalCode = "64000",
            CompanyId = 1
        };
        var resDate = _createValidator.Validate(reqInvalidDate);
        resDate.IsValid.Should().BeFalse();
        resDate.Errors.Should().Contain(e => e.ErrorMessage == "El RFC de la persona moral no contiene una fecha válida en sus datos, verifique bien la información y vuelva a capturar.");
    }

    [Fact]
    public void CreateBeneficiary_WhenCustomerWithoutIngresoOrTraslado_FailsWithExactLegacyMessage()
    {
        var request = new CreateBeneficiaryMasterRequest
        {
            LegalName = "CLIENTE COMERCIAL SA",
            TaxId = "CCO950101AB1",
            PersonType = "MORAL",
            PostalCode = "64000",
            IsCustomer = true,
            TimbrarCcpIngreso = false,
            TimbrarCcpTraslado = false,
            CompanyId = 1
        };

        var result = _createValidator.Validate(request);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.ErrorMessage == "Timbrado Ingreso o Traslado es requerido. Si el Beneficiario es tipo cliente debe especificar si su timbrado será tipo ingreso, o traslado o ambos.");
    }

    [Fact]
    public void CreateBeneficiary_WhenForeignWithoutTaxId_FailsWithExactLegacyMessage()
    {
        var request = new CreateBeneficiaryMasterRequest
        {
            LegalName = "GLOBAL LOGISTICS CORP",
            TaxId = "GLO950101AB1",
            PersonType = "MORAL",
            PostalCode = "64000",
            Nationality = "ESTADOUNIDENSE",
            ForeignTaxId = "",
            CompanyId = 1
        };

        var result = _createValidator.Validate(request);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.ErrorMessage == "El registro tributario es requerido");
    }

    [Fact]
    public async Task CreateBeneficiary_WithPortalCredentialsAndVendorDetails_PersistsCorrectly()
    {
        var (service, db) = CreateBeneficiaryService(nameof(CreateBeneficiary_WithPortalCredentialsAndVendorDetails_PersistsCorrectly));

        var request = new CreateBeneficiaryMasterRequest
        {
            BeneficiaryCode = "PROV-MTTO-001",
            LegalName = "REFACCIONES Y TALLERES SA DE CV",
            CommercialName = "REFACCIONES VORTEX",
            TaxId = "RTA950101XYZ",
            PersonType = "MORAL",
            Nationality = "MEXICANA",
            IsVendor = true,
            PortalAccessEnabled = true,
            PortalUser = "portal_rta",
            PortalPassword = "SecurePassword123!",
            AdditionalEmail = "pagos_taller@refacciones.com",
            VendorDescription = "Proveedor autorizado de mantenimiento de tractos y refacciones",
            PostalCode = "64000",
            CompanyId = 1
        };

        var result = await service.CreateBeneficiaryAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.PortalAccessEnabled.Should().BeTrue();
        result.Value.PortalUser.Should().Be("portal_rta");
        result.Value.AdditionalEmail.Should().Be("pagos_taller@refacciones.com");
        result.Value.VendorDescription.Should().Be("Proveedor autorizado de mantenimiento de tractos y refacciones");

        var persisted = await db.BeneficiaryMasters.FirstOrDefaultAsync(b => b.BeneficiaryCode == "PROV-MTTO-001");
        persisted.Should().NotBeNull();
        persisted!.PortalAccessEnabled.Should().BeTrue();
        persisted.PortalPassword.Should().Be("SecurePassword123!");
    }

    [Fact]
    public async Task DeleteBeneficiary_WhenLinkedToInvoicesOrOrdersOrAgreements_FailsWithExactLegacyMessages()
    {
        var (service, db) = CreateBeneficiaryService(nameof(DeleteBeneficiary_WhenLinkedToInvoicesOrOrdersOrAgreements_FailsWithExactLegacyMessages));

        var ben1 = new BeneficiaryMaster { LegalName = "PROVEEDOR UNO", TaxId = "PUN950101AA1", CompanyId = 1, Status = "ACTIVO" };
        var ben2 = new BeneficiaryMaster { LegalName = "CLIENTE DOS", TaxId = "CDO950101AA2", CompanyId = 1, Status = "ACTIVO" };
        var ben3 = new BeneficiaryMaster { LegalName = "CLIENTE TRES", TaxId = "CTR950101AA3", CompanyId = 1, Status = "ACTIVO" };
        db.BeneficiaryMasters.AddRange(ben1, ben2, ben3);
        await db.SaveChangesAsync();

        // Ben 1 linked to Invoice
        db.FreightInvoices.Add(new FreightInvoice { CustomerId = ben1.Id, CustomerRfc = "PUN950101AA1", CompanyId = 1, Folio = "F-001" });
        // Ben 2 linked to Order
        db.CustomerShippingOrders.Add(new CustomerShippingOrder { CustomerId = ben2.Id, Folio = "ORD-001" });
        // Ben 3 linked to Agreement
        db.CommercialSalesAgreements.Add(new CommercialSalesAgreement { CrmCompanyAccountId = ben3.Id, CompanyId = 1, AgreementFolio = "CONV-001" });

        await db.SaveChangesAsync();

        // 1. Invoices -> Code 99 legacy message
        var res1 = await service.DeleteBeneficiaryAsync(ben1.Id, 1);
        res1.IsSuccess.Should().BeFalse();
        res1.Error.Should().Be("No puede eliminar este Beneficiario porque se encuentra ligado a una factura");

        // 2. Orders -> Code 88 legacy message
        var res2 = await service.DeleteBeneficiaryAsync(ben2.Id, 1);
        res2.IsSuccess.Should().BeFalse();
        res2.Error.Should().Be("No puede eliminar este Beneficiario porque se encuentra ligado a un pedido");

        // 3. Agreements -> Code 77 legacy message
        var res3 = await service.DeleteBeneficiaryAsync(ben3.Id, 1);
        res3.IsSuccess.Should().BeFalse();
        res3.Error.Should().Be("No puede eliminar este Beneficiario porque se encuentra ligado a un convenio de venta");
    }

    [Fact]
    public async Task CreateRouteRate_ValidationsAndHappyPath_WorkAsExpected()
    {
        var (service, db) = CreateBeneficiaryService(nameof(CreateRouteRate_ValidationsAndHappyPath_WorkAsExpected));

        var ben = new BeneficiaryMaster { LegalName = "TRANSPORTISTA FLETERO", TaxId = "TFL950101AA1", CompanyId = 1, Status = "ACTIVO" };
        db.BeneficiaryMasters.Add(ben);
        await db.SaveChangesAsync();

        // 1. Without beneficiary id
        var v1 = _routeRateValidator.Validate(new CreateBeneficiaryRouteRateRequest { BeneficiaryId = 0, OriginLocalityName = "MONTERREY", DestinationLocalityName = "NUEVO LAREDO", RateAmount = 5000m, ExchangeRate = 1m });
        v1.IsValid.Should().BeFalse();
        v1.Errors.Should().Contain(e => e.ErrorMessage == "Para guardar la tarifa, debe guardar el beneficiario primero");

        // 2. Without origin
        var v2 = _routeRateValidator.Validate(new CreateBeneficiaryRouteRateRequest { BeneficiaryId = ben.Id, OriginLocalityName = "", DestinationLocalityName = "NUEVO LAREDO", RateAmount = 5000m, ExchangeRate = 1m });
        v2.IsValid.Should().BeFalse();
        v2.Errors.Should().Contain(e => e.ErrorMessage == "Para guardar la tarifa, es necesario capturar la localidad de Origen");

        // 3. Without destination
        var v3 = _routeRateValidator.Validate(new CreateBeneficiaryRouteRateRequest { BeneficiaryId = ben.Id, OriginLocalityName = "MONTERREY", DestinationLocalityName = "", RateAmount = 5000m, ExchangeRate = 1m });
        v3.IsValid.Should().BeFalse();
        v3.Errors.Should().Contain(e => e.ErrorMessage == "Para guardar la tarifa, es necesario capturar la localidad de Destino");

        // 4. Rate < 1
        var v4 = _routeRateValidator.Validate(new CreateBeneficiaryRouteRateRequest { BeneficiaryId = ben.Id, OriginLocalityName = "MONTERREY", DestinationLocalityName = "NUEVO LAREDO", RateAmount = 0.5m, ExchangeRate = 1m });
        v4.IsValid.Should().BeFalse();
        v4.Errors.Should().Contain(e => e.ErrorMessage == "Para guardar la tarifa, es necesario capturar el importe");

        // 5. Exchange rate < 1
        var v5 = _routeRateValidator.Validate(new CreateBeneficiaryRouteRateRequest { BeneficiaryId = ben.Id, OriginLocalityName = "MONTERREY", DestinationLocalityName = "NUEVO LAREDO", RateAmount = 5000m, ExchangeRate = 0m });
        v5.IsValid.Should().BeFalse();
        v5.Errors.Should().Contain(e => e.ErrorMessage == "Para guardar la tarifa, es necesario capturar el tipo de cambio");

        // 6. Happy path: Create route rate
        var createReq = new CreateBeneficiaryRouteRateRequest
        {
            BeneficiaryId = ben.Id,
            OriginLocalityId = 10,
            OriginLocalityName = "MONTERREY",
            DestinationLocalityId = 20,
            DestinationLocalityName = "NUEVO LAREDO",
            RateAmount = 14500.50m,
            Currency = "MXN",
            ExchangeRate = 1.0m,
            CompanyId = 1
        };

        var created = await service.CreateRouteRateAsync(createReq);
        created.IsSuccess.Should().BeTrue();
        created.Value.Should().NotBeNull();
        created.Value!.OriginLocalityName.Should().Be("MONTERREY");
        created.Value.DestinationLocalityName.Should().Be("NUEVO LAREDO");
        created.Value.RateAmount.Should().Be(14500.50m);

        // 7. List route rates
        var list = await service.GetRouteRatesAsync(ben.Id, 1);
        list.IsSuccess.Should().BeTrue();
        list.Value.Should().HaveCount(1);
        list.Value![0].RateAmount.Should().Be(14500.50m);

        // 8. Delete route rate
        var deleted = await service.DeleteRouteRateAsync(created.Value.Id, ben.Id, 1);
        deleted.IsSuccess.Should().BeTrue();

        var listAfter = await service.GetRouteRatesAsync(ben.Id, 1);
        listAfter.IsSuccess.Should().BeTrue();
        listAfter.Value.Should().BeEmpty();
    }
}
