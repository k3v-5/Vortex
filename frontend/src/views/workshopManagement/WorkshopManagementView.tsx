import React, { useState, useEffect, useMemo, useCallback } from 'react';
import { useAuth } from '../../contexts/AuthContext';
import { PermissionGuard } from '../../components/auth/PermissionGuard';
import {
  Wrench,
  RefreshCw,
  Building,
  CheckCircle,
  AlertTriangle,
} from 'lucide-react';
import { api, getActiveCompanyId, setActiveCompanyId } from '../../api/client';
import {
  VortexBlockShell,
  VortexButton,
  VortexSelect, useVortexI18n,
} from '../../components/vortex';
import {
  WorkshopManagementViewProps,
  WorkshopAppointmentStatus,
} from './workshopManagementTypes';
import { useWorkshopManagementData } from './useWorkshopManagementData';
import { useWorkshopManagementForms } from './useWorkshopManagementForms';
import { useWorkshopManagementOperations } from './useWorkshopManagementOperations';
import {
  getRoutineColumns,
  getTaskColumns,
  getAppointmentColumns,
  getExternalOrderColumns,
} from './workshopManagementColumns';
import { WorkshopManagementSummaryCards } from './WorkshopManagementSummaryCards';
import { WorkshopManagementTabs } from './WorkshopManagementTabs';
import { WorkshopManagementRoutineTaskModals } from './WorkshopManagementRoutineTaskModals';
import { WorkshopManagementAppointmentKioskModals } from './WorkshopManagementAppointmentKioskModals';
import { WorkshopManagementExternalOrderModals } from './WorkshopManagementExternalOrderModals';

