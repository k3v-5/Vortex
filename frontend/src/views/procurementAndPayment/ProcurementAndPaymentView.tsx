import React, { useState, useEffect, useMemo } from 'react';
import { useAuth } from '../../contexts/AuthContext';
import { PermissionGuard } from '../../components/auth/PermissionGuard';
import { getActiveCompanyId, setActiveCompanyId } from '../../api/client';
import {
  VortexBlockShell,
  VortexButton,
  VortexSelect,
  VortexTabs,
  VortexErrorState, useVortexI18n,
} from '../../components/vortex';
import { RefreshCw, Building } from 'lucide-react';
import type { ProcurementAndPaymentViewProps } from './procurementPaymentTypes';
import { useProcurementPaymentData } from './useProcurementPaymentData';
import { useProcurementPaymentForms } from './useProcurementPaymentForms';
import { useProcurementPaymentOperations } from './useProcurementPaymentOperations';
import {
  getAuthColumns,
  lineItemColumns,
  invoicePartColumns,
  invoiceLinkColumns,
  getBatchColumns,
  batchItemColumns,
  disbursementColumns,
  requisitionColumns,
  getGoodsReceiptColumns,
} from './procurementPaymentColumns';
import { ProcurementPaymentSummaryCards } from './ProcurementPaymentSummaryCards';
import { ProcurementPaymentTabs } from './ProcurementPaymentTabs';
import { ProcurementPaymentAuthModals } from './ProcurementPaymentAuthModals';
import { ProcurementPaymentLinkModals } from './ProcurementPaymentLinkModals';
import { ProcurementPaymentDisbursementModals } from './ProcurementPaymentDisbursementModals';
import { ProcurementPaymentWarehouseModals } from './ProcurementPaymentWarehouseModals';

const tabs = [
  { id: 'autorizaciones', label: 'Autorizaciones OC' },
  { id: 'partidas', label: 'Partidas y Refacciones' },
  { id: 'vinculacion', label: 'Vinculación Facturas' },
  { id: 'programacion', label: 'Programación de Pagos' },
  { id: 'dispersion', label: 'Dispersión Masiva' },
  { id: 'almacen', label: 'Recepción y Almacén' },
];

