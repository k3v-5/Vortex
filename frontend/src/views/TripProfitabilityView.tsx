import React, { useMemo } from 'react';
import { getActiveCompanyId } from '../api/client';
import {
  VortexButton,
  VortexBlockShell,
  VortexTabs, useVortexI18n,
} from '../components/vortex';
import {
  TrendingUp,
  AlertTriangle,
  CheckCircle2,
  Plus,
  RefreshCw,
  Lock,
  Layers,
  Settings,
  Tag,
} from 'lucide-react';
import {
  useTripProfitabilityState,
  useTripProfitabilityOperations,
  getTripsColumns,
  getPendingTariffColumns,
  getMatricesColumns,
  getClosureTypesColumns,
  getHistoricalLogsColumns,
  TripProfitabilitySummaryCards,
  TripProfitabilityTabs,
  TripProfitabilityModals,
  TripProfitabilityConfigModals,
} from './tripProfitability';

export interface TripProfitabilityViewProps {
  companyId?: number;
}

export const TripProfitabilityView: React.FC<TripProfitabilityViewProps> = ({ companyId: initialCompanyId = getActiveCompanyId() }) => {
  const { t: vt } = useVortexI18n();
  const state = useTripProfitabilityState(initialCompanyId);
  const operations = useTripProfitabilityOperations(state);

  const {
    activeTab,
    setActiveTab,
    loading,
    message,
    setMessage,
    summary,
    trips,
    pendingTariffTrips,
    matrices,
    closureTypes,
    parameters,
    historicalLogs,
    selectedTrip,
    setSelectedTrip,
    searchTerm,
    setSearchTerm,
    statusFilter,
    setStatusFilter,
    showCalculateModal,
    setShowCalculateModal,
    showClosureModal,
    setShowClosureModal,
    showAuditModal,
    setShowAuditModal,
    showMatrixModal,
    setShowMatrixModal,
    showClosureTypeModal,
    setShowClosureTypeModal,
    calculateForm,
    setCalculateForm,
    closureForm,
    setClosureForm,
    auditForm,
    setAuditForm,
    paramsForm,
    setParamsForm,
    matrixForm,
    setMatrixForm,
    closureTypeForm,
    setClosureTypeForm,
  } = state;

  const {
    loadData,
    handleCalculateTrip,
    handleRegisterClosure,
    handleAuditFinancials,
    handleSaveParameters,
    handleSaveMatrix,
    handleDeleteMatrix,
    handleSaveClosureType,
  } = operations;

  React.useEffect(() => {
    loadData();
  }, [state.selectedCompanyId]);

  const tripsColumns = useMemo(
    () =>
      getTripsColumns({
        onSelectTrip: (t) => setSelectedTrip(t),
        onOpenClosureModal: (form) => {
          setClosureForm(form);
          setShowClosureModal(true);
        },
        onOpenAuditModal: (form) => {
          setAuditForm(form);
          setShowAuditModal(true);
        },
      }),
    [setSelectedTrip, setClosureForm, setShowClosureModal, setAuditForm, setShowAuditModal]
  );

  const pendingTariffColumns = useMemo(
    () =>
      getPendingTariffColumns({
        onAssignTariff: (form) => {
          setCalculateForm(form);
          setShowCalculateModal(true);
        },
      }),
    [setCalculateForm, setShowCalculateModal]
  );

  const matricesColumns = useMemo(
    () =>
      getMatricesColumns({
        onDeleteMatrix: handleDeleteMatrix,
      }),
    [handleDeleteMatrix]
  );

  const closureTypesColumns = useMemo(() => getClosureTypesColumns(), []);
  const historicalLogsColumns = useMemo(() => getHistoricalLogsColumns(), []);

  const filteredTrips = useMemo(() => {
    return trips.filter((t) => {
      const matchesSearch =
        t.tripFolio.toLowerCase().includes(searchTerm.toLowerCase()) ||
        t.customerName.toLowerCase().includes(searchTerm.toLowerCase()) ||
        t.driverFullName.toLowerCase().includes(searchTerm.toLowerCase()) ||
        t.tractorUnitCode.toLowerCase().includes(searchTerm.toLowerCase()) ||
        t.origin.toLowerCase().includes(searchTerm.toLowerCase()) ||
        t.destination.toLowerCase().includes(searchTerm.toLowerCase());

      const matchesStatus = statusFilter === 'ALL' || t.closureStatus === statusFilter;
      return matchesSearch && matchesStatus;
    });
  }, [trips, searchTerm, statusFilter]);

  const tabItems = [
    { id: 'rentabilidad', label: `Auditoría de Rentabilidad & Cierre (${trips.length})`, icon: TrendingUp },
    { id: 'sin-tarifa', label: `Mesa de Control (${pendingTariffTrips.length})`, icon: AlertTriangle },
    { id: 'matriz-costos', label: `Matriz de Tarifas & Costos (${matrices.length})`, icon: Layers },
    { id: 'parametros', label: 'Parámetros Corporativos', icon: Settings },
    { id: 'tipos-cierre', label: `Catálogo de Tipos de Cierre (${closureTypes.length})`, icon: Tag },
    { id: 'bitacora', label: `Bitácora Histórica (${historicalLogs.length})`, icon: Lock },
  ];

  return (
    <VortexBlockShell
      blockId="blk-tripprofitability"
      code="FLT-30"
      title={vt('Costos Operativos de Ruta, Rentabilidad y Cierre de Flota')}
      subtitle="Operaciones de Flota · Auditoría de Márgenes de Contribución, Mesa de Control de Viajes sin Tarifa, Matrices de Costeo y Cierre Operativo"
      businessRulesKey="Fleet.TripProfitability"
    >
      <div className="p-4 space-y-6">
        <div className="flex justify-end items-center gap-2">
          <VortexButton
            variant="ghost"
            size="sm"
            onClick={loadData}
            disabled={loading}
            title={vt('Refrescar datos')}
          >
            <RefreshCw className={`h-4 w-4 ${loading ? 'animate-spin' : ''}`} />
          </VortexButton>
          <VortexButton
            variant="primary"
            size="sm"
            onClick={() => setShowCalculateModal(true)}
            icon={Plus}
          >
            Nuevo Análisis de Viaje
          </VortexButton>
        </div>
        {message && (
          <div
            className={`p-4 rounded-lg flex items-center justify-between text-sm ${
              message.type === 'success'
                ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] border border-[var(--vtx-semanticOkBorder)]'
                : 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)] border border-[var(--vtx-semanticCritBorder)]'
            }`}
          >
            <div className="flex items-center gap-2">
              {message.type === 'success' ? (
                <CheckCircle2 className="h-5 w-5 text-[var(--vtx-semanticOkText)]" />
              ) : (
                <AlertTriangle className="h-5 w-5 text-[var(--vtx-semanticCritText)]" />
              )}
              <span>{message.text}</span>
            </div>
            <VortexButton variant="ghost" size="xs" onClick={() => setMessage(null)}>
              
              {vt('Cerrar')}
            </VortexButton>
          </div>
        )}

        <TripProfitabilitySummaryCards summary={summary} />

        <VortexTabs tabs={tabItems} activeTab={activeTab} onChange={(t) => setActiveTab(t as any)} />

        <TripProfitabilityTabs
          activeTab={activeTab}
          filteredTrips={filteredTrips}
          tripsColumns={tripsColumns}
          selectedTrip={selectedTrip}
          onCloseDetail={() => setSelectedTrip(null)}
          searchTerm={searchTerm}
          onSearchChange={setSearchTerm}
          statusFilter={statusFilter}
          onStatusFilterChange={setStatusFilter}
          pendingTariffTrips={pendingTariffTrips}
          pendingTariffColumns={pendingTariffColumns}
          matrices={matrices}
          matricesColumns={matricesColumns}
          onOpenMatrixModal={() => setShowMatrixModal(true)}
          parameters={parameters}
          paramsForm={paramsForm}
          onParamsFormChange={setParamsForm}
          onSaveParameters={handleSaveParameters}
          loading={loading}
          closureTypes={closureTypes}
          closureTypesColumns={closureTypesColumns}
          onOpenClosureTypeModal={() => setShowClosureTypeModal(true)}
          historicalLogs={historicalLogs}
          historicalLogsColumns={historicalLogsColumns}
        />

        <TripProfitabilityModals
          showCalculateModal={showCalculateModal}
          onCloseCalculateModal={() => setShowCalculateModal(false)}
          calculateForm={calculateForm}
          onCalculateFormChange={setCalculateForm}
          onCalculateTrip={handleCalculateTrip}
          showClosureModal={showClosureModal}
          onCloseClosureModal={() => setShowClosureModal(false)}
          closureForm={closureForm}
          onClosureFormChange={setClosureForm}
          onRegisterClosure={handleRegisterClosure}
          closureTypes={closureTypes}
          showAuditModal={showAuditModal}
          onCloseAuditModal={() => setShowAuditModal(false)}
          auditForm={auditForm}
          onAuditFormChange={setAuditForm}
          onAuditFinancials={handleAuditFinancials}
          loading={loading}
        />

        <TripProfitabilityConfigModals
          showMatrixModal={showMatrixModal}
          onCloseMatrixModal={() => setShowMatrixModal(false)}
          matrixForm={matrixForm}
          onMatrixFormChange={setMatrixForm}
          onSaveMatrix={handleSaveMatrix}
          showClosureTypeModal={showClosureTypeModal}
          onCloseClosureTypeModal={() => setShowClosureTypeModal(false)}
          closureTypeForm={closureTypeForm}
          onClosureTypeFormChange={setClosureTypeForm}
          onSaveClosureType={handleSaveClosureType}
          loading={loading}
        />
      </div>
    </VortexBlockShell>
  );
};
