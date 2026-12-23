import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexCheckbox,
 useVortexI18n, } from '../../components/vortex';
import type {
  CreateTireAxleWearAnalysisDto,
  CreateTireCasingRetreadEvaluationDto,
} from '../../types/modular-engine';

interface AdvancedTireRfidWearAndCasingModalsProps {
  showAxleWearModal: boolean;
  axleWearForm: CreateTireAxleWearAnalysisDto;
  setAxleWearForm: React.Dispatch<React.SetStateAction<CreateTireAxleWearAnalysisDto>>;
  onPerformAxleWear: (e: React.FormEvent) => void;
  onCloseAxleWearModal: () => void;

  showCasingModal: boolean;
  casingForm: CreateTireCasingRetreadEvaluationDto;
  setCasingForm: React.Dispatch<React.SetStateAction<CreateTireCasingRetreadEvaluationDto>>;
  onEvaluateCasing: (e: React.FormEvent) => void;
  onCloseCasingModal: () => void;
}

export const AdvancedTireRfidWearAndCasingModals: React.FC<AdvancedTireRfidWearAndCasingModalsProps> = ({
  showAxleWearModal,
  axleWearForm,
  setAxleWearForm,
  onPerformAxleWear,
  onCloseAxleWearModal,
  showCasingModal,
  casingForm,
  setCasingForm,
  onEvaluateCasing,
  onCloseCasingModal,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {showAxleWearModal && (
        <VortexModal
          isOpen={true}
          onClose={onCloseAxleWearModal}
          title={t('Auditoría Milimétrica de Eje (TMC RP 216)')}
          maxWidthClass="max-w-2xl"
        >
          <form onSubmit={onPerformAxleWear} className="space-y-4 text-sm">
            <div className="grid grid-cols-3 gap-3">
              <VortexInput
                label={t('Económico Unidad')}
                required
                value={axleWearForm.unitEconomicNumber}
                onChange={(val) => setAxleWearForm((prev) => ({ ...prev, unitEconomicNumber: val }))}
              />
              <VortexSelect
                label="Eje y Tipo"
                value={axleWearForm.axleType}
                onChange={(val) => setAxleWearForm((prev) => ({ ...prev, axleType: val }))}
                options={[
                  { value: 'DIRECCIONAL', label: 'Eje 1 - Direccional' },
                  { value: 'TRACCION', label: 'Eje 2/3 - Tracción' },
                  { value: 'REMOLQUE', label: 'Eje 4/5 - Remolque' },
                ]}
              />
              <VortexInput
                label={t('Odómetro (km)')}
                type="number"
                required
                value={String(axleWearForm.unitOdometerKm)}
                onChange={(val) => setAxleWearForm((prev) => ({ ...prev, unitOdometerKm: Number(val) || 0 }))}
              />
            </div>

            <div className="p-3 bg-[color:var(--vtx-semanticCryoBg)] rounded-lg border border-[color:var(--vtx-semanticCryoBorder)] space-y-2">
              <div className="font-semibold text-[color:var(--vtx-semanticCryoText)] text-xs uppercase flex items-center justify-between">
                <span>Llanta Lado Izquierdo (Driver Side)</span>
                <div className="w-40">
                  <VortexInput
                    placeholder={t('Código Llanta Izq')}
                    required
                    value={axleWearForm.leftTireCode}
                    onChange={(val) => setAxleWearForm((prev) => ({ ...prev, leftTireCode: val }))}
                  />
                </div>
              </div>
              <div className="grid grid-cols-3 gap-3">
                <VortexInput
                  label="Hombro Exterior (mm)"
                  type="number"
                  step="0.1"
                  required
                  value={String(axleWearForm.leftOuterMm)}
                  onChange={(val) => setAxleWearForm((prev) => ({ ...prev, leftOuterMm: Number(val) || 0 }))}
                />
                <VortexInput
                  label="Centro Corona (mm)"
                  type="number"
                  step="0.1"
                  required
                  value={String(axleWearForm.leftCenterMm)}
                  onChange={(val) => setAxleWearForm((prev) => ({ ...prev, leftCenterMm: Number(val) || 0 }))}
                />
                <VortexInput
                  label="Hombro Interior (mm)"
                  type="number"
                  step="0.1"
                  required
                  value={String(axleWearForm.leftInnerMm)}
                  onChange={(val) => setAxleWearForm((prev) => ({ ...prev, leftInnerMm: Number(val) || 0 }))}
                />
              </div>
            </div>

            <div className="p-3 bg-[color:var(--vtx-bgSubtle)] rounded-lg border border-[color:var(--vtx-borderDefault)] space-y-2">
              <div className="font-semibold text-[color:var(--vtx-textPrimary)] text-xs uppercase flex items-center justify-between">
                <span>Llanta Lado Derecho (Curb Side)</span>
                <div className="w-40">
                  <VortexInput
                    placeholder={t('Código Llanta Der')}
                    required
                    value={axleWearForm.rightTireCode}
                    onChange={(val) => setAxleWearForm((prev) => ({ ...prev, rightTireCode: val }))}
                  />
                </div>
              </div>
              <div className="grid grid-cols-3 gap-3">
                <VortexInput
                  label="Hombro Exterior (mm)"
                  type="number"
                  step="0.1"
                  required
                  value={String(axleWearForm.rightOuterMm)}
                  onChange={(val) => setAxleWearForm((prev) => ({ ...prev, rightOuterMm: Number(val) || 0 }))}
                />
                <VortexInput
                  label="Centro Corona (mm)"
                  type="number"
                  step="0.1"
                  required
                  value={String(axleWearForm.rightCenterMm)}
                  onChange={(val) => setAxleWearForm((prev) => ({ ...prev, rightCenterMm: Number(val) || 0 }))}
                />
                <VortexInput
                  label="Hombro Interior (mm)"
                  type="number"
                  step="0.1"
                  required
                  value={String(axleWearForm.rightInnerMm)}
                  onChange={(val) => setAxleWearForm((prev) => ({ ...prev, rightInnerMm: Number(val) || 0 }))}
                />
              </div>
            </div>

            <VortexInput
              label="Especialista que Evalúa"
              required
              value={axleWearForm.evaluatedBySpecialist}
              onChange={(val) => setAxleWearForm((prev) => ({ ...prev, evaluatedBySpecialist: val }))}
            />

            <div className="flex justify-end gap-2 pt-3 border-t border-[color:var(--vtx-borderDefault)]">
              <VortexButton
                type="button"
                variant="secondary"
                onClick={onCloseAxleWearModal}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="primary"
              >
                Diagnosticar Desgaste Eje
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showCasingModal && (
        <VortexModal
          isOpen={true}
          onClose={onCloseCasingModal}
          title={t('Certificación Técnica de Casco Usado')}
          maxWidthClass="max-w-xl"
        >
          <form onSubmit={onEvaluateCasing} className="space-y-4 text-sm">
            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="Código Neumático"
                required
                value={casingForm.tireCode}
                onChange={(val) => setCasingForm((prev) => ({ ...prev, tireCode: val }))}
              />
              <VortexInput
                label="Número Serial DOT"
                required
                value={casingForm.dotSerialNumber}
                onChange={(val) => setCasingForm((prev) => ({ ...prev, dotSerialNumber: val }))}
                placeholder="DOT 1M4 B7 2824"
              />
            </div>

            <div className="grid grid-cols-2 gap-3">
              <VortexSelect
                label="Ciclos de Renovado Acumulados"
                value={String(casingForm.accumulatedRetreadCycles)}
                onChange={(val) => setCasingForm((prev) => ({ ...prev, accumulatedRetreadCycles: Number(val) || 0 }))}
                options={[
                  { value: '0', label: '0 (Casco Original de Fábrica - Apto R1)' },
                  { value: '1', label: '1 (Tiene 1 Renovado previo - Apto R2)' },
                  { value: '2', label: '2 (Tiene 2 Renovados previos - Apto R3)' },
                ]}
              />
              <VortexInput
                label="Planta de Renovado"
                required
                value={casingForm.retreadPlantName}
                onChange={(val) => setCasingForm((prev) => ({ ...prev, retreadPlantName: val }))}
              />
            </div>

            <div className="p-3 bg-[color:var(--vtx-bgSubtle)] rounded-lg border border-[color:var(--vtx-borderDefault)] space-y-2">
              <span className="text-xs font-bold text-[color:var(--vtx-textPrimary)] uppercase block mb-1">
                Inspección Visual y Estructural
              </span>
              <div className="grid grid-cols-2 gap-2 text-xs">
                <VortexCheckbox
                  label="Corona Intacta (Sin penetraciones)"
                  checked={casingForm.isCrownAreaIntact}
                  onChange={(checked) => setCasingForm((prev) => ({ ...prev, isCrownAreaIntact: checked }))}
                />
                <VortexCheckbox
                  label="Costado Limpio (Sin chipotes ni cortes)"
                  checked={casingForm.isSidewallCleanNoCuts}
                  onChange={(checked) => setCasingForm((prev) => ({ ...prev, isSidewallCleanNoCuts: checked }))}
                />
                <VortexCheckbox
                  label="Ceja / Talón Libre de Quemaduras"
                  checked={casingForm.isBeadAreaFreeOfDamage}
                  onChange={(checked) => setCasingForm((prev) => ({ ...prev, isBeadAreaFreeOfDamage: checked }))}
                />
                <VortexCheckbox
                  label="Liner Interno Hermético"
                  checked={casingForm.isInnerLinerHermetic}
                  onChange={(checked) => setCasingForm((prev) => ({ ...prev, isInnerLinerHermetic: checked }))}
                />
              </div>

              <div className="pt-2 border-t border-[color:var(--vtx-borderDefault)]">
                <VortexCheckbox
                  label="Prueba Shearográfica / Ultrasonido Aprobada"
                  checked={casingForm.shearographySteelCordApproved}
                  onChange={(checked) => setCasingForm((prev) => ({ ...prev, shearographySteelCordApproved: checked }))}
                />
              </div>
            </div>

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="Modelo de Banda Objetivo"
                value={casingForm.appliedTreadModelTarget || ''}
                onChange={(val) => setCasingForm((prev) => ({ ...prev, appliedTreadModelTarget: val }))}
                placeholder="Bandag BDR-AS"
              />
              <VortexInput
                label="Valor de Rescate del Casco ($)"
                type="number"
                step="0.01"
                value={String(casingForm.estimatedCasingSalvageValue)}
                onChange={(val) => setCasingForm((prev) => ({ ...prev, estimatedCasingSalvageValue: Number(val) || 0 }))}
              />
            </div>

            <VortexInput
              label="Inspector de Planta"
              required
              value={casingForm.plantInspectorName}
              onChange={(val) => setCasingForm((prev) => ({ ...prev, plantInspectorName: val }))}
            />

            <div className="flex justify-end gap-2 pt-3 border-t border-[color:var(--vtx-borderDefault)]">
              <VortexButton
                type="button"
                variant="secondary"
                onClick={onCloseCasingModal}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="primary"
              >
                Certificar y Guardar Evaluación
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
