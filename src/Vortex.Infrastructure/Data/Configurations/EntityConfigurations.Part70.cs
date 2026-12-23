using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class TerminalYardGateEventConfiguration : IEntityTypeConfiguration<TerminalYardGateEvent>
{
    public void Configure(EntityTypeBuilder<TerminalYardGateEvent> entity)
    {
        entity.ToTable("TerminalYardGateEvents", "TerminalYard");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TractorUnitNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TractorPlates).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TrailerNumber).HasMaxLength(50);
        entity.Property(e => e.ContainerNumber).HasMaxLength(50);
        entity.Property(e => e.SealNumber).HasMaxLength(100);
        entity.Property(e => e.SecondarySealNumber).HasMaxLength(100);
        entity.Property(e => e.DriverName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.DriverLicense).HasMaxLength(100).IsRequired();
        entity.Property(e => e.CarrierName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.DispatchOrderFolio).HasMaxLength(50);
        entity.Property(e => e.CustomerName).HasMaxLength(200);
        entity.Property(e => e.OriginOrDestination).HasMaxLength(300);
        entity.Property(e => e.RejectionReason).HasMaxLength(500);
        entity.Property(e => e.SecurityGuardUsername).HasMaxLength(100).IsRequired();
        entity.Property(e => e.DigitalSignatureHash).HasMaxLength(128);
        entity.Property(e => e.Observations).HasMaxLength(1000);
        entity.HasIndex(e => new { e.CompanyId, e.Folio }).IsUnique();
        entity.HasOne(e => e.YardFacility)
        .WithMany(y => y.GateAccessEvents)
        .HasForeignKey(e => e.YardFacilityId)
        .OnDelete(DeleteBehavior.Restrict);
        entity.HasOne(e => e.AssignedParkingSpot)
        .WithMany()
        .HasForeignKey(e => e.AssignedParkingSpotId)
        .OnDelete(DeleteBehavior.SetNull);
    }
}

