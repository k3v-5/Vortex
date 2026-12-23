using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class EquipmentChecklistTemplateConfiguration : IEntityTypeConfiguration<EquipmentChecklistTemplate>
{
    public void Configure(EntityTypeBuilder<EquipmentChecklistTemplate> entity)
    {
        entity.ToTable("EquipmentChecklistTemplates", "EquipmentChecklist");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.Code }).IsUnique();
    }
}

internal sealed class EquipmentChecklistExecutionConfiguration : IEntityTypeConfiguration<EquipmentChecklistExecution>
{
    public void Configure(EntityTypeBuilder<EquipmentChecklistExecution> entity)
    {
        entity.ToTable("EquipmentChecklistExecutions", "EquipmentChecklist");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.Folio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.EquipmentEconomicNumber, e.ExecutionDateUtc });
    }
}

internal sealed class EquipmentActionPlanConfiguration : IEntityTypeConfiguration<EquipmentActionPlan>
{
    public void Configure(EntityTypeBuilder<EquipmentActionPlan> entity)
    {
        entity.ToTable("EquipmentActionPlans", "EquipmentChecklist");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.Folio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.Status });
    }
}

internal sealed class WorkshopTaskMasterConfiguration : IEntityTypeConfiguration<WorkshopTaskMaster>
{
    public void Configure(EntityTypeBuilder<WorkshopTaskMaster> entity)
    {
        entity.ToTable("WorkshopTaskMasters", "EquipmentChecklist");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.TaskCode }).IsUnique();
    }
}

internal sealed class TaskClassificationConfiguration : IEntityTypeConfiguration<TaskClassification>
{
    public void Configure(EntityTypeBuilder<TaskClassification> entity)
    {
        entity.ToTable("TaskClassifications", "EquipmentChecklist");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.Code }).IsUnique();
    }
}

internal sealed class PreventativeClassificationConfiguration : IEntityTypeConfiguration<PreventativeClassification>
{
    public void Configure(EntityTypeBuilder<PreventativeClassification> entity)
    {
        entity.ToTable("PreventativeClassifications", "EquipmentChecklist");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.Code }).IsUnique();
    }
}

internal sealed class ScheduledTaskAssignmentConfiguration : IEntityTypeConfiguration<ScheduledTaskAssignment>
{
    public void Configure(EntityTypeBuilder<ScheduledTaskAssignment> entity)
    {
        entity.ToTable("ScheduledTaskAssignments", "EquipmentChecklist");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.AssignmentFolio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.Status });
    }
}

internal sealed class WorkshopToolItemConfiguration : IEntityTypeConfiguration<WorkshopToolItem>
{
    public void Configure(EntityTypeBuilder<WorkshopToolItem> entity)
    {
        entity.ToTable("WorkshopToolItems", "EquipmentChecklist");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.ToolCode }).IsUnique();
    }
}

internal sealed class ToolAssignmentRecordConfiguration : IEntityTypeConfiguration<ToolAssignmentRecord>
{
    public void Configure(EntityTypeBuilder<ToolAssignmentRecord> entity)
    {
        entity.ToTable("ToolAssignmentRecords", "EquipmentChecklist");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.ToolId, e.Status });
    }
}

internal sealed class YardContainerInventoryConfiguration : IEntityTypeConfiguration<YardContainerInventory>
{
    public void Configure(EntityTypeBuilder<YardContainerInventory> entity)
    {
        entity.ToTable("YardContainerInventories", "EquipmentChecklist");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.ContainerNumber }).IsUnique();
    }
}

internal sealed class ServiceRequestTicketConfiguration : IEntityTypeConfiguration<ServiceRequestTicket>
{
    public void Configure(EntityTypeBuilder<ServiceRequestTicket> entity)
    {
        entity.ToTable("ServiceRequestTickets", "EquipmentChecklist");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.Folio }).IsUnique();
    }
}

