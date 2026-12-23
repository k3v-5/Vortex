using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Application.Validators;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Vortex.Tests.Features;

public class TravelExpenseTests
{
    internal static (VortexDbContext Context, ITravelExpenseService Service, ITenantPolicyProvider PolicyProvider) CreateTestEnvironment(int companyId = 1)
    {
        var services = new ServiceCollection();
        var dbName = Guid.NewGuid().ToString();
        services.AddDbContext<VortexDbContext>(options =>
            options.UseInMemoryDatabase(dbName));

        services.AddScoped<ITenantContext>(_ =>
        {
            var tc = new TenantContext();
            tc.SetTenant(companyId);
            return tc;
        });

        services.AddTransient<DefaultTravelExpensePolicy>();
        services.AddTransient<StrictProfileTravelExpensePolicy>();
        services.AddScoped<ITenantPolicyProvider, TenantPolicyProvider>();

        services.AddScoped<IValidator<CreateTravelExpenseAdvanceRequest>, CreateTravelExpenseAdvanceRequestValidator>();
        services.AddScoped<IValidator<AuthorizeTravelExpenseAdvanceRequest>, AuthorizeTravelExpenseAdvanceRequestValidator>();
        services.AddScoped<IValidator<CreateTravelExpenseDisbursementRequest>, CreateTravelExpenseDisbursementRequestValidator>();
        services.AddScoped<IValidator<RegisterTravelExpenseVoucherRequest>, RegisterTravelExpenseVoucherRequestValidator>();
        services.AddScoped<IValidator<VerifyVoucherOperationalRequest>, VerifyVoucherOperationalRequestValidator>();
        services.AddScoped<IValidator<VerifyVoucherAccountingRequest>, VerifyVoucherAccountingRequestValidator>();

        services.AddScoped<ITravelExpenseService, TravelExpenseService>();

        var provider = Vortex.Tests.Helpers.TenantTestRuleHelper.AddStrictProfileCache(services, 2).BuildServiceProvider();
        var context = provider.GetRequiredService<VortexDbContext>();
        var service = provider.GetRequiredService<ITravelExpenseService>();
        var policyProvider = provider.GetRequiredService<ITenantPolicyProvider>();

        return (context, service, policyProvider);
    }

    [Fact]
    public async Task CreateAdvance_ValidRequest_CreatesSuccessfullyWithCanonicalFolio()
    {
        var (context, service, _) = CreateTestEnvironment(companyId: 1);

        var request = new CreateTravelExpenseAdvanceRequest(
            EmployeeId: 101,
            EmployeeNumber: "OP-450",
            EmployeeFullName: "Juan Pérez García",
            VehicleUnitCode: "TR-102",
            TrailerNumber: "REM-088",
            TripAssignmentFolio: "ASIG-2026-0042",
            OriginCity: "Monterrey, N.L.",
            DestinationCity: "Querétaro, QRO.",
            EstimatedTripDays: 4,
            RequestedAmount: 7500.00m,
            DepartureDateUtc: DateTime.UtcNow.AddDays(1),
            EstimatedReturnDateUtc: DateTime.UtcNow.AddDays(5),
            Purpose: "Flete de autopartes y pernocta en patio logístico",
            Notes: "Ruta 57 por cuota"
        );

        var result = await service.CreateAdvanceAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.Folio.Should().StartWith("VIAT-");
        result.Value.EmployeeFullName.Should().Be("Juan Pérez García");
        result.Value.RequestedAmount.Should().Be(7500.00m);
        result.Value.Status.Should().Be(TravelExpenseStatus.Solicitado);
        result.Value.RequiresDualAuthorization.Should().BeFalse(); 
    }

