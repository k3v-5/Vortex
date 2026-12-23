import React from 'react';
import { useAuth } from '../../contexts/AuthContext';
import { PermissionGuard } from '../../components/auth/PermissionGuard';
import {
  VortexBlockShell,
  VortexButton,
  VortexSelect,
  useVortexI18n,
} from '../../components/vortex';
import {
  RefreshCw as RefreshCwIcon,
  Plus as PlusIcon,
  CheckCircle2 as CheckCircleIcon,
  AlertTriangle as AlertTriangleIcon,
  X as XIcon,
  Building2 as BuildingIcon,
} from 'lucide-react';
import { CartaPorte31ViewProps } from './cartaPorte31Types';
import { useCartaPorte31Data } from './useCartaPorte31Data';
import { useCartaPorte31Operations } from './useCartaPorte31Operations';
import { getComprobantesColumns, cancellationsColumns } from './cartaPorte31Columns';
import { getLocationsColumns, getGoodsColumns, getStretchesColumns } from './cartaPorte31DetailColumns';
import { CartaPorte31SummaryCards } from './CartaPorte31SummaryCards';
import { CartaPorte31Tabs } from './CartaPorte31Tabs';
import { CartaPorte31ComprobanteModals } from './CartaPorte31ComprobanteModals';
import { CartaPorte31DetailModals } from './CartaPorte31DetailModals';

