import React from 'react';
import { useAuth, formatSessionAuthorizer } from '../../contexts/AuthContext';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexTextarea,
 useVortexI18n, } from '../../components/vortex';
import {
  CreatePayrollRunPayload,
  CalculatePayrollRunPayload,
  AuthorizePayrollRunPayload,
  DispersePayrollRunPayload,
} from '../../types/modular-engine';

export interface PayrollRunExecutionModalsProps {
  showCreateRunModal: boolean;
  setShowCreateRunModal: (show: boolean) => void;
  createRunForm: CreatePayrollRunPayload;
  setCreateRunForm: React.Dispatch<React.SetStateAction<CreatePayrollRunPayload>>;
  handleCreateRun: (e: React.FormEvent) => void;

  showCalculateRunModal: boolean;
  setShowCalculateRunModal: (show: boolean) => void;
  calcRunForm: CalculatePayrollRunPayload;
  setCalcRunForm: React.Dispatch<React.SetStateAction<CalculatePayrollRunPayload>>;
  handleCalculateRun: (e: React.FormEvent) => void;

  showAuthorizeRunModal: boolean;
  setShowAuthorizeRunModal: (show: boolean) => void;
  authRunForm: AuthorizePayrollRunPayload;
  setAuthRunForm: React.Dispatch<React.SetStateAction<AuthorizePayrollRunPayload>>;
  handleAuthorizeRun: (e: React.FormEvent) => void;

  showDisperseRunModal: boolean;
  setShowDisperseRunModal: (show: boolean) => void;
  disperseRunForm: DispersePayrollRunPayload;
  setDisperseRunForm: React.Dispatch<React.SetStateAction<DispersePayrollRunPayload>>;
  handleDisperseRun: (e: React.FormEvent) => void;
}

