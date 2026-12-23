using System;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Vortex.Application.Features.CrossBorderAndForeignTrade.DTOs;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Policies;
using Xunit;

namespace Vortex.Tests.Features;

public class CrossBorderAndForeignTradePhase177Tests : CrossBorderTestBase
{
    [Fact]
    public void Policies_Default_And_StrictProfile_Behavior_Accurate()
    {
        var defaultPolicy = new DefaultCrossBorderAndForeignTradePolicy();
        var specializedPolicy = new StrictProfileCrossBorderAndForeignTradePolicy();

        defaultPolicy.GetCustomsDeclarationValidationDays(1).Should().Be(30);
        specializedPolicy.GetCustomsDeclarationValidationDays(2).Should().Be(15);

        defaultPolicy.GetMaxExchangeRateDeviationPercent(1).Should().Be(5.0m);
        specializedPolicy.GetMaxExchangeRateDeviationPercent(2).Should().Be(2.0m);

        defaultPolicy.RequireCommercialInvoiceCertificateOfOrigin(1).Should().BeFalse();
        specializedPolicy.RequireCommercialInvoiceCertificateOfOrigin(2).Should().BeTrue();

        defaultPolicy.GetMaxInterchangeInspectionToleranceHours(1).Should().Be(48);
        specializedPolicy.GetMaxInterchangeInspectionToleranceHours(2).Should().Be(24);

        var validPedimento = "242435674000012";
        defaultPolicy.ValidateCustomsDeclarationNumber(validPedimento, "240", "3567", 1).IsValid.Should().BeTrue();

        var invalidPedimentoShort = "12345";
        defaultPolicy.ValidateCustomsDeclarationNumber(invalidPedimentoShort, "240", "3567", 1).IsValid.Should().BeFalse();

        defaultPolicy.ValidateTariffFraction("87042301", 1).IsValid.Should().BeTrue();
        defaultPolicy.ValidateTariffFraction("8704230101", 1).IsValid.Should().BeTrue();
        defaultPolicy.ValidateTariffFraction("8704", 1).IsValid.Should().BeFalse();

        defaultPolicy.ValidateExchangeRate(19.85m, "USD", 1).IsValid.Should().BeTrue();
        defaultPolicy.ValidateExchangeRate(0m, "USD", 1).IsValid.Should().BeFalse();
        defaultPolicy.ValidateExchangeRate(50m, "USD", 1).IsValid.Should().BeFalse();

        defaultPolicy.ValidateCarrierInterchange("CS-5301", "DRY_VAN_53", "SWFT", 1).IsValid.Should().BeTrue();
        specializedPolicy.ValidateCarrierInterchange("CS-5301", "DRY_VAN_53", "AB", 2).IsValid.Should().BeFalse(); 
        specializedPolicy.ValidateCarrierInterchange("CS-5301", "DRY_VAN_53", "SWFT", 2).IsValid.Should().BeTrue();
    }

    [Fact]
    public void TenantPolicyProvider_Resolves_Policies_Correctly()
    {
        var policyCompany1 = _tenantPolicyProvider.GetPolicy<ICrossBorderAndForeignTradePolicy>(1);
        policyCompany1.Should().BeOfType<DefaultCrossBorderAndForeignTradePolicy>();

        var policyCompany2 = _tenantPolicyProvider.GetPolicy<ICrossBorderAndForeignTradePolicy>(2);
        policyCompany2.Should().BeOfType<StrictProfileCrossBorderAndForeignTradePolicy>();
    }

    [Fact]
    public async Task GetKpiSummaryAsync_Calculates_Metrics_Correctly()
    {
        var result = await _service.GetKpiSummaryAsync(1);
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.TotalPedimentosValidated.Should().BeGreaterThan(0);
        result.Value.ActiveTariffFractionsCount.Should().BeGreaterThan(0);
        result.Value.CurrentUsdExchangeRate.Should().BeGreaterThan(10m);
    }

