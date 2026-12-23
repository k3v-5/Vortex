using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services
{
    public partial class VendorAccountsPayableMatchingService
    {
        private void EnsureSeedData()
        {
            if (!_dbContext.VendorPayableExpenseConcepts.Any())
            {
                var concepts = new List<VendorPayableExpenseConcept>
                {
                    new()
                    {
                        CompanyId = 1,
                        ConceptCode = "REFACCIONES",
                        ConceptName = "Refacciones y Repuestos de Flota",
                        Description = "Adquisición de partes, balatas, filtros y neumáticos para unidades",
                        AccountingAccountCode = "5010-001-002",
                        IsDeductible = true,
                        RequiresXmlValidation = true,
                        RequiresTripAssociation = false,
                        IsActive = true
                    },
                    new()
                    {
                        CompanyId = 1,
                        ConceptCode = "DIESEL_FORANEO",
                        ConceptName = "Combustible Diésel en Ruta",
                        Description = "Carga de combustible por vales electrónicos en estaciones foráneas",
                        AccountingAccountCode = "5010-002-001",
                        IsDeductible = true,
                        RequiresXmlValidation = true,
                        RequiresTripAssociation = true,
                        IsActive = true
                    },
                    new()
                    {
                        CompanyId = 1,
                        ConceptCode = "PEAJES_AUTOPISTAS",
                        ConceptName = "Peajes y Casetas de Autopista",
                        Description = "Cargos de telepeaje y casetas IAVE/PASE",
                        AccountingAccountCode = "5010-003-001",
                        IsDeductible = true,
                        RequiresXmlValidation = true,
                        RequiresTripAssociation = true,
                        IsActive = true
                    },
                    new()
                    {
                        CompanyId = 2,
                        ConceptCode = "MANTENIMIENTO_ESPECIALIZADO",
                        ConceptName = "Mantenimiento Preventivo Seguridad",
                        Description = "Inspección y certificación mecánica de unidades FAST",
                        AccountingAccountCode = "5020-001-001",
                        IsDeductible = true,
                        RequiresXmlValidation = true,
                        RequiresTripAssociation = false,
                        IsActive = true
                    }
                };

                _dbContext.VendorPayableExpenseConcepts.AddRange(concepts);
                _dbContext.SaveChanges();
            }

            if (!_dbContext.VendorPayableInvoices.Any())
            {
                var inv1 = new VendorPayableInvoice
                {
                    CompanyId = 1,
                    BeneficiaryId = 1,
                    VendorRfc = "CLN100203AA1",
                    VendorName = "Combustibles y Lubricantes del Norte S.A. de C.V.",
                    InvoiceSeries = "FA",
                    InvoiceFolio = "98421",
                    UuidFiscal = "4A5B6C7D-8E9F-0A1B-2C3D-4E5F6A7B8C9D",
                    IssueDate = DateTime.UtcNow.AddDays(-15),
                    DueDate = DateTime.UtcNow.AddDays(15),
                    ReceptionDate = DateTime.UtcNow.AddDays(-14),
                    Currency = "MXN",
                    ExchangeRate = 1.0m,
                    Subtotal = 45000.00m,
                    TaxIva = 7200.00m,
                    TaxRetIva = 0m,
                    TaxRetIsr = 0m,
                    TotalAmount = 52200.00m,
                    CurrentBalance = 22200.00m,
                    PaidAmount = 30000.00m,
                    Status = "PARTIALLY_PAID",
                    ExpenseConceptName = "Combustible Diésel en Ruta",
                    HasXml = true,
                    HasPdf = true,
                    PaymentMethodSat = "PPD",
                    PaymentFormSat = "03",
                    Notes = "Factura de combustible estación Monterrey - Saltillo"
                };

                inv1.TripAssociations.Add(new VendorPayableTripAssociation
                {
                    CompanyId = 1,
                    TripId = 101,
                    TripFolio = "VIAJE-2026-0891",
                    OperatorName = "Juan Carlos Hernández Pérez",
                    TractorUnitCode = "TR-204",
                    AllocatedAmount = 52200.00m,
                    AssociationType = "FUEL",
                    Status = "LINKED"
                });

                inv1.PaymentApplications.Add(new VendorPayablePaymentApplication
                {
                    CompanyId = 1,
                    PaymentReference = "TR-BBVA-884920",
                    PaymentDate = DateTime.UtcNow.AddDays(-5),
                    AppliedAmount = 30000.00m,
                    AppliedAmountMxn = 30000.00m,
                    PaymentType = "TRANSFER",
                    Status = "APPLIED",
                    AppliedBy = "TESORERIA"
                });

                var inv2 = new VendorPayableInvoice
                {
                    CompanyId = 1,
                    BeneficiaryId = 2,
                    VendorRfc = "TRF990101XYZ",
                    VendorName = "Tracto Repuestos y Filtros S.A. de C.V.",
                    InvoiceSeries = "OCF",
                    InvoiceFolio = "4501",
                    UuidFiscal = "7F8E9D0C-1B2A-3C4D-5E6F-7A8B9C0D1E2F",
                    IssueDate = DateTime.UtcNow.AddDays(-8),
                    DueDate = DateTime.UtcNow.AddDays(22),
                    ReceptionDate = DateTime.UtcNow.AddDays(-7),
                    Currency = "MXN",
                    ExchangeRate = 1.0m,
                    Subtotal = 18500.00m,
                    TaxIva = 2960.00m,
                    TaxRetIva = 0m,
                    TaxRetIsr = 0m,
                    TotalAmount = 21460.00m,
                    CurrentBalance = 21460.00m,
                    PaidAmount = 0m,
                    Status = "AUTHORIZED",
                    ExpenseConceptName = "Refacciones y Repuestos de Flota",
                    HasXml = true,
                    HasPdf = true,
                    PaymentMethodSat = "PPD",
                    PaymentFormSat = "99",
                    Notes = "Conciliada contra Orden de Compra de taller"
                };

                inv2.PurchaseOrderMatches.Add(new VendorPayablePurchaseOrderMatch
                {
                    CompanyId = 1,
                    PurchaseOrderId = 501,
                    PurchaseOrderFolio = "OC-2026-0044",
                    WarehouseReceptionFolio = "REC-ALM-1029",
                    MatchedAmount = 21460.00m,
                    VarianceAmount = 0m,
                    TolerancePercentage = 0m,
                    MatchStatus = "EXACT_MATCH",
                    AuthorizedBy = "DIR_COMPRAS"
                });

                var inv3 = new VendorPayableInvoice
                {
                    CompanyId = 1,
                    BeneficiaryId = 3,
                    VendorRfc = "LUB880808ABC",
                    VendorName = "Lubricantes Industriales de México",
                    InvoiceSeries = "FACT",
                    InvoiceFolio = "10029",
                    UuidFiscal = "11223344-5566-7788-99AA-BBCCDDEEFF00",
                    IssueDate = DateTime.UtcNow.AddDays(-20),
                    DueDate = DateTime.UtcNow.AddDays(10),
                    ReceptionDate = DateTime.UtcNow.AddDays(-19),
                    Currency = "MXN",
                    ExchangeRate = 1.0m,
                    Subtotal = 32000.00m,
                    TaxIva = 5120.00m,
                    TaxRetIva = 0m,
                    TaxRetIsr = 0m,
                    TotalAmount = 37120.00m,
                    CurrentBalance = 27120.00m,
                    PaidAmount = 0m,
                    Status = "VALIDATED",
                    ExpenseConceptName = "Refacciones y Repuestos de Flota",
                    HasXml = true,
                    HasPdf = true,
                    PaymentMethodSat = "PPD",
                    Notes = "Compensación parcial mediante neteo de fletes"
                };

                inv3.CustomerNettings.Add(new VendorPayableCustomerNetting
                {
                    CompanyId = 1,
                    CustomerReceivableInvoiceId = 9001,
                    CustomerFolio = "CXC-8812",
                    CustomerRfc = "LUB880808ABC",
                    CustomerName = "Lubricantes Industriales de México",
                    NettingFolio = "NET-2026-0001",
                    NettingDate = DateTime.UtcNow.AddDays(-2),
                    NettingAmount = 10000.00m,
                    Currency = "MXN",
                    ExchangeRate = 1.0m,
                    Status = "APPROVED",
                    RequestedBy = "CREDITO_COBRANZA",
                    ApprovedBy = "GERENCIA_FINANZAS"
                });

                var inv4 = new VendorPayableInvoice
                {
                    CompanyId = 2,
                    BeneficiaryId = 4,
                    VendorRfc = "AUT920101M44",
                    VendorName = "Autotransportes y Logística Especializada S.A. de C.V.",
                    InvoiceSeries = "VTX",
                    InvoiceFolio = "7701",
                    UuidFiscal = "99887766-5544-3322-1100-FFEEAADDCCBB",
                    IssueDate = DateTime.UtcNow.AddDays(-5),
                    DueDate = DateTime.UtcNow.AddDays(25),
                    ReceptionDate = DateTime.UtcNow.AddDays(-4),
                    Currency = "MXN",
                    ExchangeRate = 1.0m,
                    Subtotal = 85000.00m,
                    TaxIva = 13600.00m,
                    TaxRetIva = 3400.00m,
                    TaxRetIsr = 0m,
                    TotalAmount = 95200.00m,
                    CurrentBalance = 95200.00m,
                    PaidAmount = 0m,
                    Status = "REGISTERED",
                    ExpenseConceptName = "Mantenimiento Preventivo Seguridad",
                    HasXml = true,
                    HasPdf = true,
                    PaymentMethodSat = "PPD",
                    PaymentFormSat = "03",
                    Notes = "Certificación de flota especializada para cruce FAST"
                };

                _dbContext.VendorPayableInvoices.AddRange(inv1, inv2, inv3, inv4);
                _dbContext.SaveChanges();
            }
        }

        public async Task<Result<bool>> SeedInitialDataAsync(int companyId, CancellationToken ct = default)
        {
            EnsureSeedData();
            await Task.CompletedTask;
            return Result<bool>.Success(true);
        }
    }
}
