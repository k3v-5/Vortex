import React from 'react';
import {
  VortexBlockShell,
  VortexDataTable,
  VortexButton,
  VortexSelect,
  VortexDataTableColumn,
 useVortexI18n, } from '../../components/vortex';
import { Plus, CreditCard } from 'lucide-react';
import type {
  PurchaseOrderAuthorizationDto,
  PurchaseOrderLineItemDto,
  InvoicePartRelationshipDto,
  InvoicePurchaseOrderLinkDto,
  PaymentSchedulingBatchDto,
  PaymentSchedulingItemDto,
  MassivePaymentDisbursementDto,
  WarehousePurchaseRequisitionDto,
  GoodsReceiptConfirmationDto,
} from './procurementPaymentTypes';

interface ProcurementPaymentTabsProps {
  activeTab: string;
  authorizations: PurchaseOrderAuthorizationDto[];
  authColumns: VortexDataTableColumn<PurchaseOrderAuthorizationDto>[];
  lineItems: PurchaseOrderLineItemDto[];
  lineItemColumns: VortexDataTableColumn<PurchaseOrderLineItemDto>[];
  selectedPoId: number;
  handleSelectPo: (poId: number) => Promise<void>;
  invoiceParts: InvoicePartRelationshipDto[];
  invoicePartColumns: VortexDataTableColumn<InvoicePartRelationshipDto>[];
  selectedInvoiceId: number;
  handleSelectInvoice: (invId: number) => Promise<void>;
  invoiceLinks: InvoicePurchaseOrderLinkDto[];
  invoiceLinkColumns: VortexDataTableColumn<InvoicePurchaseOrderLinkDto>[];
  paymentBatches: PaymentSchedulingBatchDto[];
  batchColumns: VortexDataTableColumn<PaymentSchedulingBatchDto>[];
  selectedBatchId: number | null;
  handleSelectBatch: (bId: number) => Promise<void>;
  batchItems: PaymentSchedulingItemDto[];
  batchItemColumns: VortexDataTableColumn<PaymentSchedulingItemDto>[];
  disbursements: MassivePaymentDisbursementDto[];
  disbursementColumns: VortexDataTableColumn<MassivePaymentDisbursementDto>[];
  requisitions: WarehousePurchaseRequisitionDto[];
  requisitionColumns: VortexDataTableColumn<WarehousePurchaseRequisitionDto>[];
  goodsReceipts: GoodsReceiptConfirmationDto[];
  goodsReceiptColumns: VortexDataTableColumn<GoodsReceiptConfirmationDto>[];
  onOpenAuthModal: () => void;
  onOpenLineItemModal: () => void;
  onOpenInvoicePartModal: () => void;
  onOpenInvoiceLinkModal: () => void;
  onOpenBatchModal: () => void;
  onOpenDisbursementModal: () => void;
  onOpenRequisitionModal: () => void;
  onOpenReceiptModal: () => void;
}

