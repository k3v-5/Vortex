import React, { useMemo } from 'react';
import {
  VortexButton,
  VortexSpinner,
  VortexErrorState,
  VortexTabs,
  VortexDataTable,
  VortexInput,
 useVortexI18n, } from '../../components/vortex';
import {
  Compass,
  MapPin,
  Clock,
  Fuel,
  Anchor,
  AlertTriangle,
  Plus,
  RefreshCw,
} from 'lucide-react';
import {
  getMasterLogsColumns,
  getTrackingRecordsColumns,
  getLashingAssignmentsColumns,
  getEmptyLegsColumns,
  getFuelConciliationsColumns,
} from '../tripLogistics/tripLogisticsColumns';
import { TripLogisticsSummaryCards } from '../tripLogistics/TripLogisticsSummaryCards';
import { TripLogisticsMasterLogModal } from '../tripLogistics/TripLogisticsMasterLogModal';
import { TripLogisticsEventModals } from '../tripLogistics/TripLogisticsEventModals';
import { TripLogisticsLegAndFuelModals } from '../tripLogistics/TripLogisticsLegAndFuelModals';
import { useTripLogisticsState } from '../tripLogistics/useTripLogisticsState';

export interface TripLogisticsWorkspaceProps {
  companyId: number;
}

export const TripLogisticsWorkspace: React.FC<TripLogisticsWorkspaceProps> = ({ companyId }) => {
  const { t } = useVortexI18n();
  const state = useTripLogisticsState(companyId);

  const tabItems = [
    { id: 'masterLogs', label: `Bitácoras Maestras (${state.masterLogs.length})`, icon: Compass },
    { id: 'trackingRecords', label: `Monitoreo & Odómetros (${state.trackingRecords.length})`, icon: MapPin },
    { id: 'lashingAssignments', label: `Cuadrillas de Amarre (${state.lashingAssignments.length})`, icon: Anchor },
    { id: 'emptyLegs', label: `Tramos en Vacío (${state.emptyLegs.length})`, icon: Clock },
    { id: 'fuelConciliations', label: `Conciliación Diesel (${state.fuelConciliations.length})`, icon: Fuel },
  ];

  const masterLogsColumns = useMemo(() => getMasterLogsColumns(), []);
  const trackingRecordsColumns = useMemo(() => getTrackingRecordsColumns(), []);
  const lashingAssignmentsColumns = useMemo(() => getLashingAssignmentsColumns(), []);
  const emptyLegsColumns = useMemo(() => getEmptyLegsColumns(), []);
  const fuelConciliationsColumns = useMemo(() => getFuelConciliationsColumns(), []);

  return (
    <div className="space-y-6">
      {(state.error || state.actionError) && (() => {
        const isValidation = !state.error && state.actionErrorStatus === 400;
        const clearError = () => {
          state.setError(null);
          state.setActionError(null);
          state.setActionErrorStatus(null);
        };
        return (
          <VortexErrorState
            code={isValidation ? 'VAL-400' : 'ERR-500'}
            tone={isValidation ? 'warning' : 'error'}
            title={isValidation ? 'Revisa los datos capturados' : 'Error en Bitácoras y Monitoreo Logístico'}
            message={state.error || state.actionError || ''}
            onDismiss={clearError}
            onRetry={
              isValidation
                ? undefined
                : () => {
                    clearError();
                    state.loadData();
                  }
            }
          />
        );
      })()}

      <div className="flex items-center justify-end gap-3">
        <VortexButton variant="secondary" size="sm" onClick={state.loadData} icon={RefreshCw}>
          
          {t('Actualizar')}
        </VortexButton>
        <VortexButton
          variant="primary"
          size="sm"
          onClick={() => state.setIsMasterLogModalOpen(true)}
          icon={Plus}
        >
          Nueva Bitácora
        </VortexButton>
      </div>

      <TripLogisticsSummaryCards
        summary={state.summary}
        masterLogsCount={state.masterLogs.length}
        activeInTransitCount={state.masterLogs.filter((x) => x.status === 'EN_TRANSITO').length}
        lashingsCount={state.lashingAssignments.length}
        emptyLegsCount={state.emptyLegs.length}
      />

      <div className="mb-2">
        <VortexTabs
          tabs={tabItems}
          activeTab={state.activeTab}
          onChange={(id) => state.setActiveTab(id as typeof state.activeTab)}
        />
      </div>

      <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-3">
        <div className="flex-1 max-w-md">
          <VortexInput
            value={state.filterQuery}
            onChange={(val) => state.setFilterQuery(val)}
            placeholder={t('Filtrar por folio, unidad, operador, ruta o estación...')}
          />
        </div>

        <div className="flex items-center gap-2">
          {state.activeTab === 'trackingRecords' && (
            <VortexButton variant="secondary" onClick={() => state.setIsTrackingModalOpen(true)} icon={MapPin}>
              Registrar Punto
            </VortexButton>
          )}
          {state.activeTab === 'lashingAssignments' && (
            <VortexButton variant="secondary" onClick={() => state.setIsLashingModalOpen(true)} icon={Anchor}>
              Asignar Amarrador
            </VortexButton>
          )}
          {state.activeTab === 'emptyLegs' && (
            <VortexButton variant="secondary" onClick={() => state.setIsEmptyLegModalOpen(true)} icon={Clock}>
              Solicitar Vacío
            </VortexButton>
          )}
          {state.activeTab === 'fuelConciliations' && (
            <VortexButton variant="secondary" onClick={() => state.setIsFuelModalOpen(true)} icon={Fuel}>
              Conciliar Diesel
            </VortexButton>
          )}
          <VortexButton variant="danger" onClick={() => state.setIsCancelModalOpen(true)} icon={AlertTriangle}>
            Excepción / Cancelar
          </VortexButton>
        </div>
      </div>

      {state.isLoading ? (
        <div className="py-20 flex justify-center items-center">
          <VortexSpinner size="lg" />
        </div>
      ) : (
        <div>
          {state.activeTab === 'masterLogs' && (
            <VortexDataTable
              data={state.masterLogs.filter(
                (x) =>
                  !state.filterQuery ||
                  x.folio.toLowerCase().includes(state.filterQuery.toLowerCase()) ||
                  x.unitEconomicNumber.toLowerCase().includes(state.filterQuery.toLowerCase()) ||
                  x.primaryOperatorName.toLowerCase().includes(state.filterQuery.toLowerCase())
              )}
              columns={masterLogsColumns}
              emptyMessage="No hay bitácoras maestras registradas"
            />
          )}
          {state.activeTab === 'trackingRecords' && (
            <VortexDataTable
              data={state.trackingRecords.filter(
                (x) =>
                  !state.filterQuery ||
                  x.currentLocation.toLowerCase().includes(state.filterQuery.toLowerCase()) ||
                  x.folioBitacora.toLowerCase().includes(state.filterQuery.toLowerCase())
              )}
              columns={trackingRecordsColumns}
              emptyMessage="No hay puntos de monitoreo registrados"
            />
          )}
          {state.activeTab === 'lashingAssignments' && (
            <VortexDataTable
              data={state.lashingAssignments}
              columns={lashingAssignmentsColumns}
              emptyMessage="No hay amarres de carga asignados"
            />
          )}
          {state.activeTab === 'emptyLegs' && (
            <VortexDataTable
              data={state.emptyLegs}
              columns={emptyLegsColumns}
              emptyMessage="No hay recorridos en vacío registrados"
            />
          )}
          {state.activeTab === 'fuelConciliations' && (
            <VortexDataTable
              data={state.fuelConciliations}
              columns={fuelConciliationsColumns}
              emptyMessage="No hay cargas de diesel por conciliar"
            />
          )}
        </div>
      )}

      <TripLogisticsMasterLogModal
        isOpen={state.isMasterLogModalOpen}
        companyId={state.selectedCompanyId}
        onClose={() => {
          state.setActionError(null);
          state.setActionErrorStatus(null);
          state.setIsMasterLogModalOpen(false);
        }}
        form={state.masterLogForm}
        setForm={state.setMasterLogForm}
        fieldErrors={state.masterLogFieldErrors}
        onClearFieldError={state.clearMasterLogFieldError}
        onSubmit={state.handleCreateMasterLog}
      />

      <TripLogisticsEventModals
        isTrackingModalOpen={state.isTrackingModalOpen}
        onCloseTracking={() => state.setIsTrackingModalOpen(false)}
        trackingForm={state.trackingForm}
        setTrackingForm={state.setTrackingForm}
        onSubmitTracking={state.handleCreateTrackingRecord}
        isLashingModalOpen={state.isLashingModalOpen}
        onCloseLashing={() => state.setIsLashingModalOpen(false)}
        lashingForm={state.lashingForm}
        setLashingForm={state.setLashingForm}
        onSubmitLashing={state.handleCreateLashing}
      />

      <TripLogisticsLegAndFuelModals
        isEmptyLegModalOpen={state.isEmptyLegModalOpen}
        onCloseEmptyLeg={() => state.setIsEmptyLegModalOpen(false)}
        emptyLegForm={state.emptyLegForm}
        setEmptyLegForm={state.setEmptyLegForm}
        onSubmitEmptyLeg={state.handleCreateEmptyLeg}
        isFuelModalOpen={state.isFuelModalOpen}
        onCloseFuel={() => state.setIsFuelModalOpen(false)}
        fuelForm={state.fuelForm}
        setFuelForm={state.setFuelForm}
        onSubmitFuel={state.handleCreateFuelConciliation}
        isCancelModalOpen={state.isCancelModalOpen}
        onCloseCancel={() => state.setIsCancelModalOpen(false)}
        cancelForm={state.cancelForm}
        setCancelForm={state.setCancelForm}
        onSubmitCancel={state.handleCreateCancellation}
      />
    </div>
  );
};
