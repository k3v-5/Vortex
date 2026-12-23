import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexTextarea,
  VortexCheckbox,
 useVortexI18n, } from '../../components/vortex';
import type {
  MobileTelephonyAssignmentDto,
  ReportLossOrDamageDto,
  CreateMobileTelephonyDataPlanDto,
  CreateMobileTelephonyCorporateAccountDto,
  CreateMobileTelephonyAccessoryDto,
} from '../../types/modular-engine';

interface MobileTelephonySecondaryModalsProps {
  showLossDamageModal: boolean;
  setShowLossDamageModal: (show: boolean) => void;
  lossDamageForm: ReportLossOrDamageDto;
  setLossDamageForm: React.Dispatch<React.SetStateAction<ReportLossOrDamageDto>>;
  handleReportLossDamage: (e: React.FormEvent) => Promise<void>;
  selectedAssignment: MobileTelephonyAssignmentDto | null;
  simulatedDeduction: () => number;

  showCreatePlanModal: boolean;
  setShowCreatePlanModal: (show: boolean) => void;
  planForm: CreateMobileTelephonyDataPlanDto;
  setPlanForm: React.Dispatch<React.SetStateAction<CreateMobileTelephonyDataPlanDto>>;
  handleCreatePlan: (e: React.FormEvent) => Promise<void>;

  showCreateAccountModal: boolean;
  setShowCreateAccountModal: (show: boolean) => void;
  accountForm: CreateMobileTelephonyCorporateAccountDto;
  setAccountForm: React.Dispatch<React.SetStateAction<CreateMobileTelephonyCorporateAccountDto>>;
  handleCreateAccount: (e: React.FormEvent) => Promise<void>;

  showCreateAccessoryModal: boolean;
  setShowCreateAccessoryModal: (show: boolean) => void;
  accessoryForm: CreateMobileTelephonyAccessoryDto;
  setAccessoryForm: React.Dispatch<React.SetStateAction<CreateMobileTelephonyAccessoryDto>>;
  handleCreateAccessory: (e: React.FormEvent) => Promise<void>;
}

