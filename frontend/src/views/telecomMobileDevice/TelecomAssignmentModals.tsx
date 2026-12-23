import React from 'react';
import {
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexCheckbox,
  VortexTextarea,
  VortexButton,
 useVortexI18n, } from '../../components/vortex';
import type {
  AssignTelecomTerminalPayload,
  ReturnTelecomTerminalPayload,
  ConfigureTelecomMobileAppAccessPayload,
  TelecomAssignmentDto,
  TelecomMobileDeviceDto,
  TelecomSimCardDto,
} from './types';

interface TelecomAssignmentModalsProps {
  showAssignModal: boolean;
  setShowAssignModal: (show: boolean) => void;
  assignForm: AssignTelecomTerminalPayload;
  setAssignForm: React.Dispatch<React.SetStateAction<AssignTelecomTerminalPayload>>;
  handleAssignTerminal: (e: React.FormEvent) => Promise<void>;
  devices: TelecomMobileDeviceDto[];
  sims: TelecomSimCardDto[];

  showReturnModal: boolean;
  setShowReturnModal: (show: boolean) => void;
  returnForm: ReturnTelecomTerminalPayload;
  setReturnForm: React.Dispatch<React.SetStateAction<ReturnTelecomTerminalPayload>>;
  handleReturnTerminal: (e: React.FormEvent) => Promise<void>;
  selectedAssignment: TelecomAssignmentDto | null;

  showAppAccessModal: boolean;
  setShowAppAccessModal: (show: boolean) => void;
  appAccessForm: ConfigureTelecomMobileAppAccessPayload;
  setAppAccessForm: React.Dispatch<React.SetStateAction<ConfigureTelecomMobileAppAccessPayload>>;
  handleSaveAppAccess: (e: React.FormEvent) => Promise<void>;
}

