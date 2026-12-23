import React from 'react';
import {
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexTextarea,
  VortexModal, useVortexI18n,
} from '../../components/vortex';
import { GpsVerificationStatus } from '../../types/modular-engine';
import { TollAuditState } from './useTollAuditState';

interface TollAuditCrossingModalsProps {
  state: TollAuditState;
  onSubmitAssignTag: (e: React.FormEvent) => Promise<void>;
  onSubmitImportCrossings: (e: React.FormEvent) => Promise<void>;
  onSubmitReconcileCrossing: (e: React.FormEvent) => Promise<void>;
}

export const TollAuditCrossingModals: React.FC<TollAuditCrossingModalsProps> = ({
  state,
  onSubmitAssignTag,
  onSubmitImportCrossings,
  onSubmitReconcileCrossing,
}) => {
  const { t: vt } = useVortexI18n();
  const {
    loading,
    tags,
    showAssignModal,
    setShowAssignModal,
    assignForm,
    setAssignForm,
    showImportModal,
    setShowImportModal,
    importJsonText,
    setImportJsonText,
    showReconcileCrossingModal,
    setShowReconcileCrossingModal,
    reconcilingCrossing,
    reconcileCrossingForm,
    setReconcileCrossingForm,
  } = state;

  return (
    <>
      {showAssignModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowAssignModal(false)}
          title="Vincular TAG a Vehículo"
          maxWidthClass="max-w-md"
        >
          <form onSubmit={onSubmitAssignTag} className="mt-4 space-y-4">
            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label={vt('No. Económico')}
                required
                value={assignForm.economicNumber}
                onChange={(val) => setAssignForm({ ...assignForm, economicNumber: val })}
              />
              <VortexInput
                label="Placa Vehicular"
                required
                value={assignForm.vehiclePlate}
                onChange={(val) => setAssignForm({ ...assignForm, vehiclePlate: val })}
              />
            </div>
            <VortexSelect
              label="Seleccionar Dispositivo TAG"
              value={assignForm.tagNumber}
              onChange={(val) => {
                const selected = tags.find((t) => t.tagNumber === val);
                if (selected) {
                  setAssignForm({
                    ...assignForm,
                    tagId: selected.id,
                    tagNumber: selected.tagNumber,
                    tagProvider: selected.provider,
                  });
                }
              }}
              options={[
                { value: '', label: '-- Seleccionar TAG --' },
                ...tags.map((t) => ({
                  value: t.tagNumber,
                  label: `${t.tagNumber} (${t.provider} - Saldo: $${t.balance.toFixed(2)})`,
                })),
              ]}
            />
            <div className="flex justify-end gap-3 pt-3 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                variant="secondary"
                onClick={() => setShowAssignModal(false)}
              >
                
                {vt('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                loading={loading} disabled={loading}
                variant="primary"
              >
                {loading ? 'Asignando...' : 'Asignar TAG'}
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showImportModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowImportModal(false)}
          title={vt('Importar Cruces Electrónicos (EDI / Layout)')}
          maxWidthClass="max-w-2xl"
        >
          <form onSubmit={onSubmitImportCrossings} className="mt-4 space-y-4">
            <p className="text-xs text-[var(--vtx-textSecondary)]">
              Pegue la estructura de cruces descargada del portal de la concesionaria (IAVE, PASE, TeleVía, CAPUFE). El motor validará geocercas satelitales GPS y detectará discrepancias de ejes automáticamente.
            </p>
            <VortexTextarea
              label="JSON de Cruces"
              rows={8}
              required
              value={importJsonText}
              onChange={(val) => setImportJsonText(val)}
            />
            <div className="flex justify-end gap-3 pt-3 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                variant="secondary"
                onClick={() => setShowImportModal(false)}
              >
                
                {vt('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                loading={loading} disabled={loading}
                variant="primary"
              >
                {loading ? 'Auditando...' : 'Procesar Cruces'}
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showReconcileCrossingModal && reconcilingCrossing && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowReconcileCrossingModal(false)}
          title={`Conciliar Cruce ${reconcilingCrossing.crossingFolio}`}
          maxWidthClass="max-w-md"
        >
          <form onSubmit={onSubmitReconcileCrossing} className="mt-4 space-y-4">
            <VortexInput
              label="Folio del Viaje"
              required
              value={reconcileCrossingForm.tripFolio}
              onChange={(val) => setReconcileCrossingForm({ ...reconcileCrossingForm, tripFolio: val })}
            />
            <VortexInput
              label={vt('Nombre del Operador')}
              required
              value={reconcileCrossingForm.driverName}
              onChange={(val) => setReconcileCrossingForm({ ...reconcileCrossingForm, driverName: val })}
            />
            <VortexSelect
              label="Validación Satelital GPS"
              value={reconcileCrossingForm.gpsStatus}
              onChange={(val) => setReconcileCrossingForm({ ...reconcileCrossingForm, gpsStatus: val as GpsVerificationStatus })}
              options={[
                { value: 'Matched', label: 'Coincide con Bitácora GPS (Matched)' },
                { value: 'TimeDiscrepancy', label: 'Discrepancia de Horario (TimeDiscrepancy)' },
                { value: 'RouteDeviation', label: 'Desviación de Ruta (RouteDeviation)' },
                { value: 'NotDetected', label: 'No Detectado por Satélite (NotDetected)' },
              ]}
            />
            <VortexTextarea
              label="Notas de Conciliación"
              rows={2}
              value={reconcileCrossingForm.notes}
              onChange={(val) => setReconcileCrossingForm({ ...reconcileCrossingForm, notes: val })}
            />
            <div className="flex justify-end gap-3 pt-3 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                variant="secondary"
                onClick={() => setShowReconcileCrossingModal(false)}
              >
                
                {vt('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                loading={loading} disabled={loading}
                variant="primary"
              >
                {loading ? 'Conciliando...' : 'Confirmar Conciliación'}
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
