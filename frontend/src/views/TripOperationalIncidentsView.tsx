import React, { useMemo } from 'react';
import {
  AlertTriangle,
  RefreshCw,
  Plus,
  AlertCircle,
  CheckCircle2,
  X,
} from 'lucide-react';
import {
  VortexButton,
  VortexBlockShell,
  VortexTabs,
  VortexDataTable,
  VortexInput,
  VortexSelect, useVortexI18n,
} from '../components/vortex';
import { getActiveCompanyId } from '../api/client';
import { useTripIncidentsState } from './tripIncidents/useTripIncidentsState';
import {
  createIncidentsColumns,
  createNotificationsColumns,
  createSlasColumns,
  createTypesColumns,
} from './tripIncidents/tripIncidentsColumns';
import { TripIncidentsSummaryCards } from './tripIncidents/TripIncidentsSummaryCards';
import { TripIncidentsModals } from './tripIncidents/TripIncidentsModals';
import { TripNotificationsAndSlaModals } from './tripIncidents/TripNotificationsAndSlaModals';

export interface TripOperationalIncidentsViewProps {
  companyId?: number;
}

export const TripOperationalIncidentsView: React.FC<TripOperationalIncidentsViewProps> = ({
  companyId: initialCompanyId = getActiveCompanyId(),
}) => {
  const { t } = useVortexI18n();
  const state = useTripIncidentsState(initialCompanyId);

  const incidentsColumns = useMemo(
    () =>
      createIncidentsColumns({
        onOpenStatusModal: (item) => {
          state.setSelectedIncident(item);
          state.setStatusForm({
            incidentId: item.id,
            newStatus: item.status as any,
            notes: '',
          });
          state.setShowStatusModal(true);
        },
        onOpenResolveModal: (item) => {
          state.setSelectedIncident(item);
          state.setResolveForm({
            incidentId: item.id,
            resolutionSummary: '',
            rootCauseCategory: 'EQUIPO_VEHICULAR',
          });
          state.setShowResolveModal(true);
        },
        onOpenNotifModal: (item) => {
          state.setNotifForm({
            incidentId: item.id,
            incidentFolio: item.incidentFolio,
            customerId: item.customerId,
            customerName: item.customerName,
            customerContactName: '',
            customerContactEmail: '',
            notificationMethod: 'CORREO_AUTOMATICO',
            originalDeliveryEtaUtc: new Date().toISOString(),
            rescheduledDeliveryEtaUtc: new Date(Date.now() + 7200000).toISOString(),
            delayImpactMinutes: item.estimatedDelayMinutes || 60,
            justificationReason: `Incidencia en ruta ${item.incidentFolio}: ${item.description}`,
          });
          state.setShowNotifModal(true);
        },
        onCalculatePenalty: (item) => state.operations.handleCalculatePenalty(item),
      }),
    [state]
  );

  const notificationsColumns = useMemo(
    () =>
      createNotificationsColumns({
        onOpenAckModal: (n) => {
          state.setSelectedNotification(n);
          state.setAckForm({
            notificationId: n.id,
            acknowledgmentStatus: 'EXCEPCION_ACEPTADA_SIN_PENALIZACION',
            acknowledgedByContact: n.customerContactName || 'Contacto Cliente',
            notes: '',
          });
          state.setShowAckModal(true);
        },
      }),
    [state]
  );

  const slasColumns = useMemo(() => createSlasColumns(), []);
  const typesColumns = useMemo(() => createTypesColumns(), []);

  return (
    <VortexBlockShell
      blockId="blk-tripoperationalincidents"
      code="FLT-29"
      title={t('Gestión de Incidencias Operativas en Ruta & Acuerdos SLA')}
      subtitle="Operaciones de Flota · Matriz de Severidad, Notificaciones a Clientes y Mitigación de Penalizaciones"
      businessRulesKey="Fleet.TripOperationalIncidents"
      showBusinessRules={true}
    >
      <div className="p-4 space-y-6">
        <div className="flex flex-col md:flex-row md:items-center md:justify-between gap-4">
          <div>
            <h1 className="text-2xl font-bold text-[var(--vtx-textPrimary)] flex items-center gap-2">
              <AlertTriangle className="h-7 w-7 text-[var(--vtx-semanticWarnText)]" />
              
              {t('Gestión de Incidencias Operativas en Ruta & Acuerdos SLA')}
            </h1>
            <p className="text-sm text-[var(--vtx-textMuted)] mt-0.5">
              Control de contingencias, minutas de notificación formal a clientes y acuerdos SLA con tolerancia de gracia.
            </p>
          </div>

          <div className="flex items-center gap-3">
            <VortexButton
              onClick={state.loadData}
              loading={state.loading} disabled={state.loading}
              icon={RefreshCw}
              variant="secondary"
              title="Recargar datos"
            >
              
              {t('Actualizar')}
            </VortexButton>
          </div>
        </div>

        <TripIncidentsSummaryCards summary={state.summary} />

        {state.error && (
          <div className="p-4 bg-[var(--vtx-semanticCritBg)] border border-[var(--vtx-semanticCritBorder)] rounded-lg flex items-start justify-between shadow-sm">
            <div className="flex items-start gap-3">
              <AlertCircle className="h-5 w-5 text-[var(--vtx-semanticCritText)] mt-0.5 shrink-0" />
              <p className="text-sm text-[var(--vtx-semanticCritText)] font-medium">{state.error}</p>
            </div>
            <VortexButton size="xs" variant="ghost" onClick={() => state.setError(null)} icon={X} />
          </div>
        )}

        {state.successMessage && (
          <div className="p-4 bg-[var(--vtx-semanticOkBg)] border border-[var(--vtx-semanticOkBorder)] rounded-lg flex items-start justify-between shadow-sm">
            <div className="flex items-start gap-3">
              <CheckCircle2 className="h-5 w-5 text-[var(--vtx-semanticOkText)] mt-0.5 shrink-0" />
              <p className="text-sm text-[var(--vtx-semanticOkText)] font-medium">{state.successMessage}</p>
            </div>
            <VortexButton size="xs" variant="ghost" onClick={() => state.setSuccessMessage(null)} icon={X} />
          </div>
        )}

        <VortexTabs
          tabs={[
            { id: 'incidents', label: `Incidencias Activas (${state.filteredIncidents.length})` },
            { id: 'notifications', label: `Minutas Cliente (${state.filteredNotifications.length})` },
            { id: 'slas', label: `Acuerdos SLA (${state.filteredSlas.length})` },
            { id: 'types', label: `Catálogo de Tipos (${state.filteredTypes.length})` },
          ]}
          activeTab={state.activeTab}
          onChange={(tabId) => state.setActiveTab(tabId as any)}
        />

        {state.activeTab === 'incidents' && (
          <div className="space-y-4">
            <div className="flex flex-col md:flex-row md:items-center justify-between gap-4">
              <div className="flex items-center gap-3 flex-wrap">
                <div className="w-64">
                  <VortexInput
                    placeholder={t('Filtrar por folio, unidad, operador o cliente...')}
                    value={state.incidentFilter}
                    onChange={(val) => state.setIncidentFilter(val)}
                  />
                </div>
                <div className="w-44">
                  <VortexSelect
                    value={state.statusFilter}
                    onChange={(val) => state.setStatusFilter(val)}
                    options={[
                      { value: '', label: 'Todos los Estatus' },
                      { value: 'ABIERTA', label: 'Abierta' },
                      { value: 'EN_INVESTIGACION', label: 'En Investigación' },
                      { value: 'DICTAMINADA', label: 'Dictaminada' },
                      { value: 'CONCILIADA_CLIENTE', label: 'Conciliada Cliente' },
                      { value: 'RESUELTA', label: 'Resuelta' },
                      { value: 'CANCELADA', label: 'Cancelada' },
                    ]}
                  />
                </div>
                <div className="w-40">
                  <VortexSelect
                    value={state.severityFilter}
                    onChange={(val) => state.setSeverityFilter(val)}
                    options={[
                      { value: '', label: 'Todas las Severidades' },
                      { value: 'BAJA', label: 'Baja' },
                      { value: 'MEDIA', label: 'Media' },
                      { value: 'ALTA', label: 'Alta' },
                      { value: 'CRITICA', label: 'Crítica' },
                    ]}
                  />
                </div>
              </div>

              <VortexButton
                variant="primary"
                icon={Plus}
                onClick={() => state.setShowCreateIncidentModal(true)}
              >
                Nueva Incidencia
              </VortexButton>
            </div>

            <VortexDataTable
              data={state.filteredIncidents}
              columns={incidentsColumns}
              emptyMessage="No se encontraron incidencias operativas registradas."
            />
          </div>
        )}

        {state.activeTab === 'notifications' && (
          <div className="space-y-4">
            <div className="flex flex-col md:flex-row md:items-center justify-between gap-4">
              <div className="w-72">
                <VortexInput
                  placeholder={t('Filtrar por minuta, folio o cliente...')}
                  value={state.notifFilter}
                  onChange={(val) => state.setNotifFilter(val)}
                />
              </div>

              <VortexButton
                variant="primary"
                icon={Plus}
                onClick={() => state.setShowNotifModal(true)}
              >
                Emitir Minuta de Notificación
              </VortexButton>
            </div>

            <VortexDataTable
              data={state.filteredNotifications}
              columns={notificationsColumns}
              emptyMessage="No hay notificaciones emitidas a clientes registradas."
            />
          </div>
        )}

        {state.activeTab === 'slas' && (
          <div className="space-y-4">
            <div className="flex flex-col md:flex-row md:items-center justify-between gap-4">
              <div className="w-72">
                <VortexInput
                  placeholder={t('Buscar acuerdo SLA por cliente o folio...')}
                  value={state.slaFilter}
                  onChange={(val) => state.setSlaFilter(val)}
                />
              </div>

              <VortexButton
                variant="primary"
                icon={Plus}
                onClick={() => state.setShowSlaModal(true)}
              >
                Nuevo Acuerdo SLA
              </VortexButton>
            </div>

            <VortexDataTable
              data={state.filteredSlas}
              columns={slasColumns}
              emptyMessage="No hay acuerdos SLA registrados para esta empresa."
            />
          </div>
        )}

        {state.activeTab === 'types' && (
          <div className="space-y-4">
            <div className="flex flex-col md:flex-row md:items-center justify-between gap-4">
              <div className="w-72">
                <VortexInput
                  placeholder={t('Buscar tipo de incidencia por clave o descripción...')}
                  value={state.typeFilter}
                  onChange={(val) => state.setTypeFilter(val)}
                />
              </div>

              <VortexButton
                variant="primary"
                icon={Plus}
                onClick={() => state.setShowTypeModal(true)}
              >
                Nuevo Tipo de Incidencia
              </VortexButton>
            </div>

            <VortexDataTable
              data={state.filteredTypes}
              columns={typesColumns}
              emptyMessage="No hay tipos de incidencia registrados."
            />
          </div>
        )}

        <TripIncidentsModals
          showCreateIncidentModal={state.showCreateIncidentModal}
          setShowCreateIncidentModal={state.setShowCreateIncidentModal}
          incidentForm={state.incidentForm}
          setIncidentForm={state.setIncidentForm}
          handleCreateIncident={state.operations.handleCreateIncident}
          showStatusModal={state.showStatusModal}
          setShowStatusModal={state.setShowStatusModal}
          selectedIncident={state.selectedIncident}
          statusForm={state.statusForm}
          setStatusForm={state.setStatusForm}
          handleUpdateStatus={state.operations.handleUpdateStatus}
          showResolveModal={state.showResolveModal}
          setShowResolveModal={state.setShowResolveModal}
          resolveForm={state.resolveForm}
          setResolveForm={state.setResolveForm}
          handleResolveIncident={state.operations.handleResolveIncident}
        />

        <TripNotificationsAndSlaModals
          showNotifModal={state.showNotifModal}
          setShowNotifModal={state.setShowNotifModal}
          notifForm={state.notifForm}
          setNotifForm={state.setNotifForm}
          handleSendNotification={state.operations.handleSendNotification}
          showAckModal={state.showAckModal}
          setShowAckModal={state.setShowAckModal}
          selectedNotification={state.selectedNotification}
          ackForm={state.ackForm}
          setAckForm={state.setAckForm}
          handleAcknowledgeNotification={state.operations.handleAcknowledgeNotification}
          showSlaModal={state.showSlaModal}
          setShowSlaModal={state.setShowSlaModal}
          slaForm={state.slaForm}
          setSlaForm={state.setSlaForm}
          handleCreateSla={state.operations.handleCreateSla}
          showTypeModal={state.showTypeModal}
          setShowTypeModal={state.setShowTypeModal}
          typeForm={state.typeForm}
          setTypeForm={state.setTypeForm}
          handleCreateType={state.operations.handleCreateType}
        />
      </div>
    </VortexBlockShell>
  );
};
