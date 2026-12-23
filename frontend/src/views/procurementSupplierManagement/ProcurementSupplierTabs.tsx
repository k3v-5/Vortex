import React, { useMemo } from 'react';
import {
  VortexButton,
  VortexSpinner,
  VortexEmptyState,
  VortexDataTable,
  VortexInput,
  VortexTabs,
 useVortexI18n, } from '../../components/vortex';
import {
  ShoppingCart,
  PackageCheck,
  FileSpreadsheet,
  Layers,
  FileCheck,
  Plus,
} from 'lucide-react';
import type {
  ProcurementSupplierPriceListDto,
  ProcurementPriceListItemDto,
  OperationalSupplyItemDto,
  SupplyRequisitionDto,
  SupplyRequisitionItemDto,
  DirectWarehouseReceiptDto,
  SupplierInvoiceMatchRecordDto,
} from '../../types/modular-engine';
import type { ProcurementTabKey } from './procurementSupplierTypes';
import type { VortexDataTableColumn } from '../../components/vortex';
import { ProcurementPriceListTab } from './ProcurementPriceListTab';
import { ProcurementRequisitionTab } from './ProcurementRequisitionTab';

interface ProcurementSupplierTabsProps {
  activeTab: ProcurementTabKey;
  setActiveTab: (tab: ProcurementTabKey) => void;
  loading: boolean;
  actionLoading: boolean;
  priceLists: ProcurementSupplierPriceListDto[];
  supplyItems: OperationalSupplyItemDto[];
  requisitions: SupplyRequisitionDto[];
  warehouseReceipts: DirectWarehouseReceiptDto[];
  invoices: SupplierInvoiceMatchRecordDto[];
  priceListSearch: string;
  setPriceListSearch: (val: string) => void;
  supplyItemSearch: string;
  setSupplyItemSearch: (val: string) => void;
  requisitionSearch: string;
  setRequisitionSearch: (val: string) => void;
  receiptSearch: string;
  setReceiptSearch: (val: string) => void;
  invoiceSearch: string;
  setInvoiceSearch: (val: string) => void;
  selectedPriceList: ProcurementSupplierPriceListDto | null;
  priceListItems: ProcurementPriceListItemDto[];
  selectedRequisition: SupplyRequisitionDto | null;
  requisitionItems: SupplyRequisitionItemDto[];
  priceListColumns: VortexDataTableColumn<ProcurementSupplierPriceListDto>[];
  supplyItemColumns: VortexDataTableColumn<OperationalSupplyItemDto>[];
  requisitionColumns: VortexDataTableColumn<SupplyRequisitionDto>[];
  receiptColumns: VortexDataTableColumn<DirectWarehouseReceiptDto>[];
  invoiceColumns: VortexDataTableColumn<SupplierInvoiceMatchRecordDto>[];
  onOpenPriceListItems: (list: ProcurementSupplierPriceListDto) => void;
  onOpenRequisitionItems: (req: SupplyRequisitionDto) => void;
  onNewPriceList: () => void;
  onNewPriceListItem: () => void;
  onNewSupplyItem: () => void;
  onNewRequisition: () => void;
  onNewReceipt: () => void;
  onNewInvoiceMatch: () => void;
  onDispenseItem: (item: SupplyRequisitionItemDto) => void;
}

