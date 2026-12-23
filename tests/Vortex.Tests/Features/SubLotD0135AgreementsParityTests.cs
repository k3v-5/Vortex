using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Features.CommercialAgreementsPricing.Dtos;
using Vortex.Application.Features.SavingsAndLoans.DTOs;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD0135AgreementsParityTests
{
    private static VortexDbContext CreateDbContext(string name, int companyId = 1)
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"{name}_{Guid.NewGuid()}")
            .Options;
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentCompanyId).Returns(companyId);
        tenantMock.Setup(t => t.CurrentUser).Returns("TEST_USER");
        return new VortexDbContext(options, tenantMock.Object);
    }

    [Fact]
    public async Task AbcConveniosV2_Should_CalculateRoundingNotesEnforceGuardsAndRespectAuthParam()
    {
        using var db = CreateDbContext("D0135_ConveniosV2", 1);
        var service = new SavingsAndLoansService(db, Mock.Of<ITenantPolicyProvider>(), NullLogger<SavingsAndLoansService>.Instance);

        var ceilingCase = await service.CalculatePromissoryNotesLegacyAsync(new CalculatePromissoryNotesRequest(
            1000m, 0m, 0, 260m, true, "SEMANAL", new DateTime(2026, 1, 5, 0, 0, 0, DateTimeKind.Utc)));
        ceilingCase.IsSuccess.Should().BeTrue();
        ceilingCase.Value!.ComputedNoPagares.Should().Be(4);
        ceilingCase.Value.Schedule.Should().HaveCount(4);

        var truncateCase = await service.CalculatePromissoryNotesLegacyAsync(new CalculatePromissoryNotesRequest(
            1000m, 0m, 0, 380m, true, "SEMANAL", new DateTime(2026, 1, 5, 0, 0, 0, DateTimeKind.Utc)));
        truncateCase.IsSuccess.Should().BeTrue();
        truncateCase.Value!.ComputedNoPagares.Should().Be(2);

        var terminated = await service.SaveOperatorLoanAgreementLegacyAsync(new SaveOperatorLoanAgreementLegacyRequest(
            0, 1, "ANTICIPO", DateTime.UtcNow, 5000m, 5000m, false, null, null, null, 77, "OPERADOR BAJA", true, true, 5, "SEMANAL", DateTime.UtcNow, "Obs", false, 0m, 1000m),
            1, "ADMIN");
        terminated.IsSuccess.Should().BeFalse();
        terminated.Error.Should().Be("Este operador se encuentra dado de Baja");

        var missingAccounts = await service.SaveOperatorLoanAgreementLegacyAsync(new SaveOperatorLoanAgreementLegacyRequest(
            0, 1, "ANTICIPO", DateTime.UtcNow, 5000m, 5000m, false, null, null, null, 77, "OPERADOR ACTIVO", false, false, 5, "SEMANAL", DateTime.UtcNow, "Obs", false, 0m, 1000m),
            1, "ADMIN");
        missingAccounts.IsSuccess.Should().BeFalse();
        missingAccounts.Error.Should().Be("Favor de capturar las cuentas correspondientes del trabajador ");

        var badDepositAmount = await service.SaveOperatorLoanAgreementLegacyAsync(new SaveOperatorLoanAgreementLegacyRequest(
            0, 1, "DEPOSITO", DateTime.UtcNow, 5000m, 5000m, false, null, null, null, 77, "OPERADOR ACTIVO", false, true, 5, "SEMANAL", DateTime.UtcNow, "Obs", false, 0m, 1000m,
            DepositReceiptId: 901, DepositAmount: 4500m, DepositOperatorId: 77),
            1, "ADMIN");
        badDepositAmount.IsSuccess.Should().BeFalse();
        badDepositAmount.Error.Should().Be("EL monto de deposito es diferente al importe del convenio");

        var saved = await service.SaveOperatorLoanAgreementLegacyAsync(new SaveOperatorLoanAgreementLegacyRequest(
            0, 1, "ANTICIPO", DateTime.UtcNow, 4000m, 4000m, false, null, null, null, 77, "OPERADOR ACTIVO", false, true, 4, "QUINCENAL", DateTime.UtcNow, "Convenio prueba", false, 0m, 1000m,
            DepositReceiptId: 901, DepositAmount: 4000m, DepositOperatorId: 77),
            1, "ADMIN");
        saved.IsSuccess.Should().BeTrue();
        saved.Value!.Message.Should().Be("El Registro fue guardado exitosamente");
        saved.Value.Pagares.Should().HaveCount(4);

        var auth = await service.AuthorizeOperatorAgreementLegacyAsync(saved.Value.Id, 1, "GERENTE");
        auth.IsSuccess.Should().BeTrue();
        auth.Value!.IsAuthorized.Should().BeTrue();

        var blockedModify = await service.SuspendOrReactivateOperatorAgreementLegacyAsync(
            new SuspendOrReactivateOperatorAgreementRequest(saved.Value.Id, true, "Suspension temporal", "ADMIN", 1),
            1, "ADMIN");
        blockedModify.IsSuccess.Should().BeFalse();
        blockedModify.Error.Should().Contain("ya se encuentra autorizado, por lo cual no se permiten modificaciones.");

        db.CompanySystemConfigurationParameters.Add(new CompanySystemConfigurationParameter
        {
            CompanyId = 1,
            ParameterKey = "PERMITE_MODIFICAR_CONVENIO_OPERADOR_AUTORIZADO",
            ParameterValue = "true"
        });
        await db.SaveChangesAsync();

        var suspended = await service.SuspendOrReactivateOperatorAgreementLegacyAsync(
            new SuspendOrReactivateOperatorAgreementRequest(saved.Value.Id, true, "Suspension autorizada", "ADMIN", 1),
            1, "ADMIN");
        suspended.IsSuccess.Should().BeTrue();
        suspended.Value!.Estatus.Should().Be("SUSPENDIDO");
        suspended.Value.Pagares.Should().OnlyContain(p => p.Estatus == "SUSPENDIDO");

        var deleted = await service.DeleteOperatorLoanAgreementLegacyAsync(
            new DeleteOperatorLoanAgreementLegacyRequest(saved.Value.Id, "Liquidado por acuerdo", "ADMIN", 1),
            1, "ADMIN");
        deleted.IsSuccess.Should().BeTrue();
        deleted.Value.Should().Be("El Registro fue eliminado exitosamente");
    }

    [Fact]
    public async Task AbcConvenioVentaB1_Should_EnforceCartaPorteKmVarianceDbLimitsCloneDeleteAndDiesel()
    {
        using var db = CreateDbContext("D0135_ConvenioVentaB1", 1);
        db.CompanySystemConfigurationParameters.AddRange(
            new CompanySystemConfigurationParameter { CompanyId = 1, ParameterKey = "CONVENIO_B1_ES_TARIFADO_CATEGORIA", ParameterValue = "true" },
            new CompanySystemConfigurationParameter { CompanyId = 1, ParameterKey = "CONVENIO_B1_ES_AGRUPADO_CONCEPTO_FACTURA", ParameterValue = "true" },
            new CompanySystemConfigurationParameter { CompanyId = 1, ParameterKey = "CONVENIO_B1_IMPORTE_MXN_MAXIMO", ParameterValue = "5000" });
        await db.SaveChangesAsync();

        var service = new CommercialAgreementsPricingService(
            db, Mock.Of<ITenantPolicyProvider>(), NullLogger<CommercialAgreementsPricingService>.Instance);

        var stampConflict = await service.SaveCommercialAgreementB1LegacyAsync(1, new SaveCommercialAgreementB1LegacyRequest(
            0, "CONV-B1-01", "MTY - LAREDO", 10, "CLIENTE B1", DateTime.UtcNow, DateTime.UtcNow.AddMonths(6),
            "UN-01", 1, "MONTERREY", 2, "LAREDO", null, null, 200m, 230m, 225m,
            false, false, false, "NACIONAL", "SECA", "53FT",
            StampCartaPorteIngreso: true, StampCartaPorteTraslado: false, NoStampEmptyDispatch: true,
            false, null, null, null, 1200m, 4m));
        stampConflict.IsSuccess.Should().BeFalse();
        stampConflict.Error.Should().Contain("No se puede seleccionar la opcion \"NoTimbrar\"");

        var missingCategory = await service.SaveCommercialAgreementB1LegacyAsync(1, new SaveCommercialAgreementB1LegacyRequest(
            0, "CONV-B1-01", "MTY - LAREDO", 10, "CLIENTE B1", DateTime.UtcNow, DateTime.UtcNow.AddMonths(6),
            "UN-01", 1, "MONTERREY", 2, "LAREDO", null, null, 200m, 230m, 225m,
            false, false, false, "NACIONAL", "SECA", "53FT",
            true, false, false, false, null, null, null, 1200m, 4m,
            SaleCharges: new List<SaveCommercialAgreementB1SaleChargeInput>
            {
                new("CLIENTE_FACTURA", 1, "FLETE", 11, null, 4000m, 16m, 4m, "MXN", 1m, 1)
            }));
        missingCategory.IsSuccess.Should().BeFalse();
        missingCategory.Error.Should().Be("El campo Categoria es requerido");

        var valid = await service.SaveCommercialAgreementB1LegacyAsync(1, new SaveCommercialAgreementB1LegacyRequest(
            0, "CONV-B1-01", "MTY - LAREDO", 10, "CLIENTE B1", DateTime.UtcNow, DateTime.UtcNow.AddMonths(6),
            "UN-01", 1, "MONTERREY", 2, "LAREDO", null, null, 200m, 200m, 250m,
            false, false, false, "NACIONAL", "SECA", "53FT",
            true, false, false, false, null, null, null, 1200m, 4m,
            SaleCharges: new List<SaveCommercialAgreementB1SaleChargeInput>
            {
                new("CLIENTE_FACTURA", 1, "FLETE", 11, "53FT", 4500m, 16m, 4m, "MXN", 1m, 1)
            },
            CategoryPays: new List<SaveCommercialAgreementB1CategoryPayInput>
            {
                new(1, "TRACTO 53FT", 1800m, "MXN", 1m, 150m, 100m)
            },
            Stretches: new List<SaveCommercialAgreementB1StretchInput>
            {
                new(50, "MTY - SABINAS", 1, false, false, true, false)
            },
            Pickups: new List<SaveCommercialAgreementB1PickupInput>
            {
                new(88, "PLANTA APODACA", 12, 350m, 1)
            }));

        valid.IsSuccess.Should().BeTrue();
        valid.Value!.HasKmVarianceWarning.Should().BeTrue();
        valid.Value.SaleCharges.Should().ContainSingle(c => c.VatAmount == 720m && c.RetentionAmount == 180m && c.TotalAmount == 5040m);

        var cloned = await service.CloneCommercialAgreementB1LegacyAsync(1, new CloneCommercialAgreementB1Request(
            valid.Value.AgreementId, "CONV-B1-CLONE", "MTY - LAREDO CLON", 1, "ADMIN"));
        cloned.IsSuccess.Should().BeTrue();
        cloned.Value!.AgreementFolio.Should().Be("CONV-B1-CLONE");
        cloned.Value.Stretches.Should().ContainSingle();

        var diesel = await service.RecalculateDieselB1LegacyAsync(1, new RecalculateAgreementDieselB1Request(
            valid.Value.AgreementId, 120m, 25.50m, "ADMIN", 1));
        diesel.IsSuccess.Should().BeTrue();
        diesel.Value!.DieselCostMxn.Should().Be(3060m);

        var shortCommentDelete = await service.DeleteCommercialAgreementB1LegacyAsync(1, new DeleteCommercialAgreementB1Request(
            valid.Value.AgreementId, "Solo tres palabras", "ADMIN", 1));
        shortCommentDelete.IsSuccess.Should().BeFalse();
        shortCommentDelete.Error.Should().Be("El comentario debe contener al menos cinco palabras");

        var deleted = await service.DeleteCommercialAgreementB1LegacyAsync(1, new DeleteCommercialAgreementB1Request(
            valid.Value.AgreementId, "Se cancela convenio por renovacion anual", "ADMIN", 1));
        deleted.IsSuccess.Should().BeTrue();
        deleted.Value.Should().Be("Convenio Eliminado");
    }
}
