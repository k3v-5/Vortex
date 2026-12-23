import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexTextarea,
  VortexCheckbox,
} from '../../components/vortex';
import type {
  CreateEnvironmentalVerificationDto,
  CreateSmartWayAssessmentDto,
  EnvironmentalHologramType,
  CleanTransportationProgramType,
} from '../../types/modular-engine';

interface VerificationAndSmartWayModalsProps {
  showCreateVerifModal: boolean;
  onCloseVerifModal: () => void;
  verifForm: CreateEnvironmentalVerificationDto;
  setVerifForm: React.Dispatch<React.SetStateAction<CreateEnvironmentalVerificationDto>>;
  onSubmitVerif: (e: React.FormEvent) => Promise<void>;

  showCreateSmartWayModal: boolean;
  onCloseSmartWayModal: () => void;
  smartWayForm: CreateSmartWayAssessmentDto;
  setSmartWayForm: React.Dispatch<React.SetStateAction<CreateSmartWayAssessmentDto>>;
  onSubmitSmartWay: (e: React.FormEvent) => Promise<void>;
}

export const VerificationAndSmartWayModals: React.FC<VerificationAndSmartWayModalsProps> = ({
  showCreateVerifModal,
  onCloseVerifModal,
  verifForm,
  setVerifForm,
  onSubmitVerif,
  showCreateSmartWayModal,
  onCloseSmartWayModal,
  smartWayForm,
  setSmartWayForm,
  onSubmitSmartWay,
}) => (
  <>
    {showCreateVerifModal && (
      <VortexModal
        isOpen={true}
        onClose={onCloseVerifModal}
        title="Registrar Dictamen de Verificación Vehicular Ambiental (NOM-045)"
        maxWidthClass="max-w-2xl"
      >
        <form onSubmit={onSubmitVerif} className="space-y-4">
          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label="Unidad Económica"
              required
              value={verifForm.economicNumber}
              onChange={(val) => setVerifForm({ ...verifForm, economicNumber: val })}
            />
            <VortexInput
              label="Folio del Certificado"
              required
              placeholder="VER-NL-2026-..."
              value={verifForm.verificationCertificateFolio}
              onChange={(val) => setVerifForm({ ...verifForm, verificationCertificateFolio: val })}
            />
          </div>

          <div className="grid grid-cols-3 gap-4">
            <VortexInput
              label="Periodo Semestral"
              required
              value={verifForm.verificationPeriod}
              onChange={(val) => setVerifForm({ ...verifForm, verificationPeriod: val })}
            />
            <VortexSelect
              label="Holograma"
              value={verifForm.hologramType}
              onChange={(val) => setVerifForm({ ...verifForm, hologramType: val as EnvironmentalHologramType })}
              options={[
                { value: 'DobleCero_00', label: 'Doble Cero (00)' },
                { value: 'Cero_0', label: 'Cero (0)' },
                { value: 'Uno_1', label: 'Uno (1)' },
                { value: 'Dos_2', label: 'Dos (2)' },
                { value: 'Exento', label: 'Exento' },
              ]}
            />
            <VortexInput
              label="Año Modelo"
              type="number"
              required
              value={verifForm.vehicleModelYear}
              onChange={(val) => setVerifForm({ ...verifForm, vehicleModelYear: parseInt(val, 10) || 2024 })}
            />
          </div>

          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label="Coeficiente k (m⁻¹ NOM-045)"
              type="number"
              step="0.01"
              required
              value={verifForm.smokeAbsorptionCoefficientK}
              onChange={(val) => setVerifForm({ ...verifForm, smokeAbsorptionCoefficientK: parseFloat(val) || 0 })}
            />
            <VortexInput
              label="Opacidad de Humo (%)"
              type="number"
              step="0.1"
              required
              value={verifForm.smokeOpacityPercentage}
              onChange={(val) => setVerifForm({ ...verifForm, smokeOpacityPercentage: parseFloat(val) || 0 })}
            />
          </div>

          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label="Nombre Verificentro"
              required
              value={verifForm.verificationCenterName}
              onChange={(val) => setVerifForm({ ...verifForm, verificationCenterName: val })}
            />
            <VortexInput
              label="Técnico Autorizado"
              required
              value={verifForm.approvedByTechnician}
              onChange={(val) => setVerifForm({ ...verifForm, approvedByTechnician: val })}
            />
          </div>

          <VortexTextarea
            label="Notas Técnicas del Dictamen"
            rows={2}
            value={verifForm.technicalNotes}
            onChange={(val) => setVerifForm({ ...verifForm, technicalNotes: val })}
          />

          <div className="flex justify-end gap-3 pt-3 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton
              variant="secondary"
              type="button"
              onClick={onCloseVerifModal}
            >
              Cancelar
            </VortexButton>
            <VortexButton
              variant="primary"
              type="submit"
            >
              Registrar Dictamen
            </VortexButton>
          </div>
        </form>
      </VortexModal>
    )}

    {showCreateSmartWayModal && (
      <VortexModal
        isOpen={true}
        onClose={onCloseSmartWayModal}
        title="Registrar Evaluación Transporte Limpio / SmartWay"
        maxWidthClass="max-w-xl"
      >
        <form onSubmit={onSubmitSmartWay} className="space-y-4">
          <div className="grid grid-cols-3 gap-4">
            <VortexInput
              label="Año"
              type="number"
              required
              value={smartWayForm.assessmentYear}
              onChange={(val) => setSmartWayForm({ ...smartWayForm, assessmentYear: parseInt(val, 10) || 2026 })}
            />
            <VortexInput
              label="Unidad"
              required
              value={smartWayForm.economicNumber}
              onChange={(val) => setSmartWayForm({ ...smartWayForm, economicNumber: val })}
            />
            <VortexSelect
              label="Programa"
              value={smartWayForm.programType}
              onChange={(val) => setSmartWayForm({ ...smartWayForm, programType: val as CleanTransportationProgramType })}
              options={[
                { value: 'DualCertified', label: 'Dual SEMARNAT / EPA' },
                { value: 'TransporteLimpioSemarnat', label: 'Transporte Limpio' },
                { value: 'EpaSmartWay', label: 'EPA SmartWay' },
              ]}
            />
          </div>

          <div className="grid grid-cols-3 gap-4">
            <VortexInput
              label="Distancia Anual (km)"
              type="number"
              required
              value={smartWayForm.annualDistanceKm}
              onChange={(val) => setSmartWayForm({ ...smartWayForm, annualDistanceKm: parseFloat(val) || 0 })}
            />
            <VortexInput
              label="Diésel Anual (L)"
              type="number"
              required
              value={smartWayForm.annualDieselConsumedLiters}
              onChange={(val) => setSmartWayForm({ ...smartWayForm, annualDieselConsumedLiters: parseFloat(val) || 0 })}
            />
            <VortexInput
              label="Ton-Km Anuales"
              type="number"
              required
              value={smartWayForm.annualFreightTonKilometers}
              onChange={(val) => setSmartWayForm({ ...smartWayForm, annualFreightTonKilometers: parseFloat(val) || 0 })}
            />
          </div>

          <div className="space-y-2 pt-2 border-t border-[var(--vtx-borderDefault)]">
            <label className="block text-xs font-bold text-[var(--vtx-textSecondary)]">Tecnologías de Eficiencia Instaladas:</label>
            <div className="grid grid-cols-2 gap-2 text-xs text-[var(--vtx-textSecondary)]">
              <VortexCheckbox
                label="Gobernador de Velocidad (95 km/h)"
                checked={smartWayForm.hasSpeedGovernor}
                onChange={(checked) => setSmartWayForm({ ...smartWayForm, hasSpeedGovernor: checked })}
              />
              <VortexCheckbox
                label="Faldones Laterales de Remolque"
                checked={smartWayForm.hasTrailerSideSkirts}
                onChange={(checked) => setSmartWayForm({ ...smartWayForm, hasTrailerSideSkirts: checked })}
              />
              <VortexCheckbox
                label="Deflectores Aerodinámicos Cabina"
                checked={smartWayForm.hasCabAeroRoofFairing}
                onChange={(checked) => setSmartWayForm({ ...smartWayForm, hasCabAeroRoofFairing: checked })}
              />
              <VortexCheckbox
                label="Llantas de Baja Resistencia (SmartWay)"
                checked={smartWayForm.hasLowRollingResistanceTires}
                onChange={(checked) => setSmartWayForm({ ...smartWayForm, hasLowRollingResistanceTires: checked })}
              />
              <VortexCheckbox
                label="Unidad APU / Paro Ralentí"
                checked={smartWayForm.hasAuxiliaryPowerUnitOrIdleReduction}
                onChange={(checked) => setSmartWayForm({ ...smartWayForm, hasAuxiliaryPowerUnitOrIdleReduction: checked })}
              />
              <VortexCheckbox
                label="Telemetría Eco-Driving"
                checked={smartWayForm.hasTelematicsEcoDriving}
                onChange={(checked) => setSmartWayForm({ ...smartWayForm, hasTelematicsEcoDriving: checked })}
              />
            </div>
          </div>

          <div className="flex justify-end gap-3 pt-3 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton
              variant="secondary"
              type="button"
              onClick={onCloseSmartWayModal}
            >
              Cancelar
            </VortexButton>
            <VortexButton
              variant="primary"
              type="submit"
            >
              Guardar Evaluación
            </VortexButton>
          </div>
        </form>
      </VortexModal>
    )}
  </>
);
