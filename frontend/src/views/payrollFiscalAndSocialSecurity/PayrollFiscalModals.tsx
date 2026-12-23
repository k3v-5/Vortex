import React from 'react';
import { Lock } from 'lucide-react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
 useVortexI18n, } from '../../components/vortex';
import {
  UpsertTaxBracketRequest,
  SocialSecurityRateDto,
  UpdateSocialSecurityRateRequest,
  UpsertStatutoryReferenceRequest,
  BimonthlyVariableSbcDto,
  SuaBatchExportResultDto,
} from '../../types/modular-engine';

interface PayrollFiscalModalsProps {
  isBracketModalOpen: boolean;
  onCloseBracketModal: () => void;
  bracketForm: UpsertTaxBracketRequest;
  onBracketFormChange: (form: UpsertTaxBracketRequest) => void;
  onSaveTaxBracket: (e: React.FormEvent) => void;

  isRateModalOpen: boolean;
  onCloseRateModal: () => void;
  selectedRateForEdit: SocialSecurityRateDto | null;
  rateEditForm: UpdateSocialSecurityRateRequest;
  onRateEditFormChange: (form: UpdateSocialSecurityRateRequest) => void;
  onSaveSocialSecurityRate: (e: React.FormEvent) => void;

  isApplyVariabilityModalOpen: boolean;
  onCloseApplyVariabilityModal: () => void;
  variabilityRecords: BimonthlyVariableSbcDto[];
  selectedBimester: number;
  cryptoTokenInput: string;
  onCryptoTokenChange: (val: string) => void;
  onApplyVariability: () => void;

  isSuaBatchModalOpen: boolean;
  onCloseSuaBatchModal: () => void;
  generatedSuaBatch: SuaBatchExportResultDto | null;

  isRefModalOpen: boolean;
  onCloseRefModal: () => void;
  refForm: UpsertStatutoryReferenceRequest;
  onRefFormChange: (form: UpsertStatutoryReferenceRequest) => void;
  onSaveStatutoryRef: (e: React.FormEvent) => void;
}