    [Fact]
    public async Task CreateAdvance_ZeroOrNegativeAmount_FailsValidation()
    {
        var (_, service, _) = CreateTestEnvironment(companyId: 1);

        var request = new CreateTravelExpenseAdvanceRequest(
            EmployeeId: 101,
            EmployeeNumber: "OP-450",
            EmployeeFullName: "Juan Pérez García",
            VehicleUnitCode: "TR-102",
            TrailerNumber: "REM-088",
            TripAssignmentFolio: "ASIG-2026-0042",
            OriginCity: "Monterrey",
            DestinationCity: "Laredo",
            EstimatedTripDays: 2,
            RequestedAmount: 0m, 
            DepartureDateUtc: DateTime.UtcNow.AddDays(1),
            EstimatedReturnDateUtc: DateTime.UtcNow.AddDays(3),
            Purpose: "Entrega urgente",
            Notes: ""
        );

        var result = await service.CreateAdvanceAsync(request);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("El monto solicitado de viáticos debe ser mayor a cero");
    }

    [Fact]
    public async Task AuthorizeAdvance_UnderThresholdE1_SucceedsWithSingleAuthorizer()
    {
        var (_, service, _) = CreateTestEnvironment(companyId: 1);

        var createResult = await service.CreateAdvanceAsync(new CreateTravelExpenseAdvanceRequest(
            EmployeeId: 102,
            EmployeeNumber: "OP-502",
            EmployeeFullName: "Carlos Mendoza Silva",
            VehicleUnitCode: "TR-204",
            TrailerNumber: "REM-105",
            TripAssignmentFolio: "ASIG-2026-0099",
            OriginCity: "CDMX",
            DestinationCity: "Guadalajara",
            EstimatedTripDays: 3,
            RequestedAmount: 10000.00m,
            DepartureDateUtc: DateTime.UtcNow.AddDays(1),
            EstimatedReturnDateUtc: DateTime.UtcNow.AddDays(4),
            Purpose: "Ruta occidente",
            Notes: ""
        ));

        createResult.IsSuccess.Should().BeTrue();
        var advanceId = createResult.Value.Id;

        var authRequest = new AuthorizeTravelExpenseAdvanceRequest(
            AuthorizedAmount: 10000.00m,
            FirstAuthorizer: "jefe.trafico",
            SecondAuthorizer: null,
            Notes: "Aprobado viaje estándar"
        );

        var authResult = await service.AuthorizeAdvanceAsync(advanceId, authRequest);

        authResult.IsSuccess.Should().BeTrue();
        authResult.Value.Status.Should().Be(TravelExpenseStatus.Autorizado);
        authResult.Value.AuthorizedAmount.Should().Be(10000.00m);
        authResult.Value.FirstAuthorizer.Should().Be("jefe.trafico");
        authResult.Value.DigitalSignatureSha256.Should().HaveLength(64);
    }

    [Fact]
    public async Task AuthorizeAdvance_OverThresholdE2_RequiresDualAuthorization_FailsIfSecondAuthorizerMissing()
    {
        var (_, service, _) = CreateTestEnvironment(companyId: 2);

        var createResult = await service.CreateAdvanceAsync(new CreateTravelExpenseAdvanceRequest(
            EmployeeId: 201,
            EmployeeNumber: "OP-B1-001",
            EmployeeFullName: "Roberto Garza Treviño",
            VehicleUnitCode: "T-FAST-01",
            TrailerNumber: "VTXSEC-53-01",
            TripAssignmentFolio: "ASIG-XB-501",
            OriginCity: "Monterrey, N.L.",
            DestinationCity: "Laredo, TX",
            EstimatedTripDays: 5,
            RequestedAmount: 12000.00m,
            DepartureDateUtc: DateTime.UtcNow.AddDays(1),
            EstimatedReturnDateUtc: DateTime.UtcNow.AddDays(6),
            Purpose: "Cruce transfronterizo HazMat",
            Notes: "Seguridad nivel 4"
        ));

        createResult.IsSuccess.Should().BeTrue();
        createResult.Value.RequiresDualAuthorization.Should().BeTrue(); 

        var authRequest = new AuthorizeTravelExpenseAdvanceRequest(
            AuthorizedAmount: 12000.00m,
            FirstAuthorizer: "gerente.operaciones",
            SecondAuthorizer: null, 
            Notes: "Intento de aprobación unilateral"
        );

        var authResult = await service.AuthorizeAdvanceAsync(createResult.Value.Id, authRequest);

        authResult.IsSuccess.Should().BeFalse();
        authResult.Error.Should().Contain("TRAVEL_EXPENSE_DUAL_AUTHORIZATION_REQUIRED");
    }

