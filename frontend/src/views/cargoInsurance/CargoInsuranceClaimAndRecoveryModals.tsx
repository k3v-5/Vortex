import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexCheckbox, useVortexI18n,
} from '../../components/vortex';
import {
  CreateCargoDamageClaimRecordDto,
  RegisterIndemnificationRecoveryDto,
} from '../../types/modular-engine';

interface ClaimAndRecoveryModalsProps {
  isClaimModalOpen: boolean;
  setIsClaimModalOpen: (open: boolean) => void;
  newClaim: CreateCargoDamageClaimRecordDto;
  setNewClaim: React.Dispatch<React.SetStateAction<CreateCargoDamageClaimRecordDto>>;
  handleCreateClaim: () => void;

  isRecoveryModalOpen: boolean;
  setIsRecoveryModalOpen: (open: boolean) => void;
  newRecovery: RegisterIndemnificationRecoveryDto;
  setNewRecovery: React.Dispatch<React.SetStateAction<RegisterIndemnificationRecoveryDto>>;
  handleRegisterRecovery: () => void;

  loading: boolean;
}

export const CargoInsuranceClaimAndRecoveryModals: React.FC<ClaimAndRecoveryModalsProps> = ({
  isClaimModalOpen,
  setIsClaimModalOpen,
  newClaim,
  setNewClaim,
  handleCreateClaim,
  isRecoveryModalOpen,
  setIsRecoveryModalOpen,
  newRecovery,
  setNewRecovery,
  handleRegisterRecovery,
  loading,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {isClaimModalOpen && (
        <VortexModal
          isOpen={true}
          onClose={() => setIsClaimModalOpen(false)}
          title="Registrar Reclamación de Daño a Carga"
          maxWidthClass="max-w-2xl"
          footer={
            <div className="flex justify-end gap-3">
              <VortexButton
                variant="secondary"
                onClick={() => setIsClaimModalOpen(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                loading={loading}
                onClick={handleCreateClaim}
              >
                Registrar Reclamación
              </VortexButton>
            </div>
          }
        >
          <div className="space-y-4">
            <div className="grid grid-cols-2 gap-4">
              <VortexInput
                label="Folio Orden Asignación"
                required
                value={newClaim.assignmentOrderFolio}
                onChange={(val) => setNewClaim({ ...newClaim, assignmentOrderFolio: val })}
              />
              <VortexInput
                label={t('Razón Social del Cliente')}
                required
                value={newClaim.customerBusinessName}
                onChange={(val) => setNewClaim({ ...newClaim, customerBusinessName: val })}
              />
              <VortexInput
                label="Descripción de Mercancía"
                required
                value={newClaim.goodsDescription}
                onChange={(val) => setNewClaim({ ...newClaim, goodsDescription: val })}
              />
              <VortexSelect
                label="Causa del Daño o Avería"
                value={newClaim.damageOrigin}
                onChange={(val) => setNewClaim({ ...newClaim, damageOrigin: val })}
                options={[
                  { value: 'FRENADO_EMERGENCIA', label: 'Frenado de Emergencia (Maniobra Evasiva)' },
                  { value: 'ACCIDENTE_VIAL', label: 'Accidente Vial / Colisión' },
                  { value: 'MANIOBRA_CARGA', label: 'Maniobra de Carga / Descarga' },
                  { value: 'ESTIBA_DEFECTUOSA', label: 'Estiba Defectuosa de Origen' },
                ]}
              />
              <VortexInput
                label="Monto Reclamado ($ MXN)"
                type="number"
                required
                value={String(newClaim.claimedDamageAmount)}
                onChange={(val) => setNewClaim({ ...newClaim, claimedDamageAmount: Number(val) })}
              />
              <VortexInput
                label="Salario Mensual Operador ($ LFT 110)"
                type="number"
                required
                value={String(newClaim.operatorMonthlySalary)}
                onChange={(val) => setNewClaim({ ...newClaim, operatorMonthlySalary: Number(val) })}
              />
              <div className="col-span-2 pt-2">
                <VortexCheckbox
                  checked={newClaim.isOperatorNegligent}
                  onChange={(checked) => setNewClaim({ ...newClaim, isOperatorNegligent: checked })}
                  label="¿Hubo negligencia imputable al operador? (Si se desmarca, la empresa absorbe 100% del deducible)"
                />
              </div>
            </div>
          </div>
        </VortexModal>
      )}

      {isRecoveryModalOpen && (
        <VortexModal
          isOpen={true}
          onClose={() => setIsRecoveryModalOpen(false)}
          title="Registrar Cobro de Indemnización de Aseguradora"
          maxWidthClass="max-w-2xl"
          footer={
            <div className="flex justify-end gap-3">
              <VortexButton
                variant="secondary"
                onClick={() => setIsRecoveryModalOpen(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                loading={loading}
                onClick={handleRegisterRecovery}
              >
                Registrar Cobro
              </VortexButton>
            </div>
          }
        >
          <div className="space-y-4">
            <div className="grid grid-cols-2 gap-4">
              <VortexInput
                label="Aseguradora Emisora"
                required
                value={newRecovery.insuranceCarrierName}
                onChange={(val) => setNewRecovery({ ...newRecovery, insuranceCarrierName: val })}
              />
              <VortexSelect
                label="Concepto del Pago"
                value={newRecovery.paymentConcept}
                onChange={(val) => setNewRecovery({ ...newRecovery, paymentConcept: val })}
                options={[
                  { value: 'REPARACION_DANOS_MATERIALES', label: 'Reparación Daños Materiales' },
                  { value: 'INDEMNIZACION_CARGA', label: 'Indemnización Pérdida / Avería de Carga' },
                  { value: 'INDEMNIZACION_PERDIDA_TOTAL', label: 'Indemnización Pérdida Total' },
                ]}
              />
              <VortexInput
                label="Monto Bruto ($ MXN)"
                type="number"
                required
                value={String(newRecovery.indemnifiedGrossAmount)}
                onChange={(val) => setNewRecovery({ ...newRecovery, indemnifiedGrossAmount: Number(val) })}
              />
              <VortexInput
                label="Deducible Descontado ($ MXN)"
                type="number"
                value={String(newRecovery.deductibleSubtractedAmount)}
                onChange={(val) => setNewRecovery({ ...newRecovery, deductibleSubtractedAmount: Number(val) })}
              />
              <div className="col-span-2">
                <VortexInput
                  label="Clave de Rastreo SPEI / Referencia Bancaria"
                  required
                  value={newRecovery.bankReferenceTrackingNumber}
                  onChange={(val) => setNewRecovery({ ...newRecovery, bankReferenceTrackingNumber: val })}
                />
              </div>
            </div>
          </div>
        </VortexModal>
      )}
    </>
  );
};