export function PayrollFiscalModals({
  isBracketModalOpen,
  onCloseBracketModal,
  bracketForm,
  onBracketFormChange,
  onSaveTaxBracket,

  isRateModalOpen,
  onCloseRateModal,
  selectedRateForEdit,
  rateEditForm,
  onRateEditFormChange,
  onSaveSocialSecurityRate,

  isApplyVariabilityModalOpen,
  onCloseApplyVariabilityModal,
  variabilityRecords,
  selectedBimester,
  cryptoTokenInput,
  onCryptoTokenChange,
  onApplyVariability,

  isSuaBatchModalOpen,
  onCloseSuaBatchModal,
  generatedSuaBatch,

  isRefModalOpen,
  onCloseRefModal,
  refForm,
  onRefFormChange,
  onSaveStatutoryRef,
}: PayrollFiscalModalsProps) {
  const { t } = useVortexI18n();
  return (
    <>
      {isBracketModalOpen && (
        <VortexModal
          isOpen={true}
          onClose={onCloseBracketModal}
          title="Nuevo Rango de Retención Fiscal"
          maxWidthClass="max-w-md"
        >
          <form onSubmit={onSaveTaxBracket} className="space-y-3 text-xs">
            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="block text-[var(--vtx-textMuted)] mb-1">{t('Tipo:')}</label>
                <VortexSelect
                  value={bracketForm.bracketType}
                  onChange={(val) => onBracketFormChange({ ...bracketForm, bracketType: String(val) })}
                  options={[
                    { value: 'ISR', label: 'ISR Art. 96' },
                    { value: 'EMPLOYMENT_SUBSIDY', label: 'Subsidio Empleo' },
                  ]}
                />
              </div>
              <div>
                <label className="block text-[var(--vtx-textMuted)] mb-1">Periodicidad:</label>
                <VortexSelect
                  value={bracketForm.periodicity}
                  onChange={(val) => onBracketFormChange({ ...bracketForm, periodicity: String(val) })}
                  options={[
                    { value: 'Monthly', label: 'Mensual' },
                    { value: 'Biweekly', label: 'Quincenal' },
                    { value: 'Weekly', label: 'Semanal' },
                  ]}
                />
              </div>
            </div>

            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="block text-[var(--vtx-textMuted)] mb-1">Límite Inferior ($):</label>
                <VortexInput
                  type="number"
                  value={String(bracketForm.lowerLimit)}
                  onChange={(val) => onBracketFormChange({ ...bracketForm, lowerLimit: parseFloat(val) || 0 })}
                />
              </div>
              <div>
                <label className="block text-[var(--vtx-textMuted)] mb-1">Límite Superior ($):</label>
                <VortexInput
                  type="number"
                  value={String(bracketForm.upperLimit)}
                  onChange={(val) => onBracketFormChange({ ...bracketForm, upperLimit: parseFloat(val) || 0 })}
                />
              </div>
            </div>

            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="block text-[var(--vtx-textMuted)] mb-1">Cuota Fija ($):</label>
                <VortexInput
                  type="number"
                  value={String(bracketForm.fixedFee)}
                  onChange={(val) => onBracketFormChange({ ...bracketForm, fixedFee: parseFloat(val) || 0 })}
                />
              </div>
              <div>
                <label className="block text-[var(--vtx-textMuted)] mb-1">% Sobre Excedente:</label>
                <VortexInput
                  type="number"
                  value={String(bracketForm.overLimitPercentage)}
                  onChange={(val) => onBracketFormChange({ ...bracketForm, overLimitPercentage: parseFloat(val) || 0 })}
                />
              </div>
            </div>

            <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                variant="secondary"
                size="sm"
                onClick={onCloseBracketModal}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                size="sm"
                type="submit"
              >
                Guardar Rango
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {isRateModalOpen && selectedRateForEdit && (
        <VortexModal
          isOpen={true}
          onClose={onCloseRateModal}
          title={`Modificar Cuota IMSS: ${selectedRateForEdit.insuranceBranchCode}`}
          maxWidthClass="max-w-md"
        >
          <form onSubmit={onSaveSocialSecurityRate} className="space-y-3 text-xs">
            <div>
              <label className="block text-[var(--vtx-textMuted)] mb-1">Tasa Patronal (%):</label>
              <VortexInput
                type="number"
                value={String(rateEditForm.employerRatePercentage)}
                onChange={(val) => onRateEditFormChange({ ...rateEditForm, employerRatePercentage: parseFloat(val) || 0 })}
              />
            </div>

            <div>
              <label className="block text-[var(--vtx-textMuted)] mb-1">Tasa Obrera (%):</label>
              <VortexInput
                type="number"
                value={String(rateEditForm.employeeRatePercentage)}
                onChange={(val) => onRateEditFormChange({ ...rateEditForm, employeeRatePercentage: parseFloat(val) || 0 })}
              />
            </div>

            {selectedRateForEdit.appliesRiskClass && (
              <div>
                <label className="block text-[var(--vtx-textMuted)] mb-1">Prima de Riesgo de Trabajo (%):</label>
                <VortexInput
                  type="number"
                  value={String(rateEditForm.riskPremiumRate)}
                  onChange={(val) => onRateEditFormChange({ ...rateEditForm, riskPremiumRate: parseFloat(val) || 0 })}
                />
              </div>
            )}

            <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                variant="secondary"
                size="sm"
                onClick={onCloseRateModal}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                size="sm"
                type="submit"
              >
                Actualizar Tasa
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {isApplyVariabilityModalOpen && (
        <VortexModal
          isOpen={true}
          onClose={onCloseApplyVariabilityModal}
          title={t('Aplicar SBC y Generar Movimientos SUA')}
          maxWidthClass="max-w-md"
        >
          <p className="text-xs text-[var(--vtx-textSecondary)]">
            Se aplicará el nuevo Salario Base de Cotización (SBC) a los {variabilityRecords.length} trabajadores del Bimestre {selectedBimester} y se generarán los movimientos afiliatorios tipo 08 (Modificación de Salario).
          </p>

          <div className="space-y-1.5 text-xs">
            <label className="block text-[var(--vtx-semanticCritText)] font-semibold flex items-center gap-1.5">
              <Lock className="w-3.5 h-3.5" />
              <span>Token de Seguridad (Opcional):</span>
            </label>
            <VortexInput
              placeholder="Token de autorización..."
              value={cryptoTokenInput}
              onChange={onCryptoTokenChange}
            />
          </div>

          <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderDefault)] text-xs">
            <VortexButton
              variant="secondary"
              size="sm"
              onClick={onCloseApplyVariabilityModal}
            >
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton
              variant="success"
              size="sm"
              onClick={onApplyVariability}
            >
              Confirmar Aplicación
            </VortexButton>
          </div>
        </VortexModal>
      )}

      {isSuaBatchModalOpen && generatedSuaBatch && (
        <VortexModal
          isOpen={true}
          onClose={onCloseSuaBatchModal}
          title={t('Lote de Movimientos SUA / IDSE Generado')}
          maxWidthClass="max-w-2xl"
        >
          <div className="space-y-2 text-xs">
            <div className="text-[var(--vtx-textSecondary)] font-semibold">
              Contenido del Archivo Plano (Layout Oficial SUA/IDSE):
            </div>
            <pre className="bg-[var(--vtx-bgCanvas)] p-4 rounded-xl border border-[var(--vtx-borderDefault)] text-[11px] font-mono text-[var(--vtx-semanticOkText)] overflow-x-auto max-h-64">
              {generatedSuaBatch.layoutPlainTextContent || 'Sin registros.'}
            </pre>
          </div>

          <div className="flex justify-between items-center pt-3 border-t border-[var(--vtx-borderDefault)] text-xs">
            <span className="text-[var(--vtx-textMuted)]">Total Movimientos: {generatedSuaBatch.totalMovements}</span>
            <VortexButton
              variant="primary"
              size="sm"
              onClick={onCloseSuaBatchModal}
            >
              Cerrar Visor
            </VortexButton>
          </div>
        </VortexModal>
      )}

      {isRefModalOpen && (
        <VortexModal
          isOpen={true}
          onClose={onCloseRefModal}
          title="Valor Legal de Referencia"
          maxWidthClass="max-w-md"
        >
          <form onSubmit={onSaveStatutoryRef} className="space-y-3 text-xs">
            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="block text-[var(--vtx-textMuted)] mb-1">Código de Referencia:</label>
                <VortexInput
                  value={refForm.referenceTypeCode}
                  onChange={(val) => onRefFormChange({ ...refForm, referenceTypeCode: val })}
                  required
                />
              </div>
              <div>
                <label className="block text-[var(--vtx-textMuted)] mb-1">Año Fiscal:</label>
                <VortexInput
                  type="number"
                  value={String(refForm.fiscalYear)}
                  onChange={(val) => onRefFormChange({ ...refForm, fiscalYear: parseInt(val) || 2026 })}
                  required
                />
              </div>
            </div>

            <div>
              <label className="block text-[var(--vtx-textMuted)] mb-1">Nombre Descriptivo:</label>
              <VortexInput
                value={refForm.referenceName}
                onChange={(val) => onRefFormChange({ ...refForm, referenceName: val })}
                required
              />
            </div>

            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="block text-[var(--vtx-textMuted)] mb-1">Importe Diario ($):</label>
                <VortexInput
                  type="number"
                  value={String(refForm.dailyAmount)}
                  onChange={(val) => onRefFormChange({ ...refForm, dailyAmount: parseFloat(val) || 0 })}
                  required
                />
              </div>
              <div>
                <label className="block text-[var(--vtx-textMuted)] mb-1">Importe Mensual ($):</label>
                <VortexInput
                  type="number"
                  value={String(refForm.monthlyAmount)}
                  onChange={(val) => onRefFormChange({ ...refForm, monthlyAmount: parseFloat(val) || 0 })}
                />
              </div>
            </div>

            <div>
              <label className="block text-[var(--vtx-textMuted)] mb-1">Fecha Entrada en Vigor:</label>
              <VortexInput
                type="date"
                value={refForm.effectiveDateUtc ? refForm.effectiveDateUtc.substring(0, 10) : ''}
                onChange={(val) => onRefFormChange({ ...refForm, effectiveDateUtc: val })}
              />
            </div>

            <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                variant="secondary"
                size="sm"
                onClick={onCloseRefModal}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                size="sm"
                type="submit"
              >
                Guardar Referencia
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
}
