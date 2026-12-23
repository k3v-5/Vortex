import React, { useEffect } from 'react';
import {
  Layers,
  Truck,
  RefreshCw,
  Activity,
  FileCheck,
  Plus,
  ArrowRightLeft,
  Wrench,
  AlertTriangle,
  CheckCircle2,
} from 'lucide-react';
import { getActiveCompanyId } from '../api/client';
import { useVortexI18n, VortexBlockShell, VortexButton, VortexTabs } from '../components/vortex';
import {
  useTireManagementState,
  useTireManagementOperations,
  TireManagementSummaryCards,
  TireManagementTabs,
  TireManagementModals,
  TireTabType,
} from './tireManagement';

export interface TireManagementViewProps {
  companyId?: number;
}

export const TireManagementView: React.FC<TireManagementViewProps> = ({ companyId = getActiveCompanyId() }) => {
  const { t } = useVortexI18n();
  const state = useTireManagementState();
  const operations = useTireManagementOperations(state);

  useEffect(() => {
    operations.loadAllData();
  }, [state.statusFilter, state.axleFilter, companyId]);

  return (
    <VortexBlockShell
      blockId="blk-tiremanagement"
      code="MNT-10"
      title={t('tireManagement.title', 'Control Integral y Mantenimiento de Neumáticos')}
      subtitle={t('tireManagement.subtitle', 'Trazabilidad de CPK · Balance de Cascos Precurados, Semáforo de Desgaste en Patio y Telemetría TPMS')}
      businessRulesKey="Maintenance.TireManagement"
      showBusinessRules={true}
      headerExtra={
        <div className="flex flex-wrap items-center gap-2">
          <VortexButton
            variant="secondary"
            size="sm"
            icon={RefreshCw}
            onClick={operations.loadAllData}
            loading={state.loading} disabled={state.loading}
          >
            
            {t('Actualizar')}
          </VortexButton>
          <VortexButton
            variant="primary"
            size="sm"
            icon={Plus}
            onClick={() => state.setShowCreateTireModal(true)}
          >
            Nueva Llanta
          </VortexButton>
          <VortexButton
            variant="secondary"
            size="sm"
            icon={ArrowRightLeft}
            onClick={() => state.setActiveTab('mounting')}
          >
            Montar en Eje
          </VortexButton>
          <VortexButton
            variant="secondary"
            size="sm"
            icon={Wrench}
            onClick={() => state.setShowInspectionModal(true)}
          >
            Inspeccionar Patio
          </VortexButton>
          <VortexButton
            variant="secondary"
            size="sm"
            icon={RefreshCw}
            onClick={() => state.setShowCreateRetreadModal(true)}
          >
            Orden Renovado
          </VortexButton>
        </div>
      }
    >
      <div className="p-4 space-y-6">
        {state.errorMsg && (
          <div className="p-4 bg-[var(--vtx-semanticCritBg)] border-l-4 border-[var(--vtx-semanticCritBorder)] rounded-md flex items-center justify-between text-[var(--vtx-semanticCritText)]">
            <div className="flex items-center gap-2">
              <AlertTriangle className="w-5 h-5 flex-shrink-0" />
              <span className="text-sm font-medium">{state.errorMsg}</span>
            </div>
            <VortexButton variant="ghost" size="xs" onClick={() => state.setErrorMsg(null)} className="text-[var(--vtx-semanticCritText)] opacity-80 hover:opacity-100 text-sm font-bold">×</VortexButton>
          </div>
        )}

        {state.successMsg && (
          <div className="p-4 bg-[var(--vtx-semanticOkBg)] border-l-4 border-[var(--vtx-semanticOkBorder)] rounded-md flex items-center justify-between text-[var(--vtx-semanticOkText)]">
            <div className="flex items-center gap-2">
              <CheckCircle2 className="w-5 h-5 flex-shrink-0" />
              <span className="text-sm font-medium">{state.successMsg}</span>
            </div>
            <VortexButton variant="ghost" size="xs" onClick={() => state.setSuccessMsg(null)} className="text-[var(--vtx-semanticOkText)] opacity-80 hover:opacity-100 text-sm font-bold">×</VortexButton>
          </div>
        )}

        <TireManagementSummaryCards summary={state.summary} />

        <VortexTabs
          activeTab={state.activeTab}
          onChange={(tabId) => state.setActiveTab(tabId as TireTabType)}
          tabs={[
            { id: 'inventory', label: 'Semáforo de Desgaste & Inventario', icon: Layers },
            { id: 'mounting', label: 'Montaje & Asignación a Ejes', icon: Truck },
            { id: 'inspections', label: 'Inspecciones de Patio', icon: FileCheck },
            {
              id: 'tpms',
              label: 'Sensores TPMS en Vivo',
              icon: Activity,
              badge: state.summary && state.summary.activeTpmsAlertsCount > 0 ? state.summary.activeTpmsAlertsCount : undefined,
            },
            { id: 'retread', label: 'Ciclo de Renovado & Cascos', icon: RefreshCw },
          ]}
        />

        <TireManagementTabs
          state={state}
          operations={operations}
        />

        <TireManagementModals
          state={state}
          operations={operations}
        />
      </div>
    </VortexBlockShell>
  );
};
export default TireManagementView;
