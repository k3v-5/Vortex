using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;
using Vortex.Application.Features.SubcontractorCarriers;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;

namespace Vortex.Tests.Features;

public partial class SubcontractorCarrierTests : IDisposable
{
    internal readonly VortexDbContext _context;
    internal readonly Mock<ITenantPolicyProvider> _policyProviderMock;
    internal readonly SubcontractorCarrierService _service;
    internal readonly DefaultSubcontractorCarrierPolicy _defaultPolicy;
    internal readonly StrictProfileSubcontractorCarrierPolicy _specializedPolicy;

    public SubcontractorCarrierTests()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        _context = new VortexDbContext(options);
        _policyProviderMock = new Mock<ITenantPolicyProvider>();
        _defaultPolicy = new DefaultSubcontractorCarrierPolicy();
        _specializedPolicy = new StrictProfileSubcontractorCarrierPolicy();

        _policyProviderMock
            .Setup(p => p.GetPolicy<ISubcontractorCarrierPolicy>(1))
            .Returns(_defaultPolicy);

        _policyProviderMock
            .Setup(p => p.GetPolicy<ISubcontractorCarrierPolicy>(2))
            .Returns(_specializedPolicy);

        _service = new SubcontractorCarrierService(
            _context,
            _policyProviderMock.Object,
            NullLogger<SubcontractorCarrierService>.Instance,
            new CreateSubcontractorCarrierRequestValidator(),
            new UpdateSubcontractorCarrierRequestValidator(),
            new CreateSubcontractorBankAccountRequestValidator(),
            new AssignSubcontractorVehicleRequestValidator(),
            new CreateSubcontractorTripAgreementRequestValidator(),
            new RequestSubcontractorAdvanceRequestValidator(),
            new ReconcileTripInvoiceRequestValidator()
        );
    }

    public void Dispose()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }

    [Fact]
    public async Task Company1_CreateCarrier_Success()
    {

        var req = new CreateSubcontractorCarrierRequest(
            CompanyId: 1,
            Code: "PERM-001",
            LegalName: "Transportes Hombre Camión SA de CV",
            TradeName: "Fletes Express HC",
            Rfc: "THC210815AA1",
            TaxRegime: "601",
            PostalCode: "64000",
            Street: "Av. Universidad",
            ExteriorNumber: "123",
            InteriorNumber: null,
            Neighborhood: "Anáhuac",
            Municipality: "San Nicolás",
            State: "Nuevo León",
            PhoneNumber: "8181234567",
            Email: "contacto@expresshc.com",
            SctPermitType: "TPAF01",
            SctPermitNumber: "SCT-NL-8849",
            DefaultCommissionPercentage: 10.0m,
            AllowsAdvances: true,
            AllowsFuelVouchers: true
        );

        var result = await _service.CreateCarrierAsync(req, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.Code.Should().Be("PERM-001");
        result.Value.LegalName.Should().Be("Transportes Hombre Camión SA de CV");
        result.Value.SecurityHashSha256.Should().NotBeNullOrWhiteSpace();
        result.Value.Status.Should().Be(SubcontractorCarrierStatus.Active);
    }

    [Fact]
    public async Task Company2_CreateCarrier_InvalidRfc_ReturnsFailure()
    {

        var req = new CreateSubcontractorCarrierRequest(
            CompanyId: 2,
            Code: "PERM-002",
            LegalName: "Logística Fletes del Golfo",
            TradeName: "Fletes Golfo",
            Rfc: "RFC_INVALIDO_XYZ",
            TaxRegime: "601",
            PostalCode: "89000",
            Street: "Calle Hidalgo",
            ExteriorNumber: "500",
            InteriorNumber: null,
            Neighborhood: "Centro",
            Municipality: "Tampico",
            State: "Tamaulipas",
            PhoneNumber: "8331234567",
            Email: "golfo@fletes.com",
            SctPermitType: "TPAF01",
            SctPermitNumber: "SCT-TAM-1122",
            DefaultCommissionPercentage: 12.0m,
            AllowsAdvances: true,
            AllowsFuelVouchers: true
        );

        var result = await _service.CreateCarrierAsync(req, CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("RFC");
    }

    [Fact]
    public async Task Company2_CreateCarrier_MissingSctPermit_ReturnsFailure()
    {

        var req = new CreateSubcontractorCarrierRequest(
            CompanyId: 2,
            Code: "PERM-003",
            LegalName: "Auto Transportes Fronterizos SA",
            TradeName: "Fronterizos",
            Rfc: "ATF180512KK9",
            TaxRegime: "601",
            PostalCode: "88000",
            Street: "Av. Reforma",
            ExteriorNumber: "200",
            InteriorNumber: null,
            Neighborhood: "Juárez",
            Municipality: "Nuevo Laredo",
            State: "Tamaulipas",
            PhoneNumber: "8671122334",
            Email: "frontera@trans.com",
            SctPermitType: "",
            SctPermitNumber: "",
            DefaultCommissionPercentage: 10.0m,
            AllowsAdvances: true,
            AllowsFuelVouchers: true
        );

        var result = await _service.CreateCarrierAsync(req, CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("permiso federal");
    }

    [Fact]
    public async Task Company1_AssignVehicle_Success()
    {

        var carrier = new SubcontractorCarrier
        {
            CompanyId = 1,
            Code = "PERM-010",
            LegalName = "Fletes Regionales SA",
            Rfc = "FRE101010AB1",
            Status = SubcontractorCarrierStatus.Active
        };
        _context.SubcontractorCarriers.Add(carrier);
        await _context.SaveChangesAsync();

        var req = new AssignSubcontractorVehicleRequest(
            SubcontractorCarrierId: carrier.Id,
            AssignmentOrderId: 101,
            UnitEconomicNumber: "ECO-P01",
            UnitPlate: "78-AA-1A",
            UnitYear: "2023",
            VehicleConfiguration: "T3S2",
            InsuranceCompany: "Qualitas Seguros",
            InsurancePolicyNumber: "POL-998877",
            InsuranceExpirationUtc: DateTime.UtcNow.AddMonths(6),
            OperatorFullName: "Juan Pérez Camionero",
            OperatorRfc: "PECJ850101XYZ",
            OperatorLicenseNumber: "LIC-FED-998811",
            Trailer1Plate: "01-TY-2A",
            Trailer1Subtype: "Caja Seca 53ft",
            Trailer2Plate: null,
            Trailer2Subtype: null
        );

        var result = await _service.AssignVehicleAsync(req, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.UnitEconomicNumber.Should().Be("ECO-P01");
        result.Value.OperatorFullName.Should().Be("Juan Pérez Camionero");
        result.Value.IsInsuranceExpired.Should().BeFalse();
    }

    [Fact]
    public async Task Company2_AssignVehicle_ExpiredInsurance_ReturnsFailure()
    {

        var carrier = new SubcontractorCarrier
        {
            CompanyId = 2,
            Code = "PERM-020",
            LegalName = "Logística Internacional del Bravo",
            Rfc = "LIB190101AA2",
            Status = SubcontractorCarrierStatus.Active
        };
        _context.SubcontractorCarriers.Add(carrier);
        await _context.SaveChangesAsync();

        var req = new AssignSubcontractorVehicleRequest(
            SubcontractorCarrierId: carrier.Id,
            AssignmentOrderId: 102,
            UnitEconomicNumber: "ECO-P02",
            UnitPlate: "88-BB-2B",
            UnitYear: "2020",
            VehicleConfiguration: "T3S2",
            InsuranceCompany: "Seguros Banorte",
            InsurancePolicyNumber: "POL-VENCIDA-123",
            InsuranceExpirationUtc: DateTime.UtcNow.AddDays(-10),
            OperatorFullName: "Carlos Conductor",
            OperatorRfc: "COCC900202H11",
            OperatorLicenseNumber: "LIC-FED-554433",
            Trailer1Plate: "02-TY-3B",
            Trailer1Subtype: "Plataforma 40ft",
            Trailer2Plate: null,
            Trailer2Subtype: null
        );

        var result = await _service.AssignVehicleAsync(req, CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("PERMISIONARIO_POLIZA_SEGURO_VIGENTE_OBLIGATORIA");
    }

}
