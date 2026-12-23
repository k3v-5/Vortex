import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexCheckbox, useVortexI18n
} from '../../components/vortex';
import { TrailerInterchangeState } from './useTrailerInterchangeState';

interface TrailerInterchangeLineAndTractorModalsProps {
  state: TrailerInterchangeState;
  onCreateLine: (e: React.FormEvent) => void;
  onRegisterTractor: (e: React.FormEvent) => void;
}

export const TrailerInterchangeLineAndTractorModals: React.FC<TrailerInterchangeLineAndTractorModalsProps> = ({
  state,
  onCreateLine,
  onRegisterTractor
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {state.showLineModal && (
        <VortexModal
          isOpen={true}
          onClose={() => state.setShowLineModal(false)}
          title={<>Nueva Línea de Remolques</>}
          maxWidthClass="max-w-md"
        >
          <p className="text-xs text-[var(--vtx-textMuted)] mb-4">Registro de transportista propietario o arrendadora</p>

          <form onSubmit={onCreateLine} className="space-y-3 text-xs">
            <div className="grid grid-cols-2 gap-2">
              <VortexInput
                label="Código Línea*"
                type="text"
                required
                placeholder="SWFT"
                value={state.lineForm.lineCode}
                onChange={(val) => state.setLineForm({ ...state.lineForm, lineCode: val.toUpperCase() })}
              />
              <VortexInput
                label="Código SCAC*"
                type="text"
                required
                maxLength={10}
                placeholder="SWFT"
                value={state.lineForm.scacCode}
                onChange={(val) => state.setLineForm({ ...state.lineForm, scacCode: val.toUpperCase() })}
              />
            </div>

            <VortexInput
              label="Nombre / Razón Social*"
              type="text"
              required
              placeholder="Swift Transportation Inc."
              value={state.lineForm.lineName}
              onChange={(val) => state.setLineForm({ ...state.lineForm, lineName: val })}
            />

            <div className="grid grid-cols-2 gap-2">
              <VortexInput
                label="Días Libres de Estadía*"
                type="number"
                min="0"
                required
                value={state.lineForm.freeDaysAllowed.toString()}
                onChange={(val) => state.setLineForm({ ...state.lineForm, freeDaysAllowed: parseInt(val) || 0 })}
              />
              <VortexInput
                label="Tarifa Per Diem Diaria ($ USD)*"
                type="number"
                step="0.01"
                min="0"
                required
                value={state.lineForm.defaultDailyPerDiemUsd.toString()}
                onChange={(val) => state.setLineForm({ ...state.lineForm, defaultDailyPerDiemUsd: parseFloat(val) || 0 })}
              />
            </div>

            <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderDefault)] border-[var(--vtx-borderStrong)]">
              <VortexButton
                variant="ghost"
                onClick={() => state.setShowLineModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
              >
                Guardar Línea
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {state.showTractorModal && (
        <VortexModal
          isOpen={true}
          onClose={() => state.setShowTractorModal(false)}
          title={<>Registrar Tracto Autorizado EIR</>}
          maxWidthClass="max-w-md"
        >
          <p className="text-xs text-[var(--vtx-textMuted)] mb-4">Unidad motriz habilitada para maniobras y cruces</p>

          <form onSubmit={onRegisterTractor} className="space-y-3 text-xs">
            <div className="grid grid-cols-2 gap-2">
              <VortexInput
                label="No. Económico*"
                type="text"
                required
                placeholder="TR-881"
                value={state.tractorForm.unitEconomicNumber}
                onChange={(val) => state.setTractorForm({ ...state.tractorForm, unitEconomicNumber: val.toUpperCase() })}
              />
              <VortexInput
                label="Placas*"
                type="text"
                required
                placeholder="44-AA-9K"
                value={state.tractorForm.plateNumber}
                onChange={(val) => state.setTractorForm({ ...state.tractorForm, plateNumber: val.toUpperCase() })}
              />
            </div>

            <VortexInput
              label="Número de Serie (VIN - 17 caracteres)*"
              type="text"
              required
              maxLength={17}
              placeholder="3AKJHHDR5LS994821"
              value={state.tractorForm.vinNumber}
              onChange={(val) => state.setTractorForm({ ...state.tractorForm, vinNumber: val.toUpperCase() })}
            />

            <div className="grid grid-cols-2 gap-2">
              <VortexInput
                label="Regulación Vial Number"
                type="text"
                placeholder="USDOT-1049281"
                value={state.tractorForm.dotNumber || ''}
                onChange={(val) => state.setTractorForm({ ...state.tractorForm, dotNumber: val })}
              />
              <VortexInput
                label="MC Number"
                type="text"
                placeholder="MC-884102"
                value={state.tractorForm.mcNumber || ''}
                onChange={(val) => state.setTractorForm({ ...state.tractorForm, mcNumber: val })}
              />
            </div>

            <div className="flex gap-4 p-3 bg-[var(--vtx-bgElevated)] rounded-xl">
              <VortexCheckbox
                label="Certificación Seguridad"
                checked={state.tractorForm.hasCtpatCertification}
                onChange={(c) => state.setTractorForm({ ...state.tractorForm, hasCtpatCertification: c })}
              />
              <VortexCheckbox
                label="Permiso FAST Card"
                checked={state.tractorForm.hasFastApprovedPermit}
                onChange={(c) => state.setTractorForm({ ...state.tractorForm, hasFastApprovedPermit: c })}
              />
            </div>

            <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderDefault)] border-[var(--vtx-borderStrong)]">
              <VortexButton
                variant="ghost"
                onClick={() => state.setShowTractorModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
              >
                Registrar Tracto
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
