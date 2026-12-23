import React from 'react';
import { VortexModal, VortexInput, VortexSelect, VortexButton, useVortexI18n } from '../../components/vortex';
import {
  EmployeeSeveranceSettlementDto,
  AddSeveranceDeductionDto,
  DisburseSeveranceSettlementDto,
  ScheduleCfcrlAgreementDto,
} from '../../types/modular-engine';
import { formatCurrency } from './employeeSeveranceColumns';

interface EmployeeSeveranceActionModalsProps {
  loading: boolean;
  selectedSettlement: EmployeeSeveranceSettlementDto | null;
  // Deduction modal
  showDeductionModal: boolean;
  onCloseDeduction: () => void;
  deductionForm: AddSeveranceDeductionDto;
  setDeductionForm: React.Dispatch<React.SetStateAction<AddSeveranceDeductionDto>>;
  onAddDeduction: () => void;
  // Disburse modal
  showDisburseModal: boolean;
  onCloseDisburse: () => void;
  disburseForm: DisburseSeveranceSettlementDto;
  setDisburseForm: React.Dispatch<React.SetStateAction<DisburseSeveranceSettlementDto>>;
  onConfirmDisburse: () => void;
  // Agreement modal
  showAgreementModal: boolean;
  onCloseAgreement: () => void;
  agreementForm: ScheduleCfcrlAgreementDto;
  setAgreementForm: React.Dispatch<React.SetStateAction<ScheduleCfcrlAgreementDto>>;
  onScheduleAgreement: () => void;
}

export const EmployeeSeveranceActionModals: React.FC<EmployeeSeveranceActionModalsProps> = ({
  loading,
  selectedSettlement,
  showDeductionModal,
  onCloseDeduction,
  deductionForm,
  setDeductionForm,
  onAddDeduction,
  showDisburseModal,
  onCloseDisburse,
  disburseForm,
  setDisburseForm,
  onConfirmDisburse,
  showAgreementModal,
  onCloseAgreement,
  agreementForm,
  setAgreementForm,
  onScheduleAgreement,
}) => {
  const { t } = useVortexI18n();
  if (!selectedSettlement) return null;

  return (
    <>
      {/* Modal de Deducción */}
      {showDeductionModal && (
        <VortexModal
          isOpen={true}
          onClose={onCloseDeduction}
          title={`Agregar Deducción a ${selectedSettlement.settlementFolio}`}
          maxWidthClass="max-w-md"
        >
          <div className="space-y-3 text-sm">
            <VortexSelect
              label="Concepto de Deducción"
              value={deductionForm.deductionConceptCode}
              onChange={(val) => {
                const desc =
                  val === 'D-004'
                    ? 'Préstamo Fondo / Caja de Ahorro'
                    : val === 'D-005'
                    ? 'Adeudos de Viaje y Anticipos sin Comprobar'
                    : val === 'D-010'
                    ? 'Amortización Crédito INFONAVIT'
                    : 'Otras Deducciones';
                setDeductionForm({
                  ...deductionForm,
                  deductionConceptCode: val,
                  conceptDescription: desc,
                });
              }}
              options={[
                { value: 'D-004', label: 'Préstamo Fondo / Caja de Ahorro' },
                { value: 'D-005', label: 'Adeudos de Viaje y Anticipos' },
                { value: 'D-010', label: 'Amortización Crédito INFONAVIT' },
              ]}
            />
            <VortexInput
              label="Monto a Descontar ($)"
              type="number"
              value={deductionForm.amount}
              onChange={(val) => setDeductionForm({ ...deductionForm, amount: Number(val) })}
            />
            <VortexInput
              label="Número de Referencia / Pagaré"
              type="text"
              value={deductionForm.referenceDocumentNumber || ''}
              onChange={(val) =>
                setDeductionForm({ ...deductionForm, referenceDocumentNumber: val })
              }
            />
            <div className="flex gap-3 pt-3">
              <VortexButton variant="secondary" onClick={onCloseDeduction}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                onClick={onAddDeduction}
                loading={loading} disabled={loading}
              >
                Aplicar Descuento
              </VortexButton>
            </div>
          </div>
        </VortexModal>
      )}

      {/* Modal de Dispersión SPEI */}
      {showDisburseModal && (
        <VortexModal
          isOpen={true}
          onClose={onCloseDisburse}
          title={t('Dispersión SPEI de Liquidación')}
          maxWidthClass="max-w-md"
        >
          <div className="space-y-4">
            <div className="bg-[var(--vtx-semanticOkBg)] p-3 rounded-xl border border-[var(--vtx-semanticOkBorder)] text-[var(--vtx-semanticOkText)] text-xs">
              <span className="block font-bold">Monto Total a Transferir:</span>
              <span className="text-xl font-bold">
                {formatCurrency(selectedSettlement.netSeveranceAmountToPay)}
              </span>
              <div className="text-[var(--vtx-semanticOkText)] mt-0.5">
                
                {t('Colaborador:')} {selectedSettlement.employeeFullName}
              </div>
            </div>

            <div className="space-y-3 text-sm">
              <VortexInput
                label="Responsable de Dispersión (Tesorería)"
                type="text"
                value={disburseForm.disbursedBy}
                onChange={(val) => setDisburseForm({ ...disburseForm, disbursedBy: val })}
              />
              <VortexInput
                label="Clave de Rastreo SPEI / Referencia Bancaria"
                type="text"
                value={disburseForm.bankDisbursementReference}
                onChange={(val) =>
                  setDisburseForm({ ...disburseForm, bankDisbursementReference: val })
                }
              />
              <div className="flex gap-3 pt-3">
                <VortexButton variant="secondary" onClick={onCloseDisburse}>
                  
                  {t('Cancelar')}
                </VortexButton>
                <VortexButton
                  variant="primary"
                  onClick={onConfirmDisburse}
                  loading={loading} disabled={loading}
                >
                  Confirmar Pago SPEI
                </VortexButton>
              </div>
            </div>
          </div>
        </VortexModal>
      )}

      {/* Modal de Audiencia CFCRL */}
      {showAgreementModal && (
        <VortexModal
          isOpen={true}
          onClose={onCloseAgreement}
          title="Programar Audiencia ante el CFCRL"
          maxWidthClass="max-w-md"
        >
          <div className="space-y-3 text-sm">
            <VortexInput
              label="Sede / Delegación CFCRL"
              type="text"
              value={agreementForm.cfcrlBranchOffice}
              onChange={(val) =>
                setAgreementForm({ ...agreementForm, cfcrlBranchOffice: val })
              }
            />
            <VortexInput
              label="Funcionario Conciliador"
              type="text"
              value={agreementForm.conciliatorOfficialName}
              onChange={(val) =>
                setAgreementForm({ ...agreementForm, conciliatorOfficialName: val })
              }
            />
            <VortexInput
              label="Fecha y Hora de Cita / Audiencia"
              type="datetime-local"
              value={agreementForm.scheduledAudienciaUtc}
              onChange={(val) =>
                setAgreementForm({ ...agreementForm, scheduledAudienciaUtc: val })
              }
            />
            <div className="flex gap-3 pt-3">
              <VortexButton variant="secondary" onClick={onCloseAgreement}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                onClick={onScheduleAgreement}
                loading={loading} disabled={loading}
              >
                Agendar Audiencia
              </VortexButton>
            </div>
          </div>
        </VortexModal>
      )}
    </>
  );
};