export const CartaPorte31View: React.FC<CartaPorte31ViewProps> = ({ companyId }) => {
  const { user, availableCompanies } = useAuth();
  const { t } = useVortexI18n();

  const isPlatformOwner = Boolean(
    user?.isSuperAdmin ||
    user?.roles?.some((r: string) => r === 'SUPER_ADMIN' || r === 'PLATFORM_OWNER' || r === 'GLOBAL_ADMIN')
  );

  const dynamicCompanyOptions = (availableCompanies || []).map((c: any) => ({
    value: String(c.id || c.companyId),
    label: `${c.id || c.companyId} - ${c.name || c.legalName || c.businessName || 'Empresa'}`,
  }));

  const data = useCartaPorte31Data(companyId);

  const operations = useCartaPorte31Operations({
    activeCompanyId: data.activeCompanyId,
    selectedComprobante: data.selectedComprobante,
    setSelectedComprobante: data.setSelectedComprobante,
    loadData: data.loadData,
    setMessage: data.setMessage,
    setLoading: data.setLoading,
    loading: data.loading,
  });

  const comprobantesColumns = getComprobantesColumns({
    handleValidateForStamping: operations.handleValidateForStamping,
    setStampForm: operations.setStampForm,
    setShowStampModal: operations.setShowStampModal,
    setCancelForm: operations.setCancelForm,
    setShowCancelModal: operations.setShowCancelModal,
  });

  const locationsColumns = getLocationsColumns(operations.handleDeleteLocation);
  const goodsColumns = getGoodsColumns(operations.handleDeleteGood);
  const stretchesColumns = getStretchesColumns(operations.handleDeleteStretch);

  const currentCompanyName =
    dynamicCompanyOptions.find((c) => c.value === String(data.selectedCompanyId))?.label ||
    'Vortex ERP';

  return (
    <PermissionGuard screenKey="Billing.Cartaporte31comprobanteManagement">
      <VortexBlockShell
        blockId="blk-cartaporte31"
        code="BIL-03"
        title={t('cartaPorte31.title', 'Complemento Carta Porte 3.1 & Rutas Federales')}
        subtitle={t(
          'cartaPorte31.subtitle',
          'Orquestación fiscal SAT 3.1: Multi-ubicaciones, tramos de jurisdicción federal, peajes y HazMat con IdCCP normativo RFC 4122.'
        )}
        businessRulesKey="Billing.CartaPorte31"
        showBusinessRules={true}
        headerExtra={
          <div className="flex items-center gap-3">
            {isPlatformOwner && dynamicCompanyOptions.length > 0 ? (
              <div className="w-80">
                <VortexSelect
                  size="sm"
                  value={String(data.selectedCompanyId)}
                  onChange={(val) => data.handleCompanyChange(Number(val))}
                  options={dynamicCompanyOptions}
                />
              </div>
            ) : (
              <div className="flex items-center gap-2 px-3 py-1.5 rounded-xl border text-xs bg-[color:var(--vtx-bgElevated)] border-[color:var(--vtx-borderDefault)]">
                <BuildingIcon className="w-4 h-4 text-[color:var(--vtx-semanticCryoText)]" />
                <span className="font-semibold text-[color:var(--vtx-textPrimary)]">
                  {currentCompanyName}
                </span>
              </div>
            )}

            <VortexButton
              variant="secondary"
              size="sm"
              icon={RefreshCwIcon}
              onClick={() => data.loadData()}
              loading={data.loading}
            />

            <VortexButton
              size="sm"
              icon={PlusIcon}
              onClick={() => operations.setShowCreateModal(true)}
            >
              Nuevo Comprobante 3.1
            </VortexButton>
          </div>
        }
      >
        <div className="p-4 space-y-6">
          {data.message && (
            <div
              className={`p-4 rounded-lg flex items-center justify-between text-sm ${
                data.message.type === 'success'
                  ? 'bg-[color:var(--vtx-semanticOkBg)] text-[color:var(--vtx-semanticOkText)] border border-[color:var(--vtx-semanticOkBorder)]'
                  : 'bg-[color:var(--vtx-semanticCritBg)] text-[color:var(--vtx-semanticCritText)] border border-[color:var(--vtx-semanticCritBorder)]'
              }`}
            >
              <div className="flex items-center gap-2">
                {data.message.type === 'success' ? (
                  <CheckCircleIcon className="w-4 h-4" />
                ) : (
                  <AlertTriangleIcon className="w-4 h-4" />
                )}
                <span>{data.message.text}</span>
              </div>
              <VortexButton
                variant="ghost"
                size="sm"
                icon={XIcon}
                onClick={() => data.setMessage(null)}
              />
            </div>
          )}

          <CartaPorte31SummaryCards summary={data.summary} />

          <CartaPorte31Tabs
            activeTab={data.activeTab}
            setActiveTab={data.setActiveTab}
            filterText={data.filterText}
            setFilterText={data.setFilterText}
            statusFilter={data.statusFilter}
            setStatusFilter={data.setStatusFilter}
            handleSearch={data.handleSearch}
            comprobantes={data.comprobantes}
            comprobantesColumns={comprobantesColumns}
            selectedComprobante={data.selectedComprobante}
            setSelectedComprobante={data.setSelectedComprobante}
            locationsColumns={locationsColumns}
            goodsColumns={goodsColumns}
            stretchesColumns={stretchesColumns}
            cancellationsColumns={cancellationsColumns}
            cancellationLogs={data.cancellationLogs}
            setShowAddLocationModal={operations.setShowAddLocationModal}
            setLocationForm={operations.setLocationForm}
            locationForm={operations.locationForm}
            setShowAddGoodModal={operations.setShowAddGoodModal}
            setGoodForm={operations.setGoodForm}
            goodForm={operations.goodForm}
            setShowAddStretchModal={operations.setShowAddStretchModal}
            setStretchForm={operations.setStretchForm}
            stretchForm={operations.stretchForm}
          />

          <CartaPorte31ComprobanteModals
            showCreateModal={operations.showCreateModal}
            setShowCreateModal={operations.setShowCreateModal}
            createForm={operations.createForm}
            setCreateForm={operations.setCreateForm}
            handleCreateComprobante={operations.handleCreateComprobante}
            showStampModal={operations.showStampModal}
            setShowStampModal={operations.setShowStampModal}
            stampForm={operations.stampForm}
            setStampForm={operations.setStampForm}
            handleStampWithPac={operations.handleStampWithPac}
            showCancelModal={operations.showCancelModal}
            setShowCancelModal={operations.setShowCancelModal}
            cancelForm={operations.cancelForm}
            setCancelForm={operations.setCancelForm}
            handleCancelCartaPorte={operations.handleCancelCartaPorte}
            loading={operations.loading}
          />

          <CartaPorte31DetailModals
            showAddLocationModal={operations.showAddLocationModal}
            setShowAddLocationModal={operations.setShowAddLocationModal}
            locationForm={operations.locationForm}
            setLocationForm={operations.setLocationForm}
            handleAddLocation={operations.handleAddLocation}
            showAddStretchModal={operations.showAddStretchModal}
            setShowAddStretchModal={operations.setShowAddStretchModal}
            stretchForm={operations.stretchForm}
            setStretchForm={operations.setStretchForm}
            handleAddStretch={operations.handleAddStretch}
            showAddGoodModal={operations.showAddGoodModal}
            setShowAddGoodModal={operations.setShowAddGoodModal}
            goodForm={operations.goodForm}
            setGoodForm={operations.setGoodForm}
            handleAddGood={operations.handleAddGood}
            loading={operations.loading}
          />
        </div>
      </VortexBlockShell>
    </PermissionGuard>
  );
};

export default CartaPorte31View;