internal sealed class AssemblyPreparationBundleConfiguration : IEntityTypeConfiguration<AssemblyPreparationBundle>
{
    public void Configure(EntityTypeBuilder<AssemblyPreparationBundle> entity)
    {
        entity.ToTable("AssemblyPreparationBundles", "EquipmentChecklist");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.BundleCode }).IsUnique();
    }
}

internal sealed class ImssConfrontaBatchConfiguration : IEntityTypeConfiguration<ImssConfrontaBatch>
{
    public void Configure(EntityTypeBuilder<ImssConfrontaBatch> entity)
    {
        entity.ToTable("ImssConfrontaBatches", "FiscalAudit");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.BatchFolio }).IsUnique();
    }
}

internal sealed class ImssConfrontaDiscrepancyConfiguration : IEntityTypeConfiguration<ImssConfrontaDiscrepancy>
{
    public void Configure(EntityTypeBuilder<ImssConfrontaDiscrepancy> entity)
    {
        entity.ToTable("ImssConfrontaDiscrepancies", "FiscalAudit");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.BatchId, e.SocialSecurityNumber });
    }
}

internal sealed class ImssDeterminationCedulaConfiguration : IEntityTypeConfiguration<ImssDeterminationCedula>
{
    public void Configure(EntityTypeBuilder<ImssDeterminationCedula> entity)
    {
        entity.ToTable("ImssDeterminationCedulas", "FiscalAudit");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.CedulaFolio }).IsUnique();
    }
}

internal sealed class AnnualTaxAdjustmentRecordConfiguration : IEntityTypeConfiguration<AnnualTaxAdjustmentRecord>
{
    public void Configure(EntityTypeBuilder<AnnualTaxAdjustmentRecord> entity)
    {
        entity.ToTable("AnnualTaxAdjustmentRecords", "FiscalAudit");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.FiscalYear, e.EmployeeNumber }).IsUnique();
    }
}

internal sealed class GenericLayoutMasterConfiguration : IEntityTypeConfiguration<GenericLayoutMaster>
{
    public void Configure(EntityTypeBuilder<GenericLayoutMaster> entity)
    {
        entity.ToTable("GenericLayoutMasters", "FiscalAudit");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.SampleDownloadPath).HasMaxLength(250);
        entity.Property(e => e.StoredProcedureKey).HasMaxLength(150);
        entity.HasIndex(e => new { e.CompanyId, e.LayoutCode }).IsUnique();
    }
}

internal sealed class GenericLayoutFieldMappingConfiguration : IEntityTypeConfiguration<GenericLayoutFieldMapping>
{
    public void Configure(EntityTypeBuilder<GenericLayoutFieldMapping> entity)
    {
        entity.ToTable("GenericLayoutFieldMappings", "FiscalAudit");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.LayoutMasterId, e.ColumnIndex });
    }
}

internal sealed class FiscalVoucherConceptConfiguration : IEntityTypeConfiguration<FiscalVoucherConcept>
{
    public void Configure(EntityTypeBuilder<FiscalVoucherConcept> entity)
    {
        entity.ToTable("FiscalVoucherConcepts", "FiscalAudit");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.ConceptCode }).IsUnique();
    }
}

internal sealed class XmlCfdiAuditRecordConfiguration : IEntityTypeConfiguration<XmlCfdiAuditRecord>
{
    public void Configure(EntityTypeBuilder<XmlCfdiAuditRecord> entity)
    {
        entity.ToTable("XmlCfdiAuditRecords", "FiscalAudit");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.Uuid }).IsUnique();
    }
}

internal sealed class FiscalTaxMasterConfiguration : IEntityTypeConfiguration<FiscalTaxMaster>
{
    public void Configure(EntityTypeBuilder<FiscalTaxMaster> entity)
    {
        entity.ToTable("FiscalTaxMasters", "FiscalAudit");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.TaxCode }).IsUnique();
    }
}