export const ProcurementPaymentTabs: React.FC<ProcurementPaymentTabsProps> = ({
  activeTab,
  authorizations,
  authColumns,
  lineItems,
  lineItemColumns,
  selectedPoId,
  handleSelectPo,
  invoiceParts,
  invoicePartColumns,
  selectedInvoiceId,
  handleSelectInvoice,
  invoiceLinks,
  invoiceLinkColumns,
  paymentBatches,
  batchColumns,
  selectedBatchId,
  handleSelectBatch,
  batchItems,
  batchItemColumns,
  disbursements,
  disbursementColumns,
  requisitions,
  requisitionColumns,
  goodsReceipts,
  goodsReceiptColumns,
  onOpenAuthModal,
  onOpenLineItemModal,
  onOpenInvoicePartModal,
  onOpenInvoiceLinkModal,
  onOpenBatchModal,
  onOpenDisbursementModal,
  onOpenRequisitionModal,
  onOpenReceiptModal,
}) => {
  const { t } = useVortexI18n();
  if (activeTab === 'autorizaciones') {
    return (
      <VortexBlockShell
        businessRulesKey="fleet"
        blockId="blk-auths"
        title={t('Autorizaciones de Órdenes de Compra')}
        subtitle={t('Dictamen de compra, verificación de límites por política de empresa y aprobación escalonada.')}
      >
        <div className="flex justify-between items-center mb-4">
          <span className="text-xs text-[var(--vtx-textSecondary)]">
            
            {t('Mostrando')} {authorizations.length} autorización(es)
          </span>
          <VortexButton variant="primary" size="sm" onClick={onOpenAuthModal}>
            <Plus className="w-4 h-4 mr-2" />
            Nueva Autorización OC
          </VortexButton>
        </div>
        <VortexDataTable
          columns={authColumns}
          data={authorizations}
          emptyText="No hay autorizaciones de compra registradas."
          rowKey="id"
        />
      </VortexBlockShell>
    );
  }

  if (activeTab === 'partidas') {
    return (
      <div className="space-y-6">
        <VortexBlockShell
          blockId="blk-lines"
          title="Partidas de Orden de Compra"
          subtitle={t('Detalle de insumos, materiales y repuestos asociados a la orden seleccionada.')}
        >
          <div className="flex justify-between items-center mb-4">
            <div className="flex items-center gap-2">
              <span className="text-xs text-[var(--vtx-textSecondary)]">Orden Seleccionada:</span>
              <VortexSelect
                value={selectedPoId.toString()}
                onChange={(val) => handleSelectPo(Number(val))}
                options={authorizations.map((a) => ({
                  value: a.purchaseOrderId.toString(),
                  label: `${a.purchaseOrderFolio} - ${a.supplierName}`,
                }))}
              />
            </div>
            <VortexButton variant="primary" size="sm" onClick={onOpenLineItemModal}>
              <Plus className="w-4 h-4 mr-2" />
              Nueva Partida
            </VortexButton>
          </div>
          <VortexDataTable
            columns={lineItemColumns}
            data={lineItems}
            emptyText="No hay partidas asociadas para esta orden de compra."
            rowKey="id"
          />
        </VortexBlockShell>

        <VortexBlockShell
          blockId="blk-parts"
          title="Refacciones Vinculadas a Factura de Proveedor"
          subtitle={t('Control de piezas ingresadas a taller o inventario mediante facturas validadas.')}
        >
          <div className="flex justify-between items-center mb-4">
            <div className="flex items-center gap-2">
              <span className="text-xs text-[var(--vtx-textSecondary)]">Factura Proveedor:</span>
              <VortexSelect
                value={selectedInvoiceId.toString()}
                onChange={(val) => handleSelectInvoice(Number(val))}
                options={invoiceLinks.map((inv) => ({
                  value: inv.supplierInvoiceId.toString(),
                  label: `${inv.supplierInvoiceFolio} - ${inv.purchaseOrderFolio}`,
                }))}
              />
            </div>
            <VortexButton variant="secondary" size="sm" onClick={onOpenInvoicePartModal}>
              <Plus className="w-4 h-4 mr-2" />
              Vincular Refacción
            </VortexButton>
          </div>
          <VortexDataTable
            columns={invoicePartColumns}
            data={invoiceParts}
            emptyText="No hay refacciones vinculadas para esta factura de proveedor."
            rowKey="id"
          />
        </VortexBlockShell>
      </div>
    );
  }

  if (activeTab === 'vinculacion') {
    return (
      <VortexBlockShell
        blockId="blk-links"
        title="Vinculación de Facturas con Órdenes de Compra"
        subtitle={t('Conciliación fiscal SAT (UUID) contra órdenes autorizadas y determinación de saldos pendientes.')}
      >
        <div className="flex justify-between items-center mb-4">
          <span className="text-xs text-[var(--vtx-textSecondary)]">
            
            {t('Mostrando')} {invoiceLinks.length} vínculo(s) de factura
          </span>
          <VortexButton variant="primary" size="sm" onClick={onOpenInvoiceLinkModal}>
            <Plus className="w-4 h-4 mr-2" />
            Vincular Factura con OC
          </VortexButton>
        </div>
        <VortexDataTable
          columns={invoiceLinkColumns}
          data={invoiceLinks}
          emptyText="No hay vínculos de factura con OC registrados."
          rowKey="id"
        />
      </VortexBlockShell>
    );
  }

  if (activeTab === 'programacion') {
    return (
      <div className="space-y-6">
        <VortexBlockShell
          blockId="blk-batches"
          title={t('Lotes de Pago a Proveedores')}
          subtitle="Programación periódica de egresos agrupados por cuenta bancaria y divisa."
        >
          <div className="flex justify-between items-center mb-4">
            <span className="text-xs text-[var(--vtx-textSecondary)]">
              
              {t('Mostrando')} {paymentBatches.length} lote(s)
            </span>
            <VortexButton variant="primary" size="sm" onClick={onOpenBatchModal}>
              <Plus className="w-4 h-4 mr-2" />
              Nuevo Lote de Pago
            </VortexButton>
          </div>
          <VortexDataTable
            columns={batchColumns}
            data={paymentBatches}
            emptyText="No hay lotes de programación registrados."
            rowKey="id"
            onRowClick={(batch) => handleSelectBatch(batch.id)}
          />
        </VortexBlockShell>

        {selectedBatchId && (
          <VortexBlockShell
            blockId="blk-batch-items"
            title={`Facturas en Lote Programado #${selectedBatchId}`}
            subtitle={t('Detalle de facturas programadas con métodos de pago y comisiones.')}
          >
            <VortexDataTable
              columns={batchItemColumns}
              data={batchItems}
              emptyText="No hay partidas asignadas a este lote aún."
              rowKey="id"
            />
          </VortexBlockShell>
        )}
      </div>
    );
  }

  if (activeTab === 'dispersion') {
    return (
      <VortexBlockShell
        blockId="blk-disb"
        title={t('Dispersión Masiva y Confirmación Bancaria')}
        subtitle={t('Ejecución de pagos a cuentas CLABE de proveedores, vinculación a póliza contable y acuse bancario.')}
      >
        <div className="flex justify-between items-center mb-4">
          <span className="text-xs text-[var(--vtx-textSecondary)]">
            
            {t('Mostrando')} {disbursements.length} dispersión(es)
          </span>
          <VortexButton variant="primary" size="sm" onClick={onOpenDisbursementModal}>
            <CreditCard className="w-4 h-4 mr-2" />
            Ejecutar Dispersión Masiva
          </VortexButton>
        </div>
        <VortexDataTable
          columns={disbursementColumns}
          data={disbursements}
          emptyText="No hay registros de dispersión masiva ejecutados."
          rowKey="id"
        />
      </VortexBlockShell>
    );
  }

  if (activeTab === 'almacen') {
    return (
      <div className="space-y-6">
        <VortexBlockShell
          blockId="blk-reqs"
          title="Requisiciones de Compra de Almacén"
          subtitle="Solicitudes de abastecimiento generadas por departamentos operativos y talleres."
        >
          <div className="flex justify-between items-center mb-4">
            <span className="text-xs text-[var(--vtx-textSecondary)]">
              
              {t('Mostrando')} {requisitions.length} requisición(es)
            </span>
            <VortexButton variant="secondary" size="sm" onClick={onOpenRequisitionModal}>
              <Plus className="w-4 h-4 mr-2" />
              
              {t('Nueva Requisición')}
            </VortexButton>
          </div>
          <VortexDataTable
            columns={requisitionColumns}
            data={requisitions}
            emptyText="No hay requisiciones de almacén registradas."
            rowKey="id"
          />
        </VortexBlockShell>

        <VortexBlockShell
          blockId="blk-receipts"
          title={t('Confirmación de Recepción en Almacén')}
          subtitle={t('Entrada física de mercancías, verificación de discrepancias y liberación para pago de factura.')}
        >
          <div className="flex justify-between items-center mb-4">
            <span className="text-xs text-[var(--vtx-textSecondary)]">
              
              {t('Mostrando')} {goodsReceipts.length} recepción(es)
            </span>
            <VortexButton variant="primary" size="sm" onClick={onOpenReceiptModal}>
              <Plus className="w-4 h-4 mr-2" />
              
              {t('Confirmar Recepción')}
            </VortexButton>
          </div>
          <VortexDataTable
            columns={goodsReceiptColumns}
            data={goodsReceipts}
            emptyText="No hay confirmaciones de recepción en almacén."
            rowKey="id"
          />
        </VortexBlockShell>
      </div>
    );
  }

  return null;
};
