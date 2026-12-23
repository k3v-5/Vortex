using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class CrossBorderAndForeignTradeService
{
    private async Task EnsureSeededDemoDataAsync(int companyId, CancellationToken ct)
    {
        if (!IsDemoDataEnabled)
        {
            return;
        }

        bool hasDeclarations = await _dbContext.ForeignTradeCustomsDeclarations.AnyAsync(c => c.CompanyId == companyId, ct);
        if (!hasDeclarations)
        {
            _dbContext.ForeignTradeCustomsDeclarations.AddRange(
                new ForeignTradeCustomsDeclaration
                {
                    CompanyId = companyId,
                    DeclarationNumber = "242403567800012",
                    CustomsOfficeCode = "240",
                    CustomsBrokerPatent = "3567",
                    OperationType = "IMPORT",
                    CustomsRegimeCode = "A1",
                    ValidationDateUtc = DateTime.UtcNow.AddDays(-3),
                    PaymentDateUtc = DateTime.UtcNow.AddDays(-3),
                    ExchangeRate = 19.8540m,
                    TotalCustomsValueMxn = 1250000m,
                    TotalUsdValue = 62960.50m,
                    TotalDutiableValueMxn = 1250000m,
                    TotalVatMxn = 200000m,
                    Status = "VALIDATED",
                    Remarks = "Despacho consolidado de autopartes y componentes automotrices.",
                    CreatedAtUtc = DateTime.UtcNow.AddDays(-3)
                },
                new ForeignTradeCustomsDeclaration
                {
                    CompanyId = companyId,
                    DeclarationNumber = "242403567800013",
                    CustomsOfficeCode = "240",
                    CustomsBrokerPatent = "3567",
                    OperationType = "EXPORT",
                    CustomsRegimeCode = "IN",
                    ValidationDateUtc = DateTime.UtcNow.AddDays(-1),
                    PaymentDateUtc = DateTime.UtcNow.AddDays(-1),
                    ExchangeRate = 19.8210m,
                    TotalCustomsValueMxn = 890000m,
                    TotalUsdValue = 44901.87m,
                    TotalDutiableValueMxn = 890000m,
                    TotalVatMxn = 0m,
                    Status = "CLEARED",
                    Remarks = "Exportación de manufactura aeroespacial en caja refrigerada.",
                    CreatedAtUtc = DateTime.UtcNow.AddDays(-1)
                }
            );

            _dbContext.CrossBorderTariffClassificationItems.AddRange(
                new CrossBorderTariffClassificationItem
                {
                    CompanyId = companyId,
                    TariffFractionCode = "87042301",
                    NicoCode = "01",
                    SatProductServiceCode = "78101802",
                    SatUnitCode = "E48",
                    CommercialDescription = "Tractocamiones para semirremolque y transporte pesado.",
                    ImportDutyPercent = 0.15m,
                    ExportDutyPercent = 0m,
                    IsRegulated = true,
                    EffectiveFromDate = DateTime.UtcNow.AddYears(-1),
                    Status = "ACTIVE"
                },
                new CrossBorderTariffClassificationItem
                {
                    CompanyId = companyId,
                    TariffFractionCode = "87163999",
                    NicoCode = "99",
                    SatProductServiceCode = "78101801",
                    SatUnitCode = "C62",
                    CommercialDescription = "Semirremolques tipo caja seca de 53 pies para flete transfronterizo.",
                    ImportDutyPercent = 0.10m,
                    ExportDutyPercent = 0m,
                    IsRegulated = false,
                    EffectiveFromDate = DateTime.UtcNow.AddYears(-1),
                    Status = "ACTIVE"
                }
            );

            _dbContext.ForeignTradeCommercialInvoices.AddRange(
                new ForeignTradeCommercialInvoice
                {
                    CompanyId = companyId,
                    InvoiceFolio = "EXP-2026-0045",
                    FiscalUuid = "4B783E9F-12A4-4D2A-B6C8-192E83F04192",
                    InvoiceDateUtc = DateTime.UtcNow.AddDays(-2),
                    CustomerTaxId = "USA-LOG-982143-EIN",
                    CustomerName = "Vortex US Logistics Inc.",
                    OperationType = "FLETE_INTERNACIONAL",
                    IncotermCode = "DDP",
                    Subdivision = 0,
                    CertificateOfOrigin = true,
                    CertificateOfOriginNumber = "CO-SAT-2026-9921",
                    ReliableExporterNumber = "MEX-EXP-8821",
                    ExchangeRate = 19.8540m,
                    TotalAmountUsd = 4250.00m,
                    TotalAmountMxn = 84379.50m,
                    SatStampStatus = "TIMBRADO_OK",
                    XmlSatPath = "/sat/xml/EXP-2026-0045.xml",
                    PdfInvoicePath = "/sat/pdf/EXP-2026-0045.pdf",
                    Notes = "Flete Laredo TX - Monterrey NL con cruce internacional por Puente III.",
                    CreatedAtUtc = DateTime.UtcNow.AddDays(-2)
                }
            );

            _dbContext.CrossBorderCarrierInterchanges.AddRange(
                new CrossBorderCarrierInterchange
                {
                    CompanyId = companyId,
                    InterchangeFolio = "INT-2026-0089",
                    EquipmentNumber = "CS-5321",
                    EquipmentType = "DRY_VAN_53",
                    EquipmentOwnerCarrier = "Swift Transportation Co.",
                    UsCarrierDot = "DOT-128492",
                    UsCarrierMc = "MC-883492",
                    UsCarrierScac = "SWFT",
                    InterchangeType = "OUTBOUND_MEXICO",
                    BridgePortOfEntry = "WORLD_TRADE_BRIDGE",
                    InspectionDateTimeUtc = DateTime.UtcNow.AddHours(-6),
                    CtpatInspectionPassed = true,
                    DamageCount = 0,
                    DamageDescription = "Equipo entregado en óptimas condiciones mecánicas y estructurales.",
                    SecuritySeal1 = "SL-993812",
                    SecuritySeal2 = "SL-993813",
                    Status = "COMPLETED",
                    CreatedAtUtc = DateTime.UtcNow.AddHours(-6)
                }
            );

            _dbContext.CustomsBrokerAgencyRecords.AddRange(
                new CustomsBrokerAgencyRecord
                {
                    CompanyId = companyId,
                    AgencyCode = "AG-NL-01",
                    AgencyTradeName = "Grupo Aduanal Transfronterizo del Norte",
                    LegalName = "Agencia Aduanal Especializada de Comercio Exterior S.A. de C.V.",
                    TaxId = "AAT980412NL3",
                    PatentNumber = "3567",
                    PrincipalBrokerName = "Lic. Roberto González Garza",
                    BorderCrossingPort = "NUEVO_LAREDO",
                    ContactEmail = "despacho@agenciadelnorte.com.mx",
                    ContactPhone = "+52 (867) 711-2000",
                    CreditDays = 30,
                    CreditLimitUsd = 75000m,
                    Status = "ACTIVE",
                    CreatedAtUtc = DateTime.UtcNow.AddMonths(-2)
                }
            );

            _dbContext.CrossBorderReceivableAccounts.AddRange(
                new CrossBorderReceivableAccount
                {
                    CompanyId = companyId,
                    InvoiceId = 1,
                    InvoiceFolio = "EXP-2026-0045",
                    CustomerTaxId = "USA-LOG-982143-EIN",
                    CustomerName = "Vortex US Logistics Inc.",
                    OriginalAmountUsd = 4250.00m,
                    BalanceDueUsd = 4250.00m,
                    DueDateUtc = DateTime.UtcNow.AddDays(28),
                    CreditDays = 30,
                    Status = "PENDING",
                    TotalPaidUsd = 0m,
                    Currency = "USD",
                    ContrareciboFolio = "CR-EXP-2026-0045",
                    CreatedAtUtc = DateTime.UtcNow.AddDays(-2)
                }
            );

            await _dbContext.SaveChangesAsync(ct);
        }
    }
}
