import React, { useMemo } from 'react';
import { getActiveCompanyId } from '../api/client';
import {
  VortexBlockShell,
  VortexButton,
  VortexTabs,
  VortexDataTable, useVortexI18n,
} from '../components/vortex';
import {
  RefreshCw,
  Plus,
  Truck,
  Clock,
  ShieldCheck,
  Package,
  Layers,
  FileText,
} from 'lucide-react';
import {
  getModificationsColumns,
  getSchedulesColumns,
  getDispersionsColumns,
} from './tripInTransitAudit/tripInTransitAuditColumns';
import { TripInTransitSummaryCards } from './tripInTransitAudit/TripInTransitSummaryCards';
import { useTripInTransitAuditState } from './tripInTransitAudit/useTripInTransitAuditState';
import { TripInTransitModModals } from './tripInTransitAudit/TripInTransitModModals';
import { TripInTransitScheduleModals } from './tripInTransitAudit/TripInTransitScheduleModals';
import { TripInTransitCatalogModals } from './tripInTransitAudit/TripInTransitCatalogModals';
import { TripInTransitCatalogsTab } from './tripInTransitAudit/TripInTransitCatalogsTab';
import { TripInTransitUnitsAndBitacoraTab } from './tripInTransitAudit/TripInTransitUnitsAndBitacoraTab';

export interface TripInTransitAuditViewProps {
  companyId?: number;
}

