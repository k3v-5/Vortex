import { ShieldCheck } from 'lucide-react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect, useVortexI18n,
} from '../../components/vortex';
import { CreateVehicleInsurancePolicyRequest } from '../../types/modular-engine';

export interface FixedAssetInsuranceModalProps {
  isCreatePolicyModalOpen: boolean;
  onCloseCreatePolicyModal: () => void;
  newPolicy: CreateVehicleInsurancePolicyRequest;
  setNewPolicy: (req: CreateVehicleInsurancePolicyRequest) => void;
  onCreatePolicy: (e: React.FormEvent) => void;
  loading: boolean;
}

export function FixedAssetInsuranceModal({
  isCreatePolicyModalOpen,
  onCloseCreatePolicyModal,
  newPolicy,
  setNewPolicy,
  onCreatePolicy,
  loading,
}: FixedAssetInsuranceModalProps) {
  const { t } = useVortexI18n();
  if (!isCreatePolicyModalOpen) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onCloseCreatePolicyModal}
      title={
        <div className="flex items-center gap-2">
          <ShieldCheck className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />
          <span>Registro de Póliza de Seguro Vehicular</span>
        </div>
      }
      maxWidthClass="max-w-lg"
    >
      <form onSubmit={onCreatePolicy} className="p-5 space-y-4 text-xs">
        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label={t('Compañía Aseguradora')}
            required
            value={newPolicy.insuranceCompanyName}
            onChange={(val) => setNewPolicy({ ...newPolicy, insuranceCompanyName: val })}
          />

          <VortexInput
            label="Número de Póliza"
            required
            value={newPolicy.policyNumber}
            onChange={(val) => setNewPolicy({ ...newPolicy, policyNumber: val })}
          />
        </div>

        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label="Unidad Asegurada"
            required
            value={newPolicy.unitNumber}
            onChange={(val) => setNewPolicy({ ...newPolicy, unitNumber: val })}
          />

          <VortexSelect
            label="Tipo de Cobertura"
            value={newPolicy.coverageType}
            onChange={(val) => setNewPolicy({ ...newPolicy, coverageType: val })}
            options={[
              { value: 'AMPLIA', label: 'Amplia Integral' },
              { value: 'RESPONSABILIDAD_CIVIL', label: 'Responsabilidad Civil (RC)' },
              { value: 'LIMITADA', label: 'Limitada (Robo + RC)' },
              { value: 'CARGA_PELIGROSA', label: 'Carga Peligrosa Transfer' },
            ]}
          />
        </div>

        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label="Inicio de Vigencia"
            type="date"
            required
            value={newPolicy.effectiveStartDateUtc}
            onChange={(val) => setNewPolicy({ ...newPolicy, effectiveStartDateUtc: val })}
          />

          <VortexInput
            label="Fin de Vigencia"
            type="date"
            required
            value={newPolicy.effectiveEndDateUtc}
            onChange={(val) => setNewPolicy({ ...newPolicy, effectiveEndDateUtc: val })}
          />
        </div>

        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label="Suma Asegurada ($)"
            type="number"
            step="0.01"
            required
            value={newPolicy.insuredAmount}
            onChange={(val) =>
              setNewPolicy({ ...newPolicy, insuredAmount: parseFloat(val) || 0 })
            }
          />

          <VortexInput
            label="Prima Neta Anual ($)"
            type="number"
            step="0.01"
            required
            value={newPolicy.netPremium}
            onChange={(val) =>
              setNewPolicy({ ...newPolicy, netPremium: parseFloat(val) || 0 })
            }
          />
        </div>

        <VortexInput
          label="Teléfono Cabina de Siniestros"
          value={newPolicy.emergencyPhone || ''}
          onChange={(val) => setNewPolicy({ ...newPolicy, emergencyPhone: val })}
          placeholder="800-800-2880"
        />

        <div className="flex justify-end gap-2 pt-2 border-t border-[var(--vtx-borderDefault)]">
          <VortexButton variant="secondary" onClick={onCloseCreatePolicyModal}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton variant="primary" type="submit" loading={loading} disabled={loading}>
            Registrar Póliza
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
}