export const PayrollRunExecutionModals: React.FC<PayrollRunExecutionModalsProps> = ({
  showCreateRunModal,
  setShowCreateRunModal,
  createRunForm,
  setCreateRunForm,
  handleCreateRun,
  showCalculateRunModal,
  setShowCalculateRunModal,
  calcRunForm,
  setCalcRunForm,
  handleCalculateRun,
  showAuthorizeRunModal,
  setShowAuthorizeRunModal,
  authRunForm,
  setAuthRunForm,
  handleAuthorizeRun,
  showDisperseRunModal,
  setShowDisperseRunModal,
  disperseRunForm,
  setDisperseRunForm,
  handleDisperseRun,
}) => {
  const { t } = useVortexI18n();
  const { user } = useAuth();
  const sessionAuthorizer = formatSessionAuthorizer(user);

  React.useEffect(() => {
    if (sessionAuthorizer && authRunForm.authorizedBy !== sessionAuthorizer) {
      setAuthRunForm({ ...authRunForm, authorizedBy: sessionAuthorizer });
    }
  }, [sessionAuthorizer, authRunForm.authorizedBy]);

  return (
    <>
      <VortexModal
        isOpen={showCreateRunModal}
        onClose={() => setShowCreateRunModal(false)}
        title={t('Crear Nueva Corrida de Nómina')}
        subtitle={t('Definición de calendario y periodo de nómina')}
        badgeCode="NOM-NEW"
        maxWidthClass="max-w-2xl"
      >
        <form onSubmit={handleCreateRun} className="space-y-4">
          <div className="grid grid-cols-2 gap-4">
            <div>
              <label className="text-xs font-medium text-[var(--vtx-textSecondary)]">{t('Ejercicio Fiscal')}</label>
              <VortexInput
                type="number"
                value={createRunForm.fiscalYear}
                onChange={(val) => setCreateRunForm({ ...createRunForm, fiscalYear: Number(val) })}
                className="mt-1"
                required
              />
            </div>
            <div>
              <label className="text-xs font-medium text-[var(--vtx-textSecondary)]">Número de Periodo</label>
              <VortexInput
                type="number"
                value={createRunForm.periodNumber}
                onChange={(val) => setCreateRunForm({ ...createRunForm, periodNumber: Number(val) })}
                className="mt-1"
                required
              />
            </div>
          </div>
          <div>
            <label className="text-xs font-medium text-[var(--vtx-textSecondary)]">Tipo de Periodo</label>
            <VortexSelect
              value={createRunForm.periodType}
              onChange={(val) => setCreateRunForm({ ...createRunForm, periodType: Number(val) })}
              className="mt-1"
              options={[
                { value: 1, label: 'Semanal' },
                { value: 2, label: 'Catorcenal' },
                { value: 3, label: 'Quincenal' },
                { value: 4, label: 'Mensual' },
                { value: 5, label: 'Extraordinaria' },
              ]}
            />
          </div>
          <div>
            <label className="text-xs font-medium text-[var(--vtx-textSecondary)]">Descripción / Glosa</label>
            <VortexInput
              value={createRunForm.description}
              onChange={(val) => setCreateRunForm({ ...createRunForm, description: val })}
              className="mt-1"
              required
            />
          </div>
          <div className="grid grid-cols-2 gap-4">
            <div>
              <label className="text-xs font-medium text-[var(--vtx-textSecondary)]">{t('Fecha de Inicio')}</label>
              <VortexInput
                type="date"
                value={createRunForm.startDate}
                onChange={(val) => setCreateRunForm({ ...createRunForm, startDate: val })}
                className="mt-1"
                required
              />
            </div>
            <div>
              <label className="text-xs font-medium text-[var(--vtx-textSecondary)]">Fecha de Fin</label>
              <VortexInput
                type="date"
                value={createRunForm.endDate}
                onChange={(val) => setCreateRunForm({ ...createRunForm, endDate: val })}
                className="mt-1"
                required
              />
            </div>
          </div>
          <div className="grid grid-cols-2 gap-4">
            <div>
              <label className="text-xs font-medium text-[var(--vtx-textSecondary)]">Fecha de Pago</label>
              <VortexInput
                type="date"
                value={createRunForm.paymentDate}
                onChange={(val) => setCreateRunForm({ ...createRunForm, paymentDate: val })}
                className="mt-1"
                required
              />
            </div>
            <div>
              <label className="text-xs font-medium text-[var(--vtx-textSecondary)]">Fecha de Corte</label>
              <VortexInput
                type="date"
                value={createRunForm.cutoffDate}
                onChange={(val) => setCreateRunForm({ ...createRunForm, cutoffDate: val })}
                className="mt-1"
                required
              />
            </div>
          </div>
          <div className="flex justify-end gap-2 pt-4">
            <VortexButton variant="ghost" onClick={() => setShowCreateRunModal(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              Guardar Corrida
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={showCalculateRunModal}
        onClose={() => setShowCalculateRunModal(false)}
        title={t('Calcular Corrida de Nómina')}
        subtitle={t('Generación automática de percepciones, ISR, IMSS y créditos')}
        badgeCode="NOM-CALC"
        maxWidthClass="max-w-md"
      >
        <form onSubmit={handleCalculateRun} className="space-y-4">
          <div>
            <label className="text-xs font-medium text-[var(--vtx-textSecondary)]">Entidad Federativa (ISN)</label>
            <VortexSelect
              value={calcRunForm.stateCode}
              onChange={(val) => setCalcRunForm({ ...calcRunForm, stateCode: val })}
              className="mt-1"
              options={[
                { value: 'NL', label: 'Nuevo León (3.0% + Sobretasa)' },
                { value: 'TAM', label: 'Tamaulipas (3.0%)' },
                { value: 'COA', label: 'Coahuila (2.0%)' },
                { value: 'CDMX', label: 'Ciudad de México (3.0%)' },
              ]}
            />
          </div>
          <div>
            <label className="text-xs font-medium text-[var(--vtx-textSecondary)]">Valor Diario UMA</label>
            <VortexInput
              type="number"
              step="0.01"
              value={calcRunForm.umaValue}
              onChange={(val) => setCalcRunForm({ ...calcRunForm, umaValue: Number(val) })}
              className="mt-1"
              required
            />
          </div>
          <div className="flex justify-end gap-2 pt-4">
            <VortexButton variant="ghost" onClick={() => setShowCalculateRunModal(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              Ejecutar Cálculo
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={showAuthorizeRunModal}
        onClose={() => setShowAuthorizeRunModal(false)}
        title={t('Autorizar Corrida de Nómina')}
        subtitle={t('Firma digital y dictamen gerencial previo a dispersión')}
        badgeCode="NOM-AUTH"
        maxWidthClass="max-w-md"
      >
        <form onSubmit={handleAuthorizeRun} className="space-y-4">
          <div>
            <label className="text-xs font-medium text-[var(--vtx-textSecondary)]">{t('Autorizado Por')}</label>
            <VortexInput
              readOnly
              disabled
              value={sessionAuthorizer}
              className="mt-1"
              required
            />
          </div>
          <div>
            <label className="text-xs font-medium text-[var(--vtx-textSecondary)]">{t('Notas de Autorización')}</label>
            <VortexTextarea
              value={authRunForm.authorizationNotes}
              onChange={(val) => setAuthRunForm({ ...authRunForm, authorizationNotes: val })}
              className="mt-1"
              rows={3}
            />
          </div>
          <div className="flex justify-end gap-2 pt-4">
            <VortexButton variant="ghost" onClick={() => setShowAuthorizeRunModal(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              Aprobar Nómina
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={showDisperseRunModal}
        onClose={() => setShowDisperseRunModal(false)}
        title={t('Dispersión Bancaria SPEI')}
        subtitle={t('Confirmación de pago de nómina vía layout interbancario')}
        badgeCode="NOM-DISP"
        maxWidthClass="max-w-md"
      >
        <form onSubmit={handleDisperseRun} className="space-y-4">
          <div>
            <label className="text-xs font-medium text-[var(--vtx-textSecondary)]">Referencia de Lote Bancario</label>
            <VortexInput
              value={disperseRunForm.bankingDispersalReference}
              onChange={(val) => setDisperseRunForm({ ...disperseRunForm, bankingDispersalReference: val })}
              className="mt-1"
              required
            />
          </div>
          <div className="flex justify-end gap-2 pt-4">
            <VortexButton variant="ghost" onClick={() => setShowDisperseRunModal(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              
              {t('Confirmar Dispersión')}
            </VortexButton>
          </div>
        </form>
      </VortexModal>
    </>
  );
};