    [Fact]
    public async Task AuthorizeAdvance_OverThresholdE2_SameAuthorizers_FailsDistinctUsersValidation()
    {
        var (_, service, _) = CreateTestEnvironment(companyId: 2);

        var createResult = await service.CreateAdvanceAsync(new CreateTravelExpenseAdvanceRequest(
            EmployeeId: 201,
            EmployeeNumber: "OP-B1-001",
            EmployeeFullName: "Roberto Garza Treviño",
            VehicleUnitCode: "T-FAST-01",
            TrailerNumber: "VTXSEC-53-01",
            TripAssignmentFolio: "ASIG-XB-502",
            OriginCity: "Monterrey",
            DestinationCity: "Laredo",
            EstimatedTripDays: 4,
            RequestedAmount: 11000.00m,
            DepartureDateUtc: DateTime.UtcNow.AddDays(1),
            EstimatedReturnDateUtc: DateTime.UtcNow.AddDays(5),
            Purpose: "Cruce transfronterizo",
            Notes: ""
        ));

        var authRequest = new AuthorizeTravelExpenseAdvanceRequest(
            AuthorizedAmount: 11000.00m,
            FirstAuthorizer: "director.operaciones",
            SecondAuthorizer: "director.operaciones", 
            Notes: "Auto-aprobación dual prohibida"
        );

        var authResult = await service.AuthorizeAdvanceAsync(createResult.Value.Id, authRequest);

        authResult.IsSuccess.Should().BeFalse();
        authResult.Error.Should().Contain("DUAL_AUTHORIZATION_DISTINCT_USERS");
    }

    [Fact]
    public async Task AuthorizeAdvance_OverThresholdE2_ValidDualAuthorizers_SucceedsAndGeneratesSha256Signature()
    {
        var (_, service, _) = CreateTestEnvironment(companyId: 2);

        var createResult = await service.CreateAdvanceAsync(new CreateTravelExpenseAdvanceRequest(
            EmployeeId: 202,
            EmployeeNumber: "OP-B1-002",
            EmployeeFullName: "Alejandro Villarreal Santos",
            VehicleUnitCode: "T-FAST-02",
            TrailerNumber: "VTXSEC-53-02",
            TripAssignmentFolio: "ASIG-XB-503",
            OriginCity: "Saltillo, Coah.",
            DestinationCity: "San Antonio, TX",
            EstimatedTripDays: 6,
            RequestedAmount: 14000.00m,
            DepartureDateUtc: DateTime.UtcNow.AddDays(1),
            EstimatedReturnDateUtc: DateTime.UtcNow.AddDays(7),
            Purpose: "Exportación automotriz con escolta",
            Notes: ""
        ));

        var authRequest = new AuthorizeTravelExpenseAdvanceRequest(
            AuthorizedAmount: 13500.00m,
            FirstAuthorizer: "gerente.trafico",
            SecondAuthorizer: "director.finanzas",
            Notes: "Aprobación ejecutiva dual conforme a política Seguridad"
        );

        var authResult = await service.AuthorizeAdvanceAsync(createResult.Value.Id, authRequest);

        authResult.IsSuccess.Should().BeTrue();
        authResult.Value.Status.Should().Be(TravelExpenseStatus.Autorizado);
        authResult.Value.AuthorizedAmount.Should().Be(13500.00m);
        authResult.Value.FirstAuthorizer.Should().Be("gerente.trafico");
        authResult.Value.SecondAuthorizer.Should().Be("director.finanzas");
        authResult.Value.DigitalSignatureSha256.Should().HaveLength(64);
        authResult.Value.DigitalSignatureSha256.Should().MatchRegex("^[a-f0-9]{64}$");
    }

