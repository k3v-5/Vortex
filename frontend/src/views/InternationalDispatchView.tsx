import React, { useMemo } from 'react';
import { useAuth } from '../contexts/AuthContext';
import {
  VortexBlockShell,
  VortexButton,
  VortexTabs,
  VortexInput,
  VortexSelect,
  VortexDataTable,
  VortexErrorState,
 useVortexI18n, } from '../components/vortex';

import {
  Truck as TruckIcon,
  CheckCircle2 as CheckCircleIcon,
  XCircle as XCircleIcon,
  Clock as ClockIcon,
  FileText as FileTextIcon,
  DollarSign as DollarSignIcon,
  Plus as PlusIcon,
  RefreshCw as RefreshCwIcon,
  Search as SearchIcon,
  Layers as LayersIcon,
} from 'lucide-react';

import { useInternationalDispatchState } from './internationalDispatch/useInternationalDispatchState';
import { useInternationalDispatchOperations } from './internationalDispatch/useInternationalDispatchOperations';
import { InternationalDispatchSummaryCards } from './internationalDispatch/InternationalDispatchSummaryCards';
import { InternationalDispatchCrossingModals } from './internationalDispatch/InternationalDispatchCrossingModals';
import { InternationalDispatchVoucherModals } from './internationalDispatch/InternationalDispatchVoucherModals';
import { InternationalDispatchCheckpointsTab } from './internationalDispatch/InternationalDispatchCheckpointsTab';
import { InternationalDispatchVouchersTab } from './internationalDispatch/InternationalDispatchVouchersTab';
import {
  getCrossingColumns,
  getTariffColumns,
  getReconciliationColumns,
} from './internationalDispatch/internationalDispatchColumns';

export interface InternationalDispatchViewProps {
  companyId?: number;
}

