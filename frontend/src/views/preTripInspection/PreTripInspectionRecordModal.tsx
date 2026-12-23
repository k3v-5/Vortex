import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect, useVortexI18n,
} from '../../components/vortex';
import {
  PreTripVehicleInspectionResponseDto,
  RegisterPreTripInspectionDto,
} from '../../types/modular-engine';
import { renderStatusLamp } from './preTripInspectionColumns';

interface PreTripInspectionRecordModalProps {
  isOpen: boolean;
  onClose: () => void;
  onSubmit: (e: React.FormEvent) => void;
  inspForm: RegisterPreTripInspectionDto;
  setInspForm: React.Dispatch<React.SetStateAction<RegisterPreTripInspectionDto>>;
  updateInspectionItem: (index: number, isApproved: boolean, severity: string, defectDesc?: string) => void;
  selectedInspectionDetail: PreTripVehicleInspectionResponseDto | null;
  onCloseDetail: () => void;
}

export const PreTripInspectionRecordModal: React.FC<PreTripInspectionRecordModalProps> = ({
  isOpen,
  onClose,
  onSubmit,
  inspForm,
  setInspForm,
  updateInspectionItem,
  selectedInspectionDetail,
  onCloseDetail,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {isOpen && (
        <VortexModal
          isOpen={true}
          onClose={onClose}
          title="Registro de Inspección Físico-Mecánica 360° (Físico-Mecánica-SCT-2014)"
          maxWidthClass="max-w-3xl"
        >
          <form onSubmit={onSubmit} className="space-y-4">
            <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
              <VortexInput
                label="Unidad Tractocamión *"
                required
                value={inspForm.unitEconomicNumber}
                onChange={val => setInspForm({ ...inspForm, unitEconomicNumber: val })}
              />

              <VortexInput
                label="Remolque / Caja 1"
                value={inspForm.trailer1EconomicNumber || ''}
                onChange={val => setInspForm({ ...inspForm, trailer1EconomicNumber: val })}
              />

              <VortexInput
                label="Operador Asignado *"
                required
                value={inspForm.driverFullName}
                onChange={val => setInspForm({ ...inspForm, driverFullName: val })}
              />

              <VortexInput
                label="Inspector de Patio *"
                required
                value={inspForm.inspectorFullName}
                onChange={val => setInspForm({ ...inspForm, inspectorFullName: val })}
              />

              <VortexInput
                label="Odómetro de Salida (km) *"
                type="number"
                required
                value={inspForm.odometerKm}
                onChange={val => setInspForm({ ...inspForm, odometerKm: parseFloat(val) || 0 })}
              />

              <VortexInput
                label="Patio de Inspección *"
                required
                value={inspForm.inspectionYardCode}
                onChange={val => setInspForm({ ...inspForm, inspectionYardCode: val })}
              />
            </div>

            <div className="border-t pt-3">
              <h4 className="text-sm font-bold text-[var(--vtx-textPrimary)] mb-2">Puntos de Inspección Funcional</h4>
              <div className="space-y-2">
                {inspForm.items.map((item, idx) => (
                  <div key={item.itemCode} className="p-3 bg-[var(--vtx-bgElevated)] border border-[var(--vtx-borderDefault)] rounded-lg flex flex-col sm:flex-row justify-between items-start sm:items-center gap-3">
                    <div className="flex-1">
                      <span className="text-xs font-bold text-[var(--vtx-semanticCryoText)] block">{item.systemCategory}</span>
                      <p className="text-sm font-medium text-[var(--vtx-textPrimary)]">{item.itemDescription}</p>
                    </div>

                    <div className="flex items-center gap-2">
                      <VortexButton
                        type="button"
                        size="sm"
                        variant={item.isApproved ? 'primary' : 'secondary'}
                        onClick={() => updateInspectionItem(idx, true, 'NINGUNA')}
                      >
                        OK
                      </VortexButton>
                      <VortexButton
                        type="button"
                        size="sm"
                        variant={!item.isApproved ? 'danger' : 'secondary'}
                        onClick={() => updateInspectionItem(idx, false, 'CRITICA', 'Falla detectada en patio')}
                      >
                        NG (Falla)
                      </VortexButton>

                      {!item.isApproved && (
                        <VortexSelect
                          value={item.severity}
                          onChange={val => updateInspectionItem(idx, false, val)}
                          options={[
                            { value: 'CRITICA', label: 'CRÍTICA (Bloquea Despacho)' },
                            { value: 'MAYOR', label: 'MAYOR (Pase a Taller)' },
                            { value: 'MENOR', label: 'MENOR (Observación)' },
                          ]}
                        />
                      )}
                    </div>
                  </div>
                ))}
              </div>
            </div>

            <div className="grid grid-cols-1 md:grid-cols-2 gap-4 border-t pt-3">
              <VortexInput
                label="Firma Digital del Inspector"
                placeholder="Ej. SIG-INSP-RAMOS-99182"
                value={inspForm.inspectorDigitalSignature || ''}
                onChange={val => setInspForm({ ...inspForm, inspectorDigitalSignature: val })}
              />

              <VortexInput
                label="Firma Digital del Operador"
                placeholder="Ej. SIG-OPER-MENDOZA-44102"
                value={inspForm.driverDigitalSignature || ''}
                onChange={val => setInspForm({ ...inspForm, driverDigitalSignature: val })}
              />
            </div>

            <div className="flex justify-end gap-3 pt-3 border-t">
              <VortexButton
                type="button"
                variant="secondary"
                onClick={onClose}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="primary"
              >
                Guardar y Dictaminar Despacho
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {selectedInspectionDetail && (
        <VortexModal
          isOpen={true}
          onClose={onCloseDetail}
          title={`Dictamen de Inspección ${selectedInspectionDetail.inspectionFolio}`}
          maxWidthClass="max-w-2xl"
        >
          <div className="mb-4">
            <div className="flex items-center gap-3">
              {renderStatusLamp(selectedInspectionDetail.overallStatusLamp)}
              {selectedInspectionDetail.requiresWorkOrder && (
                <span className="text-xs font-bold text-[var(--vtx-semanticWarnText)] bg-[var(--vtx-semanticWarnBg)] px-2 py-0.5 rounded border border-[var(--vtx-semanticWarnBorder)]">
                  Orden de Trabajo: {selectedInspectionDetail.generatedWorkOrderFolio}
                </span>
              )}
            </div>
            {selectedInspectionDetail.dispatchBlockedReason && (
              <p className="text-xs text-[var(--vtx-semanticCritText)] font-semibold mt-2">
                Motivo de bloqueo: {selectedInspectionDetail.dispatchBlockedReason}
              </p>
            )}
          </div>

          <div className="space-y-2 mb-4">
            <h4 className="text-xs font-bold text-[var(--vtx-textSecondary)] uppercase">Puntos Inspeccionados:</h4>
            {selectedInspectionDetail.items.map(item => (
              <div key={item.itemCode} className="p-2.5 bg-[var(--vtx-bgElevated)] rounded border text-sm flex justify-between items-center">
                <div>
                  <span className="text-xs font-semibold text-[var(--vtx-textMuted)] block">{item.systemCategory}</span>
                  <span className="font-medium text-[var(--vtx-textPrimary)]">{item.itemDescription}</span>
                  {item.defectDescription && (
                    <p className="text-xs text-[var(--vtx-semanticCritText)] mt-0.5">{item.defectDescription}</p>
                  )}
                </div>
                <div>
                  {item.isApproved ? (
                    <span className="text-xs font-bold text-[var(--vtx-semanticOkText)] bg-[var(--vtx-semanticOkBg)] px-2 py-0.5 rounded">OK</span>
                  ) : (
                    <span className="text-xs font-bold text-[var(--vtx-semanticCritText)] bg-[var(--vtx-semanticCritBg)] px-2 py-0.5 rounded">
                      NG ({item.severity})
                    </span>
                  )}
                </div>
              </div>
            ))}
          </div>

          <div className="border-t pt-3 text-xs text-[var(--vtx-textMuted)] flex justify-between">
            <span>Vigencia hasta: {new Date(selectedInspectionDetail.expirationDateUtc).toLocaleString()}</span>
            <VortexButton
              variant="secondary"
              size="sm"
              onClick={onCloseDetail}
            >
              
              {t('Cerrar')}
            </VortexButton>
          </div>
        </VortexModal>
      )}
    </>
  );
};