    [Fact]
    public async Task DisburseAdvance_ValidRequest_RegistersDisbursementAndUpdatesStatus()
    {
        var (_, service, _) = CreateTestEnvironment(companyId: 1);

        var createResult = await service.CreateAdvanceAsync(new CreateTravelExpenseAdvanceRequest(
            EmployeeId: 103,
            EmployeeNumber: "OP-503",
            EmployeeFullName: "Esteban Morales",
            VehicleUnitCode: "TR-301",
            TrailerNumber: "REM-301",
            TripAssignmentFolio: "ASIG-1001",
            OriginCity: "QRO",
            DestinationCity: "SLP",
            EstimatedTripDays: 2,
            RequestedAmount: 5000.00m,
            DepartureDateUtc: DateTime.UtcNow.AddDays(1),
            EstimatedReturnDateUtc: DateTime.UtcNow.AddDays(3),
            Purpose: "Ruta bajío",
            Notes: ""
        ));

        await service.AuthorizeAdvanceAsync(createResult.Value.Id, new AuthorizeTravelExpenseAdvanceRequest(
            AuthorizedAmount: 5000.00m,
            FirstAuthorizer: "supervisor.patio",
            SecondAuthorizer: null,
            Notes: "Aprobado"
        ));

        var disbRequest = new CreateTravelExpenseDisbursementRequest(
            PaymentMethod: DisbursementMethod.SpeiTransfer,
            BankKey: "BBVA",
            BankAccountNumber: "012345678901234567",
            DisbursedAmount: 5000.00m,
            TransactionReference: "SPEI-BBVA-994821",
            DisbursedBy: "tesoreria.operativa",
            Notes: "Dispersión electrónica vía banca en línea"
        );

        var disbResult = await service.DisburseAdvanceAsync(createResult.Value.Id, disbRequest);

        disbResult.IsSuccess.Should().BeTrue();
        disbResult.Value.DisbursementFolio.Should().StartWith("DISP-");
        disbResult.Value.DisbursedAmount.Should().Be(5000.00m);

        var advance = await service.GetAdvanceByIdAsync(createResult.Value.Id);
        advance.Value.Status.Should().Be(TravelExpenseStatus.Dispersado);
        advance.Value.DisbursedAmount.Should().Be(5000.00m);
        advance.Value.BalanceDifference.Should().Be(5000.00m); 
    }

    [Fact]
    public async Task DisburseAdvance_WhenNotAuthorized_Fails()
    {
        var (_, service, _) = CreateTestEnvironment(companyId: 1);

        var createResult = await service.CreateAdvanceAsync(new CreateTravelExpenseAdvanceRequest(
            EmployeeId: 104,
            EmployeeNumber: "OP-504",
            EmployeeFullName: "Miguel Ángel Ruiz",
            VehicleUnitCode: "TR-302",
            TrailerNumber: "REM-302",
            TripAssignmentFolio: "ASIG-1002",
            OriginCity: "CDMX",
            DestinationCity: "Puebla",
            EstimatedTripDays: 1,
            RequestedAmount: 3000.00m,
            DepartureDateUtc: DateTime.UtcNow.AddDays(1),
            EstimatedReturnDateUtc: DateTime.UtcNow.AddDays(2),
            Purpose: "Ruta corta",
            Notes: ""
        ));

        var disbRequest = new CreateTravelExpenseDisbursementRequest(
            PaymentMethod: DisbursementMethod.EfectivoCajaChica,
            BankKey: "",
            BankAccountNumber: "",
            DisbursedAmount: 3000.00m,
            TransactionReference: "CAJA-001",
            DisbursedBy: "cajera.patio",
            Notes: "Intento antes de autorización"
        );

        var disbResult = await service.DisburseAdvanceAsync(createResult.Value.Id, disbRequest);

        disbResult.IsSuccess.Should().BeFalse();
        disbResult.Error.Should().Contain("El anticipo debe estar en estatus Autorizado");
    }
}
