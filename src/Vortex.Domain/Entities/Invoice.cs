using System;
using System.Collections.Generic;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class Invoice : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public string Folio { get; private set; } = string.Empty;
    public string Serie { get; private set; } = "A";
    public int CompanyId { get; private set; }
    public string InvoiceType { get; private set; } = "INGRESO"; 
    public string Status { get; private set; } = "BORRADOR"; 
    public DateTime IssueDateUtc { get; set; }
    public string PaymentForm { get; private set; } = "99"; 
    public string PaymentMethod { get; private set; } = "PPD"; 
    public string Currency { get; private set; } = "MXN";
    public decimal ExchangeRate { get; private set; } = 1.0m;
    public string ExpeditionPlace { get; private set; } = "01000";

    public int ClientId { get; private set; }
    public string ClientRfc { get; private set; } = string.Empty;
    public string ClientBusinessName { get; private set; } = string.Empty;
    public string ClientTaxRegime { get; private set; } = "601";
    public string ClientPostalCode { get; private set; } = "01000";
    public string CfdiUse { get; private set; } = "G03";

    public int? AssignmentOrderId { get; private set; }

    public DateTime CreatedAtUtc { get; set; }
    public string CreatedBy { get; set; } = "system";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public InvoiceTotals Totals { get; private set; } = null!;
    public List<InvoiceItem> Items { get; private set; } = [];
    public InvoiceCartaPorte? CartaPorte { get; private set; }
    public InvoiceTimbre? Timbre { get; private set; }

    protected Invoice() { }

    public Invoice(
        string folio,
        string serie,
        int companyId,
        int clientId,
        string clientRfc,
        string clientBusinessName,
        string clientTaxRegime,
        string clientPostalCode,
        string cfdiUse,
        string invoiceType = "INGRESO",
        string paymentForm = "99",
        string paymentMethod = "PPD",
        string currency = "MXN",
        string expeditionPlace = "01000",
        int? assignmentOrderId = null,
        string createdBy = "system")
    {
        Folio = folio;
        Serie = serie;
        CompanyId = companyId;
        ClientId = clientId;
        ClientRfc = clientRfc;
        ClientBusinessName = clientBusinessName;
        ClientTaxRegime = clientTaxRegime;
        ClientPostalCode = clientPostalCode;
        CfdiUse = cfdiUse;
        InvoiceType = invoiceType;
        PaymentForm = paymentForm;
        PaymentMethod = paymentMethod;
        Currency = currency;
        ExpeditionPlace = expeditionPlace;
        AssignmentOrderId = assignmentOrderId;
        Status = "BORRADOR";
        IssueDateUtc = DateTime.UtcNow;
        CreatedAtUtc = DateTime.UtcNow;
        CreatedBy = createdBy;

        Totals = new InvoiceTotals(this);
    }

    public void AddItem(
        string productServiceCode,
        string description,
        string unitCode,
        string unit,
        decimal quantity,
        decimal unitPrice,
        decimal taxRate = 0.16m,
        decimal retentionRate = 0m,
        string? itemCode = null)
    {
        if (Status != "BORRADOR")
        {
            throw new InvalidOperationException($"No se pueden agregar partidas a una factura en estado {Status}.");
        }

        var item = new InvoiceItem(
            this,
            productServiceCode,
            description,
            unitCode,
            unit,
            quantity,
            unitPrice,
            taxRate,
            retentionRate,
            itemCode
        );

        Items.Add(item);
        RecalculateTotals();
    }

    public void AttachCartaPorte(InvoiceCartaPorte cartaPorte)
    {
        CartaPorte = cartaPorte;
    }

    public void MarkAsStamped(
        string uuid,
        DateTime stampedAtUtc,
        string satCertNumber,
        string cfdiStamp,
        string satStamp,
        string originalString,
        string qrCode,
        string xmlPayload)
    {
        if (Status == "TIMBRADO")
        {
            throw new InvalidOperationException("La factura ya se encuentra timbrada.");
        }

        Status = "TIMBRADO";
        Timbre = new InvoiceTimbre(
            this,
            uuid,
            stampedAtUtc,
            satCertNumber,
            cfdiStamp,
            satStamp,
            originalString,
            qrCode,
            xmlPayload
        );
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void MarkAsCancelled(string motivo, string acuseXml, string statusCancelled = "Cancelado sin aceptación")
    {
        if (Status != "TIMBRADO")
        {
            throw new InvalidOperationException("Solo se pueden cancelar facturas timbradas.");
        }

        Status = "CANCELADO";
        if (Timbre != null)
        {
            Timbre.RecordCancellation(motivo, acuseXml, statusCancelled);
        }
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void RecalculateTotals()
    {
        Totals ??= new InvoiceTotals(this);
        Totals.Recalculate(Items);
    }
}

public class InvoiceTotals : Entity<int>
{
    public int InvoiceId { get; private set; }
    public Invoice Invoice { get; private set; } = null!;

    public decimal Subtotal { get; private set; }
    public decimal Discount { get; private set; }
    public decimal TaxIvaRate { get; private set; } = 0.16m;
    public decimal TaxIvaAmount { get; private set; }
    public decimal RetentionIvaRate { get; private set; } = 0.04m;
    public decimal RetentionIvaAmount { get; private set; }
    public decimal Total { get; private set; }

    protected InvoiceTotals() { }

    public InvoiceTotals(Invoice invoice)
    {
        Invoice = invoice;
    }

    public void Recalculate(IReadOnlyList<InvoiceItem> items)
    {
        decimal subtotal = 0m;
        decimal taxIva = 0m;
        decimal retIva = 0m;

        foreach (var item in items)
        {
            subtotal += item.Subtotal;
            taxIva += item.TaxAmount;
            retIva += item.RetentionAmount;
        }

        Subtotal = subtotal;
        TaxIvaAmount = taxIva;
        RetentionIvaAmount = retIva;
        Total = subtotal + taxIva - retIva - Discount;
    }
}
