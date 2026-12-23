import React, { useState, useEffect, useMemo } from 'react';
import { setActiveCompanyId } from '../../api/client';
import {
  useVortexTheme,
  VortexButton,
  VortexBlockShell,
  VortexSelect,
  useVortexI18n,
  VortexErrorState,
} from '../../components/vortex';
import { RotateCw, Building } from 'lucide-react';
import { useAuth } from '../../contexts/AuthContext';
import { PermissionGuard } from '../../components/auth/PermissionGuard';
import type {
  ProcurementSupplierManagementViewProps,
  ProcurementTabKey,
} from './procurementSupplierTypes';
import { useProcurementSupplierData } from './useProcurementSupplierData';
import { useProcurementSupplierForms } from './useProcurementSupplierForms';
import { useProcurementSupplierOperations } from './useProcurementSupplierOperations';
import { getPriceListColumns } from './procurementPriceListColumns';
import { getSupplyItemColumns } from './procurementSupplyColumns';
import { getRequisitionColumns } from './procurementRequisitionColumns';
import { getReceiptColumns, getInvoiceColumns } from './procurementReceiptAndInvoiceColumns';
import { ProcurementSupplierSummaryCards } from './ProcurementSupplierSummaryCards';
import { ProcurementSupplierTabs } from './ProcurementSupplierTabs';
import { PriceListModal, PriceListItemModal } from './ProcurementPriceListModals';
import {
  SupplyItemModal,
  RequisitionModal,
  AuthorizeModal,
  DispenseModal,
} from './ProcurementSupplyAndRequisitionModals';
import {
  ReceiptModal,
  InvoiceMatchModal,
  PaymentStatusModal,
} from './ProcurementReceiptAndInvoiceModals';

