import React from 'react';
import { Calendar, Play, Square } from 'lucide-react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexTextarea, useVortexI18n,
} from '../../components/vortex';
import {
  MaintenanceType,
  WorkshopTaskStatus,
  WorkshopStandardTaskDto,
  SERVICE_TYPE_OPTIONS,
  FINISH_STATUS_OPTIONS,
} from './workshopManagementTypes';
import { useWorkshopManagementForms } from './useWorkshopManagementForms';

interface AppointmentKioskModalsProps {
  forms: ReturnType<typeof useWorkshopManagementForms>;
  tasks: WorkshopStandardTaskDto[];
  onCreateAppointment: (e: React.FormEvent) => Promise<void>;
  onStartKiosk: (e: React.FormEvent) => Promise<void>;
  onFinishKiosk: (e: React.FormEvent) => Promise<void>;
}

export const WorkshopManagementAppointmentKioskModals: React.FC<AppointmentKioskModalsProps> = ({
  forms,
  tasks,
  onCreateAppointment,
  onStartKiosk,
  onFinishKiosk,
}) => {
  const { t: vt } = useVortexI18n();
  const kioskTaskOptions = tasks.length === 0
    ? [{ value: '1', label: 'TSK-FRENOS-01 - Calibración Balatas (60 min)' }]
    : tasks.map((t) => ({
        value: String(t.id),
        label: `${t.taskCode} - ${t.taskName} (${t.standardMinutes} min)`,
      }));

  return (
    <>
      {forms.showNewAppointmentModal && (
        <VortexModal
          isOpen={true}
          onClose={() => forms.setShowNewAppointmentModal(false)}
          title={
            <span className="flex items-center gap-2">
              <Calendar className="w-5 h-5 text-[var(--vtx-semanticCryoText)]" />
              Programar Cita en Taller
            </span>
          }
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={onCreateAppointment} className="space-y-3 text-xs">
            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="font-semibold text-[var(--vtx-textSecondary)]">{vt('No. Económico Unidad')}</label>
                <VortexInput
                  required
                  value={forms.appEconomicNumber}
                  onChange={forms.setAppEconomicNumber}
                />
              </div>
              <div>
                <label className="font-semibold text-[var(--vtx-textSecondary)]">Tipo de Vehículo</label>
                <VortexSelect
                  value={forms.appVehicleType}
                  onChange={forms.setAppVehicleType}
                  options={[
                    { value: 'Tractocamion', label: 'Tractocamión' },
                    { value: 'Remolque', label: 'Remolque' },
                    { value: 'Chasis', label: 'Chasis' },
                  ]}
                />
              </div>
            </div>

            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="font-semibold text-[var(--vtx-textSecondary)]">Bahía Asignada</label>
                <VortexInput
                  required
                  value={forms.appBay}
                  onChange={forms.setAppBay}
                />
              </div>
              <div>
                <label className="font-semibold text-[var(--vtx-textSecondary)]">Tipo de Servicio</label>
                <VortexSelect
                  value={String(forms.appServiceType)}
                  onChange={(val) => forms.setAppServiceType(Number(val) as MaintenanceType)}
                  options={SERVICE_TYPE_OPTIONS}
                />
              </div>
            </div>

            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="font-semibold text-[var(--vtx-textSecondary)]">Taller / Instalación</label>
                <VortexInput
                  required
                  value={forms.appFacilityName}
                  onChange={forms.setAppFacilityName}
                />
              </div>
              <div>
                <label className="font-semibold text-[var(--vtx-textSecondary)]">Fecha y Hora Programada</label>
                <VortexInput
                  type="datetime-local"
                  required
                  value={forms.appScheduledDate}
                  onChange={forms.setAppScheduledDate}
                />
              </div>
            </div>

            <div>
              <label className="font-semibold text-[var(--vtx-textSecondary)]">Operador Contacto</label>
              <VortexInput
                value={forms.appOperator}
                onChange={forms.setAppOperator}
              />
            </div>

            <div>
              <label className="font-semibold text-[var(--vtx-textSecondary)]">Motivo de la Visita</label>
              <VortexInput
                required
                value={forms.appReason}
                onChange={forms.setAppReason}
              />
            </div>

            <div>
              <label className="font-semibold text-[var(--vtx-textSecondary)]">Observaciones Adicionales</label>
              <VortexTextarea
                rows={2}
                value={forms.appNotes}
                onChange={forms.setAppNotes}
              />
            </div>

            <div className="flex justify-end gap-2 pt-4 border-t">
              <VortexButton
                variant="secondary"
                onClick={() => forms.setShowNewAppointmentModal(false)}
              >
                
                {vt('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
              >
                Programar Cita
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {forms.showStartKioskModal && (
        <VortexModal
          isOpen={true}
          onClose={() => forms.setShowStartKioskModal(false)}
          title={
            <span className="flex items-center gap-2">
              <Play className="w-5 h-5 text-[var(--vtx-semanticOkText)]" />
              Kiosco: Registro de Inicio de Tarea
            </span>
          }
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={onStartKiosk} className="space-y-3 text-xs">
            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="font-semibold text-[var(--vtx-textSecondary)]">Folio Orden Mtto</label>
                <VortexInput
                  required
                  value={forms.kioskWorkOrderFolio}
                  onChange={forms.setKioskWorkOrderFolio}
                />
              </div>
              <div>
                <label className="font-semibold text-[var(--vtx-textSecondary)]">Tarea Asignada</label>
                <VortexSelect
                  value={String(forms.kioskTaskId)}
                  onChange={(val) => forms.setKioskTaskId(Number(val))}
                  options={kioskTaskOptions}
                />
              </div>
            </div>

            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="font-semibold text-[var(--vtx-textSecondary)]">No. Empleado Mecánico</label>
                <VortexInput
                  required
                  value={forms.kioskMechanicNum}
                  onChange={forms.setKioskMechanicNum}
                />
              </div>
              <div>
                <label className="font-semibold text-[var(--vtx-textSecondary)]">Nombre del Mecánico Titular</label>
                <VortexInput
                  required
                  value={forms.kioskMechanicName}
                  onChange={forms.setKioskMechanicName}
                />
              </div>
            </div>

            <div>
              <label className="font-semibold text-[var(--vtx-textSecondary)]">Ayudante / Técnico Secundario (Opcional)</label>
              <VortexInput
                value={forms.kioskAssistant}
                onChange={forms.setKioskAssistant}
              />
            </div>

            <div>
              <label className="font-semibold text-[var(--vtx-textSecondary)]">Notas Iniciales de Diagnóstico</label>
              <VortexTextarea
                rows={2}
                value={forms.kioskDiagNotes}
                onChange={forms.setKioskDiagNotes}
              />
            </div>

            <div className="flex justify-end gap-2 pt-4 border-t">
              <VortexButton
                variant="secondary"
                onClick={() => forms.setShowStartKioskModal(false)}
              >
                
                {vt('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="success"
                type="submit"
                icon={Play}
              >
                Iniciar Conteo
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {forms.showFinishKioskModal && forms.selectedTimeLog && (
        <VortexModal
          isOpen={true}
          onClose={() => forms.setShowFinishKioskModal(false)}
          title={
            <span className="flex items-center gap-2">
              <Square className="w-5 h-5 text-[var(--vtx-semanticCritText)]" />
              Kiosco: Finalizar Tarea y Marcar Salida
            </span>
          }
          maxWidthClass="max-w-lg"
        >
          <p className="text-xs text-[var(--vtx-textSecondary)] mb-3">
            Mecánico: <span className="font-bold">{forms.selectedTimeLog.mechanicName}</span> | Tarea:{' '}
            <span className="font-bold">{forms.selectedTimeLog.taskName}</span>
          </p>

          <form onSubmit={onFinishKiosk} className="space-y-3 text-xs">
            <div>
              <label className="font-semibold text-[var(--vtx-textSecondary)]">Estatus de Conclusión</label>
              <VortexSelect
                value={String(forms.kioskFinishStatus)}
                onChange={(val) => forms.setKioskFinishStatus(Number(val) as WorkshopTaskStatus)}
                options={FINISH_STATUS_OPTIONS}
              />
            </div>

            <div>
              <label className="font-semibold text-[var(--vtx-textSecondary)]">Notas de Entrega / Calibración</label>
              <VortexTextarea
                rows={3}
                required
                value={forms.kioskFinishNotes}
                onChange={forms.setKioskFinishNotes}
              />
            </div>

            <div className="flex justify-end gap-2 pt-4 border-t">
              <VortexButton
                variant="secondary"
                onClick={() => forms.setShowFinishKioskModal(false)}
              >
                
                {vt('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="danger"
                type="submit"
              >
                Concluir Tarea
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
