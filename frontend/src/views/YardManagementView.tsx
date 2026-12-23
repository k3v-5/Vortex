import React, { useMemo } from 'react';
import { useAuth } from '../contexts/AuthContext';
import {
  RefreshCw,
  Warehouse,
  CheckCircle,
} from 'lucide-react';
import {
  VortexButton,
  VortexSelect,
  VortexErrorState, useVortexI18n,
} from '../components/vortex';
import {
  useYardManagementState,
  useYardManagementOperations,
  YardManagementSummaryCards,
  YardManagementTabs,
  YardManagementModals,
  getTerminalColumns,
  getBayColumns,
  getStayColumns,
  getMoveColumns,
  getVoucherColumns,
  ColumnHandlers,
} from './yardManagement';

export const YardManagementView: React.FC = () => {
  const { t: vt } = useVortexI18n();
  const { user } = useAuth();
  const state = useYardManagementState();
  const operations = useYardManagementOperations(state);

  const {
    kpis,
    terminals,
    selectedTerminalId,
    setSelectedTerminalId,
    isLoadingKpis,
    isLoadingData,
    errorMessage,
    successMessage,
    setSelectedSlotForAssign,
    setAssignForm,
    setIsAssignSlotModalOpen,
    setSelectedStayForExit,
    setExitForm,
    setIsExitModalOpen,
    setSelectedVoucherForRecon,
    setReconForm,
    setIsReconcileModalOpen,
  } = state;

  const {
    loadKpis,
    loadData,
    handleReleaseSlot,
    handleCompleteMove,
  } = operations;

  const columnHandlers: ColumnHandlers = useMemo(
    () => ({
      setSelectedSlotForAssign,
      setAssignForm,
      setIsAssignSlotModalOpen,
      handleReleaseSlot,
      setSelectedStayForExit,
      setExitForm,
      setIsExitModalOpen,
      handleCompleteMove,
      setSelectedVoucherForRecon,
      setReconForm,
      setIsReconcileModalOpen,
      userName: user?.fullName || user?.username || '',
    }),
    [
      setSelectedSlotForAssign,
      setAssignForm,
      setIsAssignSlotModalOpen,
      handleReleaseSlot,
      setSelectedStayForExit,
      setExitForm,
      setIsExitModalOpen,
      handleCompleteMove,
      setSelectedVoucherForRecon,
      setReconForm,
      setIsReconcileModalOpen,
      user,
    ]
  );

  const terminalColumns = useMemo(() => getTerminalColumns(), []);
  const bayColumns = useMemo(() => getBayColumns(columnHandlers), [columnHandlers]);
  const stayColumns = useMemo(() => getStayColumns(columnHandlers), [columnHandlers]);
  const moveColumns = useMemo(() => getMoveColumns(columnHandlers), [columnHandlers]);
  const voucherColumns = useMemo(() => getVoucherColumns(columnHandlers), [columnHandlers]);

  return (
    <div className="p-6 space-y-6 max-w-7xl mx-auto">
      <div className="flex flex-col md:flex-row md:items-center md:justify-between gap-4">
        <div>
          <h1 className="text-2xl font-bold tracking-tight text-[var(--vtx-textPrimary)] flex items-center space-x-2">
            <Warehouse className="w-7 h-7 text-[var(--vtx-accentSecondary)]" />
            <span>Gestión Integral de Patios (YMS) y Maniobras</span>
          </h1>
          <p className="text-sm text-[var(--vtx-textMuted)] mt-1">
            Control de Terminales, Bahías de Estacionamiento, Reubicaciones Internas, Estancias y Conciliación de Vales SAT
          </p>
        </div>

        <div className="flex items-center space-x-3">
          <div className="w-64">
            <VortexSelect
              value={selectedTerminalId}
              onChange={(val) => setSelectedTerminalId(Number(val) || 0)}
              options={[
                { value: 0, label: 'Todos los Patios / Terminales' },
                ...terminals.map((t) => ({ value: t.id, label: `${t.terminalCode} - ${t.name}` })),
              ]}
              size="sm"
            />
          </div>

          <VortexButton
            variant="secondary"
            size="sm"
            onClick={() => {
              loadKpis();
              loadData();
            }}
            loading={isLoadingData || isLoadingKpis}
            disabled={isLoadingData || isLoadingKpis}
          >
            <RefreshCw className={`w-4 h-4 mr-1.5 ${isLoadingData ? 'animate-spin' : ''}`} />
            
            {vt('Sincronizar')}
          </VortexButton>
        </div>
      </div>

      {errorMessage && (
        <VortexErrorState
          title={vt('Error en Gestión de Patios')}
          message={errorMessage}
          onRetry={() => {
            loadKpis();
            loadData();
          }}
        />
      )}
      {successMessage && (
        <div className="p-4 rounded-lg bg-[var(--vtx-semanticOkBg)] border border-[var(--vtx-semanticOkBorder)] flex items-center space-x-3 text-[var(--vtx-semanticOkText)] text-sm">
          <CheckCircle className="w-5 h-5 flex-shrink-0" />
          <span>{successMessage}</span>
        </div>
      )}

      <YardManagementSummaryCards kpis={kpis} />

      <YardManagementTabs
        state={state}
        columnHandlers={columnHandlers}
        terminalColumns={terminalColumns}
        bayColumns={bayColumns}
        stayColumns={stayColumns}
        moveColumns={moveColumns}
        voucherColumns={voucherColumns}
      />

      <YardManagementModals state={state} operations={operations} />
    </div>
  );
};