internal sealed class TerminalYardSpottingMovementConfiguration : IEntityTypeConfiguration<TerminalYardSpottingMovement>
{
    public void Configure(EntityTypeBuilder<TerminalYardSpottingMovement> entity)
    {
        entity.ToTable("TerminalYardSpottingMovements", "TerminalYard");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.UnitOrTrailerIdentifier).HasMaxLength(100).IsRequired();
        entity.Property(e => e.HostlerOperatorName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.SpotterTruckUnitNumber).HasMaxLength(50);
        entity.Property(e => e.InitialOdometer).HasPrecision(12, 2);
        entity.Property(e => e.FinalOdometer).HasPrecision(12, 2);
        entity.Property(e => e.SpottingFeeAmount).HasPrecision(18, 2);
        entity.Property(e => e.BillingInvoiceFolio).HasMaxLength(50);
        entity.Property(e => e.DispatchOrderFolio).HasMaxLength(50);
        entity.Property(e => e.Observations).HasMaxLength(1000);
        entity.HasIndex(e => new { e.CompanyId, e.Folio }).IsUnique();
        entity.HasOne(e => e.YardFacility)
        .WithMany(y => y.SpottingMovements)
        .HasForeignKey(e => e.YardFacilityId)
        .OnDelete(DeleteBehavior.Restrict);
        entity.HasOne(e => e.SourceSpot)
        .WithMany()
        .HasForeignKey(e => e.SourceSpotId)
        .OnDelete(DeleteBehavior.Restrict);
        entity.HasOne(e => e.TargetSpot)
        .WithMany()
        .HasForeignKey(e => e.TargetSpotId)
        .OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class TerminalYardOperationExpenseConfiguration : IEntityTypeConfiguration<TerminalYardOperationExpense>
{
    public void Configure(EntityTypeBuilder<TerminalYardOperationExpense> entity)
    {
        entity.ToTable("TerminalYardOperationExpenses", "TerminalYard");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ExpenseType).HasMaxLength(100).IsRequired();
        entity.Property(e => e.Amount).HasPrecision(18, 2);
        entity.Property(e => e.Currency).HasMaxLength(10).IsRequired();
        entity.Property(e => e.AuthorizedBy).HasMaxLength(100);
        entity.Property(e => e.ReceiptOrTicketNumber).HasMaxLength(100);
        entity.Property(e => e.ExpenseDescription).HasMaxLength(500);
        entity.HasOne(e => e.YardSpottingMovement)
        .WithMany(m => m.OperationExpenses)
        .HasForeignKey(e => e.YardSpottingMovementId)
        .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class TerminalYardInspectionChecklistConfiguration : IEntityTypeConfiguration<TerminalYardInspectionChecklist>
{
    public void Configure(EntityTypeBuilder<TerminalYardInspectionChecklist> entity)
    {
        entity.ToTable("TerminalYardInspectionChecklists", "TerminalYard");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.SectionName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.ItemName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.SeverityLevel).HasMaxLength(50).IsRequired();
        entity.Property(e => e.InspectorNotes).HasMaxLength(500);
        entity.Property(e => e.EvidencePhotoUrl).HasMaxLength(1000);
        entity.HasOne(e => e.YardGateAccessEvent)
        .WithMany(g => g.InspectionChecklistItems)
        .HasForeignKey(e => e.YardGateAccessEventId)
        .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class B2bCommercialAccountConfiguration : IEntityTypeConfiguration<B2bCommercialAccount>
{
    public void Configure(EntityTypeBuilder<B2bCommercialAccount> entity)
    {
        entity.ToTable("B2bCommercialAccounts", "CommercialPortal");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.AccountCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.LegalBusinessName).HasMaxLength(250).IsRequired();
        entity.Property(e => e.CommercialTradeName).HasMaxLength(250).IsRequired();
        entity.Property(e => e.TaxIdRfc).HasMaxLength(20).IsRequired();
        entity.Property(e => e.FiscalRegimeCode).HasMaxLength(10).IsRequired();
        entity.Property(e => e.PostalCode).HasMaxLength(10).IsRequired();
        entity.Property(e => e.FiscalAddress).HasMaxLength(500);
        entity.Property(e => e.CreditLimitAmount).HasPrecision(18, 2);
        entity.Property(e => e.CurrentBalanceDue).HasPrecision(18, 2);
        entity.Property(e => e.PrimaryContactName).HasMaxLength(150);
        entity.Property(e => e.PrimaryEmail).HasMaxLength(150);
        entity.Property(e => e.PrimaryPhone).HasMaxLength(50);
        entity.Property(e => e.DefaultCurrency).HasMaxLength(10);
        entity.HasIndex(e => new { e.CompanyId, e.AccountCode }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.TaxIdRfc });
    }
}

internal sealed class B2bPortalUserAccessConfiguration : IEntityTypeConfiguration<B2bPortalUserAccess>
{
    public void Configure(EntityTypeBuilder<B2bPortalUserAccess> entity)
    {
        entity.ToTable("B2bPortalUserAccesses", "CommercialPortal");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Username).HasMaxLength(100).IsRequired();
        entity.Property(e => e.FullName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.Email).HasMaxLength(150).IsRequired();
        entity.Property(e => e.PasswordHashSha256).HasMaxLength(64).IsRequired();
        entity.Property(e => e.AssignedExecutiveEmployeeName).HasMaxLength(150);
        entity.Property(e => e.PhoneNumber).HasMaxLength(50);
        entity.HasOne(e => e.CommercialAccount)
        .WithMany(a => a.PortalUsers)
        .HasForeignKey(e => e.CommercialAccountId)
        .OnDelete(DeleteBehavior.Cascade);
        entity.HasIndex(e => new { e.CompanyId, e.Username }).IsUnique();
    }
}

