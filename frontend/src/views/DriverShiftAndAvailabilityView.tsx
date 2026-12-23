import React, { useEffect } from 'react';
import {
  RefreshCw,
  Plus,
  CheckCircle2,
  AlertTriangle,
  X
} from 'lucide-react';
import { getActiveCompanyId } from '../api/client';
import {
  VortexBlockShell,
  VortexButton,
  useVortexI18n,
} from '../components/vortex';
import { useAuth } from '../contexts/AuthContext';
import { useDriverShiftState } from './driverShift/useDriverShiftState';
import { useDriverShiftOperations } from './driverShift/useDriverShiftOperations';
import { DriverShiftSummaryCards } from './driverShift/DriverShiftSummaryCards';
import { DriverShiftTabs } from './driverShift/DriverShiftTabs';
import { DriverShiftRecordModals } from './driverShift/DriverShiftRecordModals';
import { DriverShiftCellModals } from './driverShift/DriverShiftCellModals';

interface DriverShiftAndAvailabilityViewProps {
  companyId?: number;
}

export const DriverShiftAndAvailabilityView: React.FC<DriverShiftAndAvailabilityViewProps> = ({
  companyId = getActiveCompanyId()
}) => {
  const { t } = useVortexI18n();
  const activeCompanyId = companyId || getActiveCompanyId() || 1;
  const { user } = useAuth();

  const state = useDriverShiftState(activeCompanyId);
  const operations = useDriverShiftOperations(activeCompanyId, state, user);

  useEffect(() => {
    operations.loadData();
  }, [activeCompanyId]);

  return (
    <VortexBlockShell
      blockId="blk-drivershiftandavailability"
      code="FLT-04"
      title={t('Turnos y Disponibilidad de Operadores')}
      subtitle={t('Operaciones de Flota · Ciclos de Descanso Horas de Servicio-SCT / Regulación Vial, Células de Despacho y Ausentismo')}
      businessRulesKey="Fleet.DriverShiftAndAvailability"
      showBusinessRules={true}
      headerExtra={
        <div className="flex items-center gap-3">
          <VortexButton
            variant="ghost"
            size="sm"
            icon={RefreshCw}
            onClick={operations.loadData}
            loading={state.loading} disabled={state.loading}
          >
            {state.loading ? 'Actualizando...' : 'Actualizar'}
          </VortexButton>
          <VortexButton
            variant="primary"
            size="sm"
            icon={Plus}
            onClick={() => state.setShowDailyModal(true)}
          >
            Registrar Disponibilidad
          </VortexButton>
        </div>
      }
    >
      <div className="p-6">
        {state.feedbackMsg && (
          <div
            className={`mb-6 p-4 rounded-xl flex items-center justify-between border ${
              state.feedbackMsg.type === 'success'
                ? 'bg-[color:var(--vtx-semanticOkBg)] border-[color:var(--vtx-semanticOkBorder)] text-[color:var(--vtx-semanticOkText)]'
                : 'bg-[color:var(--vtx-semanticCritBg)] border-[color:var(--vtx-semanticCritBorder)] text-[color:var(--vtx-semanticCritText)]'
            }`}
          >
            <div className="flex items-center gap-3">
              {state.feedbackMsg.type === 'success' ? (
                <CheckCircle2 className="w-5 h-5 text-[color:var(--vtx-semanticOkText)]" />
              ) : (
                <AlertTriangle className="w-5 h-5 text-[color:var(--vtx-semanticCritText)]" />
              )}
              <p className="text-sm font-medium">{state.feedbackMsg.text}</p>
            </div>
            <VortexButton
              variant="ghost"
              size="xs"
              icon={X}
              onClick={() => state.setFeedbackMsg(null)}
            >
              
              {t('Cerrar')}
            </VortexButton>
          </div>
        )}

        <DriverShiftSummaryCards kpis={state.kpis} />

        <DriverShiftTabs
          companyId={activeCompanyId}
          state={state}
          onSelectCell={operations.handleSelectCell}
        />

        <DriverShiftRecordModals
          state={state}
          onRegisterDaily={operations.handleRegisterDaily}
          onEvaluateRest={operations.handleEvaluateRest}
          onRegisterAbsence={operations.handleRegisterAbsence}
          onApproveAbsence={operations.handleApproveAbsence}
        />

        <DriverShiftCellModals
          state={state}
          onCreateCell={operations.handleCreateCell}
          onAssignDriver={operations.handleAssignDriver}
          onCreateSchedule={operations.handleCreateSchedule}
        />
      </div>
    </VortexBlockShell>
  );
};
export default DriverShiftAndAvailabilityView;
