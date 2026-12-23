using System;
using System.Collections.Generic;
using System.Linq;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class TripSettlementService
{
    private void EnsureSeedData()
    {
        if (!_dbContext.PartnerTripSettlements.Any())
        {
            var seedSettlement1 = new PartnerTripSettlement
            {
                Folio = "LIQ-2026-0001",
                SettlementDate = DateTime.UtcNow.AddDays(-2),
                PartnerId = 1,
                PartnerName = "Transportes y Logística Monterrey S.A. de C.V.",
                PartnerTaxId = "TLM120304AA1",
                SettlementType = "SOCIO_PERMISIONARIO",
                Status = "AUTORIZADA",
                TotalFreightRevenue = 75000.00m,
                TotalPerceptions = 63750.00m,
                TotalDeductions = 12450.00m,
                NetPayableAmount = 51300.00m,
                Currency = "MXN",
                ExchangeRate = 1.0m,
                PaymentMethod = "TRANSFERENCIA_SPEI",
                BankAccountClabe = "012180001234567890",
                CompanyId = 1,
                Details = new List<PartnerTripSettlementDetail>
                {
                    new()
                    {
                        TripId = 101,
                        AssignmentOrderFolio = "OA-2026-8801",
                        WaybillFolio = "CP-4401",
                        TripDate = DateTime.UtcNow.AddDays(-4),
                        EconomicNumber = "TR-501",
                        OperatorName = "José Ramírez Soto",
                        RouteOrigin = "Monterrey, N.L.",
                        RouteDestination = "Nuevo Laredo, Tamps.",
                        FreightAmount = 45000.00m,
                        ManeuverCharges = 2500.00m,
                        OperatorSalaryDeduction = 4500.00m,
                        PartnerCommissionRate = 0.85m,
                        PartnerGrossEarnings = 38250.00m,
                    },
                    new()
                    {
                        TripId = 102,
                        AssignmentOrderFolio = "OA-2026-8805",
                        WaybillFolio = "CP-4405",
                        TripDate = DateTime.UtcNow.AddDays(-3),
                        EconomicNumber = "TR-502",
                        OperatorName = "Alberto Castro Meza",
                        RouteOrigin = "Saltillo, Coah.",
                        RouteDestination = "Ramos Arizpe, Coah.",
                        FreightAmount = 30000.00m,
                        ManeuverCharges = 1500.00m,
                        OperatorSalaryDeduction = 3000.00m,
                        PartnerCommissionRate = 0.85m,
                        PartnerGrossEarnings = 25500.00m,
                    }
                },
                Deductions = new List<PartnerSettlementDeductionExpense>
                {
                    new()
                    {
                        ExpenseConceptId = 1,
                        ExpenseConceptName = "Diésel UDL Cargado en Ruta",
                        ExpenseCategory = "Combustible",
                        VoucherFolio = "VAL-9901",
                        ExpenseDate = DateTime.UtcNow.AddDays(-3),
                        Amount = 8500.00m,
                        IsDeductible = true,
                        TaxVoucherUuid = "4FA2E3D1-7B1A-4C8E-9214-E83910F82910",
                        SupplierTaxId = "CCO8605231N4",
                        SupplierName = "Combustibles del Norte S.A."
                    },
                    new()
                    {
                        ExpenseConceptId = 2,
                        ExpenseConceptName = "Peaje Casetas IAVE / TAG",
                        ExpenseCategory = "Casetas",
                        VoucherFolio = "IAV-3321",
                        ExpenseDate = DateTime.UtcNow.AddDays(-3),
                        Amount = 3950.00m,
                        IsDeductible = true,
                        TaxVoucherUuid = "B823901A-6C91-4D02-A741-28B938491C83",
                        SupplierTaxId = "IAV010101AA1",
                        SupplierName = "Telepeaje Dinámico de México"
                    }
                },
                AuthorizationLogs = new List<PartnerSettlementAuthorizationLog>
                {
                    new()
                    {
                        AuthorizedByUserId = 1,
                        AuthorizedByUserName = "Director Operaciones Vortex",
                        AuthorizationLevel = "DIRECCION",
                        Decision = "AUTORIZADA",
                        AuthorizedAmount = 51300.00m,
                        PreviousStatus = "EN_AUTORIZACION",
                        NewStatus = "AUTORIZADA",
                        Reason = "Viajes concluidos y comprobantes de combustible validados."
                    }
                }
            };

            var seedSettlement2 = new PartnerTripSettlement
            {
                Folio = "LIQ-2026-0002",
                SettlementDate = DateTime.UtcNow.AddDays(-1),
                PartnerId = 2,
                PartnerName = "Fletes Especializados del Centro S.A. de C.V.",
                PartnerTaxId = "FEC990101BB2",
                SettlementType = "ALIADO_TERCERO",
                Status = "BORRADOR",
                TotalFreightRevenue = 42000.00m,
                TotalPerceptions = 35700.00m,
                TotalDeductions = 4200.00m,
                NetPayableAmount = 31500.00m,
                Currency = "MXN",
                ExchangeRate = 1.0m,
                PaymentMethod = "TRANSFERENCIA_SPEI",
                BankAccountClabe = "002180009876543210",
                CompanyId = 1,
                Details = new List<PartnerTripSettlementDetail>
                {
                    new()
                    {
                        TripId = 103,
                        AssignmentOrderFolio = "OA-2026-8910",
                        WaybillFolio = "CP-4490",
                        TripDate = DateTime.UtcNow.AddDays(-2),
                        EconomicNumber = "TR-608",
                        OperatorName = "Carlos Mendoza Fuentes",
                        RouteOrigin = "Querétaro, Qro.",
                        RouteDestination = "San Luis Potosí, S.L.P.",
                        FreightAmount = 42000.00m,
                        ManeuverCharges = 0m,
                        OperatorSalaryDeduction = 4200.00m,
                        PartnerCommissionRate = 0.85m,
                        PartnerGrossEarnings = 35700.00m,
                    }
                },
                Deductions = new List<PartnerSettlementDeductionExpense>
                {
                    new()
                    {
                        ExpenseConceptId = 3,
                        ExpenseConceptName = "Anticipo de Gastos Operador",
                        ExpenseCategory = "Anticipos",
                        VoucherFolio = "ANT-1092",
                        ExpenseDate = DateTime.UtcNow.AddDays(-2),
                        Amount = 4200.00m,
                        IsDeductible = true,
                        TaxVoucherUuid = "E2390141-8C10-4B11-8291-C83940194812",
                        SupplierTaxId = "FEC990101BB2",
                        SupplierName = "Fletes Especializados del Centro"
                    }
                }
            };

            _dbContext.PartnerTripSettlements.AddRange(seedSettlement1, seedSettlement2);
        }

        if (!_dbContext.CargoLasherReceipts.Any())
        {
            _dbContext.CargoLasherReceipts.AddRange(
                new CargoLasherReceipt
                {
                    ReceiptFolio = "REC-AMARRE-001",
                    LasherWorkerId = 1,
                    LasherWorkerName = "Raúl Gómez Estrada",
                    LasherWorkerTaxId = "GOER850101AA1",
                    YardLocationId = 1,
                    YardLocationName = "Patio Central Ciénega de Flores",
                    OperationType = "AMARRE",
                    ManeuverDate = DateTime.UtcNow.AddDays(-1),
                    VehiclePlates = "78-AB-9C",
                    EconomicNumber = "TR-501",
                    WaybillFolio = "CP-4401",
                    GrossPayAmount = 850.00m,
                    TaxWithheld = 10.63m,
                    NetPayAmount = 839.37m,
                    Status = "GENERADO",
                    CompanyId = 1
                },
                new CargoLasherReceipt
                {
                    ReceiptFolio = "REC-AMARRE-002",
                    LasherWorkerId = 2,
                    LasherWorkerName = "Ignacio Domínguez Paz",
                    LasherWorkerTaxId = "DOPI900202BB2",
                    YardLocationId = 1,
                    YardLocationName = "Patio Central Ciénega de Flores",
                    OperationType = "MANIOBRA_PATIO",
                    ManeuverDate = DateTime.UtcNow.AddDays(-1),
                    VehiclePlates = "82-CD-1E",
                    EconomicNumber = "TR-502",
                    WaybillFolio = "CP-4405",
                    GrossPayAmount = 950.00m,
                    TaxWithheld = 11.88m,
                    NetPayAmount = 938.12m,
                    Status = "GENERADO",
                    CompanyId = 1
                }
            );
        }

        if (!_dbContext.CargoLasherConceptCatalogs.Any())
        {
            _dbContext.CargoLasherConceptCatalogs.AddRange(
                new CargoLasherConceptCatalog
                {
                    ConceptCode = "AMARRE_ESTANDAR",
                    ConceptName = "Amarre y Trincado con Bandas de 4 Pulgadas",
                    Description = "Colocación y tensado de hasta 12 bandas por semirremolque plataforma.",
                    StandardRate = 850.00m,
                    RequiresVehiclePlate = true,
                    IsActive = true,
                    CompanyId = 1
                },
                new CargoLasherConceptCatalog
                {
                    ConceptCode = "LONEO_COMPLETO",
                    ConceptName = "Enlonado y Flejado Impermeable",
                    Description = "Instalación de doble lona de vinil para protección contra lluvia.",
                    StandardRate = 1200.00m,
                    RequiresVehiclePlate = true,
                    IsActive = true,
                    CompanyId = 1
                },
                new CargoLasherConceptCatalog
                {
                    ConceptCode = "DESAMARRE_PATIO",
                    ConceptName = "Desamarre y Retiro de Taquetes en Bahía",
                    Description = "Desbloqueo de carga y retiro de calzas previo a descarga en almacén.",
                    StandardRate = 600.00m,
                    RequiresVehiclePlate = true,
                    IsActive = true,
                    CompanyId = 1
                }
            );
        }

        if (!_dbContext.TreasurySettlementBankLayouts.Any())
        {
            var seedLayout = new TreasurySettlementBankLayout
            {
                LayoutFolio = "LAY-BBVA-202610-01",
                BankEntity = "BBVA",
                SettlementType = "SOCIOS",
                GeneratedDateUtc = DateTime.UtcNow.AddDays(-1),
                TotalBeneficiariesCount = 1,
                TotalDispersedAmount = 51300.00m,
                Currency = "MXN",
                FileHashMd5 = "d41d8cd98f00b204e9800998ecf8427e",
                DownloadToken = "TOK-BBVA-990141",
                LayoutStatus = "GENERADO",
                CompanyId = 1,
                Items = new List<TreasuryBankLayoutBeneficiaryItem>
                {
                    new()
                    {
                        BeneficiaryName = "Transportes y Logística Monterrey S.A. de C.V.",
                        BeneficiaryTaxId = "TLM120304AA1",
                        ClabeAccount = "012180001234567890",
                        BankCode = "012",
                        DispersedAmount = 51300.00m,
                        ConceptReference = "LIQ-2026-0001",
                        PaymentFolio = "PAG-00109",
                        ItemStatus = "PENDIENTE"
                    }
                }
            };
            _dbContext.TreasurySettlementBankLayouts.Add(seedLayout);
        }

        _dbContext.SaveChanges();
    }
}