internal sealed class B2bDeliveryEvidenceConfiguration : IEntityTypeConfiguration<B2bDeliveryEvidence>
{
    public void Configure(EntityTypeBuilder<B2bDeliveryEvidence> entity)
    {
        entity.ToTable("B2bDeliveryEvidences", "CommercialPortal");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.EvidenceFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ShippingOrderFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.InvoiceFolio).HasMaxLength(50);
        entity.Property(e => e.FileName).HasMaxLength(255).IsRequired();
        entity.Property(e => e.StorageUrl).HasMaxLength(1000).IsRequired();
        entity.Property(e => e.FileSha256Hash).HasMaxLength(64).IsRequired();
        entity.Property(e => e.ReceiverPersonName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.DeliveryLocationAddress).HasMaxLength(500);
        entity.Property(e => e.Latitude).HasPrecision(9, 6);
        entity.Property(e => e.Longitude).HasPrecision(9, 6);
        entity.Property(e => e.VerifiedBy).HasMaxLength(100);
        entity.HasOne(e => e.CommercialAccount)
        .WithMany(a => a.DeliveryEvidences)
        .HasForeignKey(e => e.CommercialAccountId)
        .OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class B2bCommercialIncidentConfiguration : IEntityTypeConfiguration<B2bCommercialIncident>
{
    public void Configure(EntityTypeBuilder<B2bCommercialIncident> entity)
    {
        entity.ToTable("B2bCommercialIncidents", "CommercialPortal");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Title).HasMaxLength(200).IsRequired();
        entity.Property(e => e.IncidentCategory).HasMaxLength(100).IsRequired();
        entity.Property(e => e.AssociatedOrderOrInvoiceFolio).HasMaxLength(50);
        entity.Property(e => e.ReportedBy).HasMaxLength(150).IsRequired();
        entity.Property(e => e.IncidentDescription).HasMaxLength(2000).IsRequired();
        entity.Property(e => e.AssignedRepresentativeName).HasMaxLength(150);
        entity.Property(e => e.ResolutionNotes).HasMaxLength(2000);
        entity.Property(e => e.FinancialImpactAmount).HasPrecision(18, 2);
        entity.HasOne(e => e.CommercialAccount)
        .WithMany(a => a.CommercialIncidents)
        .HasForeignKey(e => e.CommercialAccountId)
        .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class B2bClientBillingRequirementConfiguration : IEntityTypeConfiguration<B2bClientBillingRequirement>
{
    public void Configure(EntityTypeBuilder<B2bClientBillingRequirement> entity)
    {
        entity.ToTable("B2bClientBillingRequirements", "CommercialPortal");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.DefaultCfdiUsageCode).HasMaxLength(10).IsRequired();
        entity.Property(e => e.DefaultPaymentMethodCode).HasMaxLength(10).IsRequired();
        entity.Property(e => e.DefaultPaymentTypeCode).HasMaxLength(10).IsRequired();
        entity.Property(e => e.AddendaIdentifier).HasMaxLength(50);
        entity.Property(e => e.NotificationEmails).HasMaxLength(500);
        entity.Property(e => e.SpecificBillingInstructions).HasMaxLength(1000);
        entity.HasOne(e => e.CommercialAccount)
        .WithOne(a => a.BillingRequirement)
        .HasForeignKey<B2bClientBillingRequirement>(e => e.CommercialAccountId)
        .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class B2bCommercialStatementItemConfiguration : IEntityTypeConfiguration<B2bCommercialStatementItem>
{
    public void Configure(EntityTypeBuilder<B2bCommercialStatementItem> entity)
    {
        entity.ToTable("B2bCommercialStatementItems", "CommercialPortal");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.DocumentFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.DocumentType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TotalAmount).HasPrecision(18, 2);
        entity.Property(e => e.OutstandingBalance).HasPrecision(18, 2);
        entity.Property(e => e.Currency).HasMaxLength(10).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
        entity.Property(e => e.UuidFiscal).HasMaxLength(50);
        entity.HasOne(e => e.CommercialAccount)
        .WithMany(a => a.StatementItems)
        .HasForeignKey(e => e.CommercialAccountId)
        .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class EdiTransactionBatchConfiguration : IEntityTypeConfiguration<EdiTransactionBatch>
{
    public void Configure(EntityTypeBuilder<EdiTransactionBatch> entity)
    {
        entity.ToTable("EdiTransactionBatches", "FreightOrders");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.BatchFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TradingPartnerCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TradingPartnerName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.OriginalFileName).HasMaxLength(255).IsRequired();
        entity.Property(e => e.StorageUrl).HasMaxLength(1000);
        entity.Property(e => e.FileSha256Checksum).HasMaxLength(64).IsRequired();
        entity.Property(e => e.ProcessingSummary).HasMaxLength(2000);
        entity.HasMany(e => e.ErrorRecords)
        .WithOne(r => r.Batch)
        .HasForeignKey(r => r.EdiBatchId)
        .OnDelete(DeleteBehavior.Cascade);
        entity.HasIndex(e => new { e.CompanyId, e.BatchFolio }).IsUnique();
    }
}

internal sealed class EdiTransactionErrorConfiguration : IEntityTypeConfiguration<EdiTransactionError>
{
    public void Configure(EntityTypeBuilder<EdiTransactionError> entity)
    {
        entity.ToTable("EdiTransactionErrors", "FreightOrders");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.SegmentIdentifier).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ErrorCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ErrorDescription).HasMaxLength(500).IsRequired();
        entity.Property(e => e.RawSegmentContent).HasMaxLength(2000);
        entity.Property(e => e.ResolutionNotes).HasMaxLength(1000);
    }
}

internal sealed class FreightOrderPlanHeaderConfiguration : IEntityTypeConfiguration<FreightOrderPlanHeader>
{
    public void Configure(EntityTypeBuilder<FreightOrderPlanHeader> entity)
    {
        entity.ToTable("FreightOrderPlanHeaders", "FreightOrders");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.PlanFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.PlanName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.CommercialAccountName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.OriginHubName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.DestinationHubName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.EstimatedTotalWeightTons).HasPrecision(18, 4);
        entity.Property(e => e.EstimatedTotalFreightRevenue).HasPrecision(18, 2);
        entity.Property(e => e.SpecialOperatingInstructions).HasMaxLength(2000);
        entity.HasMany(e => e.Items)
        .WithOne(i => i.PlanHeader)
        .HasForeignKey(i => i.PlanHeaderId)
        .OnDelete(DeleteBehavior.Cascade);
        entity.HasIndex(e => new { e.CompanyId, e.PlanFolio }).IsUnique();
    }
}
