import React, { useMemo } from 'react';
import {
  ShoppingCart,
  FileText,
  DollarSign,
  Building,
  CheckCircle,
  Clock,

  RefreshCw,
  PackageCheck,
  Layers,
  Award,
  Truck,
  X,
} from 'lucide-react';
import { PermissionGuard } from '../../components/auth/PermissionGuard';
import { useAuth } from '../../contexts/AuthContext';
import {
  VortexBlockShell,
  VortexButton,
  VortexSelect,
  VortexTabs,
  VortexErrorState,
 useVortexI18n, } from '../../components/vortex';
import { useProcurementForms } from './useProcurementForms';
import { useProcurementOperations } from './useProcurementOperations';
import { getOrderColumns, getRequisitionColumns } from './procurementColumns';
import { OrdersTab } from './OrdersTab';
import { RequisitionsTab } from './RequisitionsTab';
import { QuotationsTab } from './QuotationsTab';
import { FulfillmentTab } from './FulfillmentTab';

import { ProcurementModals } from './ProcurementModals';
import type { ProcurementManagementViewProps } from './types';

export const ProcurementManagementView: React.FC<ProcurementManagementViewProps> = ({
  companyId: propCompanyId,
}) => {
  const { t } = useVortexI18n();
  const { user, activeCompanyId, availableCompanies, switchCompany } = useAuth();
  const companyId = propCompanyId || activeCompanyId || 1;

  const companyOptions = useMemo(() => {
    return availableCompanies.map((c) => ({
      value: String(c.id),
      label: c.name,
    }));
  }, [availableCompanies]);

  const activeCompanyName = useMemo(() => {
    return availableCompanies.find((c) => c.id === companyId)?.name || 'Vortex ERP';
  }, [availableCompanies, companyId]);

  const forms = useProcurementForms();
  const operations = useProcurementOperations({
    companyId,
    userName: user?.fullName || user?.username || 'Usuario',
    forms,
  });

  const orderColumns = useMemo(
    () =>
      getOrderColumns((ord) => {
        forms.setSelectedOrder(ord);
        forms.setIsSecondApproval(Boolean(ord.firstApprovedByUser && ord.requiresDualApproval));
        forms.setShowApproveOrderModal(true);
      }),
    [forms]
  );

  const requisitionColumns = useMemo(
    () =>
      getRequisitionColumns((req) => {
        forms.setSelectedRequisition(req);
        forms.setShowConvertModal(true);
      }),
    [forms]
  );

  const tabs = [
    { id: 'orders', label: `Órdenes de Compra (${operations.orders.length})`, icon: ShoppingCart },
    { id: 'requisitions', label: `Requisiciones de Material (${operations.requisitions.length})`, icon: FileText },
    { id: 'quotations', label: `Cuadro Comparativo Cotizaciones (${operations.quotations.length})`, icon: Award },
    { id: 'fulfillment', label: 'Surtido en Almacén', icon: PackageCheck },

  ];

  return (
    <PermissionGuard screenKey="Master.PurchaseOrderLookup">
      <VortexBlockShell
        blockId="blk-procurementmanagement"
        code="PUR-06"
        title={t('Ciclo de Compras y Abastecimiento')}
        subtitle="Requisiciones, cotizaciones, órdenes de compra y surtido en almacén"
        businessRulesKey="Procurement.Management"
        headerExtra={
          <div className="flex items-center gap-3">
            {companyOptions.length > 1 ? (
              <div className="w-80">
                <VortexSelect
                  size="sm"
                  value={String(companyId)}
                  onChange={(val) => switchCompany(Number(val))}
                  options={companyOptions}
                />
              </div>
            ) : (
              <div className="flex items-center gap-2 px-3 py-1.5 rounded-xl border text-xs bg-[var(--vtx-bgElevated)] border-[var(--vtx-borderStrong)]">
                <Building className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />
                <span className="font-semibold text-[var(--vtx-textPrimary)]">{activeCompanyName}</span>
              </div>
            )}

            <VortexButton
              variant="secondary"
              size="sm"
              onClick={operations.loadData}
              disabled={operations.loading}
            >
              <RefreshCw className={`w-4 h-4 mr-2 ${operations.loading ? 'animate-spin' : ''}`} />
              
              {t('Actualizar')}
            </VortexButton>
          </div>
        }
      >
        <div className="p-4 space-y-6">
          {operations.message?.type === 'error' && (
            <VortexErrorState
              title={t('Error en Gestión de Adquisiciones')}
              message={operations.message.text}
              onRetry={operations.loadData}
            />
          )}

          {operations.message?.type === 'success' && (
            <div
              className="p-4 rounded-xl border flex items-center justify-between bg-[color:var(--vtx-semanticOkBg)] border-[color:var(--vtx-semanticOkBorder)] text-[color:var(--vtx-semanticOkText)]"
            >
              <div className="flex items-center gap-2">
                <CheckCircle className="w-5 h-5" />
                <span className="text-sm font-medium">{operations.message.text}</span>
              </div>
              <VortexButton variant="ghost" size="sm" onClick={() => operations.setMessage(null)}>
                <X className="w-4 h-4" />
              </VortexButton>
            </div>
          )}

          <div className="grid grid-cols-2 md:grid-cols-3 lg:grid-cols-6 gap-4">
            <div className="p-4 rounded-xl border border-[color:var(--vtx-borderDefault)] bg-[var(--vtx-bgSurface)] bg-[color:var(--vtx-bgElevated)] shadow-sm">
              <div className="flex items-center justify-between text-[color:var(--vtx-textMuted)] text-xs font-medium">
                <span>Requisiciones</span>
                <FileText className="w-4 h-4 text-[color:var(--vtx-semanticCryoText)]" />
              </div>
              <p className="mt-2 text-2xl font-bold text-[color:var(--vtx-textPrimary)] text-[var(--vtx-textPrimary)]">
                {operations.kpis?.openRequisitionsCount ?? 0}
              </p>
              <p className="text-xs text-[color:var(--vtx-textMuted)] mt-0.5">Pendientes de surtido</p>
            </div>

            <div className="p-4 rounded-xl border border-[color:var(--vtx-borderDefault)] bg-[var(--vtx-bgSurface)] bg-[color:var(--vtx-bgElevated)] shadow-sm">
              <div className="flex items-center justify-between text-[color:var(--vtx-textMuted)] text-xs font-medium">
                <span>Cotizaciones</span>
                <Layers className="w-4 h-4 text-[color:var(--vtx-semanticWarnText)]" />
              </div>
              <p className="mt-2 text-2xl font-bold text-[color:var(--vtx-semanticWarnText)]">
                {operations.kpis?.pendingQuotesCount ?? 0}
              </p>
              <p className="text-xs text-[color:var(--vtx-textMuted)] mt-0.5">En cuadro comparativo</p>
            </div>

            <div className="p-4 rounded-xl border border-[color:var(--vtx-borderDefault)] bg-[var(--vtx-bgSurface)] bg-[color:var(--vtx-bgElevated)] shadow-sm">
              <div className="flex items-center justify-between text-[color:var(--vtx-textMuted)] text-xs font-medium">
                <span>Por Autorizar</span>
                <Clock className="w-4 h-4 text-[color:var(--vtx-semanticCryoText)]" />
              </div>
              <p className="mt-2 text-2xl font-bold text-[color:var(--vtx-semanticCryoText)]">
                {operations.kpis?.ordersAwaitingApprovalCount ?? 0}
              </p>
              <p className="text-xs text-[color:var(--vtx-textMuted)] mt-0.5">Órdenes pendientes</p>
            </div>

            <div className="p-4 rounded-xl border border-[color:var(--vtx-borderDefault)] bg-[var(--vtx-bgSurface)] bg-[color:var(--vtx-bgElevated)] shadow-sm">
              <div className="flex items-center justify-between text-[color:var(--vtx-textMuted)] text-xs font-medium">
                <span>Compras Mes</span>
                <DollarSign className="w-4 h-4 text-[color:var(--vtx-semanticOkText)]" />
              </div>
              <p className="mt-2 text-2xl font-bold text-[color:var(--vtx-semanticOkText)]">
                ${((operations.kpis?.monthlyPurchasesTotalMxn ?? 0) / 1000).toFixed(1)}k
              </p>
              <p className="text-xs text-[color:var(--vtx-textMuted)] mt-0.5">Total autorizado</p>
            </div>

            <div className="p-4 rounded-xl border border-[color:var(--vtx-borderDefault)] bg-[var(--vtx-bgSurface)] bg-[color:var(--vtx-bgElevated)] shadow-sm">
              <div className="flex items-center justify-between text-[color:var(--vtx-textMuted)] text-xs font-medium">
                <span>Por Recibir</span>
                <PackageCheck className="w-4 h-4 text-[color:var(--vtx-semanticCryoText)]" />
              </div>
              <p className="mt-2 text-2xl font-bold text-[color:var(--vtx-semanticCryoText)]">
                ${((operations.kpis?.pendingDeliveryAmountMxn ?? 0) / 1000).toFixed(1)}k
              </p>
              <p className="text-xs text-[color:var(--vtx-textMuted)] mt-0.5">En tránsito proveedor</p>
            </div>

            <div className="p-4 rounded-xl border border-[color:var(--vtx-borderDefault)] bg-[var(--vtx-bgSurface)] bg-[color:var(--vtx-bgElevated)] shadow-sm">
              <div className="flex items-center justify-between text-[color:var(--vtx-textMuted)] text-xs font-medium">
                <span>Proveedores</span>
                <Truck className="w-4 h-4 text-[color:var(--vtx-textMuted)]" />
              </div>
              <p className="mt-2 text-2xl font-bold text-[color:var(--vtx-textPrimary)] text-[var(--vtx-textPrimary)]">
                {operations.kpis?.activeSuppliersCount ?? 0}
              </p>
              <p className="text-xs text-[color:var(--vtx-textMuted)] mt-0.5">Activos en ciclo</p>
            </div>
          </div>

          <VortexTabs
            tabs={tabs}
            activeTab={operations.activeTab}
            onChange={(id) => operations.setActiveTab(id as 'orders' | 'requisitions' | 'quotations' | 'fulfillment' | 'policies')}
          />

          {operations.activeTab === 'orders' && (
            <OrdersTab
              orders={operations.orders}
              columns={orderColumns}
              onOpenNewOrderModal={() => forms.setShowNewOrderModal(true)}
            />
          )}

          {operations.activeTab === 'requisitions' && (
            <RequisitionsTab
              requisitions={operations.requisitions}
              columns={requisitionColumns}
              onOpenNewRequisitionModal={() => forms.setShowNewRequisitionModal(true)}
            />
          )}

          {operations.activeTab === 'quotations' && (
            <QuotationsTab
              quotations={operations.quotations}
              onSelectQuotation={operations.handleSelectQuotation}
            />
          )}

          {operations.activeTab === 'fulfillment' && (
            <FulfillmentTab
              requisitions={operations.requisitions}
              onOpenFulfillModal={(r) => {
                forms.setSelectedRequisition(r);
                if (r.items.length > 0) {
                  forms.setFulfillQty(r.items[0].quantityRequested - r.items[0].quantityFilled);
                }
                forms.setShowFulfillModal(true);
              }}
            />
          )}


        </div>

        <ProcurementModals forms={forms} operations={operations} />
      </VortexBlockShell>
    </PermissionGuard>
  );
};

export default ProcurementManagementView;