export const TripInTransitAuditView: React.FC<TripInTransitAuditViewProps> = ({
  companyId: initialCompanyId = getActiveCompanyId(),
}) => {
  const { t } = useVortexI18n();
  const state = useTripInTransitAuditState(initialCompanyId);

  const tabItems = [
    { id: 'modificaciones', label: `Modificaciones en Tránsito (${state.modifications.length})`, icon: Truck },
    { id: 'fechas', label: `Ajustes de Horario & Citas (${state.schedules.length})`, icon: Clock },
    { id: 'dispersion', label: `Dispersión de Sellos & Insumos (${state.dispersions.length})`, icon: ShieldCheck },
    { id: 'catalogos', label: 'Catálogo de Insumos & Movimientos', icon: Package },
    { id: 'unidades', label: 'Unidades Sin Viaje Activo', icon: Layers },
    { id: 'bitacora', label: 'Bitácora Digital & Trazabilidad', icon: FileText },
  ];

  const modificationsColumns = useMemo(
    () =>
      getModificationsColumns({
        onReviewAuth: (mod) => {
          state.setSelectedModForAuth(mod);
          state.setIsAuthModalOpen(true);
        },
      }),
    [state]
  );

  const schedulesColumns = useMemo(() => getSchedulesColumns(), []);
  const dispersionsColumns = useMemo(() => getDispersionsColumns(), []);

  return (
    <VortexBlockShell
      blockId="blk-tripintransitaudit"
      code="FLT-27"
      title={t('Auditoría Operativa de Viajes en Tránsito, Tiempos y Dispersión de Insumos')}
      subtitle="Operaciones de Flota · Modificación Controlada de Recursos, Justificación de Demoras, Sellos Fiscales ISO 17712 y Bitácora Criptográfica"
      businessRulesKey="Fleet.TripInTransitAudit"
      showBusinessRules={true}
    >
      <div className="p-4 space-y-6">
        <div className="flex flex-col md:flex-row justify-between items-start md:items-center pb-6 border-b border-[var(--vtx-borderDefault)] gap-4">
          <div>
            <h1 className="text-2xl md:text-3xl font-bold text-[var(--vtx-textPrimary)]">
              
              {t('Auditoría Operativa de Viajes en Tránsito, Tiempos y Dispersión de Insumos')}
            </h1>
            <p className="text-[var(--vtx-textMuted)] text-sm mt-1">
              Modificación controlada de recursos, justificación de demoras de ruta, sellos fiscales ISO 17712 y bitácora criptográfica inmutable.
            </p>
          </div>

          <div className="flex items-center gap-3">
            <VortexButton
              variant="secondary"
              icon={RefreshCw}
              onClick={() => state.loadData(state.selectedCompanyId)}
            >
              
              {t('Refrescar')}
            </VortexButton>
          </div>
        </div>

        {state.feedback && (
          <div
            className={`p-4 rounded-lg flex justify-between items-center ${
              state.feedback.type === 'success'
                ? 'bg-[var(--vtx-semanticOkBg)] border border-[var(--vtx-semanticOkBorder)] text-[var(--vtx-semanticOkText)]'
                : 'bg-[var(--vtx-semanticCritBg)] border border-[var(--vtx-semanticCritBorder)] text-[var(--vtx-semanticCritText)]'
            }`}
          >
            <div className="flex items-center gap-3">
              <span className="text-sm font-medium">{state.feedback.message}</span>
            </div>
            <VortexButton variant="ghost" size="xs" onClick={() => state.setFeedback(null)}>
              CERRAR
            </VortexButton>
          </div>
        )}

        <TripInTransitSummaryCards summary={state.summary} />

        <div className="mb-2">
          <VortexTabs
            tabs={tabItems}
            activeTab={state.activeTab}
            onChange={(id) => state.setActiveTab(id as any)}
          />
        </div>

        {state.activeTab === 'modificaciones' && (
          <div className="space-y-4">
            <div className="flex justify-between items-center">
              <div>
                <h3 className="text-lg font-bold text-[var(--vtx-textPrimary)]">Mesa de Control de Modificaciones de Viajes Activos</h3>
                <p className="text-xs text-[var(--vtx-textMuted)]">
                  Gestión y auditoría en tiempo real de cambios de tractor, remolque u operador en ruta.
                </p>
              </div>
              <div className="flex gap-2">
                <VortexButton
                  variant="secondary"
                  onClick={() => state.setIsReopenModalOpen(true)}
                >
                  Reabrir Viaje Finalizado
                </VortexButton>
                <VortexButton
                  variant="primary"
                  icon={Plus}
                  onClick={() => state.setIsModModalOpen(true)}
                >
                  Solicitar Modificación en Tránsito
                </VortexButton>
              </div>
            </div>

            <VortexDataTable
              data={state.modifications}
              columns={modificationsColumns}
              emptyMessage="No hay modificaciones registradas en esta empresa."
            />
          </div>
        )}

        {state.activeTab === 'fechas' && (
          <div className="space-y-4">
            <div className="flex justify-between items-center">
              <div>
                <h3 className="text-lg font-bold text-[var(--vtx-textPrimary)]">Control y Ajuste de Tiempos Operativos de Ruta</h3>
                <p className="text-xs text-[var(--vtx-textMuted)]">
                  Reprogramación autorizada de salidas, llegadas intermedias y arribos a destino.
                </p>
              </div>
              <div className="flex gap-2">
                <VortexButton
                  variant="danger"
                  onClick={() => state.setIsCancelArrivalModalOpen(true)}
                >
                  Cancelar Llegada Real
                </VortexButton>
                <VortexButton
                  variant="primary"
                  icon={Plus}
                  onClick={() => state.setIsScheduleModalOpen(true)}
                >
                  Registrar Ajuste de Horario
                </VortexButton>
              </div>
            </div>

            <VortexDataTable
              data={state.schedules}
              columns={schedulesColumns}
              emptyMessage="No hay ajustes de tiempos registrados en esta empresa."
            />
          </div>
        )}

        {state.activeTab === 'dispersion' && (
          <div className="space-y-4">
            <div className="flex justify-between items-center">
              <div>
                <h3 className="text-lg font-bold text-[var(--vtx-textPrimary)]">Dispersión de Insumos, Kits de Sujeción y Sellos de Seguridad</h3>
                <p className="text-xs text-[var(--vtx-textMuted)]">
                  Control de entrega y trazabilidad de sellos fiscales, esquineros y material de sujeción.
                </p>
              </div>
              <VortexButton
                variant="primary"
                icon={Plus}
                onClick={() => state.setIsDispersionModalOpen(true)}
              >
                Dispersar Insumos / Sellos a Viaje
              </VortexButton>
            </div>

            <VortexDataTable
              data={state.dispersions}
              columns={dispersionsColumns}
              emptyMessage="No hay dispersiones registradas para esta empresa."
            />
          </div>
        )}

        {state.activeTab === 'catalogos' && (
          <TripInTransitCatalogsTab
            supplies={state.supplies}
            movementTypes={state.movementTypes}
            emptyConcepts={state.emptyConcepts}
            onOpenSupplyModal={() => state.setIsSupplyModalOpen(true)}
            onOpenMovementModal={() => state.setIsMovementModalOpen(true)}
            onOpenEmptyConceptModal={() => state.setIsEmptyConceptModalOpen(true)}
          />
        )}

        {(state.activeTab === 'unidades' || state.activeTab === 'bitacora') && (
          <TripInTransitUnitsAndBitacoraTab
            activeTab={state.activeTab}
            modifications={state.modifications}
            auditLogs={state.auditLogs}
            onOpenReleaseModal={() => state.setIsReleaseModalOpen(true)}
            onOpenBitacoraViewer={() => {
              if (state.modifications[0]?.waybillNumber) {
                state.setSelectedWaybillForViewer(state.modifications[0].waybillNumber);
              }
              state.setIsBitacoraViewerOpen(true);
            }}
          />
        )}

        <TripInTransitModModals
          isModModalOpen={state.isModModalOpen}
          onCloseMod={() => state.setIsModModalOpen(false)}
          modForm={state.modForm}
          setModForm={state.setModForm}
          onSubmitMod={state.handleRequestModification}
          isAuthModalOpen={state.isAuthModalOpen}
          onCloseAuth={() => state.setIsAuthModalOpen(false)}
          selectedModForAuth={state.selectedModForAuth}
          authReason={state.authReason}
          setAuthReason={state.setAuthReason}
          onAuthorize={state.handleAuthorizeModification}
          isReopenModalOpen={state.isReopenModalOpen}
          onCloseReopen={() => state.setIsReopenModalOpen(false)}
          reopenForm={state.reopenForm}
          setReopenForm={state.setReopenForm}
          onSubmitReopen={state.handleReopenTrip}
          loading={state.loading}
        />

        <TripInTransitScheduleModals
          isScheduleModalOpen={state.isScheduleModalOpen}
          onCloseSchedule={() => state.setIsScheduleModalOpen(false)}
          scheduleForm={state.scheduleForm}
          setScheduleForm={state.setScheduleForm}
          onSubmitSchedule={state.handleAdjustSchedule}
          isCancelArrivalModalOpen={state.isCancelArrivalModalOpen}
          onCloseCancelArrival={() => state.setIsCancelArrivalModalOpen(false)}
          cancelArrivalForm={state.cancelArrivalForm}
          setCancelArrivalForm={state.setCancelArrivalForm}
          onSubmitCancelArrival={state.handleCancelArrival}
          isReleaseModalOpen={state.isReleaseModalOpen}
          onCloseRelease={() => state.setIsReleaseModalOpen(false)}
          releaseForm={state.releaseForm}
          setReleaseForm={state.setReleaseForm}
          onSubmitRelease={state.handleReleaseResource}
          isBitacoraViewerOpen={state.isBitacoraViewerOpen}
          onCloseBitacoraViewer={() => state.setIsBitacoraViewerOpen(false)}
          selectedWaybillForViewer={state.selectedWaybillForViewer}
          latestModification={state.modifications[0]}
          loading={state.loading}
        />

        <TripInTransitCatalogModals
          isSupplyModalOpen={state.isSupplyModalOpen}
          onCloseSupply={() => state.setIsSupplyModalOpen(false)}
          supplyForm={state.supplyForm}
          setSupplyForm={state.setSupplyForm}
          onSubmitSupply={state.handleCreateSupply}
          isDispersionModalOpen={state.isDispersionModalOpen}
          onCloseDispersion={() => state.setIsDispersionModalOpen(false)}
          dispersionForm={state.dispersionForm}
          setDispersionForm={state.setDispersionForm}
          onSubmitDispersion={state.handleDisperseSupply}
          isMovementModalOpen={state.isMovementModalOpen}
          onCloseMovement={() => state.setIsMovementModalOpen(false)}
          movementForm={state.movementForm}
          setMovementForm={state.setMovementForm}
          onSubmitMovement={state.handleCreateMovementType}
          isEmptyConceptModalOpen={state.isEmptyConceptModalOpen}
          onCloseEmptyConcept={() => state.setIsEmptyConceptModalOpen(false)}
          emptyConceptForm={state.emptyConceptForm}
          setEmptyConceptForm={state.setEmptyConceptForm}
          onSubmitEmptyConcept={state.handleCreateEmptyConcept}
          loading={state.loading}
        />
      </div>
    </VortexBlockShell>
  );
};

export default TripInTransitAuditView;
