import React from 'react';
import {
  CreateWorkshopAppointmentDto,
  CreateWorkshopNoticeOfFaultDto,
} from '../../types/modular-engine';
import {
  VortexButton,
  VortexValidatedInput,
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexCheckbox,
 useVortexI18n, } from '../../components/vortex';
import { LookupPicker } from '../../components/modular/LookupPicker';
import type { LookupItem } from '../../types/modular-engine';

interface FleetPreventiveAppointmentModalsProps {
  activeCompanyId: number;
  actionLoading: boolean;
  modalError?: string | null;
  onClearError?: () => void;
  showAppointmentModal: boolean;
  setShowAppointmentModal: (show: boolean) => void;
  appointmentForm: CreateWorkshopAppointmentDto;
  setAppointmentForm: React.Dispatch<React.SetStateAction<CreateWorkshopAppointmentDto>>;
  handleScheduleAppointment: (e: React.FormEvent) => void;

  showFaultModal: boolean;
  setShowFaultModal: (show: boolean) => void;
  faultForm: CreateWorkshopNoticeOfFaultDto;
  setFaultForm: React.Dispatch<React.SetStateAction<CreateWorkshopNoticeOfFaultDto>>;
  handleCreateFaultNotice: (e: React.FormEvent) => void;
}

export const FleetPreventiveAppointmentModals: React.FC<FleetPreventiveAppointmentModalsProps> = ({
  activeCompanyId,
  actionLoading,
  modalError,
  onClearError,
  showAppointmentModal,
  setShowAppointmentModal,
  appointmentForm,
  setAppointmentForm,
  handleScheduleAppointment,
  showFaultModal,
  setShowFaultModal,
  faultForm,
  setFaultForm,
  handleCreateFaultNotice,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      <VortexModal
        isOpen={showAppointmentModal}
        onClose={() => setShowAppointmentModal(false)}
        title={`Programar Cita de Taller: ${appointmentForm.economicNumber}`}
        errorMessage={modalError}
        onClearError={onClearError}
      >
        <form onSubmit={handleScheduleAppointment} className="space-y-4">
          <VortexValidatedInput
            label="Taller / Instalación"
            value={appointmentForm.workshopFacilityName}
            onChange={(val) => setAppointmentForm(prev => ({ ...prev, workshopFacilityName: val }))}
            ruleType="REQUIRED"
          />
          <div className="grid grid-cols-2 gap-4">
            <VortexValidatedInput
              label="Bahía / Fosa Asignada"
              value={appointmentForm.assignedBaySlot}
              onChange={(val) => setAppointmentForm(prev => ({ ...prev, assignedBaySlot: val }))}
              ruleType="REQUIRED"
            />
            <VortexValidatedInput
              label="Mecánico Líder"
              value={appointmentForm.assignedLeadMechanic}
              onChange={(val) => setAppointmentForm(prev => ({ ...prev, assignedLeadMechanic: val }))}
              ruleType="REQUIRED"
            />
          </div>
          <div className="grid grid-cols-2 gap-4">
            <div>
              <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">Fecha / Hora Inicio</label>
              <VortexInput
                type="datetime-local"
                value={appointmentForm.scheduledStartUtc}
                onChange={(val) => setAppointmentForm(prev => ({ ...prev, scheduledStartUtc: val }))}
              />
            </div>
            <div>
              <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">Fecha / Hora Estimada Término</label>
              <VortexInput
                type="datetime-local"
                value={appointmentForm.scheduledEndUtc}
                onChange={(val) => setAppointmentForm(prev => ({ ...prev, scheduledEndUtc: val }))}
              />
            </div>
          </div>
          <VortexValidatedInput
            label={t('Observaciones')}
            value={appointmentForm.remarks || ''}
            onChange={(val) => setAppointmentForm(prev => ({ ...prev, remarks: val }))}
            placeholder={t('Instrucciones previas para el taller...')}
          />
          <div className="flex justify-end gap-2 pt-4">
            <VortexButton variant="secondary" type="button" onClick={() => setShowAppointmentModal(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit" loading={actionLoading} disabled={actionLoading}>
              {actionLoading ? 'Programando...' : 'Confirmar Cita'}
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={showFaultModal}
        onClose={() => setShowFaultModal(false)}
        title="Reportar Aviso Previo de Falla en Ruta"
        errorMessage={modalError}
        onClearError={onClearError}
      >
        <form onSubmit={handleCreateFaultNotice} className="space-y-4">
          <div className="grid grid-cols-2 gap-4">
            <LookupPicker
              lookupKey="unidades-tracto"
              label={t('Económico de Unidad')}
              companyId={activeCompanyId}
              value={faultForm.economicNumber}
              placeholder={t('Seleccionar unidad...')}
              onSelect={(item: LookupItem | null) =>
                setFaultForm(prev => ({ ...prev, economicNumber: item ? (item.code || item.description || item.id) : '' }))
              }
            />
            <LookupPicker
              lookupKey="operadores"
              label="Operador / Reportante"
              companyId={activeCompanyId}
              value={faultForm.operatorName}
              placeholder={t('Seleccionar operador...')}
              onSelect={(item: LookupItem | null) =>
                setFaultForm(prev => ({ ...prev, operatorName: item ? (item.description || item.code || item.id) : '' }))
              }
            />
          </div>
          <div className="grid grid-cols-2 gap-4">
            <div>
              <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">{t('Severidad')}</label>
              <VortexSelect
                value={faultForm.severity}
                onChange={(val) => setFaultForm(prev => ({ ...prev, severity: val }))}
              >
                <option value="Baja">Baja (Rendimiento / Confort)</option>
                <option value="Media">Media (Advertencia preventiva)</option>
                <option value="Alta">Alta (Riesgo mecánico inminente)</option>
                <option value="Crítica">Crítica (Detener unidad)</option>
              </VortexSelect>
            </div>
            <VortexValidatedInput
              label="Código DTC / Falla J1939"
              value={faultForm.diagnosticTroubleCodes}
              onChange={(val) => setFaultForm(prev => ({ ...prev, diagnosticTroubleCodes: val }))}
              placeholder="SPN 520202 FMI 3"
            />
          </div>
          <VortexValidatedInput
            label="Ubicación Satelital / Referencia"
            value={faultForm.reportedLocationDesc}
            onChange={(val) => setFaultForm(prev => ({ ...prev, reportedLocationDesc: val }))}
            placeholder={t('Carretera 57 km 140 dirección San Luis Potosí')}
            ruleType="REQUIRED"
          />
          <div className="grid grid-cols-2 gap-4">
            <VortexValidatedInput
              label={t('Latitud GPS')}
              value={faultForm.latitude.toString()}
              onChange={(val) => setFaultForm(prev => ({ ...prev, latitude: parseFloat(val) || 0 }))}
              ruleType="DECIMAL"
            />
            <VortexValidatedInput
              label={t('Longitud GPS')}
              value={faultForm.longitude.toString()}
              onChange={(val) => setFaultForm(prev => ({ ...prev, longitude: parseFloat(val) || 0 }))}
              ruleType="DECIMAL"
            />
          </div>
          <VortexValidatedInput
            label="Comentarios del Operador"
            value={faultForm.operatorComments}
            onChange={(val) => setFaultForm(prev => ({ ...prev, operatorComments: val }))}
            placeholder={t('Descripción detallada de la anomalía escuchada o sentida...')}
            ruleType="REQUIRED"
          />
          <div className="flex items-center gap-2 pt-2">
            <VortexCheckbox
              id="requiresRescue"
              checked={faultForm.requiresRoadRescue}
              onChange={(chk) => setFaultForm(prev => ({ ...prev, requiresRoadRescue: chk }))}
              label="Requiere Rescate Mecánico Carretero / Grúa"
            />
          </div>
          <div className="flex justify-end gap-2 pt-4">
            <VortexButton variant="secondary" type="button" onClick={() => setShowFaultModal(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit" loading={actionLoading} disabled={actionLoading}>
              {actionLoading ? 'Transmitiendo...' : 'Transmitir Aviso'}
            </VortexButton>
          </div>
        </form>
      </VortexModal>
    </>
  );
};
