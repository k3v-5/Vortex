import React from 'react';
import { CheckCircle, XCircle } from 'lucide-react';
import {
  TerminalYardParkingSpotDto,
  TerminalYardGateEventDto,
  RegisterTerminalGateAccessRequest,
} from '../../types/modular-engine';
import {
  VortexButton,
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexCopyChip, useVortexI18n,
} from '../../components/vortex';
import { renderInspectionBadge } from './terminalYardControlColumns';

export interface TerminalYardControlGateModalsProps {
  showGateModal: boolean;
  onCloseGateModal: () => void;
  gateForm: RegisterTerminalGateAccessRequest;
  setGateForm: React.Dispatch<React.SetStateAction<RegisterTerminalGateAccessRequest>>;
  handleRegisterGateAccess: (e: React.FormEvent) => void;
  handleChecklistToggle: (index: number) => void;
  parkingSpots: TerminalYardParkingSpotDto[];
  showChecklistDetailModal: boolean;
  onCloseChecklistDetailModal: () => void;
  selectedGateEventForDetail: TerminalYardGateEventDto | null;
  loading: boolean;
}

export const TerminalYardControlGateModals: React.FC<TerminalYardControlGateModalsProps> = ({
  showGateModal,
  onCloseGateModal,
  gateForm,
  setGateForm,
  handleRegisterGateAccess,
  handleChecklistToggle,
  parkingSpots,
  showChecklistDetailModal,
  onCloseChecklistDetailModal,
  selectedGateEventForDetail,
  loading,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      <VortexModal
        isOpen={showGateModal}
        onClose={onCloseGateModal}
        title="Registrar Evento de Caseta (Gate In / Gate Out)"
      >
        <form onSubmit={handleRegisterGateAccess} className="space-y-4">
          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
                Tipo de Acceso
              </label>
              <VortexSelect
                value={gateForm.eventType}
                onChange={(val) => setGateForm({ ...gateForm, eventType: val as any })}
                options={[
                  { value: 'GateIn', label: 'Entrada a Patio (Gate In)' },
                  { value: 'GateOut', label: 'Salida de Patio (Gate Out)' },
                ]}
              />
            </div>

            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
                Bahía Asignada
              </label>
              <VortexSelect
                value={gateForm.assignedParkingSpotId ? String(gateForm.assignedParkingSpotId) : ''}
                onChange={(val) => setGateForm({ ...gateForm, assignedParkingSpotId: val ? Number(val) : undefined })}
                options={[
                  { value: '', label: 'Sin bahía asignada' },
                  ...parkingSpots.map(s => ({
                    value: String(s.id),
                    label: `${s.spotName} (${s.blockZone} - ${s.occupancyStatus})`
                  }))
                ]}
              />
            </div>
          </div>

          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
                No. Económico Tracto
              </label>
              <VortexInput
                value={gateForm.tractorUnitNumber}
                onChange={(val) => setGateForm({ ...gateForm, tractorUnitNumber: val.toUpperCase() })}
                placeholder="TR-501"
              />
            </div>

            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
                
                {t('Placas Tractor')}
              </label>
              <VortexInput
                value={gateForm.tractorPlates}
                onChange={(val) => setGateForm({ ...gateForm, tractorPlates: val.toUpperCase() })}
                placeholder="45-AA-8B"
              />
            </div>
          </div>

          <div className="grid grid-cols-3 gap-3">
            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
                No. Remolque
              </label>
              <VortexInput
                value={gateForm.trailerNumber || ''}
                onChange={(val) => setGateForm({ ...gateForm, trailerNumber: val.toUpperCase() })}
                placeholder="R-9021"
              />
            </div>

            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
                Contenedor
              </label>
              <VortexInput
                value={gateForm.containerNumber || ''}
                onChange={(val) => setGateForm({ ...gateForm, containerNumber: val.toUpperCase() })}
                placeholder="MSKU-123456"
              />
            </div>

            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
                Sello Fiscal ISO 17712
              </label>
              <VortexInput
                value={gateForm.sealNumber || ''}
                onChange={(val) => setGateForm({ ...gateForm, sealNumber: val.toUpperCase() })}
                placeholder="SEAL-987456"
              />
            </div>
          </div>

          <div className="grid grid-cols-3 gap-3">
            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
                
                {t('Nombre del Operador')}
              </label>
              <VortexInput
                value={gateForm.driverName}
                onChange={(val) => setGateForm({ ...gateForm, driverName: val })}
                placeholder="Juan Pérez"
              />
            </div>

            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
                Licencia Federal
              </label>
              <VortexInput
                value={gateForm.driverLicense}
                onChange={(val) => setGateForm({ ...gateForm, driverLicense: val.toUpperCase() })}
                placeholder="LIC-12345"
              />
            </div>

            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
                Línea / Transportista
              </label>
              <VortexInput
                value={gateForm.carrierName}
                onChange={(val) => setGateForm({ ...gateForm, carrierName: val })}
                placeholder="Transportes Vortex"
              />
            </div>
          </div>

          <div className="space-y-2 pt-2 border-t border-[var(--vtx-borderDefault)]">
            <label className="block text-xs font-bold text-[var(--vtx-textPrimary)]">
              Checklist de Inspección de Seguridad
            </label>
            <div className="space-y-1.5 max-h-40 overflow-y-auto pr-1">
              {gateForm.checklistItems?.map((item, idx) => (
                <div
                  key={idx}
                  className="flex items-center justify-between p-2 rounded-lg border border-[var(--vtx-borderDefault)] bg-[var(--vtx-bgElevated)] cursor-pointer hover:border-[var(--vtx-accentPrimary)]"
                  onClick={() => handleChecklistToggle(idx)}
                >
                  <div className="flex items-center gap-2">
                    {item.isCompliant ? (
                      <CheckCircle className="w-4 h-4 text-[var(--vtx-semanticOkText)] shrink-0" />
                    ) : (
                      <XCircle className="w-4 h-4 text-[var(--vtx-semanticCritText)] shrink-0" />
                    )}
                    <span className="text-xs text-[var(--vtx-textPrimary)]">
                      [{item.sectionName}] {item.itemName}
                    </span>
                  </div>
                  <span className={`text-[10px] font-bold px-1.5 py-0.5 rounded ${
                    item.isCompliant ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]' : 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)]'
                  }`}>
                    {item.isCompliant ? 'CUMPLE' : 'FALLA'}
                  </span>
                </div>
              ))}
            </div>
          </div>

          <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="ghost" size="sm" onClick={onCloseGateModal}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" size="sm" type="submit" loading={loading}>
              Registrar en Caseta
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={showChecklistDetailModal}
        onClose={onCloseChecklistDetailModal}
        title={`Inspección Físico-Mecánica: ${selectedGateEventForDetail?.folio || ''}`}
      >
        <div className="space-y-4">
          <div className="p-3 bg-[var(--vtx-bgElevated)] rounded-lg border border-[var(--vtx-borderDefault)] flex items-center justify-between">
            <div>
              <span className="text-xs text-[var(--vtx-textMuted)] block">Tracto y Placas</span>
              <span className="font-bold text-sm text-[var(--vtx-textPrimary)]">
                {selectedGateEventForDetail?.tractorUnitNumber} ({selectedGateEventForDetail?.tractorPlates})
              </span>
            </div>
            <div>
              <span className="text-xs text-[var(--vtx-textMuted)] block">{t('Operador')}</span>
              <span className="font-medium text-xs text-[var(--vtx-textPrimary)]">
                {selectedGateEventForDetail?.driverName}
              </span>
            </div>
            <div>
              <span className="text-xs text-[var(--vtx-textMuted)] block">Estatus de Inspección</span>
              {selectedGateEventForDetail && renderInspectionBadge(selectedGateEventForDetail.inspectionStatus)}
            </div>
          </div>

          <div className="space-y-2">
            <h4 className="text-xs font-bold text-[var(--vtx-textPrimary)]">
              Puntos de Inspección Verificados
            </h4>
            <div className="space-y-2">
              {selectedGateEventForDetail?.checklistItems?.map(item => (
                <div
                  key={item.id}
                  className="p-2.5 rounded-lg border border-[var(--vtx-borderDefault)] bg-[var(--vtx-bgSurface)] flex items-start justify-between"
                >
                  <div className="flex items-start gap-2">
                    {item.isCompliant ? (
                      <CheckCircle className="w-4 h-4 text-[var(--vtx-semanticOkText)] mt-0.5" />
                    ) : (
                      <XCircle className="w-4 h-4 text-[var(--vtx-semanticCritText)] mt-0.5" />
                    )}
                    <div>
                      <span className="text-xs font-semibold text-[var(--vtx-textPrimary)] block">
                        [{item.sectionName}] {item.itemName}
                      </span>
                      {item.inspectorNotes && (
                        <span className="text-[10px] text-[var(--vtx-textMuted)] block mt-0.5">
                          Nota: {item.inspectorNotes}
                        </span>
                      )}
                    </div>
                  </div>

                  <span className={`text-[10px] font-bold px-1.5 py-0.5 rounded ${
                    item.severityLevel === 'CRITICAL' ? 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)] border border-[var(--vtx-semanticCritBorder)]' : 'bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)]'
                  }`}>
                    {item.severityLevel}
                  </span>
                </div>
              ))}
            </div>
          </div>

          {selectedGateEventForDetail?.digitalSignatureHash && (
            <div className="pt-2 border-t border-[var(--vtx-borderDefault)]">
              <span className="text-[10px] uppercase font-bold text-[var(--vtx-textMuted)] block mb-1">
                Firma Digital Criptográfica (Control)
              </span>
              <VortexCopyChip
                value={selectedGateEventForDetail.digitalSignatureHash}
                label="Folio de Control de Caseta"
              />
            </div>
          )}

          <div className="flex justify-end pt-3 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="secondary" size="sm" onClick={onCloseChecklistDetailModal}>
              
              {t('Cerrar')}
            </VortexButton>
          </div>
        </div>
      </VortexModal>
    </>
  );
};