export const WorkshopManagementView: React.FC<WorkshopManagementViewProps> = ({
  companyId: initialCompanyId = getActiveCompanyId()
}) => {
  const { t } = useVortexI18n();
  const { user, availableCompanies } = useAuth();
  const [selectedCompanyId, setSelectedCompanyId] = useState<number>(initialCompanyId);
  const [activeTab, setActiveTab] = useState<string>('routines');
  const [message, setMessage] = useState<{ type: 'success' | 'error'; text: string } | null>(null);

  const isPlatformOwner = Boolean(
    user?.isSuperAdmin ||
    user?.roles?.some((r: string) => r === 'SUPER_ADMIN' || r === 'PLATFORM_OWNER' || r === 'GLOBAL_ADMIN')
  );

  const companyOptions = useMemo(() => {
    if (availableCompanies && availableCompanies.length > 0) {
      return availableCompanies.map((c) => ({
        value: c.id,
        label: `${c.id} - ${c.name}`,
      }));
    }
    return [{ value: selectedCompanyId, label: `Empresa ${selectedCompanyId}` }];
  }, [availableCompanies, selectedCompanyId]);

  useEffect(() => {
    if (initialCompanyId && initialCompanyId !== selectedCompanyId) {
      setSelectedCompanyId(initialCompanyId);
    }
  }, [initialCompanyId, selectedCompanyId]);

  useEffect(() => {
    setActiveCompanyId(selectedCompanyId);
  }, [selectedCompanyId]);

  const showNotification = useCallback((type: 'success' | 'error', text: string) => {
    setMessage({ type, text });
    setTimeout(() => setMessage(null), 6000);
  }, []);

  const {
    kpis,
    routines,
    tasks,
    appointments,
    externalOrders,
    activeTimeLogs,
    loading,
    loadAllData,
  } = useWorkshopManagementData(selectedCompanyId, (err) => showNotification('error', err));

  const forms = useWorkshopManagementForms();
  const ops = useWorkshopManagementOperations(selectedCompanyId, forms, loadAllData, showNotification);

  const handleUpdateAppointmentStatus = useCallback(async (id: number, status: WorkshopAppointmentStatus) => {
    try {
      await api.updateWorkshopAppointmentStatus(id, { status });
      showNotification('success', 'Estatus de cita actualizado');
      await loadAllData();
    } catch (err: any) {
      showNotification('error', err.message);
    }
  }, [loadAllData, showNotification]);

  const routineColumns = useMemo(() => getRoutineColumns(), []);
  const taskColumns = useMemo(() => getTaskColumns(), []);
  const appointmentColumns = useMemo(
    () => getAppointmentColumns(handleUpdateAppointmentStatus),
    [handleUpdateAppointmentStatus]
  );
  const externalOrderColumns = useMemo(
    () =>
      getExternalOrderColumns(
        (order) => {
          forms.setSelectedExternalOrder(order);
          forms.setAuthAmount(order.quotedAmount);
          forms.setShowAuthorizeExternalModal(true);
        },
        (order) => {
          forms.setSelectedExternalOrder(order);
          forms.setRecInvoicedAmount(order.authorizedAmount);
          forms.setShowReceiveExternalModal(true);
        }
      ),
    [forms]
  );

  return (
    <PermissionGuard screenKey="Workshop.WorkshopstandardtaskManagement">
      <VortexBlockShell
        blockId="blk-workshopmanagement"
        code="WRK-01"
        title={t('Administración de Taller y Órdenes de Mantenimiento')}
        subtitle={t('Mantenimiento y Taller · Control de Bahías, Mecánicos, Órdenes de Trabajo Preventivas y Correctivas')}
        businessRulesKey="Workshop.WorkshopManagement"
        showBusinessRules={true}
      >
        <div className="p-4 space-y-6">
          <div className="flex flex-col md:flex-row md:items-center justify-between gap-4 bg-[var(--vtx-bgSurface)] p-6 rounded-xl border border-[var(--vtx-borderDefault)] shadow-xs">
            <div>
              <div className="flex items-center gap-2">
                <span className="px-2.5 py-0.5 rounded-full text-xs font-semibold bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]">
                  Mantenimiento Integral de Flota
                </span>
                {loading && <RefreshCw className="w-3.5 h-3.5 animate-spin text-[var(--vtx-semanticCryoText)]" />}
              </div>
              <h1 className="text-2xl font-bold text-[var(--vtx-textPrimary)] mt-1 flex items-center gap-2">
                <Wrench className="w-7 h-7 text-[var(--vtx-semanticCryoText)]" />
                Control de Taller, Rutinas Preventivas y Agencias
              </h1>
              <p className="text-sm text-[var(--vtx-textSecondary)]">
                Odómetros con candado operativo, catálogo de tareas y tiempos estándar, citas programadas, órdenes externas con sellado Control y kiosco táctil de mecánicos.
              </p>
            </div>

            <div className="flex items-center gap-3">
              {isPlatformOwner ? (
                <div className="w-80">
                  <VortexSelect
                    size="sm"
                    value={String(selectedCompanyId)}
                    onChange={(val) => {
                      const id = Number(val);
                      setSelectedCompanyId(id);
                      setActiveCompanyId(id);
                    }}
                    options={companyOptions}
                  />
                </div>
              ) : (
                <div className="flex items-center gap-2 px-3 py-1.5 rounded-xl border text-xs bg-[var(--vtx-bgElevated)] border-[var(--vtx-borderStrong)]">
                  <Building className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />
                  <span className="font-semibold text-[var(--vtx-textPrimary)]">
                    {companyOptions.find((c) => c.value === selectedCompanyId)?.label || `Empresa ${selectedCompanyId}`}
                  </span>
                </div>
              )}
              <VortexButton
                variant="secondary"
                size="sm"
                onClick={loadAllData}
                loading={loading} disabled={loading}
                icon={RefreshCw}
                title={t('Refrescar datos')}
              />
            </div>
          </div>

          {message && (
            <div
              className={`p-4 rounded-lg flex items-center justify-between ${
                message.type === 'success'
                  ? 'bg-[var(--vtx-semanticOkBg)] border border-[var(--vtx-semanticOkBorder)] text-[var(--vtx-semanticOkText)]'
                  : 'bg-[var(--vtx-semanticCritBg)] border border-[var(--vtx-semanticCritBorder)] text-[var(--vtx-semanticCritText)]'
              }`}
            >
              <div className="flex items-center gap-2">
                {message.type === 'success' ? (
                  <CheckCircle className="w-5 h-5 text-[var(--vtx-semanticOkText)]" />
                ) : (
                  <AlertTriangle className="w-5 h-5 text-[var(--vtx-semanticCritText)]" />
                )}
                <span className="text-sm font-medium">{message.text}</span>
              </div>
              <VortexButton
                variant="ghost"
                size="xs"
                onClick={() => setMessage(null)}
              >
                
                {t('Cerrar')}
              </VortexButton>
            </div>
          )}

          <WorkshopManagementSummaryCards
            kpis={kpis}
            appointmentsCount={appointments.length}
            externalOrdersCount={externalOrders.length}
            activeTimeLogsCount={activeTimeLogs.length}
          />

          <WorkshopManagementTabs
            activeTab={activeTab}
            setActiveTab={setActiveTab}
            routines={routines}
            tasks={tasks}
            appointments={appointments}
            externalOrders={externalOrders}
            activeTimeLogs={activeTimeLogs}
            routineColumns={routineColumns}
            taskColumns={taskColumns}
            appointmentColumns={appointmentColumns}
            externalOrderColumns={externalOrderColumns}
            onRefresh={loadAllData}
            onNewRoutine={() => forms.setShowNewRoutineModal(true)}
            onNewTask={() => forms.setShowNewTaskModal(true)}
            onNewAppointment={() => forms.setShowNewAppointmentModal(true)}
            onNewExternalOrder={() => forms.setShowNewExternalOrderModal(true)}
            onStartKiosk={() => forms.setShowStartKioskModal(true)}
            onFinishKiosk={(log) => {
              forms.setSelectedTimeLog(log);
              forms.setShowFinishKioskModal(true);
            }}
          />

          <WorkshopManagementRoutineTaskModals
            forms={forms}
            routines={routines}
            onCreateRoutine={ops.handleCreateRoutine}
            onCreateTask={ops.handleCreateTask}
          />

          <WorkshopManagementAppointmentKioskModals
            forms={forms}
            tasks={tasks}
            onCreateAppointment={ops.handleCreateAppointment}
            onStartKiosk={ops.handleStartKioskTimeLog}
            onFinishKiosk={ops.handleFinishKioskTimeLog}
          />

          <WorkshopManagementExternalOrderModals
            forms={forms}
            onCreateExternalOrder={ops.handleCreateExternalOrder}
            onAuthorizeExternalOrder={ops.handleAuthorizeExternalOrder}
            onReceiveExternalOrder={ops.handleReceiveExternalOrder}
          />
        </div>
      </VortexBlockShell>
    </PermissionGuard>
  );
};
