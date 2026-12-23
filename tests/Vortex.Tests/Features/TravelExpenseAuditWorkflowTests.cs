using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;
using FluentAssertions;
using Vortex.Application.Features.TravelExpenseAudit.DTOs;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;
using Vortex.Application.Tenancy;

namespace Vortex.Tests.Features;

public class TravelExpenseAuditWorkflowTests
{
    private static VortexDbContext CreateInMemoryDbContext(string dbName)
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;
        return new VortexDbContext(options);
    }

    private class TestTenantPolicyProvider : ITenantPolicyProvider
    {
        private readonly int _companyId;

        public TestTenantPolicyProvider(int companyId)
        {
            _companyId = companyId;
        }

        public TPolicy GetPolicy<TPolicy>(int companyId) where TPolicy : class
        {
            var targetCompany = companyId > 0 ? companyId : _companyId;
            if (typeof(TPolicy) == typeof(IExpenseVoucherAuditPolicy))
            {
                if (targetCompany == 2)
                    return (new StrictProfileExpenseVoucherAuditPolicy() as TPolicy)!;
                return (new DefaultExpenseVoucherAuditPolicy() as TPolicy)!;
            }
            throw new NotSupportedException();
        }
    }

    private class TestTenantContext : ITenantContext
    {
        public int CurrentCompanyId { get; set; } = 1;
        public string CurrentUser { get; set; } = "TEST_USER";

        public void SetTenant(int companyId, string user)
        {
            CurrentCompanyId = companyId;
            CurrentUser = user;
        }
    }

    [Fact]
    public async Task Service_AddVoucherDetail_ValidatesDeductibilityAndUpdatesAmounts()
    {
        var db = CreateInMemoryDbContext("Db_AddDetail_Wf");
        var policyProvider = new TestTenantPolicyProvider(1);
        var tenantContext = new TestTenantContext { CurrentCompanyId = 1 };
        var service = new TravelExpenseAuditService(db, policyProvider, tenantContext, NullLogger<TravelExpenseAuditService>.Instance);

        var voucher = await service.CreateExpenseVoucherAsync(new CreateExpenseVoucherRequest(
            EmployeeId: 102,
            EmployeeCode: "OP-451",
            EmployeeFullName: "Alejandro Silva",
            Purpose: "Circuito Bajío",
            Destination: "Querétaro, Qro.",
            VehicleCode: "TR-105",
            TripFolio: "VIAJE-2026-902",
            RequestedAmount: 3000.00m,
            ReturnDate: DateTime.UtcNow.AddDays(-2),
            Comments: "Comprobación ordinaria"
        ));

        var detailReq = new AddExpenseVoucherDetailRequest(
            ExpenseHeaderId: voucher.Value.Id,
            DocumentType: "FACTURA_CFDI",
            DocumentFolio: "A-9988",
            DocumentSeries: "FA",
            FiscalUuid: "550E8400-E29B-41D4-A716-446655440000",
            SupplierRfc: "SHE900101XYZ",
            SupplierName: "Servicio Carretero Shell SA de CV",
            DocumentDate: DateTime.UtcNow.AddDays(-2),
            ExpenseCategory: "COMBUSTIBLE",
            IsTaxDeductible: true,
            SubtotalAmount: 2155.17m,
            VatPercentage: 16.0m,
            VatAmount: 344.83m,
            VatRetainedAmount: 0m,
            OtherTaxesAmount: 0m,
            NetTotalAmount: 2500.00m,
            Notes: "Carga de diesel en paradero seguro"
        );

        var detail = await service.CreateVoucherDetailAsync(detailReq);
        detail.IsSuccess.Should().BeTrue();
        detail.Value.AuthorizedAmount.Should().Be(2500.00m);

        var header = await service.GetExpenseHeaderByIdAsync(voucher.Value.Id);
        header!.VerifiedAmount.Should().Be(2500.00m);
        header.Status.Should().Be("EN_REVISION");
    }

    [Fact]
    public async Task Service_AuditVoucherDetail_UpdatesAuditorAndStatus()
    {
        var db = CreateInMemoryDbContext("Db_AuditDetail_Wf");
        var policyProvider = new TestTenantPolicyProvider(1);
        var tenantContext = new TestTenantContext { CurrentCompanyId = 1 };
        var service = new TravelExpenseAuditService(db, policyProvider, tenantContext, NullLogger<TravelExpenseAuditService>.Instance);

        var v = await service.CreateExpenseVoucherAsync(new CreateExpenseVoucherRequest(
            EmployeeId: 103,
            EmployeeCode: "OP-452",
            EmployeeFullName: "Javier Ortega",
            Purpose: "Ruta Saltillo",
            Destination: "Saltillo, Coah.",
            VehicleCode: "TR-106",
            TripFolio: "VIAJE-2026-903",
            RequestedAmount: 2000.00m,
            ReturnDate: null,
            Comments: "Comisión"
        ));

        var detail = await service.CreateVoucherDetailAsync(new AddExpenseVoucherDetailRequest(
            ExpenseHeaderId: v.Value.Id,
            DocumentType: "BOLETO_CASETA",
            DocumentFolio: "CAS-1002",
            DocumentSeries: "CAPUFE",
            FiscalUuid: "",
            SupplierRfc: "",
            SupplierName: "CAPUFE",
            DocumentDate: DateTime.UtcNow,
            ExpenseCategory: "CASETAS",
            IsTaxDeductible: false,
            SubtotalAmount: 450.00m,
            VatPercentage: 0,
            VatAmount: 0,
            VatRetainedAmount: 0,
            OtherTaxesAmount: 0,
            NetTotalAmount: 450.00m,
            Notes: "Caseta La Carbonera"
        ));

        var auditRes = await service.AuditVoucherDetailAsync(detail.Value.Id, new AuditExpenseVoucherDetailRequest(
            IsApprovedByImmediateBoss: true,
            IsApprovedByAccounting: true,
            AuthorizedAmount: 450.00m,
            AuditorName: "Contador Fiscal Vortex",
            Notes: "Boleto validado con IAVE"
        ));

        auditRes.IsSuccess.Should().BeTrue();
        auditRes.Value.Status.Should().Be("AUDITADO_CONTABILIDAD");
        auditRes.Value.AccountingAuditor.Should().Be("Contador Fiscal Vortex");
    }

    [Fact]
    public async Task Service_UploadDigitalAttachment_StoresWithSha256()
    {
        var db = CreateInMemoryDbContext("Db_UploadAttachment_Wf");
        var policyProvider = new TestTenantPolicyProvider(1);
        var tenantContext = new TestTenantContext { CurrentCompanyId = 1 };
        var service = new TravelExpenseAuditService(db, policyProvider, tenantContext, NullLogger<TravelExpenseAuditService>.Instance);

        var v = await service.CreateExpenseVoucherAsync(new CreateExpenseVoucherRequest(
            EmployeeId: 105,
            EmployeeCode: "OP-454",
            EmployeeFullName: "Roberto Garza",
            Purpose: "Ruta Puebla",
            Destination: "Puebla, Pue.",
            VehicleCode: "TR-108",
            TripFolio: "VIAJE-2026-905",
            RequestedAmount: 1500.00m,
            ReturnDate: null,
            Comments: "Viáticos"
        ));

        var attachRes = await service.UploadAttachmentAsync(new UploadDigitalAttachmentRequest(
            ExpenseHeaderId: v.Value.Id,
            VoucherDetailId: null,
            FileName: "CFDI_Factura_Gasolina.xml",
            FileExtension: ".xml",
            ContentType: "application/xml",
            FileSizeBytes: 1024,
            AttachmentCategory: "CFDI_XML",
            Base64Content: Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes("<cfdi:Comprobante ... />"))
        ));

        attachRes.IsSuccess.Should().BeTrue();
        attachRes.Value.HashSha256.Should().NotBeNullOrEmpty();
        attachRes.Value.StoragePath.Should().Contain(v.Value.Folio);

        var list = await service.GetAttachmentsByHeaderIdAsync(v.Value.Id);
        list.Should().HaveCount(1);
    }

    [Fact]
    public async Task Service_ConsolidateExpenseRequests_CreatesBatchAndLinksHeaders()
    {
        var db = CreateInMemoryDbContext("Db_Consolidate_Wf");
        var policyProvider = new TestTenantPolicyProvider(1);
        var tenantContext = new TestTenantContext { CurrentCompanyId = 1 };
        var service = new TravelExpenseAuditService(db, policyProvider, tenantContext, NullLogger<TravelExpenseAuditService>.Instance);

        var v1 = await service.CreateExpenseVoucherAsync(new CreateExpenseVoucherRequest(
            EmployeeId: 106,
            EmployeeCode: "OP-455",
            EmployeeFullName: "Esteban Morales",
            Purpose: "Tramo 1",
            Destination: "Toluca",
            VehicleCode: "TR-110",
            TripFolio: "V-1",
            RequestedAmount: 2000.00m,
            ReturnDate: null,
            Comments: "Tramo 1"
        ));

        var v2 = await service.CreateExpenseVoucherAsync(new CreateExpenseVoucherRequest(
            EmployeeId: 106,
            EmployeeCode: "OP-455",
            EmployeeFullName: "Esteban Morales",
            Purpose: "Tramo 2",
            Destination: "Morelia",
            VehicleCode: "TR-110",
            TripFolio: "V-2",
            RequestedAmount: 1500.00m,
            ReturnDate: null,
            Comments: "Tramo 2"
        ));

        var batchRes = await service.ConsolidateExpenseRequestsAsync(new ConsolidateExpenseRequestsPayload(
            EmployeeId: 106,
            ExpenseHeaderIds: new List<int> { v1.Value.Id, v2.Value.Id },
            ConsolidationReason: "Fusión de solicitudes por circuito redondo Toluca-Morelia",
            ProcessedBy: "Coordinador Tráfico"
        ));

        batchRes.IsSuccess.Should().BeTrue();
        batchRes.Value.BatchFolio.Should().StartWith("LOT-VIAT-");
        batchRes.Value.ConsolidatedRequestsCount.Should().Be(2);

        var batches = await service.GetConsolidatedBatchesAsync();
        batches.Should().HaveCount(1);
    }

    [Fact]
    public async Task Service_ExtraordinaryExpense_CreateAndAuthorize()
    {
        var db = CreateInMemoryDbContext("Db_Extraordinary_Wf");
        var policyProvider = new TestTenantPolicyProvider(1);
        var tenantContext = new TestTenantContext { CurrentCompanyId = 1 };
        var service = new TravelExpenseAuditService(db, policyProvider, tenantContext, NullLogger<TravelExpenseAuditService>.Instance);

        var createRes = await service.CreateExtraordinaryExpenseAsync(new CreateExtraordinaryExpenseRequest(
            IncidentFolio: "INC-MAN-01",
            TripFolio: "VIAJE-2026-910",
            EmployeeId: 107,
            EmployeeFullName: "Pedro Infante",
            ExpenseConcept: "GRUA_CARRETERA",
            AmountRequested: 3500.00m,
            Justification: "Ponchadura múltiple en autopista 57",
            LocationHighway: "KM 120 Autopista México-Querétaro"
        ));

        createRes.IsSuccess.Should().BeTrue();
        createRes.Value.ApprovalStatus.Should().Be("PENDIENTE");

        var authRes = await service.AuthorizeExtraordinaryExpenseAsync(createRes.Value.Id, new AuthorizeExtraordinaryExpenseRequest(
            IsApproved: true,
            ApprovedAmount: 3500.00m,
            AuthorizedBy: "Director de Operaciones",
            Notes: "Autorizada maniobra de grúa de urgencia"
        ));

        authRes.IsSuccess.Should().BeTrue();
        authRes.Value.ApprovalStatus.Should().Be("APROBADO_GERENCIA");
        authRes.Value.AmountApproved.Should().Be(3500.00m);
    }
}
