import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexTextarea,
 useVortexI18n, } from '../../components/vortex';
import {
  CreateDriverAdvancePayload,
  AuthorizeDriverAdvancePayload,
  DisburseDriverAdvancePayload,
  LiquidateAdvancePayload,
  ConsolidateAdvancesPayload,
} from '../../types/modular-engine';

interface DriverTravelExpensesModalsProps {
  isCreateModalOpen: boolean;
  setIsCreateModalOpen: (v: boolean) => void;
  onCreateAdvance: (e: React.FormEvent) => void;
  createForm: CreateDriverAdvancePayload;
  setCreateForm: React.Dispatch<React.SetStateAction<CreateDriverAdvancePayload>>;

  isAuthorizeModalOpen: boolean;
  setIsAuthorizeModalOpen: (v: boolean) => void;
  onAuthorizeAdvance: (e: React.FormEvent) => void;
  authForm: AuthorizeDriverAdvancePayload;
  setAuthForm: React.Dispatch<React.SetStateAction<AuthorizeDriverAdvancePayload>>;

  isDisburseModalOpen: boolean;
  setIsDisburseModalOpen: (v: boolean) => void;
  onDisburseAdvance: (e: React.FormEvent) => void;
  disburseForm: DisburseDriverAdvancePayload;
  setDisburseForm: React.Dispatch<React.SetStateAction<DisburseDriverAdvancePayload>>;

  isLiquidateModalOpen: boolean;
  setIsLiquidateModalOpen: (v: boolean) => void;
  onLiquidateAdvance: (e: React.FormEvent) => void;
  liquidateForm: LiquidateAdvancePayload;
  setLiquidateForm: React.Dispatch<React.SetStateAction<LiquidateAdvancePayload>>;

  isConsolidateModalOpen: boolean;
  setIsConsolidateModalOpen: (v: boolean) => void;
  onConsolidateAdvances: (e: React.FormEvent) => void;
  consolidateForm: ConsolidateAdvancesPayload;
  setConsolidateForm: React.Dispatch<React.SetStateAction<ConsolidateAdvancesPayload>>;
}