export const ProcurementSupplierManagementView: React.FC<ProcurementSupplierManagementViewProps> = ({
  companyId: propCompanyId,
}) => {
  const { tokens } = useVortexTheme();
  const { user, availableCompanies } = useAuth();
  const { t } = useVortexI18n();

  const isPlatformOwner = Boolean(
    user?.isSuperAdmin ||
    user?.roles?.some((r: string) => r === 'SUPER_ADMIN' || r === 'PLATFORM_OWNER' || r === 'GLOBAL_ADMIN')
  );

  const [selectedCompanyId, setSelectedCompanyId] = useState<number>(
    propCompanyId || user?.activeCompanyId || 1
  );

  useEffect(() => {
    if (propCompanyId && propCompanyId !== selectedCompanyId) {
      setSelectedCompanyId(propCompanyId);
    }
  }, [propCompanyId]);

  useEffect(() => {
    setActiveCompanyId(selectedCompanyId);
  }, [selectedCompanyId]);

  const companyOptions = useMemo(() => {
    if (availableCompanies && availableCompanies.length > 0) {
      return availableCompanies.map((c) => ({
        value: String(c.id),
        label: `${c.id} - ${c.name || `Empresa ${c.id}`}`,
      }));
    }
    return [{ value: String(selectedCompanyId), label: `Empresa ${selectedCompanyId}` }];
  }, [availableCompanies, selectedCompanyId]);

  const handleCompanyChange = (newCompanyId: number) => {
    setSelectedCompanyId(newCompanyId);
    setActiveCompanyId(newCompanyId);
  };

  const data = useProcurementSupplierData(selectedCompanyId);
  const forms = useProcurementSupplierForms();

  const [activeTab, setActiveTab] = useState<ProcurementTabKey>('priceLists');
  const [priceListSearch, setPriceListSearch] = useState<string>('');
  const [supplyItemSearch, setSupplyItemSearch] = useState<string>('');
  const [requisitionSearch, setRequisitionSearch] = useState<string>('');
  const [receiptSearch, setReceiptSearch] = useState<string>('');
  const [invoiceSearch, setInvoiceSearch] = useState<string>('');

  const ops = useProcurementSupplierOperations({
    selectedCompanyId,
    setActionLoading: data.setActionLoading,
    setError: data.setError,
    loadData: data.loadData,
    selectedPriceList: data.selectedPriceList,
    selectedRequisition: data.selectedRequisition,
    selectedDispenseItem: data.selectedDispenseItem,
    selectedInvoiceRecord: data.selectedInvoiceRecord,
    setSelectedRequisition: data.setSelectedRequisition,
    setPriceListItems: data.setPriceListItems,
    setRequisitionItems: data.setRequisitionItems,
    setIsPriceListModalOpen: forms.setIsPriceListModalOpen,
    setIsPriceListItemModalOpen: forms.setIsPriceListItemModalOpen,
    setIsSupplyItemModalOpen: forms.setIsSupplyItemModalOpen,
    setIsRequisitionModalOpen: forms.setIsRequisitionModalOpen,
    setIsAuthorizeModalOpen: forms.setIsAuthorizeModalOpen,
    setIsDispenseModalOpen: forms.setIsDispenseModalOpen,
    setIsReceiptModalOpen: forms.setIsReceiptModalOpen,
    setIsInvoiceMatchModalOpen: forms.setIsInvoiceMatchModalOpen,
    setIsPaymentStatusModalOpen: forms.setIsPaymentStatusModalOpen,
  });

  const priceListColumns = useMemo(
    () =>
      getPriceListColumns({
        tokens,
        onOpenItems: data.handleOpenPriceListItems,
      }),
    [tokens, data.handleOpenPriceListItems]
  );

  const supplyItemColumns = useMemo(() => getSupplyItemColumns({ tokens }), [tokens]);

  const requisitionColumns = useMemo(
    () =>
      getRequisitionColumns({
        tokens,
        authorizeForm: forms.authorizeForm,
        setAuthorizeForm: forms.setAuthorizeForm,
        setIsAuthorizeModalOpen: forms.setIsAuthorizeModalOpen,
      }),
    [tokens, forms.authorizeForm]
  );

  const receiptColumns = useMemo(() => getReceiptColumns({ tokens }), [tokens]);

  const invoiceColumns = useMemo(
    () =>
      getInvoiceColumns({
        tokens,
        setSelectedInvoiceRecord: data.setSelectedInvoiceRecord,
        setPaymentStatusForm: forms.setPaymentStatusForm,
        setIsPaymentStatusModalOpen: forms.setIsPaymentStatusModalOpen,
      }),
    [tokens]
  );

  return (
    <PermissionGuard screenKey="Commercial.ProcurementSupplierManagementManagement">
      <VortexBlockShell
        blockId="blk-procurementsuppliermanagement"
        code="PUR-07"
        title={t('procurementSuppliers.title', 'Gestión de Proveedores y Adquisiciones')}
        subtitle={t(
          'procurementSuppliers.subtitle',
          'Convenios de precios, refacciones críticas, requisiciones y conciliación fiscal SAT'
        )}
        businessRulesKey="Procurement.SupplierManagement"
        headerExtra={
          <div className="flex items-center gap-3">
            {isPlatformOwner ? (
              <div className="w-80">
                <VortexSelect
                  size="sm"
                  value={String(selectedCompanyId)}
                  onChange={(val) => handleCompanyChange(Number(val))}
                  options={companyOptions}
                />
              </div>
            ) : (
              <div className="flex items-center gap-2 px-3 py-1.5 rounded-xl border text-xs bg-[var(--vtx-bgElevated)] border-[var(--vtx-borderStrong)]">
                <Building className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />
                <span className="font-semibold text-[var(--vtx-textPrimary)]">
                  {companyOptions.find((c) => c.value === String(selectedCompanyId))?.label || `Empresa ${selectedCompanyId}`}
                </span>
              </div>
            )}

            <VortexButton
              variant="secondary"
              size="sm"
              onClick={data.loadData}
              disabled={data.loading}
            >
              <RotateCw className={`w-4 h-4 mr-2 ${data.loading ? 'animate-spin' : ''}`} />
              {t('common.refresh', 'Actualizar')}
            </VortexButton>
          </div>
        }
      >
        <div className="p-4 space-y-6">
          {data.error && (
            <VortexErrorState
              title={t('Error en Proveedores y Adquisiciones')}
              message={data.error}
              onRetry={data.loadData}
            />
          )}

          <ProcurementSupplierSummaryCards summary={data.summary} />

          <ProcurementSupplierTabs
            activeTab={activeTab}
            setActiveTab={setActiveTab}
            loading={data.loading}
            actionLoading={data.actionLoading}
            priceLists={data.priceLists}
            supplyItems={data.supplyItems}
            requisitions={data.requisitions}
            warehouseReceipts={data.warehouseReceipts}
            invoices={data.invoices}
            priceListSearch={priceListSearch}
            setPriceListSearch={setPriceListSearch}
            supplyItemSearch={supplyItemSearch}
            setSupplyItemSearch={setSupplyItemSearch}
            requisitionSearch={requisitionSearch}
            setRequisitionSearch={setRequisitionSearch}
            receiptSearch={receiptSearch}
            setReceiptSearch={setReceiptSearch}
            invoiceSearch={invoiceSearch}
            setInvoiceSearch={setInvoiceSearch}
            selectedPriceList={data.selectedPriceList}
            priceListItems={data.priceListItems}
            selectedRequisition={data.selectedRequisition}
            requisitionItems={data.requisitionItems}
            priceListColumns={priceListColumns}
            supplyItemColumns={supplyItemColumns}
            requisitionColumns={requisitionColumns}
            receiptColumns={receiptColumns}
            invoiceColumns={invoiceColumns}
            onOpenPriceListItems={data.handleOpenPriceListItems}
            onOpenRequisitionItems={data.handleOpenRequisitionItems}
            onNewPriceList={() => forms.setIsPriceListModalOpen(true)}
            onNewPriceListItem={() => forms.setIsPriceListItemModalOpen(true)}
            onNewSupplyItem={() => forms.setIsSupplyItemModalOpen(true)}
            onNewRequisition={() => forms.setIsRequisitionModalOpen(true)}
            onNewReceipt={() => forms.setIsReceiptModalOpen(true)}
            onNewInvoiceMatch={() => forms.setIsInvoiceMatchModalOpen(true)}
            onDispenseItem={(item) => {
              data.setSelectedDispenseItem(item);
              forms.setDispenseForm({
                itemId: item.id,
                quantityToDispense: item.quantityRequested - item.quantityDispensed,
                notes: 'Entrega física en mostrador.',
              });
              forms.setIsDispenseModalOpen(true);
            }}
          />
        </div>

        <PriceListModal
          isOpen={forms.isPriceListModalOpen}
          onClose={() => forms.setIsPriceListModalOpen(false)}
          form={forms.priceListForm}
          setForm={forms.setPriceListForm}
          onSubmit={(e) => ops.handleSavePriceList(e, forms.priceListForm)}
          actionLoading={data.actionLoading}
        />

        <PriceListItemModal
          isOpen={forms.isPriceListItemModalOpen}
          onClose={() => forms.setIsPriceListItemModalOpen(false)}
          selectedPriceList={data.selectedPriceList}
          form={forms.priceListItemForm}
          setForm={forms.setPriceListItemForm}
          onSubmit={(e) => ops.handleSavePriceListItem(e, forms.priceListItemForm)}
          actionLoading={data.actionLoading}
        />

        <SupplyItemModal
          isOpen={forms.isSupplyItemModalOpen}
          onClose={() => forms.setIsSupplyItemModalOpen(false)}
          form={forms.supplyItemForm}
          setForm={forms.setSupplyItemForm}
          onSubmit={(e) => ops.handleSaveSupplyItem(e, forms.supplyItemForm)}
          actionLoading={data.actionLoading}
        />

        <RequisitionModal
          isOpen={forms.isRequisitionModalOpen}
          onClose={() => forms.setIsRequisitionModalOpen(false)}
          form={forms.requisitionForm}
          setForm={forms.setRequisitionForm}
          onSubmit={(e) => ops.handleCreateRequisition(e, forms.requisitionForm)}
          actionLoading={data.actionLoading}
        />

        <AuthorizeModal
          isOpen={forms.isAuthorizeModalOpen}
          onClose={() => forms.setIsAuthorizeModalOpen(false)}
          form={forms.authorizeForm}
          setForm={forms.setAuthorizeForm}
          onSubmit={(e) => ops.handleAuthorizeRequisition(e, forms.authorizeForm)}
          actionLoading={data.actionLoading}
        />

        <DispenseModal
          isOpen={forms.isDispenseModalOpen}
          onClose={() => forms.setIsDispenseModalOpen(false)}
          selectedDispenseItem={data.selectedDispenseItem}
          form={forms.dispenseForm}
          setForm={forms.setDispenseForm}
          onSubmit={(e) => ops.handleDispenseItem(e, forms.dispenseForm)}
          actionLoading={data.actionLoading}
        />

        <ReceiptModal
          isOpen={forms.isReceiptModalOpen}
          onClose={() => forms.setIsReceiptModalOpen(false)}
          form={forms.receiptForm}
          setForm={forms.setReceiptForm}
          onSubmit={(e) => ops.handleCreateReceipt(e, forms.receiptForm)}
          actionLoading={data.actionLoading}
        />

        <InvoiceMatchModal
          isOpen={forms.isInvoiceMatchModalOpen}
          onClose={() => forms.setIsInvoiceMatchModalOpen(false)}
          form={forms.invoiceMatchForm}
          setForm={forms.setInvoiceMatchForm}
          onSubmit={(e) => ops.handleMatchInvoice(e, forms.invoiceMatchForm)}
          actionLoading={data.actionLoading}
        />

        <PaymentStatusModal
          isOpen={forms.isPaymentStatusModalOpen}
          onClose={() => forms.setIsPaymentStatusModalOpen(false)}
          selectedInvoiceRecord={data.selectedInvoiceRecord}
          form={forms.paymentStatusForm}
          setForm={forms.setPaymentStatusForm}
          onSubmit={(e) => ops.handleUpdatePaymentStatus(e, forms.paymentStatusForm)}
          actionLoading={data.actionLoading}
        />
      </VortexBlockShell>
    </PermissionGuard>
  );
};

export default ProcurementSupplierManagementView;
