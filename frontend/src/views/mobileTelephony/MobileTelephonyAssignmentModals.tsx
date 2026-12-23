import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexTextarea,
 useVortexI18n, } from '../../components/vortex';
import type {
  MobileTelephonyDeviceDto,
  MobileTelephonySimChipDto,
  MobileTelephonyAssignmentDto,
  CreateMobileTelephonyAssignmentDto,
  ProcessAssignmentReturnDto,
} from '../../types/modular-engine';

interface MobileTelephonyAssignmentModalsProps {
  showCreateAssignmentModal: boolean;
  setShowCreateAssignmentModal: (show: boolean) => void;
  assignmentForm: CreateMobileTelephonyAssignmentDto;
  setAssignmentForm: React.Dispatch<React.SetStateAction<CreateMobileTelephonyAssignmentDto>>;
  handleCreateAssignment: (e: React.FormEvent) => Promise<void>;
  devices: MobileTelephonyDeviceDto[];
  chips: MobileTelephonySimChipDto[];

  showReturnModal: boolean;
  setShowReturnModal: (show: boolean) => void;
  returnForm: ProcessAssignmentReturnDto;
  setReturnForm: React.Dispatch<React.SetStateAction<ProcessAssignmentReturnDto>>;
  handleProcessReturn: (e: React.FormEvent) => Promise<void>;
  selectedAssignment: MobileTelephonyAssignmentDto | null;
}

export const MobileTelephonyAssignmentModals: React.FC<MobileTelephonyAssignmentModalsProps> = ({
  showCreateAssignmentModal,
  setShowCreateAssignmentModal,
  assignmentForm,
  setAssignmentForm,
  handleCreateAssignment,
  devices,
  chips,
  showReturnModal,
  setShowReturnModal,
  returnForm,
  setReturnForm,
  handleProcessReturn,
  selectedAssignment,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {showCreateAssignmentModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowCreateAssignmentModal(false)}
          title={<>Nueva Asignación / Resguardo Digital</>}
          maxWidthClass="max-w-xl"
        >
          <form onSubmit={handleCreateAssignment} className="p-6 space-y-4">
            <div>
              <VortexSelect
                label="Dispositivo Móvil Disponible"
                required
                value={String(assignmentForm.deviceId)}
                onChange={(val) => setAssignmentForm({ ...assignmentForm, deviceId: Number(val) })}
                options={[
                  { value: '0', label: '-- Seleccione un equipo disponible --' },
                  ...devices.filter(d => d.status === 'DISPONIBLE').map(d => ({
                    value: String(d.id),
                    label: `${d.brand} ${d.model} | IMEI: ${d.imei} | ${d.deviceType === 'RUGGED_TERMINAL' ? '[Rugerizado]' : '[Estándar]'}`,
                  })),
                ]}
              />
              {devices.filter(d => d.status === 'DISPONIBLE').length === 0 && (
                <p className="text-xs text-[var(--vtx-semanticCritText)] mt-1">⚠️ No hay dispositivos con estatus DISPONIBLE en inventario.</p>
              )}
            </div>

            <div>
              <VortexSelect
                label="Tarjeta SIM / Línea Disponible (Opcional)"
                value={String(assignmentForm.simChipId || 0)}
                onChange={(val) => setAssignmentForm({ ...assignmentForm, simChipId: Number(val) || undefined })}
                options={[
                  { value: '0', label: '-- Sin SIM (Sólo equipo WiFi o SIM previa) --' },
                  ...chips.filter(c => c.status === 'DISPONIBLE').map(c => ({
                    value: String(c.id),
                    label: `Línea: ${c.phoneNumber} | ${c.carrierCompany} | ${c.roamingEnabled ? '[Roaming OK]' : '[Nacional]'}`,
                  })),
                ]}
              />
            </div>

            <div className="grid grid-cols-2 gap-4">
              <VortexInput
                label="Nombre Completo del Operador"
                required
                value={assignmentForm.employeeFullName || ''}
                onChange={(val) => setAssignmentForm({ ...assignmentForm, employeeFullName: val })}
              />
              <VortexInput
                label="Unidad / Tractocamión"
                value={assignmentForm.utilityVehicleEconomicNumber || ''}
                onChange={(val) => setAssignmentForm({ ...assignmentForm, utilityVehicleEconomicNumber: val })}
                placeholder="Ej. T-101"
              />
            </div>

            <VortexTextarea
              label="Observaciones / Notas de Resguardo"
              rows={2}
              value={assignmentForm.notes || ''}
              onChange={(val) => setAssignmentForm({ ...assignmentForm, notes: val })}
              placeholder={t('Condiciones particulares de resguardo y accesorios entregados...')}
            />

            <div className="flex items-center justify-end gap-3 pt-4 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                type="button"
                variant="secondary"
                onClick={() => setShowCreateAssignmentModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="primary"
                disabled={!assignmentForm.deviceId}
              >
                Generar Resguardo Digital
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showReturnModal && selectedAssignment && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowReturnModal(false)}
          title={<>Recibir Devolución de Dispositivo</>}
          maxWidthClass="max-w-md"
        >
          <form onSubmit={handleProcessReturn} className="p-6 space-y-4">
            <div className="bg-[var(--vtx-bgElevated)] p-3 rounded-lg text-xs space-y-1">
              <div>{t('Folio:')} <span className="font-bold text-[var(--vtx-textPrimary)]">{selectedAssignment.assignmentFolio}</span></div>
              <div>{t('Operador:')} <span className="font-semibold text-[var(--vtx-textPrimary)]">{selectedAssignment.employeeFullName}</span></div>
              <div>{t('Equipo:')} <span className="font-semibold text-[var(--vtx-textPrimary)]">{selectedAssignment.deviceModelAndImei}</span></div>
            </div>

            <VortexSelect
              label="Estado de Devolución"
              value={returnForm.returnCondition}
              onChange={(val) => setReturnForm({ ...returnForm, returnCondition: val })}
              options={[
                { value: 'BUENO_FUNCIONAL', label: 'Bueno / Funcional (Listo para reintegrar)' },
                { value: 'EXCELENTE_LIMPIO', label: 'Excelente / Como Nuevo' },
                { value: 'REGULAR_CON_DESGASTE', label: 'Regular con desgaste normal de ruta' },
                { value: 'PANTALLA_RAYADA', label: 'Pantalla rayada leve' },
              ]}
            />

            <VortexTextarea
              label="Comentarios de Inspección"
              rows={3}
              value={returnForm.notes || ''}
              onChange={(val) => setReturnForm({ ...returnForm, notes: val })}
              placeholder={t('Detallar condiciones de pantalla, cargador y carcasa...')}
            />

            <div className="flex items-center justify-end gap-3 pt-4 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                type="button"
                variant="secondary"
                onClick={() => setShowReturnModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="primary"
              >
                Confirmar Devolución
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