    [Fact]
    public async Task CreateCustomsDeclarationAsync_Validates_DeclarationNumber_And_Creates_Entity()
    {
        var req = new CreateCustomsDeclarationRequest(
            CompanyId: 1,
            DeclarationNumber: "242435674000099",
            CustomsOfficeCode: "240",
            CustomsBrokerPatent: "3567",
            OperationType: "IMPORT",
            CustomsRegimeCode: "A1",
            ExchangeRate: 19.8540m,
            TotalCustomsValueMxn: 500000m,
            TotalUsdValue: 25183.84m,
            TotalDutiableValueMxn: 500000m,
            TotalVatMxn: 80000m,
            Remarks: "Prueba unitaria de importación consolidada."
        );

        var result = await _service.CreateCustomsDeclarationAsync(req);
        result.IsSuccess.Should().BeTrue();
        result.Value.DeclarationNumber.Should().Be("242435674000099");
        result.Value.Status.Should().Be("VALIDATED");
    }

    [Fact]
    public async Task CreateCustomsDeclarationAsync_Rejects_Invalid_DeclarationNumber()
    {
        var req = new CreateCustomsDeclarationRequest(
            CompanyId: 1,
            DeclarationNumber: "SHORT_INVALID",
            CustomsOfficeCode: "240",
            CustomsBrokerPatent: "3567",
            OperationType: "IMPORT",
            CustomsRegimeCode: "A1",
            ExchangeRate: 19.8540m,
            TotalCustomsValueMxn: 100000m,
            TotalUsdValue: 5000m,
            TotalDutiableValueMxn: 100000m,
            TotalVatMxn: 16000m,
            Remarks: "Rechazo esperado."
        );

        var result = await _service.CreateCustomsDeclarationAsync(req);
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("15 dígitos");
    }

    [Fact]
    public async Task UpdateCustomsDeclarationStatusAsync_Updates_Status_And_PaymentDate()
    {
        var reqCreate = new CreateCustomsDeclarationRequest(
            CompanyId: 1,
            DeclarationNumber: "242435674000100",
            CustomsOfficeCode: "240",
            CustomsBrokerPatent: "3567",
            OperationType: "EXPORT",
            CustomsRegimeCode: "IN",
            ExchangeRate: 19.8000m,
            TotalCustomsValueMxn: 300000m,
            TotalUsdValue: 15151.51m,
            TotalDutiableValueMxn: 300000m,
            TotalVatMxn: 0m,
            Remarks: "Exportación inicial."
        );

        var created = await _service.CreateCustomsDeclarationAsync(reqCreate);
        created.IsSuccess.Should().BeTrue();

        var paymentDate = DateTime.UtcNow;
        var updateReq = new UpdateCustomsDeclarationStatusRequest(
            Id: created.Value.Id,
            CompanyId: 1,
            NewStatus: "PAID",
            PaymentDateUtc: paymentDate,
            RectificationNumber: null,
            Remarks: "Pedimento pagado ante ventanilla bancaria SAT."
        );

        var updated = await _service.UpdateCustomsDeclarationStatusAsync(updateReq);
        updated.IsSuccess.Should().BeTrue();
        updated.Value.Status.Should().Be("PAID");
        updated.Value.PaymentDateUtc.Should().BeCloseTo(paymentDate, TimeSpan.FromSeconds(2));
    }

    [Fact]
    public async Task CreateTariffClassificationAsync_Validates_And_Persists_Tariff()
    {
        var req = new CreateTariffClassificationRequest(
            CompanyId: 1,
            TariffFractionCode: "87082999",
            NicoCode: "02",
            SatProductServiceCode: "25172500",
            SatUnitCode: "H87",
            CommercialDescription: "Otras partes y accesorios de carrocería para vehículos pesados.",
            ImportDutyPercent: 0.05m,
            ExportDutyPercent: 0m,
            IsRegulated: false
        );

        var result = await _service.CreateTariffClassificationAsync(req);
        result.IsSuccess.Should().BeTrue();
        result.Value.TariffFractionCode.Should().Be("87082999");
        result.Value.Status.Should().Be("ACTIVE");
    }

    [Fact]
    public async Task CreateTariffClassificationAsync_Rejects_Invalid_TariffCode()
    {
        var req = new CreateTariffClassificationRequest(
            CompanyId: 1,
            TariffFractionCode: "123", 
            NicoCode: "00",
            SatProductServiceCode: "25172500",
            SatUnitCode: "H87",
            CommercialDescription: "Descripción errónea.",
            ImportDutyPercent: 0m,
            ExportDutyPercent: 0m,
            IsRegulated: false
        );

        var result = await _service.CreateTariffClassificationAsync(req);
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().ContainEquivalentOf("fracción arancelaria");
    }