export const DriverTravelExpensesModals: React.FC<DriverTravelExpensesModalsProps> = ({
  isCreateModalOpen,
  setIsCreateModalOpen,
  onCreateAdvance,
  createForm,
  setCreateForm,
  isAuthorizeModalOpen,
  setIsAuthorizeModalOpen,
  onAuthorizeAdvance,
  authForm,
  setAuthForm,
  isDisburseModalOpen,
  setIsDisburseModalOpen,
  onDisburseAdvance,
  disburseForm,
  setDisburseForm,
  isLiquidateModalOpen,
  setIsLiquidateModalOpen,
  onLiquidateAdvance,
  liquidateForm,
  setLiquidateForm,
  isConsolidateModalOpen,
  setIsConsolidateModalOpen,
  onConsolidateAdvances,
  consolidateForm,
  setConsolidateForm,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      <VortexModal
        isOpen={isCreateModalOpen}
        onClose={() => setIsCreateModalOpen(false)}
        title="Nueva Solicitud de Viáticos de Operador"
        maxWidthClass="max-w-2xl"
      >
        <form onSubmit={onCreateAdvance} className="space-y-4">
          <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
            <VortexInput
              label={t('Operador')}
              type="text"
              value={createForm.operatorName}
              onChange={(val) => setCreateForm({ ...createForm, operatorName: val })}
              required
            />
            <VortexInput
              label={t('Económico Unidad')}
              type="text"
              value={createForm.unitEconomicNumber}
              onChange={(val) => setCreateForm({ ...createForm, unitEconomicNumber: val })}
              required
            />
            <VortexInput
              label={t('Origen')}
              type="text"
              value={createForm.originCity}
              onChange={(val) => setCreateForm({ ...createForm, originCity: val })}
              required
            />
            <VortexInput
              label={t('Destino')}
              type="text"
              value={createForm.destinationCity}
              onChange={(val) => setCreateForm({ ...createForm, destinationCity: val })}
              required
            />
            <VortexInput
              label="Fecha Salida"
              type="date"
              value={createForm.departureDateUtc}
              onChange={(val) => setCreateForm({ ...createForm, departureDateUtc: val })}
              required
            />
            <VortexInput
              label="Fecha Retorno Estimada"
              type="date"
              value={createForm.estimatedReturnDateUtc}
              onChange={(val) => setCreateForm({ ...createForm, estimatedReturnDateUtc: val })}
              required
            />
            <div className="sm:col-span-2">
              <VortexInput
                label="Importe Solicitado ($ MXN)"
                type="number"
                step="0.01"
                value={createForm.requestedAmount}
                onChange={(val) => setCreateForm({ ...createForm, requestedAmount: Number(val) })}
                required
              />
            </div>
            <div className="sm:col-span-2">
              <VortexTextarea
                label="Comentarios / Justificación"
                value={createForm.comments || ''}
                onChange={(val) => setCreateForm({ ...createForm, comments: val })}
                rows={2}
              />
            </div>
          </div>
          <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="secondary" onClick={() => setIsCreateModalOpen(false)}>{t('Cancelar')}</VortexButton>
            <VortexButton type="submit" variant="primary">Guardar Solicitud</VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={isAuthorizeModalOpen}
        onClose={() => setIsAuthorizeModalOpen(false)}
        title={t('Autorizar Anticipo de Viáticos')}
        maxWidthClass="max-w-md"
      >
        <form onSubmit={onAuthorizeAdvance} className="space-y-4">
          <VortexInput
            label="Importe Autorizado ($ MXN)"
            type="number"
            step="0.01"
            value={authForm.authorizedAmount}
            onChange={(val) => setAuthForm({ ...authForm, authorizedAmount: Number(val) })}
            required
          />
          <VortexInput
            label={t('Usuario Autorizador')}
            type="text"
            value={authForm.user}
            onChange={(val) => setAuthForm({ ...authForm, user: val })}
            required
          />
          <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="secondary" onClick={() => setIsAuthorizeModalOpen(false)}>{t('Cancelar')}</VortexButton>
            <VortexButton type="submit" variant="primary">{t('Confirmar Autorización')}</VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={isDisburseModalOpen}
        onClose={() => setIsDisburseModalOpen(false)}
        title={t('Dispersión Bancaria y Referencia SPEI')}
        maxWidthClass="max-w-md"
      >
        <form onSubmit={onDisburseAdvance} className="space-y-4">
          <VortexInput
            label="Monto Dispersado ($ MXN)"
            type="number"
            step="0.01"
            value={disburseForm.disbursedAmount}
            onChange={(val) => setDisburseForm({ ...disburseForm, disbursedAmount: Number(val) })}
            required
          />
          <VortexInput
            label="Referencia / Rastreo Bancario"
            type="text"
            value={disburseForm.bankDepositReference}
            onChange={(val) => setDisburseForm({ ...disburseForm, bankDepositReference: val })}
            required
          />
          <VortexInput
            label="Usuario Tesorería"
            type="text"
            value={disburseForm.user}
            onChange={(val) => setDisburseForm({ ...disburseForm, user: val })}
            required
          />
          <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="secondary" onClick={() => setIsDisburseModalOpen(false)}>{t('Cancelar')}</VortexButton>
            <VortexButton type="submit" variant="primary">{t('Confirmar Dispersión')}</VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={isLiquidateModalOpen}
        onClose={() => setIsLiquidateModalOpen(false)}
        title={t('Liquidación y Cierre Contable de Viáticos')}
        maxWidthClass="max-w-md"
      >
        <form onSubmit={onLiquidateAdvance} className="space-y-4">
          <p className="text-xs text-[var(--vtx-textSecondary)]">
            Al liquidar el viático se cerrará la comprobación, calculando la diferencia entre el monto dispersado y los comprobantes auditados.
          </p>
          <VortexTextarea
            label="Notas de Cierre / Póliza"
            value={liquidateForm.settlementNotes || ''}
            onChange={(val) => setLiquidateForm({ ...liquidateForm, settlementNotes: val })}
            rows={3}
          />
          <VortexInput
            label="Usuario Liquidador"
            type="text"
            value={liquidateForm.user}
            onChange={(val) => setLiquidateForm({ ...liquidateForm, user: val })}
            required
          />
          <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="secondary" onClick={() => setIsLiquidateModalOpen(false)}>{t('Cancelar')}</VortexButton>
            <VortexButton type="submit" variant="primary">Cerrar y Liquidar</VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={isConsolidateModalOpen}
        onClose={() => setIsConsolidateModalOpen(false)}
        title={t('Consolidación de Solicitudes de Viáticos Multi-Tramo')}
        maxWidthClass="max-w-md"
      >
        <form onSubmit={onConsolidateAdvances} className="space-y-4">
          <p className="text-xs text-[var(--vtx-textSecondary)]">
            Fusiona múltiples anticipos activos en un solo folio consolidado sumando los importes solicitados y dispersados.
          </p>
          <VortexInput
            label="IDs de Viáticos a Unir (separados por coma)"
            type="text"
            placeholder={t('Ej. 1, 2')}
            value={consolidateForm.advanceIdsToConsolidate.join(', ')}
            onChange={(val) => {
              const ids = val.split(',').map((x) => parseInt(x.trim())).filter((x) => !isNaN(x));
              setConsolidateForm({ ...consolidateForm, advanceIdsToConsolidate: ids });
            }}
            required
          />
          <VortexInput
            label="Usuario Coordinador"
            type="text"
            value={consolidateForm.user}
            onChange={(val) => setConsolidateForm({ ...consolidateForm, user: val })}
            required
          />
          <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="secondary" onClick={() => setIsConsolidateModalOpen(false)}>{t('Cancelar')}</VortexButton>
            <VortexButton type="submit" variant="primary">Fusionar Anticipos</VortexButton>
          </div>
        </form>
      </VortexModal>
    </>
  );
};