export const ProcurementSupplierTabs: React.FC<ProcurementSupplierTabsProps> = ({
  activeTab,
  setActiveTab,
  loading,
  actionLoading,
  priceLists,
  supplyItems,
  requisitions,
  warehouseReceipts,
  invoices,
  priceListSearch,
  setPriceListSearch,
  supplyItemSearch,
  setSupplyItemSearch,
  requisitionSearch,
  setRequisitionSearch,
  receiptSearch,
  setReceiptSearch,
  invoiceSearch,
  setInvoiceSearch,
  selectedPriceList,
  priceListItems,
  selectedRequisition,
  requisitionItems,
  priceListColumns,
  supplyItemColumns,
  requisitionColumns,
  receiptColumns,
  invoiceColumns,
  onOpenPriceListItems,
  onOpenRequisitionItems,
  onNewPriceList,
  onNewPriceListItem,
  onNewSupplyItem,
  onNewRequisition,
  onNewReceipt,
  onNewInvoiceMatch,
  onDispenseItem,
}) => {
  const { t } = useVortexI18n();
  const filteredPriceLists = useMemo(() => {
    return priceLists.filter(p =>
      p.listCode.toLowerCase().includes(priceListSearch.toLowerCase()) ||
      p.supplierName.toLowerCase().includes(priceListSearch.toLowerCase()) ||
      p.supplierRfc.toLowerCase().includes(priceListSearch.toLowerCase())
    );
  }, [priceLists, priceListSearch]);

  const filteredSupplyItems = useMemo(() => {
    return supplyItems.filter(s =>
      s.itemCode.toLowerCase().includes(supplyItemSearch.toLowerCase()) ||
      s.name.toLowerCase().includes(supplyItemSearch.toLowerCase()) ||
      s.category.toLowerCase().includes(supplyItemSearch.toLowerCase())
    );
  }, [supplyItems, supplyItemSearch]);

  const filteredRequisitions = useMemo(() => {
    return requisitions.filter(r =>
      r.requisitionFolio.toLowerCase().includes(requisitionSearch.toLowerCase()) ||
      r.requestedByWorkerName.toLowerCase().includes(requisitionSearch.toLowerCase()) ||
      r.department.toLowerCase().includes(requisitionSearch.toLowerCase())
    );
  }, [requisitions, requisitionSearch]);

  const filteredReceipts = useMemo(() => {
    return warehouseReceipts.filter(w =>
      w.receiptFolio.toLowerCase().includes(receiptSearch.toLowerCase()) ||
      w.supplierName.toLowerCase().includes(receiptSearch.toLowerCase()) ||
      w.referenceDocumentNumber.toLowerCase().includes(receiptSearch.toLowerCase())
    );
  }, [warehouseReceipts, receiptSearch]);

  const filteredInvoices = useMemo(() => {
    return invoices.filter(i =>
      i.fiscalUuid.toLowerCase().includes(invoiceSearch.toLowerCase()) ||
      i.supplierName.toLowerCase().includes(invoiceSearch.toLowerCase()) ||
      i.invoiceSeriesFolio.toLowerCase().includes(invoiceSearch.toLowerCase())
    );
  }, [invoices, invoiceSearch]);

  const tabs = [
    { id: 'priceLists', label: `Listas de Precios (${filteredPriceLists.length})`, icon: FileSpreadsheet },
    { id: 'supplyItems', label: `Insumos y Repuestos (${filteredSupplyItems.length})`, icon: Layers },
    { id: 'requisitions', label: `Requisiciones Operativas (${filteredRequisitions.length})`, icon: ShoppingCart },
    { id: 'warehouseReceipts', label: `Entradas Directas de Almacén (${filteredReceipts.length})`, icon: PackageCheck },
    { id: 'invoices', label: `Facturas y Evidencias SAT (${filteredInvoices.length})`, icon: FileCheck },
  ];

  return (
    <>
      <VortexTabs
        tabs={tabs}
        activeTab={activeTab}
        onChange={(id) => setActiveTab(id as ProcurementTabKey)}
      />

      {loading ? (
        <div className="flex justify-center items-center py-24">
          <VortexSpinner size="lg" />
        </div>
      ) : (
        <>
          {activeTab === 'priceLists' && (
            <ProcurementPriceListTab
              filteredPriceLists={filteredPriceLists}
              priceListSearch={priceListSearch}
              setPriceListSearch={setPriceListSearch}
              priceListColumns={priceListColumns}
              selectedPriceList={selectedPriceList}
              priceListItems={priceListItems}
              actionLoading={actionLoading}
              onOpenPriceListItems={onOpenPriceListItems}
              onNewPriceList={onNewPriceList}
              onNewPriceListItem={onNewPriceListItem}
            />
          )}

          {activeTab === 'supplyItems' && (
            <div className="space-y-4">
              <div className="flex flex-col sm:flex-row items-center justify-between gap-3">
                <div className="w-full sm:w-80">
                  <VortexInput
                    type="text"
                    placeholder={t('Buscar por código, descripción o categoría...')}
                    value={supplyItemSearch}
                    onChange={(val) => setSupplyItemSearch(val)}
                  />
                </div>

                <VortexButton variant="primary" size="sm" onClick={onNewSupplyItem}>
                  <Plus className="w-4 h-4 mr-2" />
                  Nuevo Insumo / Refacción
                </VortexButton>
              </div>

              {filteredSupplyItems.length === 0 ? (
                <VortexEmptyState
                  title={t('No hay insumos registrados')}
                  description="Registra piezas, lubricantes o consumibles para control de almacén y talleres."
                />
              ) : (
                <VortexDataTable
                  columns={supplyItemColumns}
                  data={filteredSupplyItems}
                  emptyText="No hay insumos registrados"
                  rowKey="id"
                />
              )}
            </div>
          )}

          {activeTab === 'requisitions' && (
            <ProcurementRequisitionTab
              filteredRequisitions={filteredRequisitions}
              requisitionSearch={requisitionSearch}
              setRequisitionSearch={setRequisitionSearch}
              requisitionColumns={requisitionColumns}
              selectedRequisition={selectedRequisition}
              requisitionItems={requisitionItems}
              actionLoading={actionLoading}
              onOpenRequisitionItems={onOpenRequisitionItems}
              onNewRequisition={onNewRequisition}
              onDispenseItem={onDispenseItem}
            />
          )}

          {activeTab === 'warehouseReceipts' && (
            <div className="space-y-4">
              <div className="flex flex-col sm:flex-row items-center justify-between gap-3">
                <div className="w-full sm:w-80">
                  <VortexInput
                    type="text"
                    placeholder={t('Buscar por folio, proveedor o remisión...')}
                    value={receiptSearch}
                    onChange={(val) => setReceiptSearch(val)}
                  />
                </div>

                <VortexButton variant="primary" size="sm" onClick={onNewReceipt}>
                  <Plus className="w-4 h-4 mr-2" />
                  Nueva Entrada Directa sin OC
                </VortexButton>
              </div>

              {filteredReceipts.length === 0 ? (
                <VortexEmptyState
                  title="No hay recepciones directas registradas"
                  description="Registra adquisiciones inmediatas de auxilio vial o contingencias justificadas sin orden de compra previa."
                />
              ) : (
                <VortexDataTable
                  columns={receiptColumns}
                  data={filteredReceipts}
                  emptyText="No hay recepciones directas registradas"
                  rowKey="id"
                />
              )}
            </div>
          )}

          {activeTab === 'invoices' && (
            <div className="space-y-4">
              <div className="flex flex-col sm:flex-row items-center justify-between gap-3">
                <div className="w-full sm:w-80">
                  <VortexInput
                    type="text"
                    placeholder={t('Buscar por UUID SAT, proveedor o serie/folio...')}
                    value={invoiceSearch}
                    onChange={(val) => setInvoiceSearch(val)}
                  />
                </div>

                <VortexButton variant="primary" size="sm" onClick={onNewInvoiceMatch}>
                  <Plus className="w-4 h-4 mr-2" />
                  Conciliar Factura de Proveedor
                </VortexButton>
              </div>

              {filteredInvoices.length === 0 ? (
                <VortexEmptyState
                  title={t('No hay facturas de proveedores registradas')}
                  description="Registra y valida comprobantes fiscales CFDI 4.0 contra órdenes de compra y evidencias documentales."
                />
              ) : (
                <VortexDataTable
                  columns={invoiceColumns}
                  data={filteredInvoices}
                  emptyText="No hay facturas de proveedores registradas"
                  rowKey="id"
                />
              )}
            </div>
          )}
        </>
      )}
    </>
  );
};
