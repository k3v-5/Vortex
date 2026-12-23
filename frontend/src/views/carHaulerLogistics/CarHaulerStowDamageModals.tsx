import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexTextarea,
  VortexCheckbox, useVortexI18n
} from '../../components/vortex';
import { VehicleVinMasterDto } from '../../types/modular-engine';
import { StowFormState, DamageFormState } from './types';

interface CarHaulerStowDamageModalsProps {
  showStowModal: boolean;
  setShowStowModal: (show: boolean) => void;
  targetStowPosition: number;
  targetStowDeck: 'Upper' | 'Lower';
  stowForm: StowFormState;
  setStowForm: React.Dispatch<React.SetStateAction<StowFormState>>;
  vins: VehicleVinMasterDto[];
  handleStowVin: () => Promise<void>;

  showDamageModal: boolean;
  setShowDamageModal: (show: boolean) => void;
  damageForm: DamageFormState;
  setDamageForm: React.Dispatch<React.SetStateAction<DamageFormState>>;
  fullAiagCodePreview: string;
  handleCreateDamage: (e?: React.FormEvent) => Promise<void>;
}

export const CarHaulerStowDamageModals: React.FC<CarHaulerStowDamageModalsProps> = ({
  showStowModal,
  setShowStowModal,
  targetStowPosition,
  targetStowDeck,
  stowForm,
  setStowForm,
  vins,
  handleStowVin,
  showDamageModal,
  setShowDamageModal,
  damageForm,
  setDamageForm,
  fullAiagCodePreview,
  handleCreateDamage
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {showStowModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowStowModal(false)}
          title={`Estibar Unidad en Posición #${targetStowPosition} (${targetStowDeck})`}
          maxWidthClass="max-w-md"
          footer={
            <div className="flex justify-end gap-2">
              <VortexButton
                variant="secondary"
                onClick={() => setShowStowModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                onClick={handleStowVin}
                disabled={stowForm.vinId <= 0}
              >
                Confirmar Amarre & Estiba
              </VortexButton>
            </div>
          }
        >
          <div className="space-y-4 text-xs">
            <VortexSelect
              label="Seleccionar Vehículo VIN Disponible"
              value={String(stowForm.vinId)}
              onChange={(val) => setStowForm((prev) => ({ ...prev, vinId: Number(val) }))}
              options={[
                { value: '0', label: 'Seleccione un VIN...' },
                ...vins
                  .filter((v) => v.currentStatus === 'EnPatioOrigen' && !v.isHoldForDamage)
                  .map((v) => ({
                    value: String(v.id),
                    label: `${v.vin} - ${v.vehicleModel} (${v.destinationDealershipName})`
                  }))
              ]}
            />

            <VortexInput
              label="Ángulo de Rampa Hidráulica (grados)"
              type="number"
              value={String(stowForm.rampAngle)}
              onChange={(val) => setStowForm((prev) => ({ ...prev, rampAngle: Number(val) }))}
            />

            <div>
              <VortexInput
                label="Correas de Trinquete de Sujeción (Tie-Downs)"
                type="number"
                value={String(stowForm.straps)}
                onChange={(val) => setStowForm((prev) => ({ ...prev, straps: Number(val) }))}
              />
              <span className="text-[10px] text-[var(--vtx-textMuted)] mt-1 block">
                Mínimo 4 correas de trinquete y 2 calzas de rueda por rampa.
              </span>
            </div>
          </div>
        </VortexModal>
      )}

      {showDamageModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowDamageModal(false)}
          title="Registrar Incidencia de Daño AIAG"
          maxWidthClass="max-w-lg"
          footer={
            <div className="flex justify-end gap-2">
              <VortexButton
                variant="secondary"
                onClick={() => setShowDamageModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="danger"
                onClick={() => handleCreateDamage()}
                disabled={damageForm.vinId <= 0}
              >
                Registrar Dictamen AIAG
              </VortexButton>
            </div>
          }
        >
          <div className="space-y-4 text-xs">
            <p className="text-xs text-[var(--vtx-textMuted)] mb-2">
              Codificador universal conforme a estándar internacional Automotive Industry Action Group.
            </p>

            <VortexSelect
              label="Vehículo Afectado (VIN)"
              value={String(damageForm.vinId)}
              onChange={(val) => setDamageForm((prev) => ({ ...prev, vinId: Number(val) }))}
              options={[
                { value: '0', label: 'Seleccione VIN...' },
                ...vins.map((v) => ({
                  value: String(v.id),
                  label: `${v.vin} - ${v.vehicleModel}`
                }))
              ]}
            />

            <div className="grid grid-cols-2 gap-3 bg-[var(--vtx-bgSurface)] p-3 rounded-xl border border-[var(--vtx-borderStrong)]">
              <VortexSelect
                label="PE (Parte Afectada)"
                value={damageForm.pe}
                onChange={(val) => setDamageForm((prev) => ({ ...prev, pe: val }))}
                options={[
                  { value: '02', label: '02 - Cofre / Hood' },
                  { value: '15', label: '15 - Puerta Delantera Izq' },
                  { value: '24', label: '24 - Facia Delantera' },
                  { value: '25', label: '25 - Facia Trasera' },
                  { value: '31', label: '31 - Toldo / Techo' },
                  { value: '41', label: '41 - Parabrisas' }
                ]}
              />

              <VortexSelect
                label="TD (Tipo de Daño)"
                value={damageForm.td}
                onChange={(val) => setDamageForm((prev) => ({ ...prev, td: val }))}
                options={[
                  { value: '01', label: '01 - Abolladura s/pintura' },
                  { value: '04', label: '04 - Rayón en pintura' },
                  { value: '11', label: '11 - Cristal estrellado' },
                  { value: '14', label: '14 - Raspadura profunda' },
                  { value: '22', label: '22 - Desalineación panel' }
                ]}
              />

              <VortexSelect
                label="SD (Severidad)"
                value={damageForm.sd}
                onChange={(val) => setDamageForm((prev) => ({ ...prev, sd: val }))}
                options={[
                  { value: '01', label: '01 - Menor a 1 pulgada (< 2.5cm)' },
                  { value: '02', label: '02 - 1 a 3 pulgadas (2.5 - 7.5cm)' },
                  { value: '03', label: '03 - > 3 a 6 pulgadas' },
                  { value: '04', label: '04 - Mayor a 6 pulgadas' },
                  { value: '05', label: '05 - Pieza rota / Desprendida' }
                ]}
              />

              <VortexSelect
                label="LD (Lado Perimetral)"
                value={damageForm.ld}
                onChange={(val) => setDamageForm((prev) => ({ ...prev, ld: val }))}
                options={[
                  { value: '01', label: '01 - Frontal / Frente' },
                  { value: '02', label: '02 - Izquierdo / Conductor' },
                  { value: '03', label: '03 - Derecho / Pasajero' },
                  { value: '04', label: '04 - Trasero / Posterior' },
                  { value: '05', label: '05 - Superior / Techo' }
                ]}
              />
            </div>

            <div className="flex items-center justify-between p-2.5 bg-[var(--vtx-semanticCryoBg)] rounded-lg border border-[var(--vtx-semanticCryoBorder)]">
              <span className="text-[var(--vtx-textSecondary)] font-semibold">Código Universal AIAG Resultante:</span>
              <span className="text-base font-mono font-black text-[var(--vtx-semanticCryoText)]">{fullAiagCodePreview}</span>
            </div>

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="Costo Estimado Reparación (MXN)"
                type="number"
                value={String(damageForm.repairCost)}
                onChange={(val) => setDamageForm((prev) => ({ ...prev, repairCost: Number(val) }))}
              />
              <VortexSelect
                label="Origen del Daño"
                value={damageForm.origin}
                onChange={(val) => setDamageForm((prev) => ({ ...prev, origin: val }))}
                options={[
                  { value: 'PatioArmadora', label: 'Patio Armadora / Origen' },
                  { value: 'ManiobraEstibaMadrina', label: 'Maniobra Estiba Madrina' },
                  { value: 'ProyectilCarretera', label: 'Proyectil en Carretera' },
                  { value: 'ManiobraDescarga', label: 'Maniobra Descarga' }
                ]}
              />
            </div>

            <div className="flex items-center gap-6 py-1">
              <VortexCheckbox
                checked={damageForm.inHouseFloorRepair}
                onChange={(checked) => setDamageForm((prev) => ({ ...prev, inHouseFloorRepair: checked }))}
                label="Reparación en Piso (PDR)"
              />
              <VortexCheckbox
                checked={damageForm.driverLiability}
                onChange={(checked) => setDamageForm((prev) => ({ ...prev, driverLiability: checked }))}
                label="Cargo al Operador"
              />
            </div>

            <VortexTextarea
              label="Observaciones Periciales"
              rows={2}
              value={damageForm.observations}
              onChange={(val) => setDamageForm((prev) => ({ ...prev, observations: val }))}
            />
          </div>
        </VortexModal>
      )}
    </>
  );
};