export const ProcurementAndPaymentView: React.FC<ProcurementAndPaymentViewProps> = ({
  companyId: propCompanyId = getActiveCompanyId(),
}) => {
  const { t } = useVortexI18n();
  const { user, availableCompanies } = useAuth();
  const isPlatformOwner = Boolean(
    user?.isSuperAdmin ||
    user?.roles?.some((r: string) => r === 'SUPER_ADMIN' || r === 'PLATFORM_OWNER' || r === 'GLOBAL_ADMIN')
  );

  const [companyId, setCompanyId] = useState<number>(propCompanyId || getActiveCompanyId() || 1);
  const [activeTab, setActiveTab] = useState<string>('autorizaciones');

  const companyOptions = useMemo(() => {
    if (availableCompanies && availableCompanies.length > 0) {
      return availableCompanies.map((c) => ({
        value: c.id,
        label: `${c.id} - ${c.name}`,
      }));
    }
    return [{ value: companyId, label: `Empresa ${companyId}` }];
  }, [availableCompanies, companyId]);

  const handleCompanyChange = (newCompanyId: number) => {
    setCompanyId(newCompanyId);
    setActiveCompanyId(newCompanyId);
  };

  useEffect(() => {
    if (propCompanyId && propCompanyId !== companyId) {
      setCompanyId(propCompanyId);
    }
  }, [propCompanyId, companyId]);

  const {
    loading,
    error,
    setError,
    kpis,
    authorizations,
    selectedPoId,
    lineItems,
    selectedInvoiceId,
    invoiceParts,
    invoiceLinks,
    paymentBatches,
    selectedBatchId,
    batchItems,
    disbursements,
    requisitions,
    goodsReceipts,
    loadData,
    handleSelectPo,
    handleSelectInvoice,
    handleSelectBatch,
  } = useProcurementPaymentData(companyId);

  const forms = useProcurementPaymentForms();

  const operations = useProcurementPaymentOperations(
    companyId,
    loadData,
    handleSelectPo,
    handleSelectInvoice,
    handleSelectBatch,
    selectedBatchId,
    forms,
    setError
  );

  const authColumns = useMemo(
    () =>
      getAuthColumns({
        onApprove: (auth) => {
          forms.setSelectedAuth(auth);
          forms.setDecideIsApproved(true);
          forms.setIsDecideModalOpen(true);
        },
        onReject: (auth) => {
          forms.setSelectedAuth(auth);
          forms.setDecideIsApproved(false);
          forms.setIsDecideModalOpen(true);
        },
      }),
    [forms]
  );

  const batchColumns = useMemo(
    () =>
      getBatchColumns({
        onAddInvoice: (batch) => {
          forms.setItemBatchId(batch.id);
          forms.setIsBatchItemModalOpen(true);
        },
      }),
    [forms]
  );

  const goodsReceiptColumns = useMemo(
    () =>
      getGoodsReceiptColumns({
        onLiberate: (receiptId) => operations.handleLiberateReceipt(receiptId),
      }),
    [operations]
  );

  return (
    <PermissionGuard screenKey="Fleet.ProcurementAndPaymentManagement">
      <VortexBlockShell
        blockId="blk-procurement-payment"
        code="PUR-05"
        title={t('Cuentas por Pagar y Abastecimiento')}
        subtitle={t('Gestión ejecutiva de autorizaciones de órdenes de compra, conciliación de facturas, dispersión programada y recepción en almacén')}
        businessRulesKey="Procurement.Payment"
        showBusinessRules={true}
        headerExtra={
          <div className="flex items-center gap-3">
            {isPlatformOwner ? (
              <div className="w-80">
                <VortexSelect
                  size="sm"
                  value={String(companyId)}
                  onChange={(val) => handleCompanyChange(Number(val))}
                  options={companyOptions}
                />
              </div>
            ) : (
              <div className="flex items-center gap-2 px-3 py-1.5 rounded-xl border text-xs bg-[var(--vtx-bgElevated)] border-[var(--vtx-borderStrong)]">
                <Building className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />
                <span className="font-semibold text-[var(--vtx-textPrimary)]">
                  {companyOptions.find((c) => c.value === companyId)?.label || `Empresa ${companyId}`}
                </span>
              </div>
            )}
            <VortexButton
              variant="secondary"
              size="sm"
              onClick={loadData}
              disabled={loading}
            >
              <RefreshCw className={`w-4 h-4 mr-2 ${loading ? 'animate-spin' : ''}`} />
              
              {t('Actualizar')}
            </VortexButton>
          </div>
        }
      >
        <div className="space-y-6 p-6">
          {error && (
            <VortexErrorState
              title={t('Error en Cuentas por Pagar y Abastecimiento')}
              message={error}
              onRetry={loadData}
            />
          )}

          <ProcurementPaymentSummaryCards kpis={kpis} />

          <VortexTabs
            tabs={tabs}
            activeTab={activeTab}
            onChange={setActiveTab}
          />

          <ProcurementPaymentTabs
            activeTab={activeTab}
            authorizations={authorizations}
            authColumns={authColumns}
            lineItems={lineItems}
            lineItemColumns={lineItemColumns}
            selectedPoId={selectedPoId}
            handleSelectPo={handleSelectPo}
            invoiceParts={invoiceParts}
            invoicePartColumns={invoicePartColumns}
            selectedInvoiceId={selectedInvoiceId}
            handleSelectInvoice={handleSelectInvoice}
            invoiceLinks={invoiceLinks}
            invoiceLinkColumns={invoiceLinkColumns}
            paymentBatches={paymentBatches}
            batchColumns={batchColumns}
            selectedBatchId={selectedBatchId}
            handleSelectBatch={handleSelectBatch}
            batchItems={batchItems}
            batchItemColumns={batchItemColumns}
            disbursements={disbursements}
            disbursementColumns={disbursementColumns}
            requisitions={requisitions}
            requisitionColumns={requisitionColumns}
            goodsReceipts={goodsReceipts}
            goodsReceiptColumns={goodsReceiptColumns}
            onOpenAuthModal={() => forms.setIsAuthModalOpen(true)}
            onOpenLineItemModal={() => forms.setIsLineItemModalOpen(true)}
            onOpenInvoicePartModal={() => forms.setIsInvoicePartModalOpen(true)}
            onOpenInvoiceLinkModal={() => forms.setIsInvoiceLinkModalOpen(true)}
            onOpenBatchModal={() => forms.setIsBatchModalOpen(true)}
            onOpenDisbursementModal={() => forms.setIsDisbursementModalOpen(true)}
            onOpenRequisitionModal={() => forms.setIsRequisitionModalOpen(true)}
            onOpenReceiptModal={() => forms.setIsReceiptModalOpen(true)}
          />

          <ProcurementPaymentAuthModals
            forms={forms}
            handleCreateAuth={operations.handleCreateAuth}
            handleDecideAuth={operations.handleDecideAuth}
            handleCreateLineItem={operations.handleCreateLineItem}
          />

          <ProcurementPaymentLinkModals
            forms={forms}
            handleLinkInvoice={operations.handleLinkInvoice}
            handleCreateInvoicePart={operations.handleCreateInvoicePart}
          />

          <ProcurementPaymentDisbursementModals
            forms={forms}
            handleCreateBatch={operations.handleCreateBatch}
            handleAddBatchItem={operations.handleAddBatchItem}
            handleExecuteDisbursement={operations.handleExecuteDisbursement}
          />

          <ProcurementPaymentWarehouseModals
            forms={forms}
            handleCreateRequisition={operations.handleCreateRequisition}
            handleCreateReceipt={operations.handleCreateReceipt}
          />
        </div>
      </VortexBlockShell>
    </PermissionGuard>
  );
};

export default ProcurementAndPaymentView;
