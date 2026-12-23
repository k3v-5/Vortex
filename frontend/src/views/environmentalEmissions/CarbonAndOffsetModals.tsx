import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
} from '../../components/vortex';
import type {
  CalculateTripCarbonFootprintDto,
  CreateEnvironmentalInsuranceOffsetDto,
  EnvironmentalCoverageType,
} from '../../types/modular-engine';

interface CarbonAndOffsetModalsProps {
  showCarbonModal: boolean;
  onCloseCarbonModal: () => void;
  carbonForm: CalculateTripCarbonFootprintDto;
  setCarbonForm: React.Dispatch<React.SetStateAction<CalculateTripCarbonFootprintDto>>;
  onSubmitCarbon: (e: React.FormEvent) => Promise<void>;

  showOffsetModal: boolean;
  onCloseOffsetModal: () => void;
  offsetForm: CreateEnvironmentalInsuranceOffsetDto;
  setOffsetForm: React.Dispatch<React.SetStateAction<CreateEnvironmentalInsuranceOffsetDto>>;
  onSubmitOffset: (e: React.FormEvent) => Promise<void>;
}

export const CarbonAndOffsetModals: React.FC<CarbonAndOffsetModalsProps> = ({
  showCarbonModal,
  onCloseCarbonModal,
  carbonForm,
  setCarbonForm,
  onSubmitCarbon,
  showOffsetModal,
  onCloseOffsetModal,
  offsetForm,
  setOffsetForm,
  onSubmitOffset,
}) => (
  <>
    {showCarbonModal && (
      <VortexModal
        isOpen={true}
        onClose={onCloseCarbonModal}
        title="Calcular Emisiones de Carbono (CO2e) por Viaje"
        maxWidthClass="max-w-xl"
      >
        <form onSubmit={onSubmitCarbon} className="space-y-4">
          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label="Folio Viaje"
              required
              value={carbonForm.tripFolio}
              onChange={(val) => setCarbonForm({ ...carbonForm, tripFolio: val })}
            />
            <VortexInput
              label="Unidad"
              required
              value={carbonForm.economicNumber}
              onChange={(val) => setCarbonForm({ ...carbonForm, economicNumber: val })}
            />
          </div>

          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label="Origen"
              required
              value={carbonForm.originLocation}
              onChange={(val) => setCarbonForm({ ...carbonForm, originLocation: val })}
            />
            <VortexInput
              label="Destino"
              required
              value={carbonForm.destinationLocation}
              onChange={(val) => setCarbonForm({ ...carbonForm, destinationLocation: val })}
            />
          </div>

          <div className="grid grid-cols-3 gap-4">
            <VortexInput
              label="Distancia (km)"
              type="number"
              step="0.1"
              required
              value={carbonForm.distanceKm}
              onChange={(val) => setCarbonForm({ ...carbonForm, distanceKm: parseFloat(val) || 0 })}
            />
            <VortexInput
              label="Carga (Ton)"
              type="number"
              step="0.1"
              required
              value={carbonForm.cargoWeightTons}
              onChange={(val) => setCarbonForm({ ...carbonForm, cargoWeightTons: parseFloat(val) || 0 })}
            />
            <VortexInput
              label="Diésel Consumido (L)"
              type="number"
              step="0.1"
              required
              value={carbonForm.dieselConsumedLiters}
              onChange={(val) => setCarbonForm({ ...carbonForm, dieselConsumedLiters: parseFloat(val) || 0 })}
            />
          </div>

          <div className="p-3 bg-[var(--vtx-semanticOkBg)] border border-[var(--vtx-semanticOkBorder)] rounded-xl text-xs text-[var(--vtx-semanticOkText)]">
            Factor oficial: <strong>2.68 kg CO2e / litro</strong>. Se calculará el ahorro de carbono vs la línea base nacional.
          </div>

          <div className="flex justify-end gap-3 pt-3 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton
              variant="secondary"
              type="button"
              onClick={onCloseCarbonModal}
            >
              Cancelar
            </VortexButton>
            <VortexButton
              variant="primary"
              type="submit"
            >
              Calcular y Guardar
            </VortexButton>
          </div>
        </form>
      </VortexModal>
    )}

    {showOffsetModal && (
      <VortexModal
        isOpen={true}
        onClose={onCloseOffsetModal}
        title="Registrar Póliza Ecológica y Bonos de Compensación"
        maxWidthClass="max-w-xl"
      >
        <form onSubmit={onSubmitOffset} className="space-y-4">
          <VortexInput
            label="Aseguradora o Certificadora"
            required
            value={offsetForm.insuranceCarrierName}
            onChange={(val) => setOffsetForm({ ...offsetForm, insuranceCarrierName: val })}
          />

          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label="Número de Póliza"
              required
              value={offsetForm.policyNumber}
              onChange={(val) => setOffsetForm({ ...offsetForm, policyNumber: val })}
            />
            <VortexSelect
              label="Tipo de Cobertura"
              value={offsetForm.coverageType}
              onChange={(val) => setOffsetForm({ ...offsetForm, coverageType: val as EnvironmentalCoverageType })}
              options={[
                { value: 'ResponsabilidadAmbientalSCT', label: 'Responsabilidad Ambiental SCT' },
                { value: 'DerrameSustanciasPeligrosas', label: 'Derrame de Materiales Peligrosos' },
                { value: 'CompensacionBonosCarbono', label: 'Compensación con Bonos de Carbono' },
              ]}
            />
          </div>

          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label="Suma Asegurada ($ MXN)"
              type="number"
              required
              value={offsetForm.insuredAmount}
              onChange={(val) => setOffsetForm({ ...offsetForm, insuredAmount: parseFloat(val) || 0 })}
            />
            <VortexInput
              label="Créditos de Carbono (Ton)"
              type="number"
              value={offsetForm.carbonCreditsPurchasedTons}
              onChange={(val) => setOffsetForm({ ...offsetForm, carbonCreditsPurchasedTons: parseFloat(val) || 0 })}
            />
          </div>

          <VortexInput
            label="Proyecto de Compensación / Certificado"
            value={offsetForm.carbonOffsetProjectName}
            onChange={(val) => setOffsetForm({ ...offsetForm, carbonOffsetProjectName: val })}
          />

          <div className="flex justify-end gap-3 pt-3 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton
              variant="secondary"
              type="button"
              onClick={onCloseOffsetModal}
            >
              Cancelar
            </VortexButton>
            <VortexButton
              variant="primary"
              type="submit"
            >
              Guardar Póliza
            </VortexButton>
          </div>
        </form>
      </VortexModal>
    )}
  </>
);