export const TelecomAssignmentModals: React.FC<TelecomAssignmentModalsProps> = ({
  showAssignModal,
  setShowAssignModal,
  assignForm,
  setAssignForm,
  handleAssignTerminal,
  devices,
  sims,
  showReturnModal,
  setShowReturnModal,
  returnForm,
  setReturnForm,
  handleReturnTerminal,
  selectedAssignment,
  showAppAccessModal,
  setShowAppAccessModal,
  appAccessForm,
  setAppAccessForm,
  handleSaveAppAccess,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      <VortexModal
        isOpen={showAssignModal}
        onClose={() => setShowAssignModal(false)}
        title={t('Asignación de Terminal Móvil a Operador')}
      >
        <form onSubmit={handleAssignTerminal} className="space-y-4">
          <div className="grid grid-cols-1 sm:grid-cols-2 gap-3">
            <VortexInput
              label="Nombre del Operador / Trabajador"
              required
              value={assignForm.workerFullName}
              onChange={(val) => setAssignForm({ ...assignForm, workerFullName: val })}
              placeholder="Ej. Roberto Sánchez García"
            />
            <VortexInput
              label="Puesto / Rol"
              value={assignForm.workerJobTitle}
              onChange={(val) => setAssignForm({ ...assignForm, workerJobTitle: val })}
            />
          </div>

          <div className="grid grid-cols-1 sm:grid-cols-2 gap-3">
            <VortexInput
              label="Unidad Económica Asignada"
              value={assignForm.unitEconomicNumber || ''}
              onChange={(val) => setAssignForm({ ...assignForm, unitEconomicNumber: val })}
              placeholder="Ej. T-850"
            />
            <VortexSelect
              label="Dispositivo Celular Disponible"
              value={assignForm.mobileDeviceId}
              onChange={(val) => setAssignForm({ ...assignForm, mobileDeviceId: Number(val) })}
              options={[
                { value: 0, label: 'Seleccione un equipo...' },
                ...devices.filter(d => d.status === 'InStock' || d.status === 'AVAILABLE').map(d => ({
                  value: d.id,
                  label: `${d.brand} ${d.model} - IMEI: ${d.imei}`,
                })),
              ]}
            />
          </div>

          <div className="grid grid-cols-1 sm:grid-cols-2 gap-3">
            <VortexSelect
              label="Tarjeta SIM Activa / Teléfono"
              value={assignForm.simCardId}
              onChange={(val) => setAssignForm({ ...assignForm, simCardId: Number(val) })}
              options={[
                { value: 0, label: 'Seleccione una SIM...' },
                ...sims.filter(s => s.status === 'Available' || s.status === 'AVAILABLE' || s.status === 'ACTIVE').map(s => ({
                  value: s.id,
                  label: `${s.phoneNumber} (${s.carrierProvider}) - ${s.iccidSimNumber}`,
                })),
              ]}
            />
            <VortexInput
              label="Folio de Control de Responsiva Firmada"
              value={assignForm.responsiveAgreementSignedSha256}
              onChange={(val) => setAssignForm({ ...assignForm, responsiveAgreementSignedSha256: val })}
            />
          </div>

          <div className="p-3 rounded bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] space-y-2">
            <span className="block text-xs font-semibold text-[var(--vtx-textPrimary)]">Accesorios Incluidos en la Entrega:</span>
            <div className="flex flex-wrap gap-4 text-xs">
              <VortexCheckbox
                label="Cargador de Cabina Vehicular"
                checked={assignForm.includesVehicleCharger}
                onChange={(checked) => setAssignForm({ ...assignForm, includesVehicleCharger: checked })}
              />
              <VortexCheckbox
                label="Funda Uso Rudo Industrial"
                checked={assignForm.includesHeavyDutyCase}
                onChange={(checked) => setAssignForm({ ...assignForm, includesHeavyDutyCase: checked })}
              />
              <VortexCheckbox
                label="Cristal Protector de Pantalla"
                checked={assignForm.includesScreenProtector}
                onChange={(checked) => setAssignForm({ ...assignForm, includesScreenProtector: checked })}
              />
            </div>
          </div>

          <div className="flex justify-end gap-2 pt-2 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="ghost" onClick={() => setShowAssignModal(false)}>{t('Cancelar')}</VortexButton>
            <VortexButton variant="primary" type="submit">Generar Asignación</VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={showReturnModal}
        onClose={() => setShowReturnModal(false)}
        title="Registro de Devolución de Terminal"
      >
        <form onSubmit={handleReturnTerminal} className="space-y-4">
          {selectedAssignment && (
            <div className="p-3 rounded bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] text-xs space-y-1">
              <div><span className="font-medium">{t('Folio:')}</span> {selectedAssignment.assignmentFolio}</div>
              <div><span className="font-medium">{t('Operador:')}</span> {selectedAssignment.workerFullName}</div>
              <div><span className="font-medium">{t('Equipo:')}</span> {selectedAssignment.deviceModel} (IMEI: {selectedAssignment.deviceImei})</div>
              <div><span className="font-medium">Línea:</span> {selectedAssignment.simPhoneNumber}</div>
            </div>
          )}

          <div>
            <VortexCheckbox
              label="Terminal devuelta en buen estado funcional y físico"
              checked={returnForm.deviceInGoodCondition}
              onChange={(checked) => setReturnForm({ ...returnForm, deviceInGoodCondition: checked })}
            />
            <p className="text-xs text-[var(--vtx-textSecondary)] mt-1 ml-5">
              Si se desmarca, el equipo pasará a estatus de mantenimiento/reparación para inspección técnica.
            </p>
          </div>

          <VortexTextarea
            label="Observaciones de Entrega / Notas Técnicas"
            rows={3}
            value={returnForm.returnConditionNotes}
            onChange={(val) => setReturnForm({ ...returnForm, returnConditionNotes: val })}
            placeholder={t('Describa el estado de entrega física de la terminal y accesorios...')}
          />

          <div className="flex justify-end gap-2 pt-2 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="ghost" onClick={() => setShowReturnModal(false)}>{t('Cancelar')}</VortexButton>
            <VortexButton variant="primary" type="submit">Confirmar Devolución</VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={showAppAccessModal}
        onClose={() => setShowAppAccessModal(false)}
        title={t('Configuración de Credenciales App Móvil & Bloqueo IMEI')}
      >
        <form onSubmit={handleSaveAppAccess} className="space-y-4">
          <div className="grid grid-cols-1 sm:grid-cols-2 gap-3">
            <VortexInput
              label={t('Nombre Operador')}
              required
              value={appAccessForm.workerFullName}
              onChange={(val) => setAppAccessForm({ ...appAccessForm, workerFullName: val })}
            />
            <VortexInput
              label="Usuario App Móvil"
              required
              value={appAccessForm.appUsername}
              onChange={(val) => setAppAccessForm({ ...appAccessForm, appUsername: val })}
            />
          </div>

          <div>
            <VortexInput
              label="IMEI Autorizado para Bloqueo Estricto"
              required
              maxLength={18}
              value={appAccessForm.registeredImei}
              onChange={(val) => setAppAccessForm({ ...appAccessForm, registeredImei: val })}
              placeholder={t('IMEI del equipo celular institucional')}
            />
            <p className="text-xs text-[var(--vtx-textSecondary)] mt-1">
              La sesión en la aplicación sólo se permitirá si el IMEI reportado por el dispositivo coincide de forma idéntica con este registro.
            </p>
          </div>

          <div className="flex justify-end gap-2 pt-2 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="ghost" onClick={() => setShowAppAccessModal(false)}>{t('Cancelar')}</VortexButton>
            <VortexButton variant="primary" type="submit">Guardar Credenciales</VortexButton>
          </div>
        </form>
      </VortexModal>
    </>
  );
};
