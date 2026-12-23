using System;
using System.Collections.Generic;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities
{
        public class TollBooth : Entity<int>, IAuditableEntity, ISoftDeletable
    {
        public new int Id
        {
            get => base.Id;
            set => base.Id = value;
        }

        public int CompanyId { get; set; }
        public string BoothCode { get; set; } = string.Empty; 
        public string BoothName { get; set; } = string.Empty;
        public string HighwayRoute { get; set; } = string.Empty; 
        public string HighwaySegment { get; set; } = string.Empty;
        public string ConcessionaireName { get; set; } = "CAPUFE"; 
        public string ConcessionaireRfc { get; set; } = string.Empty;

        public decimal Latitude { get; set; }
        public decimal Longitude { get; set; }
        public decimal KilometerMarker { get; set; }

        public decimal RateAxles2 { get; set; } 
        public decimal RateAxles3 { get; set; } 
        public decimal RateAxles5 { get; set; } 
        public decimal RateAxles6 { get; set; } 
        public decimal RateAxles8 { get; set; } 
        public decimal RateAxles9 { get; set; } 

        public decimal VatRate { get; set; } = 16.0m;
        public bool RequiresTaxInvoice { get; set; } = true;
        public string IaveSctCode { get; set; } = string.Empty; 
        public string Status { get; set; } = "ACTIVO"; 

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public string CreatedBy { get; set; } = "SYSTEM";
        public DateTime? UpdatedAtUtc { get; set; }
        public string? UpdatedBy { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAtUtc { get; set; }
        public string? DeletedBy { get; set; }
    }

        public class VehicleTollTag : Entity<int>, IAuditableEntity, ISoftDeletable
    {
        public new int Id
        {
            get => base.Id;
            set => base.Id = value;
        }

        public int CompanyId { get; set; }
        public int UnitId { get; set; }
        public string EconomicNumber { get; set; } = string.Empty; 

        public string TagProvider { get; set; } = "IAVE"; 
        public string TagCardNumber { get; set; } = string.Empty; 
        public string AccountNumber { get; set; } = string.Empty; 

        public string TagModality { get; set; } = "POSTPAGO"; 
        public decimal CurrentBalanceAmount { get; set; } 
        public decimal CreditLimitAmount { get; set; } 

        public DateTime AssignedDateUtc { get; set; } = DateTime.UtcNow;
        public string Status { get; set; } = "ACTIVO"; 
        public string SystemNotes { get; set; } = string.Empty;

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public string CreatedBy { get; set; } = "SYSTEM";
        public DateTime? UpdatedAtUtc { get; set; }
        public string? UpdatedBy { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAtUtc { get; set; }
        public string? DeletedBy { get; set; }
    }

        public class TollCrossingTransaction : Entity<int>, IAuditableEntity, ISoftDeletable
    {
        public new int Id
        {
            get => base.Id;
            set => base.Id = value;
        }

        public int CompanyId { get; set; }
        public string TransactionFolio { get; set; } = string.Empty; 
        public int VehicleTollTagId { get; set; }
        public string TagCardNumber { get; set; } = string.Empty;
        public int UnitId { get; set; }
        public string EconomicNumber { get; set; } = string.Empty;
        public int? OperatorId { get; set; }
        public string OperatorName { get; set; } = string.Empty;

        public int? TripAssignmentId { get; set; }
        public string TripAssignmentFolio { get; set; } = string.Empty; 

        public int? TollBoothId { get; set; }
        public string BoothCode { get; set; } = string.Empty;
        public string BoothName { get; set; } = string.Empty;
        public string LaneNumber { get; set; } = "CARRIL-02"; 

        public DateTime CrossingTimestampUtc { get; set; } = DateTime.UtcNow;
        public int BilledAxlesCount { get; set; } = 6; 
        public decimal ExpectedAmount { get; set; } 
        public decimal ChargedAmount { get; set; } 
        public decimal VarianceAmount => ChargedAmount - ExpectedAmount;

        public string PaymentMethod { get; set; } = "TAG_ELECTRONICO"; 
        public string AuthorizationFolio { get; set; } = string.Empty; 
        public string TagProvider { get; set; } = "IAVE";

        public string AuditStatus { get; set; } = "CONCILIADO_CONFORME";

        public string AuditRemarks { get; set; } = string.Empty;
        public int? TollInvoiceReconciliationId { get; set; }

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public string CreatedBy { get; set; } = "SYSTEM";
        public DateTime? UpdatedAtUtc { get; set; }
        public string? UpdatedBy { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAtUtc { get; set; }
        public string? DeletedBy { get; set; }
    }

        public class LoadingUnloadingManeuverVoucher : Entity<int>, IAuditableEntity, ISoftDeletable
    {
        public new int Id
        {
            get => base.Id;
            set => base.Id = value;
        }

        public int CompanyId { get; set; }
        public string VoucherFolio { get; set; } = string.Empty; 
        public string TripAssignmentFolio { get; set; } = string.Empty;

        public int UnitId { get; set; }
        public string EconomicNumber { get; set; } = string.Empty;
        public int OperatorId { get; set; }
        public string OperatorName { get; set; } = string.Empty;

        public string ManeuverType { get; set; } = "DESCARGA_EN_BODEGA";

        public string LocationFacilityName { get; set; } = string.Empty; 
        public string CityAndState { get; set; } = string.Empty; 

        public int? VendorId { get; set; }
        public string VendorName { get; set; } = string.Empty; 
        public string VendorRfc { get; set; } = string.Empty;

        public decimal SubtotalAmount { get; set; }
        public decimal VatAmount { get; set; } 
        public decimal VatWithholdingAmount { get; set; } 
        public decimal TotalAmount { get; set; }

        public bool BillToCustomer { get; set; } = true; 
        public string CustomerInvoiceFolio { get; set; } = string.Empty;

        public string AuthorizedBy { get; set; } = "Coordinador de Tráfico";
        public string Status { get; set; } = "AUTORIZADO";

        public string EvidencePhotoUrl { get; set; } = string.Empty; 
        public string IntermodalContainerNumber { get; set; } = string.Empty; 

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public string CreatedBy { get; set; } = "SYSTEM";
        public DateTime? UpdatedAtUtc { get; set; }
        public string? UpdatedBy { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAtUtc { get; set; }
        public string? DeletedBy { get; set; }
    }

        public class TollInvoiceReconciliation : Entity<int>, IAuditableEntity, ISoftDeletable
    {
        public new int Id
        {
            get => base.Id;
            set => base.Id = value;
        }

        public int CompanyId { get; set; }
        public string ReconciliationFolio { get; set; } = string.Empty; 
        public string TagProvider { get; set; } = "IAVE"; 

        public string SupplierInvoiceFolio { get; set; } = string.Empty;
        public string SupplierInvoiceUuid { get; set; } = string.Empty; 
        public DateTime InvoiceDateUtc { get; set; } = DateTime.UtcNow;

        public DateTime PeriodStartDateUtc { get; set; }
        public DateTime PeriodEndDateUtc { get; set; }

        public int TotalCrossingsCount { get; set; }
        public decimal TotalExpectedAmount { get; set; }
        public decimal TotalInvoiceAmount { get; set; }
        public decimal DiscrepancyAmount => TotalInvoiceAmount - TotalExpectedAmount;

        public string Status { get; set; } = "CONCILIADO_CONFORME";

        public string ResolutionNotes { get; set; } = string.Empty;

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public string CreatedBy { get; set; } = "SYSTEM";
        public DateTime? UpdatedAtUtc { get; set; }
        public string? UpdatedBy { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAtUtc { get; set; }
        public string? DeletedBy { get; set; }
    }
}