export const InternationalDispatchView: React.FC<InternationalDispatchViewProps> = ({ companyId }) => {
  const { t } = useVortexI18n();
  const { user } = useAuth();
  const actorName = user?.fullName || user?.username || '';
  const state = useInternationalDispatchState(companyId, actorName);
  const ops = useInternationalDispatchOperations(state, actorName);

  const {
    activeTab,
    setActiveTab,
    loading,
    message,
    setMessage,
    summary,
    crossings,
    selectedCrossing,
    setSelectedCrossing,
    checkpoints,
    vouchers,
    tariffs,
    reconciliations,
    filterText,
    setFilterText,
    statusFilter,
    setStatusFilter,
    setShowCreateCrossingModal,
    setShowCreateVoucherModal,
    setShowCreateTariffModal,
  } = state;

  const {
    loadAllData,
    loadCheckpoints,
    handleAuthorizeVoucher,
    openStatusModal,
    openCheckpointModal,
    openReconcileModal,
  } = ops;

  const crossingColumns = useMemo(
    () => getCrossingColumns(openStatusModal, openCheckpointModal),
    [openStatusModal, openCheckpointModal]
  );

  const tariffColumns = useMemo(() => getTariffColumns(), []);
  const reconciliationColumns = useMemo(() => getReconciliationColumns(), []);

  const tabs = [
    { id: 'cruces', label: 'Cruces Transfer', icon: TruckIcon },
    { id: 'checkpoints', label: 'Trazabilidad & Garitas', icon: ClockIcon },
    { id: 'vales', label: 'Vales de Maniobra', icon: FileTextIcon },
    { id: 'tarifas', label: 'Tarifario de Puentes', icon: DollarSignIcon },
    { id: 'conciliaciones', label: 'Auditoría CxP', icon: LayersIcon },
  ];

  return (
    <VortexBlockShell
      blockId="blk-internationaldispatch"
      code="FLT-15"
      title={t('Despacho Internacional y Cruces Transfer')}
      subtitle="Operaciones de Flota · Despacho Fronterizo México-EE.UU., Modulación SAT DODA/PITA, Inspección Aduanal CBP, Maniobras y Cuadre de Tarifas de Puentes"
      businessRulesKey="Fleet.InternationalDispatch"
      showBusinessRules={true}
      headerExtra={
        <div className="flex items-center gap-3">
          <VortexButton
            variant="secondary"
            size="sm"
            onClick={loadAllData}
            loading={loading}
            icon={RefreshCwIcon}
          >
            
            {t('Actualizar')}
          </VortexButton>

          {activeTab === 'cruces' && (
            <VortexButton
              variant="primary"
              size="sm"
              onClick={() => setShowCreateCrossingModal(true)}
              icon={PlusIcon}
            >
              Nuevo Cruce Transfer
            </VortexButton>
          )}

          {activeTab === 'vales' && (
            <VortexButton
              variant="primary"
              size="sm"
              onClick={() => setShowCreateVoucherModal(true)}
              icon={PlusIcon}
            >
              Emitir Vale Maniobra
            </VortexButton>
          )}

          {activeTab === 'tarifas' && (
            <VortexButton
              variant="primary"
              size="sm"
              onClick={() => setShowCreateTariffModal(true)}
              icon={PlusIcon}
            >
              Nueva Tarifa
            </VortexButton>
          )}
        </div>
      }
    >
      <div className="p-4 space-y-6">
        {message?.type === 'error' && (
          <VortexErrorState
            title={t('Error en Despacho Internacional')}
            message={message.text}
            onRetry={loadAllData}
          />
        )}

        {message?.type === 'success' && (
          <div className="flex items-center justify-between p-3.5 rounded-xl border text-xs font-medium bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] border-[var(--vtx-semanticOkBorder)]">
            <div className="flex items-center gap-2">
              <CheckCircleIcon className="w-4 h-4" />
              <span>{message.text}</span>
            </div>
            <VortexButton size="xs" variant="ghost" onClick={() => setMessage(null)} icon={XCircleIcon} />
          </div>
        )}

        <InternationalDispatchSummaryCards summary={summary} />

        <VortexTabs
          tabs={tabs}
          activeTab={activeTab}
          onChange={(tab) => setActiveTab(tab as any)}
        />

        {activeTab === 'cruces' && (
          <div className="space-y-4">
            <div className="flex flex-col md:flex-row gap-3 items-center justify-between bg-[var(--vtx-bgSurface)] p-3 rounded-xl border border-[var(--vtx-borderDefault)]">
              <div className="flex-1 w-full md:w-auto">
                <VortexInput
                  placeholder={t('Buscar por folio, unidad, remolque, operador, puente o pedimento...')}
                  value={filterText}
                  onChange={(val) => setFilterText(val)}
                  icon={SearchIcon}
                />
              </div>

              <div className="flex gap-2 w-full md:w-auto">
                <VortexSelect
                  value={statusFilter}
                  onChange={(val) => setStatusFilter(String(val))}
                  options={[
                    { value: 'Todos', label: 'Todos los Estatus' },
                    { value: 'Programado', label: 'Programado' },
                    { value: 'EnTransitoPuente', label: 'En Tránsito Puente' },
                    { value: 'EnInspeccionAduanal', label: 'En Aduana' },
                    { value: 'CruzoCompletado', label: 'Cruzó Completado' },
                    { value: 'CruceEnFalso', label: 'Cruce en Falso' },
                    { value: 'Cancelado', label: 'Cancelado' },
                  ]}
                />
                <VortexButton variant="secondary" onClick={loadAllData}>
                  
                  {t('Filtrar')}
                </VortexButton>
              </div>
            </div>

            <VortexDataTable
              columns={crossingColumns}
              data={crossings}
              rowKey="id"
              emptyMessage="No se encontraron movimientos transfer registrados."
              onRowClick={(c) => {
                setSelectedCrossing(c);
                loadCheckpoints(c.id);
                setActiveTab('checkpoints');
              }}
            />
          </div>
        )}

        {activeTab === 'checkpoints' && (
          <InternationalDispatchCheckpointsTab
            selectedCrossing={selectedCrossing}
            checkpoints={checkpoints}
            onOpenStatusModal={openStatusModal}
            onOpenCheckpointModal={openCheckpointModal}
          />
        )}

        {activeTab === 'vales' && (
          <InternationalDispatchVouchersTab
            vouchers={vouchers}
            onOpenCreateVoucherModal={() => setShowCreateVoucherModal(true)}
            onAuthorizeVoucher={handleAuthorizeVoucher}
            onOpenReconcileModal={openReconcileModal}
          />
        )}

        {activeTab === 'tarifas' && (
          <div className="space-y-4">
            <div className="flex justify-between items-center bg-[var(--vtx-bgSurface)] p-3 rounded-xl border border-[var(--vtx-borderDefault)]">
              <span className="text-xs font-semibold text-[var(--vtx-textSecondary)]">
                Matriz Tarifaria Homologada de Cruces, Maniobras y Retornos en Vacío
              </span>

              <VortexButton
                onClick={() => setShowCreateTariffModal(true)}
                variant="primary"
                icon={PlusIcon}
              >
                Registrar Tarifa de Cruce
              </VortexButton>
            </div>

            <VortexDataTable
              columns={tariffColumns}
              data={tariffs}
              rowKey="id"
              emptyMessage="No hay tarifas de maniobra registradas."
            />
          </div>
        )}

        {activeTab === 'conciliaciones' && (
          <div className="space-y-4">
            <div className="bg-[var(--vtx-bgSurface)] p-4 rounded-xl border border-[var(--vtx-borderDefault)] flex justify-between items-center">
              <div>
                <h3 className="text-sm font-bold text-[var(--vtx-textPrimary)]">Auditoría de Maniobras vs Facturas de Proveedores CxP</h3>
                <p className="text-xs text-[var(--vtx-textMuted)]">Cruce de CFDI 4.0, detección de discrepancias y autorización de pago</p>
              </div>
            </div>

            <VortexDataTable
              columns={reconciliationColumns}
              data={reconciliations}
              rowKey="id"
              emptyMessage="No hay conciliaciones registradas."
            />
          </div>
        )}

        <InternationalDispatchCrossingModals state={state} ops={ops} />
        <InternationalDispatchVoucherModals state={state} ops={ops} />
      </div>
    </VortexBlockShell>
  );
};