    [Fact]
    public async Task CreateForeignTradeInvoiceAsync_Generates_Uuid_And_ReceivableAccount()
    {
        var req = new CreateForeignTradeInvoiceRequest(
            CompanyId: 1,
            InvoiceFolio: "EXP-UNIT-01",
            CustomerTaxId: "US-TAX-10029",
            CustomerName: "Texas Freight Logistics LLC",
            OperationType: "FLETE_INTERNACIONAL",
            IncotermCode: "DDP",
            Subdivision: 0,
            CertificateOfOrigin: false,
            CertificateOfOriginNumber: null,
            ReliableExporterNumber: null,
            ExchangeRate: 19.8500m,
            TotalAmountUsd: 3500.00m,
            Notes: "Flete transfronterizo."
        );

        var result = await _service.CreateForeignTradeInvoiceAsync(req);
        result.IsSuccess.Should().BeTrue();
        result.Value.InvoiceFolio.Should().Be("EXP-UNIT-01");
        result.Value.FiscalUuid.Should().NotBeNullOrEmpty();
        result.Value.TotalAmountMxn.Should().Be(69475.00m);

        var receivables = await _service.GetReceivableAccountsAsync(1, "EXP-UNIT-01");
        receivables.IsSuccess.Should().BeTrue();
        receivables.Value.Should().ContainSingle(r => r.InvoiceFolio == "EXP-UNIT-01" && r.BalanceDueUsd == 3500.00m);
    }

    [Fact]
    public async Task CreateForeignTradeInvoiceAsync_Rejects_Missing_CertificateOfOrigin_When_Specialized_Policy()
    {
        var req = new CreateForeignTradeInvoiceRequest(
            CompanyId: 2, 
            InvoiceFolio: "EXP-UNIT-02",
            CustomerTaxId: "US-TAX-99881",
            CustomerName: "North America Carriers Inc.",
            OperationType: "EXPORTACION_DEFINITIVA",
            IncotermCode: "CIF",
            Subdivision: 0,
            CertificateOfOrigin: false, 
            CertificateOfOriginNumber: null,
            ReliableExporterNumber: null,
            ExchangeRate: 19.8500m,
            TotalAmountUsd: 5000.00m,
            Notes: "Sin certificado de origen."
        );

        var result = await _service.CreateForeignTradeInvoiceAsync(req);
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("certificado de origen");
    }

    [Fact]
    public async Task CreateCarrierInterchangeAsync_Validates_And_Records_Interchange()
    {
        var req = new CreateCarrierInterchangeRequest(
            CompanyId: 1,
            InterchangeFolio: "INT-TEST-001",
            EquipmentNumber: "TC-9921",
            EquipmentType: "CHASSIS_40",
            EquipmentOwnerCarrier: "Schneider National",
            UsCarrierDot: "DOT-9921",
            UsCarrierMc: "MC-10029",
            UsCarrierScac: "SNLU",
            InterchangeType: "INBOUND_USA",
            BridgePortOfEntry: "COLOMBIA_BRIDGE",
            CtpatInspectionPassed: true,
            SecuritySeal1: "SEAL-A1",
            SecuritySeal2: "SEAL-A2"
        );

        var result = await _service.CreateCarrierInterchangeAsync(req);
        result.IsSuccess.Should().BeTrue();
        result.Value.EquipmentNumber.Should().Be("TC-9921");
        result.Value.Status.Should().Be("OPEN");
    }