export const MobileTelephonySecondaryModals: React.FC<MobileTelephonySecondaryModalsProps> = ({
  showLossDamageModal,
  setShowLossDamageModal,
  lossDamageForm,
  setLossDamageForm,
  handleReportLossDamage,
  selectedAssignment,
  simulatedDeduction,
  showCreatePlanModal,
  setShowCreatePlanModal,
  planForm,
  setPlanForm,
  handleCreatePlan,
  showCreateAccountModal,
  setShowCreateAccountModal,
  accountForm,
  setAccountForm,
  handleCreateAccount,
  showCreateAccessoryModal,
  setShowCreateAccessoryModal,
  accessoryForm,
  setAccessoryForm,
  handleCreateAccessory,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {showLossDamageModal && selectedAssignment && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowLossDamageModal(false)}
          title={<>Reportar Extravío, Robo o Daño</>}
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={handleReportLossDamage} className="p-6 space-y-4">
            <div className="bg-[var(--vtx-bgElevated)] p-3 rounded-lg text-xs space-y-1">
              <div>{t('Folio:')} <span className="font-bold text-[var(--vtx-textPrimary)]">{selectedAssignment.assignmentFolio}</span></div>
              <div>{t('Operador:')} <span className="font-semibold text-[var(--vtx-textPrimary)]">{selectedAssignment.employeeFullName}</span></div>
              <div>{t('Equipo:')} <span className="font-semibold text-[var(--vtx-textPrimary)]">{selectedAssignment.deviceModelAndImei}</span></div>
            </div>

            <VortexSelect
              label={t('Tipo de Incidencia')}
              value={lossDamageForm.status}
              onChange={(val) => setLossDamageForm({ ...lossDamageForm, status: val as any })}
              options={[
                { value: 'EXTRAVIADO_ROBADO', label: 'Extraviado o Robado en Ruta' },
                { value: 'DANADO_REPARACION', label: 'Dañado / Requiere Reparación' },
              ]}
            />

            <div className="grid grid-cols-1 gap-2 p-3 bg-[var(--vtx-semanticWarnBg)] border border-[var(--vtx-semanticWarnBorder)] rounded-lg">
              <VortexCheckbox
                label="Cuenta con Acta Ministerial / Denuncia Penal ante Fiscalía"
                checked={lossDamageForm.hasPoliceReport}
                onChange={(checked) => setLossDamageForm({ ...lossDamageForm, hasPoliceReport: checked })}
              />
              <VortexCheckbox
                label="Existe Negligencia Comprobada del Operador"
                checked={lossDamageForm.isNegligentDamage}
                onChange={(checked) => setLossDamageForm({ ...lossDamageForm, isNegligentDamage: checked })}
              />
            </div>

            <VortexInput
              label="Salario Mensual del Operador (Para Tope LFT Art. 110)"
              type="number"
              step="100"
              min={0}
              required
              value={lossDamageForm.employeeMonthlySalary}
              onChange={(val) => setLossDamageForm({ ...lossDamageForm, employeeMonthlySalary: Number(val) })}
            />

            <div className="p-4 bg-[var(--vtx-semanticCritBg)] border border-[var(--vtx-semanticCritBorder)] rounded-lg space-y-1">
              <div className="flex items-center justify-between">
                <span className="text-xs font-semibold text-[var(--vtx-semanticCritText)]">Deducción Calculada por Política:</span>
                <span className="text-lg font-black text-[var(--vtx-semanticCritText)]">
                  ${simulatedDeduction().toLocaleString('es-MX', { minimumFractionDigits: 2 })} MXN
                </span>
              </div>
              <div className="text-[11px] text-[var(--vtx-semanticCritText)]">
                {lossDamageForm.hasPoliceReport ? (
                  '✅ Exención total (100%) por presentación de acta ministerial formal.'
                ) : (
                  'Tope máximo de deducción conforme al Art. 110 LFT (no excede salario mensual ni 50% de daño).'
                )}
              </div>
            </div>

            <VortexInput
              label="Motivo o Razón de la Deducción"
              value={lossDamageForm.deductionReason || ''}
              onChange={(val) => setLossDamageForm({ ...lossDamageForm, deductionReason: val })}
              placeholder={t('Ej. Descuidos graves de custodia en patio')}
            />

            <VortexTextarea
              label="Notas Detalladas del Hecho"
              rows={2}
              value={lossDamageForm.notes || ''}
              onChange={(val) => setLossDamageForm({ ...lossDamageForm, notes: val })}
              placeholder={t('Explicación de cómo ocurrieron los hechos...')}
            />

            <div className="flex items-center justify-end gap-3 pt-4 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                type="button"
                variant="secondary"
                onClick={() => setShowLossDamageModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="danger"
              >
                Confirmar Incidencia & Deducción
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showCreatePlanModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowCreatePlanModal(false)}
          title={<>Registrar Plan Tarifario</>}
          maxWidthClass="max-w-md"
        >
          <form onSubmit={handleCreatePlan} className="p-6 space-y-4">
            <VortexInput
              label={t('Nombre Comercial')}
              required
              value={planForm.planName}
              onChange={(val) => setPlanForm({ ...planForm, planName: val })}
              placeholder={t('Ej. Plan Telcel Flota Tráfico 15GB')}
            />
            <div className="grid grid-cols-2 gap-4">
              <VortexInput
                label="Datos Mensuales (GB)"
                required
                value={planForm.includedDataGigabytes || ''}
                onChange={(val) => setPlanForm({ ...planForm, includedDataGigabytes: val })}
                placeholder="15.0"
              />
              <VortexInput
                label="Renta Mensual (MXN)"
                type="number"
                step="0.01"
                min={0}
                required
                value={planForm.monthlyRentPrice}
                onChange={(val) => setPlanForm({ ...planForm, monthlyRentPrice: Number(val) })}
              />
            </div>

            <div className="grid grid-cols-2 gap-4">
              <VortexInput
                label="Minutos Incluidos"
                value={planForm.includedMinutesAllCarriers || ''}
                onChange={(val) => setPlanForm({ ...planForm, includedMinutesAllCarriers: val })}
                placeholder="5000"
              />
              <VortexInput
                label="SMS Incluidos"
                value={planForm.includedSms || ''}
                onChange={(val) => setPlanForm({ ...planForm, includedSms: val })}
                placeholder="1000"
              />
            </div>

            <div>
              <VortexCheckbox
                label="Redes Sociales & Apps de Tráfico Ilimitadas"
                checked={planForm.isUnlimitedSocialMedia}
                onChange={(checked) => setPlanForm({ ...planForm, isUnlimitedSocialMedia: checked })}
              />
            </div>

            <div className="flex items-center justify-end gap-3 pt-4 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                type="button"
                variant="secondary"
                onClick={() => setShowCreatePlanModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="primary"
              >
                Guardar Plan
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showCreateAccountModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowCreateAccountModal(false)}
          title={<>Registrar Cuenta Corporativa</>}
          maxWidthClass="max-w-md"
        >
          <form onSubmit={handleCreateAccount} className="p-6 space-y-4">
            <VortexInput
              label="Número de Cuenta Carrier"
              required
              value={accountForm.accountNumber}
              onChange={(val) => setAccountForm({ ...accountForm, accountNumber: val })}
            />
            <VortexInput
              label="Descripción de la Cuenta"
              required
              value={accountForm.accountDescription}
              onChange={(val) => setAccountForm({ ...accountForm, accountDescription: val })}
            />
            <div className="grid grid-cols-2 gap-4">
              <VortexInput
                label="Carrier"
                required
                value={accountForm.carrierName}
                onChange={(val) => setAccountForm({ ...accountForm, carrierName: val })}
              />
              <VortexInput
                label="Límite de Crédito (MXN)"
                type="number"
                step="1000"
                min={0}
                value={accountForm.creditLimitAmount}
                onChange={(val) => setAccountForm({ ...accountForm, creditLimitAmount: Number(val) })}
              />
            </div>
            <div>
              <VortexCheckbox
                label="Cuenta Maestra Consolidada"
                checked={accountForm.isParentAccount}
                onChange={(checked) => setAccountForm({ ...accountForm, isParentAccount: checked })}
              />
            </div>

            <div className="flex items-center justify-end gap-3 pt-4 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                type="button"
                variant="secondary"
                onClick={() => setShowCreateAccountModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="primary"
              >
                
                {t('Guardar Cuenta')}
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showCreateAccessoryModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowCreateAccessoryModal(false)}
          title={<>Registrar Accesorio / Consumible</>}
          maxWidthClass="max-w-md"
        >
          <form onSubmit={handleCreateAccessory} className="p-6 space-y-4">
            <VortexSelect
              label="Tipo de Accesorio"
              value={accessoryForm.accessoryType}
              onChange={(val) => setAccessoryForm({ ...accessoryForm, accessoryType: val })}
              options={[
                { value: 'CARGADOR_VEHICULAR_12V', label: 'Cargador Vehicular 12V Tracto' },
                { value: 'FUNDA_USO_RUDO', label: 'Funda de Uso Rudo Anticaídas' },
                { value: 'SOPORTE_ANTIVIBRACION', label: 'Soporte Antivibración Tablero' },
                { value: 'CABLE_USB_REFORZADO', label: 'Cable USB Reforzado' },
                { value: 'ADAPTADOR_CORRIENTE', label: 'Adaptador de Corriente 110V' },
              ]}
            />
            <div className="grid grid-cols-2 gap-4">
              <VortexInput
                label={t('Marca')}
                required
                value={accessoryForm.brand}
                onChange={(val) => setAccessoryForm({ ...accessoryForm, brand: val })}
              />
              <VortexInput
                label="Valor Comercial (MXN)"
                type="number"
                step="10"
                min={0}
                required
                value={accessoryForm.commercialValue}
                onChange={(val) => setAccessoryForm({ ...accessoryForm, commercialValue: Number(val) })}
              />
            </div>
            <VortexInput
              label={t('Descripción')}
              value={accessoryForm.description || ''}
              onChange={(val) => setAccessoryForm({ ...accessoryForm, description: val })}
            />

            <div className="flex items-center justify-end gap-3 pt-4 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                type="button"
                variant="secondary"
                onClick={() => setShowCreateAccessoryModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="primary"
              >
                Guardar Accesorio
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