internal sealed class AutomotiveDealerConfiguration : IEntityTypeConfiguration<AutomotiveDealer>
{
    public void Configure(EntityTypeBuilder<AutomotiveDealer> entity)
    {
        entity.ToTable("AutomotiveDealers", "Distribution");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.DealerCode }).IsUnique();
    }
}

internal sealed class DealerClientRelationshipConfiguration : IEntityTypeConfiguration<DealerClientRelationship>
{
    public void Configure(EntityTypeBuilder<DealerClientRelationship> entity)
    {
        entity.ToTable("DealerClientRelationships", "Distribution");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.DealerId, e.ClientBeneficiaryId });
    }
}

internal sealed class DealerTransitUnitConfiguration : IEntityTypeConfiguration<DealerTransitUnit>
{
    public void Configure(EntityTypeBuilder<DealerTransitUnit> entity)
    {
        entity.ToTable("DealerTransitUnits", "Distribution");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.OrderFolio });
    }
}

internal sealed class FreightOrderPricingConfiguration : IEntityTypeConfiguration<FreightOrderPricing>
{
    public void Configure(EntityTypeBuilder<FreightOrderPricing> entity)
    {
        entity.ToTable("FreightOrderPricings", "Distribution");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.OrderId });
    }
}

internal sealed class FreightOrderPricingHistoryConfiguration : IEntityTypeConfiguration<FreightOrderPricingHistory>
{
    public void Configure(EntityTypeBuilder<FreightOrderPricingHistory> entity)
    {
        entity.ToTable("FreightOrderPricingHistories", "Distribution");
        entity.HasKey(e => e.Id);
    }
}

internal sealed class CommercialAgreementPricingConfiguration : IEntityTypeConfiguration<CommercialAgreementPricing>
{
    public void Configure(EntityTypeBuilder<CommercialAgreementPricing> entity)
    {
        entity.ToTable("CommercialAgreementPricings", "Distribution");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.AgreementFolio }).IsUnique();
    }
}

internal sealed class DirectPaymentAgreementConfiguration : IEntityTypeConfiguration<DirectPaymentAgreement>
{
    public void Configure(EntityTypeBuilder<DirectPaymentAgreement> entity)
    {
        entity.ToTable("DirectPaymentAgreements", "Distribution");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.AgreementFolio }).IsUnique();
    }
}

internal sealed class LogisticsProjectConfiguration : IEntityTypeConfiguration<LogisticsProject>
{
    public void Configure(EntityTypeBuilder<LogisticsProject> entity)
    {
        entity.ToTable("LogisticsProjects", "Distribution");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.ProjectCode }).IsUnique();
    }
}

internal sealed class DistributionPlacementOrderConfiguration : IEntityTypeConfiguration<DistributionPlacementOrder>
{
    public void Configure(EntityTypeBuilder<DistributionPlacementOrder> entity)
    {
        entity.ToTable("DistributionPlacementOrders", "Distribution");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.PlacementFolio }).IsUnique();
    }
}

internal sealed class PurchaseOrderAuthorizationConfiguration : IEntityTypeConfiguration<PurchaseOrderAuthorization>
{
    public void Configure(EntityTypeBuilder<PurchaseOrderAuthorization> entity)
    {
        entity.ToTable("PurchaseOrderAuthorizations", "Procurement");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.PurchaseOrderId });
    }
}

internal sealed class PurchaseOrderLineItemConfiguration : IEntityTypeConfiguration<PurchaseOrderLineItem>
{
    public void Configure(EntityTypeBuilder<PurchaseOrderLineItem> entity)
    {
        entity.ToTable("PurchaseOrderLineItems", "Procurement");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.PurchaseOrderId, e.LineItemNumber });
    }
}

internal sealed class InvoicePurchaseOrderLinkConfiguration : IEntityTypeConfiguration<InvoicePurchaseOrderLink>
{
    public void Configure(EntityTypeBuilder<InvoicePurchaseOrderLink> entity)
    {
        entity.ToTable("InvoicePurchaseOrderLinks", "Procurement");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.SupplierInvoiceId, e.PurchaseOrderId });
    }
}