    [Fact]
    public async Task RecordInterchangeDamageAsync_Updates_DamageCount_And_Status()
    {
        var reqCreate = new CreateCarrierInterchangeRequest(
            CompanyId: 1,
            InterchangeFolio: "INT-TEST-002",
            EquipmentNumber: "CS-8812",
            EquipmentType: "DRY_VAN_53",
            EquipmentOwnerCarrier: "Werner Enterprises",
            UsCarrierDot: "DOT-8812",
            UsCarrierMc: "MC-8812",
            UsCarrierScac: "WERN",
            InterchangeType: "OUTBOUND_MEXICO",
            BridgePortOfEntry: "WORLD_TRADE_BRIDGE",
            CtpatInspectionPassed: true,
            SecuritySeal1: "S1",
            SecuritySeal2: "S2"
        );

        var created = await _service.CreateCarrierInterchangeAsync(reqCreate);
        created.IsSuccess.Should().BeTrue();

        var damageReq = new RecordInterchangeDamageRequest(
            Id: created.Value.Id,
            CompanyId: 1,
            DamageCount: 2,
            DamageDescription: "Golpe en panel lateral izquierdo y puerta trasera derecha raspada.",
            Status: "DISPUTED"
        );

        var updated = await _service.CreateInterchangeDamageAsync(damageReq);
        updated.IsSuccess.Should().BeTrue();
        updated.Value.DamageCount.Should().Be(2);
        updated.Value.Status.Should().Be("DISPUTED");
    }

    [Fact]
    public async Task ApplyReceivablePaymentAsync_Decreases_Balance_And_Sets_Paid_Status()
    {
        var invoiceReq = new CreateForeignTradeInvoiceRequest(
            CompanyId: 1,
            InvoiceFolio: "EXP-PAY-01",
            CustomerTaxId: "US-TAX-3321",
            CustomerName: "Continental Logistics LLC",
            OperationType: "FLETE_INTERNACIONAL",
            IncotermCode: "FCA",
            Subdivision: 0,
            CertificateOfOrigin: true,
            CertificateOfOriginNumber: "CO-1",
            ReliableExporterNumber: null,
            ExchangeRate: 19.8500m,
            TotalAmountUsd: 1000.00m,
            Notes: "Cobranza de prueba."
        );

        var inv = await _service.CreateForeignTradeInvoiceAsync(invoiceReq);
        inv.IsSuccess.Should().BeTrue();

        var receivables = await _service.GetReceivableAccountsAsync(1, "EXP-PAY-01");
        receivables.Value.Should().NotBeEmpty();
        var account = receivables.Value.First(r => r.InvoiceFolio == "EXP-PAY-01");

        var partialPayReq = new ApplyReceivablePaymentRequest(
            Id: account.Id,
            CompanyId: 1,
            PaymentAmountUsd: 400.00m,
            ContrareciboFolio: "CR-PARTIAL",
            PaymentDateUtc: DateTime.UtcNow
        );
        var partialResult = await _service.ApplyReceivablePaymentAsync(partialPayReq);
        partialResult.IsSuccess.Should().BeTrue();
        partialResult.Value.BalanceDueUsd.Should().Be(600.00m);
        partialResult.Value.Status.Should().Be("PARTIALLY_PAID");

        var fullPayReq = new ApplyReceivablePaymentRequest(
            Id: account.Id,
            CompanyId: 1,
            PaymentAmountUsd: 600.00m,
            ContrareciboFolio: "CR-FULL",
            PaymentDateUtc: DateTime.UtcNow
        );
        var fullResult = await _service.ApplyReceivablePaymentAsync(fullPayReq);
        fullResult.IsSuccess.Should().BeTrue();
        fullResult.Value.BalanceDueUsd.Should().Be(0.00m);
        fullResult.Value.Status.Should().Be("PAID");
    }

    [Fact]
    public async Task CalculateExchangeRateAsync_Converts_Amount_And_Validates_Rate()
    {
        var req = new CalculateExchangeRateRequest(
            AmountInUsd: 1000.00m,
            CustomRate: 20.0000m,
            CompanyId: 1
        );

        var result = await _service.CalculateExchangeRateAsync(req);
        result.IsSuccess.Should().BeTrue();
        result.Value.ConvertedAmount.Should().Be(20000.00m);
        result.Value.ExchangeRate.Should().Be(20.0000m);

        var reqInvalid = new CalculateExchangeRateRequest(
            AmountInUsd: 1000.00m,
            CustomRate: 50.0000m, 
            CompanyId: 1
        );
        var invalidResult = await _service.CalculateExchangeRateAsync(reqInvalid);
        invalidResult.IsSuccess.Should().BeFalse();
    }
}
